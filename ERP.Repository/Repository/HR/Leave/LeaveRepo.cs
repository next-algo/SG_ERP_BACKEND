using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository
{
    public class LeaveRepo : ILeaveRepo
    {
        private readonly DbContext _dbContext;
        private readonly IAttendanceEODRepo _attendanceEODRepo;

        public LeaveRepo(DbContext _dbContext, IAttendanceEODRepo attendanceEODRepo)
        {
            this._dbContext = _dbContext;
            this._attendanceEODRepo = attendanceEODRepo;
        }

        public async Task<Leave?> Insert(Leave entity)
        {
            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;
            entity.LeaveStatus = LeaveStatus.Pending;

            // Navigation properties are read-only here - never insert them.
            entity.MasterEmployees = null;
            entity.LeaveType = null;
            entity.Approver = null;

            // ---------------- Approver resolution ----------------
            // Route the request to the applicant's line manager (ReportTo) and FREEZE it
            // here — a later manager change must not orphan pending requests.
            // null stays null => the request lands in the HR-role pool instead.
            if (entity.ApproverId == null && entity.MasterEmployeeId.HasValue)
            {
                entity.ApproverId = await _dbContext.MasterEmployees
                    .AsNoTracking()
                    .Where(x => x.Id == entity.MasterEmployeeId.Value)
                    .Select(x => x.ReportTo)
                    .FirstOrDefaultAsync();
            }

            // ---------------- Day-wise expansion ----------------
            // The requested range becomes one Pending LeaveDay per chargeable day: holidays and
            // the policy's weekly offs are skipped unless the sandwich rule charges them — the
            // same days the ESS Apply flow charges (STM-1412: HR leaves charged Sundays).
            if (entity.LeaveDays == null || entity.LeaveDays.Count == 0)
            {
                entity.LeaveDays = new List<LeaveDay>();

                var _from = entity.FromDate.Date;
                var _to = (entity.ToDate ?? entity.FromDate).Date;

                foreach (var day in await ChargeableLeaveDates(entity.MasterEmployeeId, _from, _to))
                {
                    entity.LeaveDays.Add(new LeaveDay
                    {
                        Date = day,
                        DayStatus = LeaveDayStatus.Pending,
                        IsPaid = true,
                        DayFraction = 1.0m,
                        CreationDate = entity.CreationDate,
                        CreatedBy = entity.CreatedBy
                    });
                }
            }

            entity.TotalDays = entity.LeaveDays.Sum(x => x.DayFraction);

            await _dbContext.Leaves.AddAsync(entity);

            var _result = await _dbContext.SaveChangesAsync();

            return await GetLeaveWithDetails(entity.Id);
        }

        public async Task<Leave?> Update(Leave entity)
        {
            // Master Leave "Delete" posts the row back with Status = Deleted. Route it through
            // Delete so an approved leave is cancelled (paid days credited back) before it is
            // hidden — a plain status flip would keep the ledger Debit (STM-1369).
            if (entity.Status == (int)Common.Status.Deleted)
                return await Delete(entity.Id, null, true, entity.ModifiedBy);

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.Leaves
                                                  .Include(x => x.LeaveDays)
                                                  .FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            // Master Leave Maintenance (HR manual corrections): Reason / Attachment /
            // Employee / Approver / record Status stay editable regardless of workflow
            // state. Date range and Leave Type are only editable while every day is
            // still Pending — once a day has been approved or rejected, changing either
            // would misalign the paid/unpaid pricing already locked into the LeaveLedger.
            var _allDaysPending = _existingEntity.LeaveDays.All(x => x.DayStatus == LeaveDayStatus.Pending);

            var _oldFromDate = _existingEntity.FromDate;
            var _oldToDate = _existingEntity.ToDate;

            // A request's employee/type can change but never be REMOVED — an incoming null
            // means "not sent by this client", not "clear it", so keep the existing value.
            if (entity.MasterEmployeeId.HasValue)
                _existingEntity.MasterEmployeeId = _ValueComparison.IsUpdatedValue(_existingEntity.MasterEmployeeId, _existingEntity.MasterEmployeeId, entity.MasterEmployeeId, entity.MasterEmployeeId, "MasterEmployeeId", ref headerChangeLog, "", "HEADER");

            if (entity.LeaveTypeId.HasValue && entity.LeaveTypeId != _existingEntity.LeaveTypeId && !_allDaysPending)
                throw new Exception("Leave Type cannot be changed after any day has been approved or rejected!");

            if (entity.LeaveTypeId.HasValue)
                _existingEntity.LeaveTypeId = _ValueComparison.IsUpdatedValue(_existingEntity.LeaveTypeId, _existingEntity.LeaveTypeId, entity.LeaveTypeId, entity.LeaveTypeId, "LeaveTypeId", ref headerChangeLog, "", "HEADER");

            _existingEntity.FromDate = _ValueComparison.IsUpdatedValue(_existingEntity.FromDate, _existingEntity.FromDate, entity.FromDate, entity.FromDate, "FromDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.ToDate = _ValueComparison.IsUpdatedValue(_existingEntity.ToDate, _existingEntity.ToDate, entity.ToDate, entity.ToDate, "ToDate", ref headerChangeLog, "", "HEADER");

            _existingEntity.Reason = _ValueComparison.IsUpdatedValue(_existingEntity.Reason, _existingEntity.Reason, entity.Reason, entity.Reason, "Reason", ref headerChangeLog, "", "HEADER");
            _existingEntity.AttachmentUrl = _ValueComparison.IsUpdatedValue(_existingEntity.AttachmentUrl, _existingEntity.AttachmentUrl, entity.AttachmentUrl, entity.AttachmentUrl, "AttachmentUrl", ref headerChangeLog, "", "HEADER");

            _existingEntity.ApproverId = _ValueComparison.IsUpdatedValue(_existingEntity.ApproverId, _existingEntity.ApproverId, entity.ApproverId, entity.ApproverId, "ApproverId", ref headerChangeLog, "", "HEADER");

            // WORKFLOW LOCK: LeaveStatus / ApprovedBy / ApprovedDate / RejectionReason are
            // OWNED by the Approve/Reject/Cancel endpoints (ledger + day rows move with
            // them). Whatever the legacy screens send here is silently ignored.

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            // ---------------- Keep the day rows in sync ----------------
            // Date range edits are only allowed while nothing has been actioned yet: if every
            // day is still Pending, regenerate the rows for the new range. Once any day is
            // approved/rejected the range is locked (actioned days must not silently vanish).
            var _rangeChanged = _oldFromDate != _existingEntity.FromDate || _oldToDate != _existingEntity.ToDate;

            if (_rangeChanged)
            {
                if (!_allDaysPending)
                    throw new Exception("Date range cannot be changed after days have been approved or rejected!");

                _dbContext.LeaveDays.RemoveRange(_existingEntity.LeaveDays);
                _existingEntity.LeaveDays = new List<LeaveDay>();

                var _from = _existingEntity.FromDate.Date;
                var _to = (_existingEntity.ToDate ?? _existingEntity.FromDate).Date;

                foreach (var day in await ChargeableLeaveDates(_existingEntity.MasterEmployeeId, _from, _to))
                {
                    _existingEntity.LeaveDays.Add(new LeaveDay
                    {
                        Date = day,
                        DayStatus = LeaveDayStatus.Pending,
                        IsPaid = true,
                        DayFraction = 1.0m,
                        CreationDate = DateTime.UtcNow,
                        CreatedBy = entity.ModifiedBy
                    });
                }
            }

            _existingEntity.TotalDays = _existingEntity.LeaveDays
                .Where(x => x.DayStatus != LeaveDayStatus.Cancelled && x.DayStatus != LeaveDayStatus.Rejected)
                .Sum(x => x.DayFraction);

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = entity.ModifiedBy;

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                headerChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.ChangeLogs.Add(headerChangeLog);
            }

            // Single Update call EF Core tracks entity automatically
            _dbContext.Leaves.Update(_existingEntity);
            var _result = await _dbContext.SaveChangesAsync();

            return await GetLeaveWithDetails(entity.Id);
        }

        /// <summary>
        /// The days of a leave range that are charged, by the employee's policy — same rule as
        /// Apply: holidays and full weekly offs are free, unless the policy's sandwich rule
        /// charges them. No employee or no policy = every calendar day (old behaviour).
        /// </summary>
        /// <summary>Preview for the HR Master Leave popup — exactly the days Insert / Update will save.</summary>
        public Task<List<DateTime>> GetChargeableLeaveDates(int masterEmployeeId, DateTime from, DateTime to)
        {
            if (to.Date < from.Date)
                throw new Exception("To Date cannot be before From Date!");
            return ChargeableLeaveDates(masterEmployeeId, from, to);
        }

        private async Task<List<DateTime>> ChargeableLeaveDates(int? masterEmployeeId, DateTime from, DateTime to)
        {
            var _all = new List<DateTime>();
            for (var d = from.Date; d <= to.Date; d = d.AddDays(1))
                _all.Add(d);

            if (!masterEmployeeId.HasValue || _all.Count == 0)
                return _all;

            var _policyId = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.Id == masterEmployeeId.Value)
                .Select(x => x.PolicyId)
                .FirstOrDefaultAsync();

            var _policies = await _dbContext.HRPolicies
                .Include(p => p.WeeklyOffs)
                .Where(p => (p.Id == _policyId && p.IsActive) || p.IsDefault)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
            var _policy = _policies.FirstOrDefault(p => p.Id == _policyId) ?? _policies.FirstOrDefault(p => p.IsDefault);
            if (_policy == null)
                return _all;

            var _windows = await _dbContext.HRPolicySeasonalWindows
                .Include(w => w.WindowOffs)
                .Where(w => w.FromDate <= to && w.ToDate >= from)
                .AsNoTracking()
                .ToListAsync();

            var _holidays = await _dbContext.Holidays
                .Where(h => h.HolidayStatus == HolidayStatus.Active && !h.IsOptional)
                .Where(h => h.IsRecurringAnnually
                         || (h.FromDate <= to && (h.ToDate ?? h.FromDate) >= from))
                .AsNoTracking()
                .ToListAsync();

            var _work = new List<DateTime>();
            var _off = new List<DateTime>();
            foreach (var d in _all)
            {
                var _offs = HRPolicyCalendar.EffectiveOffs(_policy, HRPolicyCalendar.PickWindow(_windows, _policy.Id, d));
                if (HRPolicyCalendar.IsHoliday(d, _holidays) || HRPolicyCalendar.IsFullWeeklyOff(d, _offs))
                    _off.Add(d);
                else
                    _work.Add(d);
            }

            if (_work.Count == 0)
                throw new Exception("The selected range has no working days — pick different dates.");

            if (_policy.SandwichMode != SandwichMode.None)
            {
                var _firstWork = _work.Min();
                var _lastWork = _work.Max();
                _work.AddRange(_off.Where(off => _policy.SandwichMode == SandwichMode.Adjacent
                                              || (off > _firstWork && off < _lastWork)));
            }

            return _work.OrderBy(x => x).ToList();
        }

        /// <summary>
        /// Resolve a legacy enum-name type string ("Annual", "Umrah", ...) to the LeaveType
        /// master row's Id. Bridge for the old screens that still send Type by name; the new
        /// Apply screen sends LeaveTypeId directly.
        /// </summary>
        public async Task<int?> ResolveLeaveTypeIdByName(string? typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
                return null;

            // Legacy enum member names carry no spaces ("ImmediateFamilyDeath"); the master
            // rows do ("Immediate Family Death") — compare with spaces stripped.
            var _normalized = typeName.Replace(" ", "").ToUpper();

            var _types = await _dbContext.LeaveTypes
                .AsNoTracking()
                .Select(x => new { x.Id, x.Name })
                .ToListAsync();

            return _types.FirstOrDefault(x =>
                (x.Name ?? "").Replace(" ", "").ToUpper() == _normalized)?.Id;
        }

        // ════════════════════════════════════════════════════════════════════════
        // Approval workflow (Leave Approvals inbox)
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Resolve the calling user to their MasterEmployee link + HR-level flag.
        /// HR / Admin / Super Admin act as HR: they see and can action every request.
        /// </summary>
        public async Task<(int? MasterEmployeeId, bool IsHrRole)> GetCallerIdentity(string userId, string userRole)
        {
            var _isHr = Roles.HrLevel.Contains(userRole);

            var _masterEmployeeId = await _dbContext.Users
                .AsNoTracking()
                .Where(x => x.Id == userId)
                .Select(x => x.MasterEmployeeId)
                .FirstOrDefaultAsync();

            return (_masterEmployeeId, _isHr);
        }

        /// <summary>
        /// The approver's inbox: Pending requests routed to THIS manager (ApproverId),
        /// plus — for HR-level roles — every pending request including the unrouted ones
        /// (employees whose ReportTo was empty at apply time).
        /// </summary>
        public async Task<(IEnumerable<Leave> List, int TotalCount, int Pending)> GetPendingApprovals(int? approverMasterEmployeeId, bool isHrRole, QueryParameters queryParameters)
        {
            IQueryable<Leave> _query = _dbContext.Leaves
                .Where(x => x.LeaveStatus == LeaveStatus.Pending);

            if (!isHrRole)
            {
                if (!approverMasterEmployeeId.HasValue)
                    return (Enumerable.Empty<Leave>(), 0, 0); // user not linked to an employee — nothing to approve

                _query = _query.Where(x => x.ApproverId == approverMasterEmployeeId.Value);
            }

            var Pending = await _query.CountAsync();

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.Reason.ToUpper().Contains(search) ||
                    x.MasterEmployees.FullName.ToUpper().Contains(search) ||
                    x.LeaveType.Name.ToUpper().Contains(search));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Include(x => x.LeaveDays.OrderBy(d => d.Date))
                .Include(x => x.LeaveType)
                .Include(x => x.MasterEmployees)
                .Include(x => x.Approver)
                .OrderBy(x => x.FromDate)
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount, Pending);
        }

        /// <summary>
        /// Only the request's frozen approver — or an HR-level role — may action it.
        /// </summary>
        private static void EnsureCanAction(Leave leave, int? actorMasterEmployeeId, bool isHrRole)
        {
            if (isHrRole)
                return;

            if (!actorMasterEmployeeId.HasValue || leave.ApproverId != actorMasterEmployeeId.Value)
                throw new Exception("You are not the approver of this leave request!");
        }

        /// <summary>
        /// Day-wise (partial) approval. The given dates of the request's Pending days become
        /// Approved; every other pending day is auto-REJECTED. Paid/unpaid is resolved per
        /// day against the employee's ledger balance (days beyond the available balance turn
        /// unpaid), and the paid total is debited from the ledger in the same save.
        /// Header: all approved => Approved, mixed => PartiallyApproved.
        /// </summary>
        public async Task<Leave?> Approve(int leaveId, List<DateTime> approvedDates, string? remarks, int? actorMasterEmployeeId, bool isHrRole, string? actedBy, bool payBeyondMonthlyLimit = false)
        {
            var _leave = await _dbContext.Leaves
                .Include(x => x.LeaveDays)
                .Include(x => x.LeaveType)
                .FirstOrDefaultAsync(x => x.Id == leaveId);

            if (_leave == null)
                throw new Exception("Not Found!");

            if (_leave.LeaveStatus != LeaveStatus.Pending)
                throw new Exception($"This request is already {_leave.LeaveStatus} — only Pending requests can be approved.");

            EnsureCanAction(_leave, actorMasterEmployeeId, isHrRole);

            if (approvedDates == null || approvedDates.Count == 0)
                throw new Exception("No days selected — use Reject to decline the whole request.");

            var _wanted = approvedDates.Select(d => d.Date).ToHashSet();
            var _pendingDays = _leave.LeaveDays.Where(d => d.DayStatus == LeaveDayStatus.Pending).ToList();

            if (_wanted.Except(_pendingDays.Select(d => d.Date.Date)).Any())
                throw new Exception("One or more selected days are not pending days of this request!");

            // ---------------- Paid/unpaid per day against the ledger balance ----------------
            // Each day is priced against the balance of ITS OWN leave year (yearly types) —
            // a leave crossing the leave-year boundary draws on both years correctly. Once /
            // lifetime-quota types use one lifetime pool (quota + lifetime ledger); per-request
            // types (Death, Maternity) get a fresh quota for this request. Days are consumed in
            // date order; once a pool runs out the remaining approved days turn UNPAID (9.7.4).
            var _type = _leave.LeaveType;
            var _canDebit = _leave.LeaveTypeId.HasValue && _leave.MasterEmployeeId.HasValue
                            && (_type == null || _type.IsPaid);
            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _isYearly = _type == null || _type.IsYearlyAllocation;
            var _pool = new Dictionary<int, decimal>();      // leave year (or 0 = lifetime) -> available

            async Task<decimal> AvailableFor(int poolKey)
            {
                if (_pool.TryGetValue(poolKey, out var _left)) return _left;
                if (_type != null && _type.IsPerRequestQuota)
                {
                    _pool[poolKey] = _type.QuotaDays;
                    return _type.QuotaDays;
                }
                var _ledgerSum = await _dbContext.LeaveLedgers
                    .AsNoTracking()
                    .Where(x => x.MasterEmployeeId == _leave.MasterEmployeeId!.Value
                             && x.LeaveTypeId == _leave.LeaveTypeId!.Value
                             && (!_isYearly || x.Year == poolKey))
                    .SumAsync(x => (decimal?)x.Days) ?? 0m;
                _left = _isYearly ? _ledgerSum : (_type?.QuotaDays ?? 0m) + _ledgerSum;
                _pool[poolKey] = _left;
                return _left;
            }

            // Monthly paid-leave limits (soft): approved days beyond them stay UNPAID — unless
            // HR explicitly chooses to pay them (then only the balance decides).
            var _payBeyondLimit = payBeyondMonthlyLimit && isHrRole;
            var _beyondLimit = _canDebit && _type != null && !_payBeyondLimit
                ? await DaysBeyondMonthlyLimit(_leave.MasterEmployeeId!.Value, _type,
                    await MonthlyLeaveCapFor(_leave.MasterEmployeeId!.Value),
                    _pendingDays.Where(d => _wanted.Contains(d.Date.Date)).Select(d => (d.Date, d.DayFraction)),
                    _leave.Id)
                : new HashSet<DateTime>();

            var _now = DateTime.UtcNow;
            var _paidByYear = new Dictionary<int, decimal>();  // leave year -> paid days to debit
            ChangeLog changeLog = new ChangeLog();

            foreach (var day in _pendingDays.OrderBy(d => d.Date))
            {
                if (_wanted.Contains(day.Date.Date))
                {
                    day.DayStatus = LeaveDayStatus.Approved;
                    day.IsPaid = false;

                    if (_canDebit && !_beyondLimit.Contains(day.Date.Date))
                    {
                        var _dayYear = LeaveYear.Of(day.Date, _sm);
                        var _poolKey = _isYearly ? _dayYear : 0;
                        var _available = await AvailableFor(_poolKey);

                        // Consume balance in date order; beyond it the day is unpaid.
                        if (_available >= day.DayFraction)
                        {
                            day.IsPaid = true;
                            _pool[_poolKey] = _available - day.DayFraction;
                            _paidByYear[_dayYear] = (_paidByYear.TryGetValue(_dayYear, out var _p) ? _p : 0m) + day.DayFraction;
                        }
                    }
                }
                else
                {
                    day.DayStatus = LeaveDayStatus.Rejected;
                }

                day.ModificationDate = _now;
                day.ModifiedBy = actedBy;
            }

            // ---------------- Ledger debit (paid days only, one row per leave year) ----------------
            foreach (var kv in _paidByYear.Where(kv => kv.Value > 0))
            {
                await _dbContext.LeaveLedgers.AddAsync(new LeaveLedger
                {
                    MasterEmployeeId = _leave.MasterEmployeeId!.Value,
                    LeaveTypeId = _leave.LeaveTypeId!.Value,
                    Year = kv.Key,
                    EntryType = LeaveLedgerEntryType.Debit,
                    Days = -kv.Value,
                    RefLeaveId = _leave.Id,
                    Remarks = $"Leave #{_leave.Id} approved ({kv.Value:0.#} paid day(s), leave year {LeaveYear.Label(kv.Key, _sm)})",
                    CreationDate = _now,
                    CreatedBy = actedBy
                });
            }

            // ---------------- Header derivation ----------------
            var _anyRejected = _leave.LeaveDays.Any(d => d.DayStatus == LeaveDayStatus.Rejected);
            _leave.LeaveStatus = _anyRejected ? LeaveStatus.PartiallyApproved : LeaveStatus.Approved;
            _leave.ApprovedBy = actedBy;
            _leave.ApprovedDate = _now;
            _leave.TotalDays = _leave.LeaveDays
                .Where(x => x.DayStatus == LeaveDayStatus.Approved)
                .Sum(x => x.DayFraction);
            _leave.ModificationDate = _now;
            _leave.ModifiedBy = actedBy;

            changeLog.Details.Add(new ChangeLogDetail
            {
                VariableName = "LeaveStatus",
                OldValue = LeaveStatus.Pending.ToString(),
                NewValue = _leave.LeaveStatus.ToString(),
                Type = ChangeLogType.UPDATE,
                EntryType = "APPROVAL",
                Info = $"{_wanted.Count} day(s) approved ({_paidByYear.Values.Sum():0.#} paid)"
                     + (_beyondLimit.Count > 0 ? $", {_beyondLimit.Count} unpaid — beyond the monthly limit" : "")
                     + (_payBeyondLimit ? ", HR paid beyond the monthly limit" : "")
                     + (string.IsNullOrWhiteSpace(remarks) ? "" : " — " + remarks)
            });
            changeLog.UpdatedBy = actedBy;
            changeLog.DateTime = _now;
            // New list instance: EF doesn't detect an in-place Add on this JSON-converted column.
            _leave.ChangeLogs = (_leave.ChangeLogs ?? new List<ChangeLog>()).Append(changeLog).ToList();

            await _dbContext.SaveChangesAsync();

            // The day may already have an attendance record (a backdated approval, most
            // commonly): if it shows real punch evidence the employee actually attended,
            // that outranks the just-approved leave — reverse it via the same rule an
            // out-of-order punch uses. Otherwise (no record, or a prior EOD-assigned
            // A/W/H/EX with no punch) stamp the day as Leave immediately rather than
            // waiting for the next EOD run.
            if (_leave.MasterEmployeeId.HasValue)
            {
                foreach (var day in _wanted)
                {
                    var _record = await _dbContext.EmployeeAttendanceRecords
                        .FirstOrDefaultAsync(x => x.MasterEmployeeId == _leave.MasterEmployeeId.Value
                                                && x.AttendanceDate.Date == day);

                    if (_record != null && (_record.ClockInTime.HasValue || _record.ClockOutTime.HasValue))
                    {
                        await _attendanceEODRepo.ReverseLeaveIfAttended(_leave.MasterEmployeeId.Value, day, actedBy);
                    }
                    else if (_record != null)
                    {
                        _record.AttendanceStatus = AttendanceStatus.LEAVE;
                        _record.ModificationDate = _now;
                        _record.ModifiedBy = actedBy;
                        await _dbContext.SaveChangesAsync();
                    }
                }
            }

            return await GetLeaveWithDetails(leaveId);
        }

        /// <summary>
        /// Decline the whole request: every pending day becomes Rejected. No ledger movement
        /// (nothing was ever debited for a pending request).
        /// </summary>
        public async Task<Leave?> Reject(int leaveId, string rejectionReason, int? actorMasterEmployeeId, bool isHrRole, string? actedBy)
        {
            if (string.IsNullOrWhiteSpace(rejectionReason))
                throw new Exception("Rejection reason is required!");

            var _leave = await _dbContext.Leaves
                .Include(x => x.LeaveDays)
                .FirstOrDefaultAsync(x => x.Id == leaveId);

            if (_leave == null)
                throw new Exception("Not Found!");

            if (_leave.LeaveStatus != LeaveStatus.Pending)
                throw new Exception($"This request is already {_leave.LeaveStatus} — only Pending requests can be rejected.");

            EnsureCanAction(_leave, actorMasterEmployeeId, isHrRole);

            var _now = DateTime.UtcNow;

            foreach (var day in _leave.LeaveDays.Where(d => d.DayStatus == LeaveDayStatus.Pending))
            {
                day.DayStatus = LeaveDayStatus.Rejected;
                day.ModificationDate = _now;
                day.ModifiedBy = actedBy;
            }

            _leave.LeaveStatus = LeaveStatus.Rejected;
            _leave.RejectionReason = rejectionReason;
            _leave.TotalDays = 0;
            _leave.ModificationDate = _now;
            _leave.ModifiedBy = actedBy;

            ChangeLog changeLog = new ChangeLog();
            changeLog.Details.Add(new ChangeLogDetail
            {
                VariableName = "LeaveStatus",
                OldValue = LeaveStatus.Pending.ToString(),
                NewValue = LeaveStatus.Rejected.ToString(),
                Type = ChangeLogType.UPDATE,
                EntryType = "APPROVAL",
                Info = rejectionReason
            });
            changeLog.UpdatedBy = actedBy;
            changeLog.DateTime = _now;
            // New list instance: EF doesn't detect an in-place Add on this JSON-converted column.
            _leave.ChangeLogs = (_leave.ChangeLogs ?? new List<ChangeLog>()).Append(changeLog).ToList();

            await _dbContext.SaveChangesAsync();

            return await GetLeaveWithDetails(leaveId);
        }

        /// <summary>
        /// Cancel a request. Pending: the owner (or HR) simply withdraws it. Approved /
        /// PartiallyApproved: allowed while no approved day has already passed (HR may
        /// override); the paid days flow BACK into the ledger as a CreditBack row — the
        /// original Debit is never edited (insert-only ledger).
        /// </summary>
        public async Task<Leave?> Cancel(int leaveId, int? actorMasterEmployeeId, bool isHrRole, string? actedBy)
        {
            var _leave = await _dbContext.Leaves
                .Include(x => x.LeaveDays)
                .FirstOrDefaultAsync(x => x.Id == leaveId);

            if (_leave == null)
                throw new Exception("Not Found!");

            if (_leave.LeaveStatus == LeaveStatus.Cancelled || _leave.LeaveStatus == LeaveStatus.Rejected)
                throw new Exception($"This request is already {_leave.LeaveStatus}.");

            // Owner may cancel their own request; approver/HR may cancel too.
            var _isOwner = actorMasterEmployeeId.HasValue && _leave.MasterEmployeeId == actorMasterEmployeeId.Value;
            if (!_isOwner)
                EnsureCanAction(_leave, actorMasterEmployeeId, isHrRole);

            var _now = DateTime.UtcNow;
            var _today = _now.Date;

            // Past approved days are attendance history — only HR may unwind those.
            if (!isHrRole && _leave.LeaveDays.Any(d => d.DayStatus == LeaveDayStatus.Approved && d.Date.Date < _today))
                throw new Exception("Days in the past cannot be cancelled — contact HR.");

            // Paid approved days return to the balance — each into the leave year it was
            // debited from (the day's own leave year), so a cross-year leave unwinds exactly.
            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _paidBackByYear = _leave.LeaveDays
                .Where(d => d.DayStatus == LeaveDayStatus.Approved && d.IsPaid)
                .GroupBy(d => LeaveYear.Of(d.Date, _sm))
                .ToDictionary(g => g.Key, g => g.Sum(d => d.DayFraction));

            foreach (var day in _leave.LeaveDays.Where(d => d.DayStatus == LeaveDayStatus.Pending
                                                         || d.DayStatus == LeaveDayStatus.Approved))
            {
                day.DayStatus = LeaveDayStatus.Cancelled;
                day.ModificationDate = _now;
                day.ModifiedBy = actedBy;
            }

            if (_leave.LeaveTypeId.HasValue && _leave.MasterEmployeeId.HasValue)
            {
                foreach (var kv in _paidBackByYear.Where(kv => kv.Value > 0))
                {
                    await _dbContext.LeaveLedgers.AddAsync(new LeaveLedger
                    {
                        MasterEmployeeId = _leave.MasterEmployeeId.Value,
                        LeaveTypeId = _leave.LeaveTypeId.Value,
                        Year = kv.Key,
                        EntryType = LeaveLedgerEntryType.CreditBack,
                        Days = kv.Value,
                        RefLeaveId = _leave.Id,
                        Remarks = $"Leave #{_leave.Id} cancelled ({kv.Value:0.#} paid day(s) returned, leave year {LeaveYear.Label(kv.Key, _sm)})",
                        CreationDate = _now,
                        CreatedBy = actedBy
                    });
                }
            }

            var _oldStatus = _leave.LeaveStatus;
            _leave.LeaveStatus = LeaveStatus.Cancelled;
            _leave.TotalDays = 0;
            _leave.ModificationDate = _now;
            _leave.ModifiedBy = actedBy;

            ChangeLog changeLog = new ChangeLog();
            changeLog.Details.Add(new ChangeLogDetail
            {
                VariableName = "LeaveStatus",
                OldValue = _oldStatus.ToString(),
                NewValue = LeaveStatus.Cancelled.ToString(),
                Type = ChangeLogType.UPDATE,
                EntryType = "APPROVAL",
                Info = _paidBackByYear.Values.Sum() > 0 ? $"{_paidBackByYear.Values.Sum():0.#} paid day(s) credited back" : "Cancelled before approval"
            });
            changeLog.UpdatedBy = actedBy;
            changeLog.DateTime = _now;
            // New list instance: EF doesn't detect an in-place Add on this JSON-converted column.
            _leave.ChangeLogs = (_leave.ChangeLogs ?? new List<ChangeLog>()).Append(changeLog).ToList();

            await _dbContext.SaveChangesAsync();

            return await GetLeaveWithDetails(leaveId);
        }

        /// <summary>
        /// Delete a request (HR only). A live request (Pending / Approved / PartiallyApproved)
        /// is cancelled first, so paid approved days are credited back to the ledger — a bare
        /// soft delete would leave the Debit behind and the balance short. Then the header and
        /// its day rows are soft-deleted (hidden by the query filters everywhere).
        /// </summary>
        public async Task<Leave?> Delete(int leaveId, int? actorMasterEmployeeId, bool isHrRole, string? actedBy)
        {
            if (!isHrRole)
                throw new Exception("Only HR can delete a leave request.");

            var _leave = await _dbContext.Leaves
                .Include(x => x.LeaveDays)
                .FirstOrDefaultAsync(x => x.Id == leaveId);

            if (_leave == null)
                throw new Exception("Not Found!");

            if (_leave.LeaveStatus != LeaveStatus.Cancelled && _leave.LeaveStatus != LeaveStatus.Rejected)
                await Cancel(leaveId, actorMasterEmployeeId, true, actedBy);   // same tracked _leave is updated

            var _now = DateTime.UtcNow;

            foreach (var day in _leave.LeaveDays)
            {
                day.Status = (int)Common.Status.Deleted;
                day.ModificationDate = _now;
                day.ModifiedBy = actedBy;
            }

            ChangeLog changeLog = new ChangeLog();
            changeLog.Details.Add(new ChangeLogDetail
            {
                VariableName = "Status",
                OldValue = _leave.Status.ToString(),
                NewValue = ((int)Common.Status.Deleted).ToString(),
                Type = ChangeLogType.DELETE,
                EntryType = "HEADER",
                Info = "Leave request deleted"
            });
            changeLog.UpdatedBy = actedBy;
            changeLog.DateTime = _now;
            // New list instance: EF doesn't detect an in-place Add on this JSON-converted column.
            _leave.ChangeLogs = (_leave.ChangeLogs ?? new List<ChangeLog>()).Append(changeLog).ToList();

            _leave.Status = (int)Common.Status.Deleted;
            _leave.ModificationDate = _now;
            _leave.ModifiedBy = actedBy;

            await _dbContext.SaveChangesAsync();

            return _leave;
        }

        /// <summary>The still-pending days of a request — what a bulk approve approves.</summary>
        public async Task<List<DateTime>> GetPendingDates(int leaveId)
        {
            return await _dbContext.LeaveDays
                .AsNoTracking()
                .Where(x => x.LeaveId == leaveId && x.DayStatus == LeaveDayStatus.Pending)
                .Select(x => x.Date)
                .ToListAsync();
        }

        /// <summary>
        /// Drop whatever a failed action left tracked, so the next request of a bulk run
        /// doesn't save half-done changes of the one that failed.
        /// </summary>
        public void DiscardTrackedChanges()
        {
            _dbContext.ChangeTracker.Clear();
        }

        /// <summary>
        /// Days of a request that fall beyond the MONTHLY PAID-LEAVE limits — the leave type's
        /// own MaxPerMonth and the policy's MaxLeavesPerMonth (the latter counts yearly types
        /// only; event leaves are neither capped nor counted). The limits are soft: such days
        /// are not refused, they just turn UNPAID (HR may still pay them on approval).
        /// Counting is in date order against the employee's other PAID pending/approved days
        /// of that month (an unpaid day doesn't use up the limit).
        /// </summary>
        private async Task<HashSet<DateTime>> DaysBeyondMonthlyLimit(int masterEmployeeId, LeaveType type, int policyCap,
            IEnumerable<(DateTime Date, decimal Fraction)> days, int? excludeLeaveId)
        {
            var _over = new HashSet<DateTime>();
            var _policyApplies = policyCap > 0 && type.IsYearlyAllocation;
            if (!type.MaxPerMonth.HasValue && !_policyApplies)
                return _over;

            foreach (var month in days.OrderBy(d => d.Date).GroupBy(d => new { d.Date.Year, d.Date.Month }))
            {
                var _mStart = new DateTime(month.Key.Year, month.Key.Month, 1);
                var _mEnd = _mStart.AddMonths(1);

                var _existing = await _dbContext.LeaveDays
                    .AsNoTracking()
                    .Where(d => d.Leave!.MasterEmployeeId == masterEmployeeId
                             && (excludeLeaveId == null || d.LeaveId != excludeLeaveId)
                             && d.Date >= _mStart && d.Date < _mEnd && d.IsPaid
                             && (d.DayStatus == LeaveDayStatus.Pending || d.DayStatus == LeaveDayStatus.Approved))
                    .Select(d => new { d.DayFraction, d.Leave!.LeaveTypeId, IsYearly = d.Leave.LeaveType == null || d.Leave.LeaveType.IsYearlyAllocation })
                    .ToListAsync();

                var _typeUsed = _existing.Where(x => x.LeaveTypeId == type.Id).Sum(x => x.DayFraction);
                var _yearlyUsed = _existing.Where(x => x.IsYearly).Sum(x => x.DayFraction);

                foreach (var day in month)
                {
                    var _overType = type.MaxPerMonth.HasValue && _typeUsed + day.Fraction > type.MaxPerMonth.Value;
                    var _overPolicy = _policyApplies && _yearlyUsed + day.Fraction > policyCap;
                    if (_overType || _overPolicy)
                    {
                        _over.Add(day.Date.Date);
                        continue;
                    }
                    _typeUsed += day.Fraction;
                    _yearlyUsed += day.Fraction;
                }
            }
            return _over;
        }

        /// <summary>Effective policy's monthly leave cap (assigned-and-active ?? default); 0 = none.</summary>
        private async Task<int> MonthlyLeaveCapFor(int masterEmployeeId)
        {
            var _policyId = await _dbContext.MasterEmployees.AsNoTracking()
                .Where(x => x.Id == masterEmployeeId).Select(x => x.PolicyId).FirstOrDefaultAsync();
            var _caps = await _dbContext.HRPolicies.AsNoTracking()
                .Where(p => (p.Id == _policyId && p.IsActive) || p.IsDefault)
                .Select(p => new { p.Id, p.IsDefault, p.MaxLeavesPerMonth })
                .ToListAsync();
            return (_caps.FirstOrDefault(p => p.Id == _policyId) ?? _caps.FirstOrDefault(p => p.IsDefault))?.MaxLeavesPerMonth ?? 0;
        }

        private async Task<Leave?> GetLeaveWithDetails(int id)
        {
            return await _dbContext.Leaves
                                   .Include(x => x.LeaveDays.OrderBy(d => d.Date))
                                   .Include(x => x.LeaveType)
                                   .Include(x => x.MasterEmployees)
                                   .Include(x => x.Approver)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.Id == id);
        }

        // ═══════════════ Employee self-service Apply (Step 4) ═══════════════
        // EVERY check reads policy / leave-type VALUES — nothing behavioural is
        // hardcoded. DryRun = true runs the identical pipeline without saving, so
        // the ESS popup previews exactly what a real submit would do.

        public async Task<LeaveApplyResultVM> Apply(int masterEmployeeId, LeaveApplyVM vm)
        {
            var _today = DateTime.UtcNow.Date;
            var _from = vm.FromDate.Date;
            var _to = (vm.ToDate ?? vm.FromDate).Date;

            if (_to < _from)
                throw new Exception("To Date cannot be before From Date!");

            if (vm.DayFraction != 1.0m && _to != _from)
                throw new Exception("Half-day leave can only be a single-day request!");

            // Days before the HR go-live date are covered by the opening balance.
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            if (_liveFrom.HasValue && _from < _liveFrom.Value)
                throw new Exception($"Leave before {_liveFrom.Value:dd MMM yyyy} (HR go-live) is part of the opening balance — pick dates from go-live onwards.");

            // ---------------- Load everything the chain needs ----------------
            var _employee = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.Id == masterEmployeeId)
                .Select(x => new { x.Id, x.JoinDate, x.Gender, x.ReportTo, x.ApplicationStatus, x.PolicyId })
                .FirstOrDefaultAsync()
                ?? throw new Exception("Employee not found!");

            var _type = await _dbContext.LeaveTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == vm.LeaveTypeId && x.IsActive)
                ?? throw new Exception("Leave Type not found or inactive!");

            // Effective policy: assigned-and-active ?? default.
            var _policy = await _dbContext.HRPolicies
                .Include(p => p.WeeklyOffs)
                .Where(p => (p.Id == _employee.PolicyId && p.IsActive) || p.IsDefault)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync()
                is { Count: > 0 } _policies
                    ? _policies.FirstOrDefault(p => p.Id == _employee.PolicyId) ?? _policies.First(p => p.IsDefault)
                    : throw new Exception("No HR Policy is configured!");

            var _windows = await _dbContext.HRPolicySeasonalWindows
                .Include(w => w.WindowOffs)
                .Where(w => w.FromDate <= _to && w.ToDate >= _from)
                .AsNoTracking()
                .ToListAsync();

            var _holidays = await _dbContext.Holidays
                .Where(h => h.HolidayStatus == HolidayStatus.Active && !h.IsOptional)
                .Where(h => h.IsRecurringAnnually
                         || (h.FromDate <= _to && (h.ToDate ?? h.FromDate) >= _from))
                .AsNoTracking()
                .ToListAsync();

            var _result = new LeaveApplyResultVM();

            // ---------------- Validation chain (policy/type VALUES only) ----------------

            // Backdated window.
            if (_from < _today)
            {
                var _daysBack = (_today - _from).Days;
                if (_policy.BackdatedLeaveAllowedDays <= 0)
                    throw new Exception("Backdated leave applications are not allowed by your policy!");
                if (_daysBack > _policy.BackdatedLeaveAllowedDays)
                    throw new Exception($"Backdated applications are allowed only up to {_policy.BackdatedLeaveAllowedDays} day(s) back!");
            }

            // Notice period (only meaningful for future-dated requests).
            if (_type.MinNoticeDays > 0 && _from >= _today && (_from - _today).Days < _type.MinNoticeDays)
                throw new Exception($"'{_type.Name}' requires at least {_type.MinNoticeDays} day(s) notice before the leave starts!");

            // Minimum service.
            if (_type.MinServiceMonths > 0)
            {
                if (!_employee.JoinDate.HasValue || _employee.JoinDate.Value.AddMonths(_type.MinServiceMonths) > _from)
                    throw new Exception($"'{_type.Name}' requires {_type.MinServiceMonths} month(s) of completed service!");
            }

            // Gender restriction.
            if (!_type.AllowsGender(_employee.Gender))
                throw new Exception($"'{_type.Name}' is only available to {_type.GenderRestriction} employees!");

            // Supporting document.
            if (_type.RequiresAttachment && string.IsNullOrWhiteSpace(vm.AttachmentUrl))
            {
                if (vm.DryRun)
                    _result.Notes.Add($"'{_type.Name}' requires a supporting document — attach it before submitting.");
                else
                    throw new Exception($"'{_type.Name}' requires a supporting document to be attached!");
            }

            // Once per employment (Hajj / Marriage) — a request in the system, or marked
            // "already availed" in the opening balance (net Opening rows below zero).
            if (_type.OncePerEmployment)
            {
                var _already = await _dbContext.Leaves
                    .AsNoTracking()
                    .AnyAsync(x => x.MasterEmployeeId == masterEmployeeId
                                && x.LeaveTypeId == _type.Id
                                && (x.LeaveStatus == LeaveStatus.Pending
                                 || x.LeaveStatus == LeaveStatus.Approved
                                 || x.LeaveStatus == LeaveStatus.PartiallyApproved))
                    || (await _dbContext.LeaveLedgers.AsNoTracking()
                        .Where(x => x.MasterEmployeeId == masterEmployeeId && x.LeaveTypeId == _type.Id
                                 && x.EntryType == LeaveLedgerEntryType.Opening)
                        .SumAsync(x => (decimal?)x.Days) ?? 0m) < 0;
                if (_already)
                    throw new Exception($"'{_type.Name}' can only be availed once during the entire employment!");
            }

            // Probation: paid types are blocked while on probation (unpaid types pass).
            var _inProbation = _employee.ApplicationStatus == EmployeeStatus.Probation
                || (_employee.JoinDate.HasValue
                    && _policy.ProbationMonths > 0
                    && _employee.JoinDate.Value.AddMonths(_policy.ProbationMonths) > _today);

            if (_inProbation && !_policy.ProbationLeavesAllowed && _type.IsPaid)
                throw new Exception("Paid leaves are not allowed during probation — only unpaid leave can be applied.");

            // Overlap: no day of this range may already be pending/approved.
            var _overlap = await _dbContext.LeaveDays
                .AsNoTracking()
                .AnyAsync(d => d.Leave!.MasterEmployeeId == masterEmployeeId
                            && d.Date >= _from && d.Date <= _to
                            && (d.DayStatus == LeaveDayStatus.Pending || d.DayStatus == LeaveDayStatus.Approved));
            if (_overlap)
                throw new Exception("You already have a pending or approved leave on one of these days!");

            // ---------------- Day expansion + sandwich rule ----------------
            var _chargedDays = new List<LeaveApplyDayVM>();
            var _offDates = new List<DateTime>();

            for (var d = _from; d <= _to; d = d.AddDays(1))
            {
                var _window = HRPolicyCalendar.PickWindow(_windows, _policy.Id, d);
                var _offs = HRPolicyCalendar.EffectiveOffs(_policy, _window);

                if (HRPolicyCalendar.IsHoliday(d, _holidays) || HRPolicyCalendar.IsFullWeeklyOff(d, _offs))
                    _offDates.Add(d);
                else
                    _chargedDays.Add(new LeaveApplyDayVM { Date = d, Fraction = vm.DayFraction });
            }

            if (_chargedDays.Count == 0)
                throw new Exception("The selected range has no working days — pick different dates.");

            // Off days inside the range per SandwichMode: None => free; Enclosed => charged
            // only when strictly BETWEEN working leave days; Adjacent => charged whenever
            // the range contains any working leave day next to them.
            if (_policy.SandwichMode != SandwichMode.None)
            {
                var _firstWork = _chargedDays.Min(x => x.Date);
                var _lastWork = _chargedDays.Max(x => x.Date);

                foreach (var off in _offDates)
                {
                    var charge = _policy.SandwichMode == SandwichMode.Adjacent
                        || (off > _firstWork && off < _lastWork);

                    if (charge)
                    {
                        _chargedDays.Add(new LeaveApplyDayVM { Date = off, Fraction = 1.0m, IsSandwiched = true });
                        _result.Notes.Add($"{off:dd-MMM} is an off day but is charged (sandwich rule: {_policy.SandwichMode}).");
                    }
                }
            }

            _chargedDays = _chargedDays.OrderBy(x => x.Date).ToList();
            var _totalDays = _chargedDays.Sum(x => x.Fraction);

            // ---------------- Monthly limits (type cap AND policy cap) — SOFT ----------------
            // Days beyond either limit are not refused: they turn UNPAID. HR can still pay
            // them at approval (Approve's payBeyondMonthlyLimit) when balance allows.
            var _beyondLimit = _type.IsPaid
                ? await DaysBeyondMonthlyLimit(masterEmployeeId, _type, _policy.MaxLeavesPerMonth,
                    _chargedDays.Select(d => (d.Date, d.Fraction)), null)
                : new HashSet<DateTime>();

            // ---------------- Balance + paid/unpaid pricing (soft block, 9.7.4) ----------------
            // Yearly types: each day draws on the balance of ITS leave year (Global Settings
            // start month), minus other PENDING days in that same leave year. Once / lifetime-
            // quota types: one lifetime pool (quota + lifetime ledger − all pending days).
            // Per-request types (Death, Maternity): a fresh quota for this request alone.
            var _ySm = await LeaveYear.GetStartMonth(_dbContext);
            var _pricePool = new Dictionary<int, decimal>();   // leave year (0 = lifetime) -> available

            async Task<decimal> PriceAvailable(int poolKey)
            {
                if (_pricePool.TryGetValue(poolKey, out var _left)) return _left;

                if (_type.IsPerRequestQuota)
                {
                    _pricePool[poolKey] = _type.QuotaDays;
                    return _type.QuotaDays;
                }

                var _ledgerSum = await _dbContext.LeaveLedgers
                    .AsNoTracking()
                    .Where(x => x.MasterEmployeeId == masterEmployeeId
                             && x.LeaveTypeId == _type.Id
                             && (!_type.IsYearlyAllocation || x.Year == poolKey))
                    .SumAsync(x => (decimal?)x.Days) ?? 0m;

                var _balance = !_type.IsYearlyAllocation ? _type.QuotaDays + _ledgerSum : _ledgerSum;

                // Other PENDING days of this type block the balance so two overlapping
                // requests can't spend the same quota twice.
                var _pendingDates = await _dbContext.LeaveDays
                    .AsNoTracking()
                    .Where(d => d.Leave!.MasterEmployeeId == masterEmployeeId
                             && d.Leave!.LeaveTypeId == _type.Id
                             && d.DayStatus == LeaveDayStatus.Pending)
                    .Select(d => new { d.Date, d.DayFraction })
                    .ToListAsync();
                var _pendingBlocked = _pendingDates
                    .Where(d => !_type.IsYearlyAllocation || LeaveYear.Of(d.Date, _ySm) == poolKey)
                    .Sum(d => d.DayFraction);

                _left = _balance - _pendingBlocked;
                _pricePool[poolKey] = _left;
                return _left;
            }

            // Consume in date order; beyond the available balance (or the monthly limit) the
            // day turns unpaid. A beyond-limit day doesn't consume balance.
            foreach (var day in _chargedDays)
            {
                day.IsPaid = false;
                if (!_type.IsPaid || _beyondLimit.Contains(day.Date.Date)) continue;

                var _poolKey = _type.IsYearlyAllocation ? LeaveYear.Of(day.Date, _ySm) : 0;
                var _available = await PriceAvailable(_poolKey);
                if (_available >= day.Fraction)
                {
                    day.IsPaid = true;
                    _pricePool[_poolKey] = _available - day.Fraction;
                }
            }

            _result.TotalDays = _totalDays;
            _result.PaidDays = _chargedDays.Where(x => x.IsPaid).Sum(x => x.Fraction);
            _result.UnpaidDays = _totalDays - _result.PaidDays;
            _result.Days = _chargedDays;

            var _limitUnpaid = _chargedDays.Where(x => _beyondLimit.Contains(x.Date.Date)).Sum(x => x.Fraction);
            var _balanceUnpaid = _result.UnpaidDays - _limitUnpaid;

            if (!_type.IsPaid)
                _result.Notes.Add($"'{_type.Name}' is an unpaid type — all days are unpaid by design.");
            else
            {
                if (_limitUnpaid > 0)
                {
                    var _limits = new List<string>();
                    if (_type.MaxPerMonth.HasValue) _limits.Add($"{_type.Name} {_type.MaxPerMonth}/month");
                    if (_policy.MaxLeavesPerMonth > 0 && _type.IsYearlyAllocation) _limits.Add($"policy {_policy.MaxLeavesPerMonth}/month");
                    _result.Notes.Add($"{_limitUnpaid} day(s) are beyond the monthly paid-leave limit ({string.Join(", ", _limits)}) and will be UNPAID (salary deduction).");
                }
                if (_balanceUnpaid > 0)
                    _result.Notes.Add($"{_balanceUnpaid} day(s) exceed your available balance and will be UNPAID (salary deduction).");
            }

            // Over-quota soft block: a PAID type spilling past the balance needs explicit consent.
            if (_type.IsPaid && _result.UnpaidDays > 0 && !vm.AcceptUnpaid)
            {
                _result.RequiresUnpaidConsent = true;
                _result.Saved = false;
                return _result;
            }

            // ---------------- Routing ----------------
            // Backdated + policy flag => straight to the HR pool (ApproverId null);
            // otherwise the frozen line manager (null ReportTo also lands in the pool).
            int? _approverId = _employee.ReportTo;
            if (_from < _today && _policy.BackdatedNeedsHrApproval)
            {
                _approverId = null;
                _result.RoutedToHr = true;
                _result.Notes.Add("Backdated request — routed directly to HR for approval.");
            }

            if (_approverId.HasValue)
            {
                _result.ApproverEmployeeId = _approverId;
                _result.ApproverName = await _dbContext.MasterEmployees
                    .AsNoTracking()
                    .Where(x => x.Id == _approverId.Value)
                    .Select(x => x.FullName)
                    .FirstOrDefaultAsync();
            }
            else
            {
                _result.RoutedToHr = true;
            }

            if (vm.DryRun)
            {
                _result.Saved = false;
                return _result;
            }

            // ---------------- Save ----------------
            var _leave = new Leave
            {
                MasterEmployeeId = masterEmployeeId,
                LeaveTypeId = _type.Id,
                FromDate = _from,
                ToDate = _to == _from ? null : _to,
                TotalDays = _totalDays,
                Reason = vm.Reason,
                AttachmentUrl = vm.AttachmentUrl,
                ApproverId = _approverId,
                LeaveStatus = LeaveStatus.Pending,
                CreationDate = DateTime.UtcNow,
                CreatedBy = vm.UserName,
                LeaveDays = _chargedDays.Select(d => new LeaveDay
                {
                    Date = d.Date,
                    DayStatus = LeaveDayStatus.Pending,
                    // Provisional pricing; Approve re-resolves against the ledger at action time.
                    IsPaid = d.IsPaid,
                    DayFraction = d.Fraction,
                    CreationDate = DateTime.UtcNow,
                    CreatedBy = vm.UserName
                }).ToList()
            };

            await _dbContext.Leaves.AddAsync(_leave);
            await _dbContext.SaveChangesAsync();

            _result.LeaveId = _leave.Id;
            _result.Saved = true;
            return _result;
        }

        /// <summary>The caller's own applications (ESS "My Leaves"), newest first.</summary>
        public async Task<IEnumerable<Leave>> GetMyLeaves(int masterEmployeeId, int? year)
        {
            // `year` is a LEAVE year (Global Settings start month) — e.g. Jul 2026 – Jun 2027.
            // Not given → the CURRENT leave year (the server knows the start month; the client
            // must not guess it from the calendar year).
            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _year = year ?? LeaveYear.Of(_DateTime.Now(), _sm);
            var _from = LeaveYear.Start(_year, _sm);
            var _toExclusive = LeaveYear.End(_year, _sm).AddDays(1);

            return await _dbContext.Leaves
                .Where(x => x.MasterEmployeeId == masterEmployeeId)
                .Where(x => x.FromDate >= _from && x.FromDate < _toExclusive)
                .Include(x => x.LeaveDays.OrderBy(d => d.Date))
                .Include(x => x.LeaveType)
                .Include(x => x.Approver)
                .OrderByDescending(x => x.FromDate)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        /// <summary>Active employees whose Report To is this head (direct reports only).
        /// Resigned / terminated / retired / suspended staff keep Status = Active on the record, so their
        /// ApplicationStatus is checked too — they must not be offered in "My Team" (STM-1434).</summary>
        public async Task<List<LeaveTeamMemberVM>> GetTeamMembers(int headMasterEmployeeId)
        {
            return await _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.ReportTo == headMasterEmployeeId && x.Id != headMasterEmployeeId
                         && x.Status == (int)Common.Status.Active
                         && (x.ApplicationStatus == null || !EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus)))
                .OrderBy(x => x.FullName)
                .Select(x => new LeaveTeamMemberVM
                {
                    MasterEmployeeId = x.Id,
                    EmpNo = x.EmpNo,
                    Name = x.FullName,
                    Designation = x.Designation != null ? x.Designation.Description : null,
                })
                .ToListAsync();
        }

        /// <summary>The direct reports' leave applications in a leave year (ESS "My Team").</summary>
        public async Task<IEnumerable<Leave>> GetTeamLeaves(int headMasterEmployeeId, int? year)
        {
            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _year = year ?? LeaveYear.Of(_DateTime.Now(), _sm);
            var _from = LeaveYear.Start(_year, _sm);
            var _toExclusive = LeaveYear.End(_year, _sm).AddDays(1);

            return await _dbContext.Leaves
                .Where(x => x.MasterEmployees!.ReportTo == headMasterEmployeeId && x.MasterEmployeeId != headMasterEmployeeId)
                .Where(x => x.FromDate >= _from && x.FromDate < _toExclusive)
                .Include(x => x.LeaveDays.OrderBy(d => d.Date))
                .Include(x => x.LeaveType)
                .Include(x => x.MasterEmployees)
                .Include(x => x.Approver)
                .OrderByDescending(x => x.FromDate)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<(IEnumerable<Leave> List, int TotalCount, int All, int Pending, int Approved, int PartiallyApproved, int Rejected, int Cancelled)> GetAllLeaves(QueryParameters queryParameters)
        {
            IQueryable<Leave> _baseQuery = _dbContext.Leaves;

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                _baseQuery = _baseQuery.Where(x =>
                    x.FromDate >= fromDate &&
                    x.FromDate < toDate);
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _baseQuery = _baseQuery.Where(x =>
                    x.Reason.ToUpper().Contains(search) ||
                    x.ApprovedBy.ToUpper().Contains(search) ||
                    x.MasterEmployees.FullName.ToUpper().Contains(search) ||
                    x.MasterEmployees.EmpNo.ToString().Contains(search) ||
                    x.MasterEmployees.Designation.Description.ToUpper().Contains(search) ||
                    x.MasterEmployees.Location.Name.ToUpper().Contains(search) ||
                    x.LeaveType.Name.ToUpper().Contains(search));
            }

            var All = await _baseQuery.CountAsync();

            var Pending = await _baseQuery.CountAsync(x => x.LeaveStatus == LeaveStatus.Pending);

            var Approved = await _baseQuery.CountAsync(x => x.LeaveStatus == LeaveStatus.Approved);

            var PartiallyApproved = await _baseQuery.CountAsync(x => x.LeaveStatus == LeaveStatus.PartiallyApproved);

            var Rejected = await _baseQuery.CountAsync(x => x.LeaveStatus == LeaveStatus.Rejected);

            var Cancelled = await _baseQuery.CountAsync(x => x.LeaveStatus == LeaveStatus.Cancelled);

            IQueryable<Leave> _query = _baseQuery
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == ((int)LeaveStatus.Pending).ToString(),
                    x => x.LeaveStatus == LeaveStatus.Pending)
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == ((int)LeaveStatus.Approved).ToString(),
                    x => x.LeaveStatus == LeaveStatus.Approved)
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == ((int)LeaveStatus.Rejected).ToString(),
                    x => x.LeaveStatus == LeaveStatus.Rejected)
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == ((int)LeaveStatus.Cancelled).ToString(),
                    x => x.LeaveStatus == LeaveStatus.Cancelled)
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == ((int)LeaveStatus.PartiallyApproved).ToString(),
                    x => x.LeaveStatus == LeaveStatus.PartiallyApproved);

            if (!string.IsNullOrEmpty(queryParameters.OrderBy) && queryParameters.OrderBy != "null")
            {
                // The grid sorts by VM field names; the ones that live on the employee /
                // leave type are mapped to their entity paths (dynamic LINQ runs on Leave).
                var sortField = (queryParameters.OrderBy ?? "").ToLower() switch
                {
                    "employeename" => "MasterEmployees.FullName",
                    "employeecode" => "MasterEmployees.EmpNo",
                    "designationname" => "MasterEmployees.Designation.Description",
                    "locationname" => "MasterEmployees.Location.Name",
                    "type" or "leavetypename" => "LeaveType.Name",
                    _ => queryParameters.OrderBy
                };
                _query = _query.OrderBy(queryParameters.Order == 1 ? sortField + " asc" : sortField + " desc");
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Include(x => x.LeaveDays.OrderBy(d => d.Date))
                .Include(x => x.LeaveType)
                .Include(x => x.MasterEmployees).ThenInclude(e => e.Designation)
                .Include(x => x.MasterEmployees).ThenInclude(e => e.Location)
                .Include(x => x.Approver)
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount, All, Pending, Approved, PartiallyApproved, Rejected, Cancelled);
        }

        // ════════════════════════════════════════════════════════════════════════
        // HR Leave Dashboard (Step 7)
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>Everyone on an Approved leave day on <paramref name="date"/> (today when null) — one query, no per-employee lookups.</summary>
        public async Task<List<OnLeaveTodayVM>> GetOnLeaveToday(DateTime? date = null)
        {
            var _day = (date ?? _DateTime.Now()).Date;

            return await _dbContext.LeaveDays
                .AsNoTracking()
                .Where(d => d.Date == _day && d.DayStatus == LeaveDayStatus.Approved)
                .Select(d => new OnLeaveTodayVM
                {
                    MasterEmployeeId = d.Leave!.MasterEmployeeId!.Value,
                    EmpNo = d.Leave.MasterEmployees!.EmpNo,
                    EmployeeName = d.Leave.MasterEmployees.FullName,
                    DepartmentName = d.Leave.MasterEmployees.Department!.Description,
                    DesignationName = d.Leave.MasterEmployees.Designation!.Description,
                    LocationName = d.Leave.MasterEmployees.Location!.Name,
                    LeaveTypeName = d.Leave.LeaveType!.Name,
                    DayFraction = d.DayFraction,
                    IsPaid = d.IsPaid
                })
                .OrderBy(x => x.EmployeeName)
                .ToListAsync();
        }

        /// <summary>Approved leave days starting tomorrow through the given window (default 7 days).</summary>
        public async Task<List<UpcomingLeaveVM>> GetUpcomingLeaves(int days = 7)
        {
            var _from = _DateTime.Now().Date.AddDays(1);
            var _to = _from.AddDays(days - 1);

            return await _dbContext.LeaveDays
                .AsNoTracking()
                .Where(d => d.Date >= _from && d.Date <= _to && d.DayStatus == LeaveDayStatus.Approved)
                .Select(d => new UpcomingLeaveVM
                {
                    MasterEmployeeId = d.Leave!.MasterEmployeeId!.Value,
                    EmployeeName = d.Leave.MasterEmployees!.FullName,
                    DepartmentName = d.Leave.MasterEmployees.Department!.Description,
                    LocationName = d.Leave.MasterEmployees.Location!.Name,
                    LeaveTypeName = d.Leave.LeaveType!.Name,
                    Date = d.Date,
                    DayFraction = d.DayFraction
                })
                .OrderBy(x => x.Date)
                .ThenBy(x => x.EmployeeName)
                .ToListAsync();
        }
    }
}
