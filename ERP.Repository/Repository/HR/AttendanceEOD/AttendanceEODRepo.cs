using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    /// <summary>
    /// Step 10 — EOD day-close engine. Fills the non-punched attendance matrix
    /// (A/L/W/H/EX), applies missing-punch outcomes, reverses attended-despite-approved
    /// leave, and keeps the attendance-deduction ledger in sync. Every operation is
    /// idempotent — safe to re-run over the same date(s) any number of times.
    /// </summary>
    public class AttendanceEODRepo(DbContext dbContext) : IAttendanceEODRepo
    {
        // How far back a no-date-given catch-up run reaches (today itself is always
        // excluded — the current day is still "live", never closed).
        private const int CATCHUP_WINDOW_DAYS = 45;

        public async Task<AttendanceEODResultVM> RunDayClose(DateTime? date, string? actedBy)
        {
            var _localToday = _DateTime.Now().Date;

            DateTime _fromDate, _toDate;
            if (date.HasValue)
            {
                _fromDate = date.Value.Date;
                _toDate = date.Value.Date;
            }
            else
            {
                _toDate = _localToday.AddDays(-1);
                _fromDate = _toDate.AddDays(-(CATCHUP_WINDOW_DAYS - 1));
            }

            var _result = new AttendanceEODResultVM();

            // Nothing before the HR go-live date is closed — those days belong to the
            // previous system (prod holds attendance going back years).
            var _liveFrom = await HRGoLive.GetDate(dbContext);
            if (_liveFrom.HasValue && _fromDate < _liveFrom.Value)
                _fromDate = _liveFrom.Value;

            for (var day = _fromDate; day <= _toDate && day < _localToday; day = day.AddDays(1))
            {
                _result.Days.Add(await CloseSingleDay(day, actedBy));
            }

            return _result;
        }

        private async Task<DayCloseResultVM> CloseSingleDay(DateTime day, string? actedBy)
        {
            var _employeesRaw = await dbContext.MasterEmployees
                .Where(x => x.JoinDate.HasValue && x.JoinDate.Value.Date <= day)
                .Select(x => new { x.Id, x.ApplicationStatus, x.StatusChangeLogs })
                .ToListAsync();

            var _employeeIds = new List<int>();
            foreach (var emp in _employeesRaw)
            {
                if (emp.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(emp.ApplicationStatus))
                {
                    _employeeIds.Add(emp.Id);
                    continue;
                }

                // Separated: only in scope for days BEFORE the derived separation date.
                // No derivable date -> excluded entirely (safer than guessing wrong).
                var _sepDate = DeriveSeparationDate(emp.StatusChangeLogs);
                if (_sepDate.HasValue && day < _sepDate.Value.Date)
                    _employeeIds.Add(emp.Id);
            }

            var _result = new DayCloseResultVM { Date = day, EmployeesConsidered = _employeeIds.Count };

            if (_employeeIds.Count == 0)
                return _result;

            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(dbContext, _employeeIds, day, day);

            var _existing = await dbContext.EmployeeAttendanceRecords
                .Where(x => x.MasterEmployeeId.HasValue && _employeeIds.Contains(x.MasterEmployeeId.Value)
                         && x.AttendanceDate.Date == day)
                .ToListAsync();
            var _existingByEmp = _existing
                .Where(x => x.MasterEmployeeId.HasValue)
                .GroupBy(x => x.MasterEmployeeId!.Value)
                .ToDictionary(g => g.Key, g => g.First());

            // Approved, FULL-DAY LeaveDays for this date. Half-day leave + attendance
            // interaction needs an AM/PM marker LeaveDay doesn't carry yet — deferred;
            // half-day leave rows are left untouched by the EOD matrix.
            var _onApprovedLeave = (await dbContext.LeaveDays
                    .Where(x => x.DayStatus == LeaveDayStatus.Approved && x.DayFraction == 1.0m
                             && x.Date.Date == day
                             && x.Leave!.MasterEmployeeId.HasValue
                             && _employeeIds.Contains(x.Leave.MasterEmployeeId.Value))
                    .Select(x => x.Leave!.MasterEmployeeId!.Value)
                    .ToListAsync())
                .ToHashSet();

            var _now = DateTime.UtcNow;
            var _touchedEmployees = new HashSet<int>();
            var _newRecords = new List<EmployeeAttendanceRecord>();

            foreach (var empId in _employeeIds)
            {
                if (_existingByEmp.TryGetValue(empId, out var record))
                {
                    // A night shift dated yesterday is still running when the day closes (it ends
                    // this morning) — its clock-out isn't missing yet. The next catch-up run judges it.
                    var _shiftStillRunning = record.ClockInTime.HasValue && !record.ClockOutTime.HasValue
                        && HRAttendanceClassifier.ShiftEndsAt(record) > _DateTime.Now();

                    var _policy = HRAttendanceClassifier.ResolvePolicy(empId, _rules);
                    if (_policy != null && _policy.AttendanceRequired && !_shiftStillRunning
                        && record.AttendanceStatus != AttendanceStatus.LEAVE)
                    {
                        if (ApplyMissingPunchOutcome(record, _policy))
                            _result.MissingPunchOutcomesApplied++;

                        // One punch only: the day counts even when its status stays Present, so
                        // the counters and the note must be brought up to date tonight.
                        if (record.ClockInTime.HasValue != record.ClockOutTime.HasValue)
                            _touchedEmployees.Add(empId);
                    }
                    continue;
                }

                var _effectivePolicy = HRAttendanceClassifier.ResolvePolicy(empId, _rules);

                var _newRecord = new EmployeeAttendanceRecord
                {
                    MasterEmployeeId = empId,
                    AttendanceDate = day,
                    Date = DateOnly.FromDateTime(day),
                    CreationDate = _now,
                    CreatedBy = actedBy
                };

                // Priority: an actual approved leave outranks everything else (even
                // exempt-policy staff), then exemption, then holiday, then weekly-off,
                // then absent.
                if (_onApprovedLeave.Contains(empId))
                {
                    _newRecord.AttendanceStatus = AttendanceStatus.LEAVE;
                }
                else if (_effectivePolicy != null && !_effectivePolicy.AttendanceRequired)
                {
                    _newRecord.AttendanceStatus = AttendanceStatus.EXEMPT;
                }
                else if (HRPolicyCalendar.IsHoliday(day, _rules.Holidays))
                {
                    _newRecord.AttendanceStatus = AttendanceStatus.HOLIDAY;
                }
                else
                {
                    var _offs = _effectivePolicy != null
                        ? HRPolicyCalendar.EffectiveOffs(_effectivePolicy, HRPolicyCalendar.PickWindow(_rules.Windows, _effectivePolicy.Id, day))
                        : Enumerable.Empty<(int, WeeklyOffType, WeekPattern)>();

                    _newRecord.AttendanceStatus = (_effectivePolicy != null && HRPolicyCalendar.IsFullWeeklyOff(day, _offs))
                        ? AttendanceStatus.WEEK_END
                        : AttendanceStatus.ABSENT;
                }

                _newRecords.Add(_newRecord);
                _result.RecordsCreated++;
                _touchedEmployees.Add(empId);
            }

            if (_newRecords.Count > 0)
                await dbContext.EmployeeAttendanceRecords.AddRangeAsync(_newRecords);

            await dbContext.SaveChangesAsync();

            var _leaveYear = LeaveYear.Of(day, await LeaveYear.GetStartMonth(dbContext));
            foreach (var empId in _touchedEmployees)
                await ReevaluateDeductions(empId, _leaveYear, actedBy);

            _result.DeductionAdjustments = _touchedEmployees.Count;

            return _result;
        }

        /// <summary>The earliest change-log entry where ApplicationStatus first became a separated value.</summary>
        private static DateTime? DeriveSeparationDate(List<ChangeLog>? statusChangeLogs)
        {
            if (statusChangeLogs == null || statusChangeLogs.Count == 0)
                return null;

            var _entry = statusChangeLogs
                .Where(cl => cl.Details.Any(d => d.VariableName == "ApplicationStatus" && EmployeeStatus.Separated.Contains(d.NewValue)))
                .OrderBy(cl => cl.DateTime)
                .FirstOrDefault();

            return _entry?.DateTime.Date;
        }

        /// <summary>
        /// Re-derives AttendanceStatus (and hours/late/overtime) from the record's current
        /// Clock In/Out times — same engine live punches and the EOD gap-fill already use,
        /// so a manual HR time-correction can never leave status disagreeing with the times.
        /// </summary>
        public async Task ClassifyRecord(EmployeeAttendanceRecord record)
        {
            if (!record.MasterEmployeeId.HasValue) { record.CalculateAttendance(); return; }
            if (record.AttendanceStatus == AttendanceStatus.LEAVE) { record.CalculateAttendance(); return; }

            var _day = record.AttendanceDate.Date;
            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(
                dbContext, new List<int> { record.MasterEmployeeId.Value }, _day, _day);

            HRAttendanceClassifier.ApplyPolicyClassification(record, _rules);

            var _policy = HRAttendanceClassifier.ResolvePolicy(record.MasterEmployeeId, _rules);
            if (_policy == null) return;

            if (!record.ClockInTime.HasValue && !record.ClockOutTime.HasValue)
            {
                // Neither punch present on a day that would otherwise be a normal working
                // day — same "zero punches" rule the EOD gap-fill uses for a brand-new day.
                if (record.AttendanceStatus != AttendanceStatus.EXEMPT
                    && record.AttendanceStatus != AttendanceStatus.HOLIDAY
                    && record.AttendanceStatus != AttendanceStatus.WEEK_END)
                {
                    record.AttendanceStatus = AttendanceStatus.ABSENT;
                }
                return;
            }

            ApplyMissingPunchOutcome(record, _policy);
        }

        /// <summary>'A,B' → [A, B]; empty / 'All' → null (no filter).</summary>
        private static List<string>? ParseCodes(string? value)
        {
            if (string.IsNullOrWhiteSpace(value) || value.Trim().ToUpper() == Constants.ALLDATA)
                return null;
            var _codes = value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
            return _codes.Count == 0 ? null : _codes;
        }

        public async Task<ReclassifyResultVM> ReclassifyRange(DateTime from, DateTime to, int? masterEmployeeId, string? actedBy,
            string? departmentCodes = null, string? designationCodes = null, string? locationCodes = null)
        {
            var _from = from.Date;
            var _toExclusive = to.Date.AddDays(1);

            // Bulk filters (comma separated codes, 'All'/empty = no filter) — the MASTER employee's
            // own department / designation / HR work location, same source the Update Attendance
            // list filters on. Ignored when one employee is picked.
            var _deptCodes = masterEmployeeId.HasValue ? null : ParseCodes(departmentCodes);
            var _desigCodes = masterEmployeeId.HasValue ? null : ParseCodes(designationCodes);
            var _locationCodes = masterEmployeeId.HasValue ? null : ParseCodes(locationCodes);

            // Only days with punch evidence — the non-punched matrix (A/W/H/EX) is the day
            // close's job. Approved-leave days stay owned by the leave pipeline.
            var _records = await dbContext.EmployeeAttendanceRecords
                .Where(x => x.MasterEmployeeId.HasValue
                         && x.AttendanceDate >= _from && x.AttendanceDate < _toExclusive
                         && (x.ClockInTime.HasValue || x.ClockOutTime.HasValue)
                         && x.AttendanceStatus != AttendanceStatus.LEAVE)
                .WhereIf(masterEmployeeId.HasValue, x => x.MasterEmployeeId == masterEmployeeId)
                .WhereIf(_deptCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.DepartmentCode != null && _deptCodes!.Contains(x.MasterEmployees.DepartmentCode))
                .WhereIf(_desigCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.DesignationCode != null && _desigCodes!.Contains(x.MasterEmployees.DesignationCode))
                .WhereIf(_locationCodes != null, x => x.MasterEmployees != null && x.MasterEmployees.Location != null && x.MasterEmployees.Location.Code != null && _locationCodes!.Contains(x.MasterEmployees.Location.Code))
                .ToListAsync();

            var _result = new ReclassifyResultVM { From = _from, To = to.Date, RecordsChecked = _records.Count };
            if (_records.Count == 0)
                return _result;

            var _employeeIds = _records.Select(x => x.MasterEmployeeId!.Value).Distinct().ToList();
            // A day early / a day late: a night shift's next-morning punches belong to the
            // previous date's record (same shift-date rule the live punch sync uses).
            var _rules = await HRAttendanceClassifier.LoadDayClassificationRules(dbContext, _employeeIds, _from.AddDays(-1), to.Date);

            // Same net worked time the live punch sync uses (paired sessions, not first-to-last).
            var _logsByDay = (await dbContext.AttendanceLogs
                    .AsNoTracking()
                    .Where(x => x.MasterEmployeeId.HasValue && _employeeIds.Contains(x.MasterEmployeeId.Value)
                             && x.Timestamp >= _from && x.Timestamp < _toExclusive.AddDays(1))
                    .ToListAsync())
                .GroupBy(x => (EmployeeId: x.MasterEmployeeId!.Value,
                               Date: HRAttendanceClassifier.ShiftDateOf(x.MasterEmployeeId!.Value, x.Timestamp!.Value, _rules)))
                .ToDictionary(g => g.Key, g => g.ToList());

            var _now = DateTime.UtcNow;
            var _reevaluate = new HashSet<(int EmployeeId, int Year)>();   // Year = leave year
            var _sm = await LeaveYear.GetStartMonth(dbContext);

            foreach (var record in _records)
            {
                var _key = (record.MasterEmployeeId!.Value, record.AttendanceDate.Date);
                var _oldStatus = record.AttendanceStatus;
                var _oldOvertime = record.Overtime;

                // Net time from the punch log only while the record still carries the machine's
                // own first-in / last-out. If HR corrected a time by hand the log no longer
                // describes the day, so fall back to the span — exactly what a manual edit does.
                TimeSpan? _netWorked = null;
                if (_logsByDay.TryGetValue(_key, out var _dayLogs))
                {
                    var _firstIn = _dayLogs.Where(x => x.AttendanceState == 0).Min(x => x.Timestamp);
                    var _lastOut = _dayLogs.Where(x => x.AttendanceState == 1).Max(x => x.Timestamp);
                    if (_firstIn == record.ClockInTime && _lastOut == record.ClockOutTime)
                        _netWorked = HRAttendanceClassifier.ComputeNetWorkedTime(_dayLogs);
                }

                HRAttendanceClassifier.ApplyPolicyClassification(record, _rules, _netWorked);

                var _policy = HRAttendanceClassifier.ResolvePolicy(record.MasterEmployeeId, _rules);
                if (_policy != null && _policy.AttendanceRequired)
                    ApplyMissingPunchOutcome(record, _policy);

                // One punch only: the day counts even when its status stays Present, so
                // Recalculate brings the counters and the note up to date as well.
                if (record.ClockInTime.HasValue != record.ClockOutTime.HasValue)
                    _reevaluate.Add((_key.Item1, LeaveYear.Of(_key.Item2, _sm)));

                if (record.AttendanceStatus == _oldStatus && record.Overtime == _oldOvertime)
                    continue;

                if (record.AttendanceStatus != _oldStatus)
                {
                    _result.StatusChanged++;
                    // New list instance: ChangeLogs is JSON-converted, EF only tracks a replaced value.
                    record.ChangeLogs = new List<ChangeLog>(record.ChangeLogs ?? new List<ChangeLog>())
                    {
                        new ChangeLog
                    {
                        DateTime = _now,
                        UpdatedBy = actedBy ?? "SYSTEM",
                        Details = new List<ChangeLogDetail>
                        {
                            new ChangeLogDetail
                            {
                                VariableName = "AttendanceStatus",
                                OldValue = _oldStatus,
                                NewValue = record.AttendanceStatus,
                                Type = "UPDATE",
                                EntryType = "HEADER",
                                Info = "Re-classified against the current HR policy rules"
                            }
                        }
                    }
                    };
                }

                record.ModificationDate = _now;
                record.ModifiedBy = actedBy;
                _result.RecordsUpdated++;
                _reevaluate.Add((_key.Item1, LeaveYear.Of(_key.Item2, _sm)));
            }

            await dbContext.SaveChangesAsync();

            foreach (var target in _reevaluate)
                await ReevaluateDeductions(target.EmployeeId, target.Year, actedBy);

            _result.EmployeesReevaluated = _reevaluate.Select(x => x.EmployeeId).Distinct().Count();
            return _result;
        }

        /// <summary>
        /// A record with punch evidence but only one side present: apply the policy's
        /// configured outcome for the missing side. Both-null (pure non-punch day, already
        /// A/L/W/H/EX) and both-present (already classified by punch-time) are no-ops.
        /// </summary>
        private static bool ApplyMissingPunchOutcome(EmployeeAttendanceRecord record, HRPolicy policy)
        {
            if (!record.ClockInTime.HasValue && !record.ClockOutTime.HasValue)
                return false;

            if (record.ClockInTime.HasValue && record.ClockOutTime.HasValue)
                return false;

            var _missingIn = !record.ClockInTime.HasValue;

            // The shift is still running (Recalculate or a manual edit during the day): the
            // clock-out isn't missing yet, so the day keeps what its arrival earned.
            if (!_missingIn && HRAttendanceClassifier.ShiftEndsAt(record) > _DateTime.Now())
                return false;

            var _outcome = _missingIn ? policy.MissingClockInOutcome : policy.MissingClockOutOutcome;

            var _newStatus = _outcome switch
            {
                AttendanceEventOutcome.CountAsAbsent => AttendanceStatus.ABSENT,
                AttendanceEventOutcome.CountAsHalfDay => AttendanceStatus.HALF_DAY,
                AttendanceEventOutcome.CountAsLate => AttendanceStatus.LATE,
                // Ignore / CountAsShortLeave / CountAsEarlyLeave carry no status of their own —
                // the corresponding COUNTER (derived in ReevaluateDeductions) is what fires
                // any deduction, and the day keeps what its arrival earned.
                _ => null
            };

            // A missing punch can only make the day heavier: a Late or Half Day arrival must not
            // come out lighter just because the employee also forgot to clock out.
            if (_newStatus == null || StatusWeight(_newStatus) <= StatusWeight(record.AttendanceStatus))
                return false;

            record.AttendanceStatus = _newStatus;
            record.ModificationDate = DateTime.UtcNow;
            return true;
        }

        private static int StatusWeight(string? status) => status switch
        {
            AttendanceStatus.LATE => 1,
            AttendanceStatus.HALF_DAY => 2,
            AttendanceStatus.ABSENT => 3,
            _ => 0
        };

        public async Task<List<DayCloseStatusVM>> GetDayCloseStatus(DateTime from, DateTime to)
        {
            var _result = new List<DayCloseStatusVM>();

            for (var day = from.Date; day <= to.Date; day = day.AddDays(1))
            {
                var _expected = await dbContext.MasterEmployees
                    .Where(x => x.JoinDate.HasValue && x.JoinDate.Value.Date <= day
                             && (x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus)))
                    .CountAsync();

                var _present = await dbContext.EmployeeAttendanceRecords
                    .Where(x => x.AttendanceDate.Date == day)
                    .Select(x => x.MasterEmployeeId)
                    .Distinct()
                    .CountAsync();

                _result.Add(new DayCloseStatusVM
                {
                    Date = day,
                    ExpectedEmployees = _expected,
                    RecordsPresent = _present,
                    IsClosed = _expected > 0 && _present >= _expected
                });
            }

            return _result;
        }

        public async Task<List<AttendanceSalaryDeduction>> GetPendingSalaryDeductions(int masterEmployeeId)
        {
            return await dbContext.AttendanceSalaryDeductions
                .Where(x => x.MasterEmployeeId == masterEmployeeId && x.ConsumedForPayrollDate == null)
                .OrderByDescending(x => x.CreationDate)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<AttendanceCounterStatusVM>> GetCounterStatus(int masterEmployeeId)
        {
            var _policy = await ResolveEmployeePolicyWithRules(masterEmployeeId);
            if (_policy == null || _policy.DeductionRules.Count == 0)
                return new List<AttendanceCounterStatusVM>();

            var _today = _DateTime.Now().Date;
            var _sm = await LeaveYear.GetStartMonth(dbContext);
            var _yearStart = LeaveYear.Start(LeaveYear.Of(_today, _sm), _sm);

            // Counters start at the HR go-live date when it falls inside this leave year.
            var _liveFrom = await HRGoLive.GetDate(dbContext);
            if (_liveFrom.HasValue && _liveFrom.Value > _yearStart)
                _yearStart = _liveFrom.Value;

            var _records = await dbContext.EmployeeAttendanceRecords
                .Where(x => x.MasterEmployeeId == masterEmployeeId
                         && x.AttendanceDate >= _yearStart && x.AttendanceDate < _today.AddDays(1))
                .AsNoTracking()
                .ToListAsync();

            if (_records.Count == 0)
                return new List<AttendanceCounterStatusVM>();

            var (_counts, _) = BuildCounterTallies(_records, _policy);

            var _result = new List<AttendanceCounterStatusVM>();
            foreach (var rule in _policy.DeductionRules.OrderBy(r => r.Sequence))
            {
                var _count = rule.Period == CounterPeriod.Month
                    ? (_counts.TryGetValue((_today.Month, rule.CounterType), out var mc) ? mc : 0)
                    : _counts.Where(kv => kv.Key.Counter == rule.CounterType).Sum(kv => kv.Value);

                _result.Add(new AttendanceCounterStatusVM
                {
                    CounterType = (int)rule.CounterType,
                    CounterLabel = CounterTitle(rule.CounterType),
                    Count = _count,
                    FreeAllowance = rule.FreeAllowance,
                    PeriodWord = PeriodWord(rule.Period),
                    StatusText = BuildCurrentStatusText(rule, _count),
                });
            }
            return _result;
        }

        /// <summary>
        /// Read-only salary-month view of the policy deduction rules (Salary Days report): how many
        /// days the rules deduct in <paramref name="month"/>, and how much of that the leave balance
        /// covers — the rest comes off the salary. Uses the same tallies, firing maths, go-live cut
        /// and leave-type choice as <see cref="ReevaluateDeductions"/>, so the report never disagrees
        /// with what is actually deducted. Leave balance is used up in date order across the leave
        /// year: earlier months' deductions take it first.
        /// <paramref name="previewBeforeGoLive"/>: a month before go-live is counted on its own as
        /// if the rules had applied (to compare with the old software) — still read-only.
        /// </summary>
        public async Task<Dictionary<int, MonthDeductionVM>> GetMonthDeductions(List<int> masterEmployeeIds, DateTime month, bool previewBeforeGoLive = false)
        {
            var _result = new Dictionary<int, MonthDeductionVM>();
            if (masterEmployeeIds.Count == 0)
                return _result;

            var _monthStart = new DateTime(month.Year, month.Month, 1);
            var _monthEnd = _monthStart.AddMonths(1);   // exclusive
            var _today = _DateTime.Now().Date;
            var _sm = await LeaveYear.GetStartMonth(dbContext);
            var _year = LeaveYear.Of(_monthStart, _sm);

            // Counting starts at the HR go-live date inside the leave year — same as ReevaluateDeductions.
            var _countFrom = LeaveYear.Start(_year, _sm);
            var _liveFrom = await HRGoLive.GetDate(dbContext);
            if (_liveFrom.HasValue && _liveFrom.Value > _countFrom)
                _countFrom = _liveFrom.Value;
            if (previewBeforeGoLive && _countFrom > _monthStart)
                _countFrom = _monthStart;
            var _countTo = _monthEnd < _today.AddDays(1) ? _monthEnd : _today.AddDays(1);   // exclusive
            if (_countTo <= _countFrom || _countTo <= _monthStart)
                return _result;   // the whole month is before go-live, or still in the future

            // Each employee's effective policy (assigned and active, else the default) with its rules.
            var _assigned = await dbContext.MasterEmployees
                .Where(x => masterEmployeeIds.Contains(x.Id))
                .Select(x => new { x.Id, x.PolicyId })
                .ToDictionaryAsync(x => x.Id, x => x.PolicyId);
            var _assignedIds = _assigned.Values.Where(v => v.HasValue).Select(v => v!.Value).Distinct().ToList();
            var _policies = await dbContext.HRPolicies
                .Include(p => p.DeductionRules)
                .Where(p => p.IsDefault || _assignedIds.Contains(p.Id))
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
            var _default = _policies.FirstOrDefault(p => p.IsDefault);
            HRPolicy? PolicyOf(int id) =>
                _assigned.TryGetValue(id, out var pid) && pid.HasValue
                    && _policies.FirstOrDefault(p => p.Id == pid.Value) is { IsActive: true } assigned
                    ? assigned
                    : _default;

            var _recordsByEmp = (await dbContext.EmployeeAttendanceRecords
                    .Where(x => x.MasterEmployeeId.HasValue && masterEmployeeIds.Contains(x.MasterEmployeeId.Value)
                             && x.AttendanceDate >= _countFrom && x.AttendanceDate < _countTo)
                    .AsNoTracking()
                    .ToListAsync())
                .GroupBy(x => x.MasterEmployeeId!.Value)
                .ToDictionary(g => g.Key, g => g.ToList());

            var _leaveTypes = await dbContext.LeaveTypes.AsNoTracking().ToListAsync();
            var _defaultLeaveTypeId = _leaveTypes.Where(t => t.IsActive && t.IsYearlyAllocation)
                .OrderBy(t => t.Id).Select(t => (int?)t.Id).FirstOrDefault();

            // Leave balance BEFORE any attendance deduction (allocation, opening, leaves taken …),
            // as it stood by the end of the counted period.
            var _ledger = await dbContext.LeaveLedgers
                .Where(x => masterEmployeeIds.Contains(x.MasterEmployeeId)
                         && x.EntryType != LeaveLedgerEntryType.AttendanceDeduction
                         && x.Status != (int)Common.Status.Deleted
                         && x.CreationDate < _countTo)
                .Select(x => new { x.MasterEmployeeId, x.LeaveTypeId, x.Year, x.Days })
                .AsNoTracking()
                .ToListAsync();

            var _m = _monthStart.Month;
            foreach (var empId in masterEmployeeIds)
            {
                var _policy = PolicyOf(empId);
                if (_policy == null || _policy.DeductionRules.Count == 0
                    || !_recordsByEmp.TryGetValue(empId, out var _records) || _records.Count == 0)
                    continue;

                var (_counts, _matches) = BuildCounterTallies(_records, _policy);
                int Count(AttendanceCounterType c) => _counts.TryGetValue((_m, c), out var n) ? n : 0;

                var _vm = new MonthDeductionVM
                {
                    EarlyCount = Count(AttendanceCounterType.ShortLeave) + Count(AttendanceCounterType.EarlyLeave),
                    MissingPunchCount = Count(AttendanceCounterType.MissingClockIn) + Count(AttendanceCounterType.MissingClockOut),
                };

                // Days the rules deduct: this month, everything up to its end, and everything before it.
                decimal _month = 0m, _upToEnd = 0m, _beforeStart = 0m;
                var _scratch = new Dictionary<int, string?>();   // notes are not written from here
                // Where the days come from — the policy's first rule decides, as in ReevaluateDeductions.
                var _source = SourceText(_policy.DeductionRules.OrderBy(r => r.Sequence).First().DeductionSource);
                void AddItem(HRPolicyDeductionRule rule, List<EmployeeAttendanceRecord> monthRecords, decimal days) =>
                    _vm.Items.Add(new SalaryDaysDeductionItemVM
                    {
                        Counter = rule.CounterType.ToString(),
                        Label = CounterTitle(rule.CounterType),
                        Occurrences = monthRecords.Count,
                        RuleText = RuleText(rule),
                        Source = _source,
                        Days = days,
                        Dates = monthRecords.Select(r => r.AttendanceDate.Date).OrderBy(d => d).ToList(),
                    });
                foreach (var rule in _policy.DeductionRules.OrderBy(r => r.Sequence))
                {
                    if (rule.Period == CounterPeriod.Month)
                    {
                        foreach (var _group in _matches.Where(kv => kv.Key.Counter == rule.CounterType && kv.Value.Count > 0))
                        {
                            var _days = CountRuleFirings(rule, _group.Value.Count) * rule.DeductionDays;
                            var _groupMonthStart = new DateTime(_group.Value[0].AttendanceDate.Year, _group.Value[0].AttendanceDate.Month, 1);
                            _upToEnd += _days;
                            if (_groupMonthStart < _monthStart) _beforeStart += _days;
                            if (_groupMonthStart == _monthStart)
                            {
                                _month += _days;
                                AddItem(rule, _group.Value, _days);
                                foreach (var t in StampTriggerNotes(_group.Value, rule, $"in {_monthStart:MMMM yyyy}", _scratch))
                                    _vm.Reasons.Add($"{t.Record.AttendanceDate:dd MMM}: {t.ShortText}");
                            }
                        }
                    }
                    else
                    {
                        var _all = _matches.Where(kv => kv.Key.Counter == rule.CounterType)
                            .SelectMany(kv => kv.Value).OrderBy(r => r.AttendanceDate).ToList();
                        if (_all.Count == 0) continue;

                        var _end = CountRuleFirings(rule, _all.Count) * rule.DeductionDays;
                        var _start = CountRuleFirings(rule, _all.Count(r => r.AttendanceDate < _monthStart)) * rule.DeductionDays;
                        _upToEnd += _end;
                        _beforeStart += _start;
                        _month += _end - _start;
                        var _inMonth = _all.Where(r => r.AttendanceDate >= _monthStart && r.AttendanceDate < _monthEnd).ToList();
                        if (_inMonth.Count > 0) AddItem(rule, _inMonth, _end - _start);
                        foreach (var t in StampTriggerNotes(_all, rule, $"in the {LeaveYear.Label(_year, _sm)} leave year", _scratch))
                            if (t.Record.AttendanceDate >= _monthStart)
                                _vm.Reasons.Add($"{t.Record.AttendanceDate:dd MMM}: {t.ShortText}");
                    }
                }

                // Same per-day wording the EOD engine saves on the record (what ESS shows).
                var _ruledCounters = _policy.DeductionRules.Select(r => r.CounterType).ToHashSet();
                foreach (var kv in _matches.Where(x => x.Key.Month == _m && x.Value.Count > 0 && !_ruledCounters.Contains(x.Key.Counter)))
                    NoteUnruledOccurrences(kv.Value, kv.Key.Counter, $"in {_monthStart:MMMM yyyy}", _scratch, _policy);

                foreach (var r in _records)
                    if (r.AttendanceDate >= _monthStart && r.AttendanceDate < _monthEnd
                        && _scratch.TryGetValue(r.Id, out var _note) && !string.IsNullOrWhiteSpace(_note))
                        _vm.DayNotes[r.AttendanceDate.Date] = _note!;

                _vm.RuleDays = _month;
                if (_month == 0m)
                {
                    _result[empId] = _vm;
                    continue;
                }

                // Where the days come from — the policy's first rule decides, as in ReevaluateDeductions.
                var _primary = _policy.DeductionRules.OrderBy(r => r.Sequence).First();
                if (_primary.DeductionSource == DeductionSource.Salary)
                {
                    _vm.FromSalary = _month;
                }
                else if (_primary.DeductionSource == DeductionSource.LeaveBalance)
                {
                    _vm.FromLeaveBalance = _month;
                }
                else
                {
                    var _typeId = _primary.DeductLeaveTypeId ?? _defaultLeaveTypeId;
                    var _type = _typeId.HasValue ? _leaveTypes.FirstOrDefault(t => t.Id == _typeId.Value) : null;
                    decimal _available = 0m;
                    if (_type != null && !_type.IsPerRequestQuota)
                    {
                        var _rows = _ledger.Where(x => x.MasterEmployeeId == empId && x.LeaveTypeId == _type.Id
                                                    && (!_type.IsYearlyAllocation || x.Year == _year))
                                           .Sum(x => x.Days);
                        _available = Math.Max(0m, _type.IsYearlyAllocation ? _rows : _type.QuotaDays + _rows);
                    }

                    // The balance is used up in date order: earlier months took their share first.
                    decimal Covered(decimal owed) => Math.Min(owed, _available);
                    _vm.FromLeaveBalance = Covered(_upToEnd) - Covered(_beforeStart);
                    _vm.FromSalary = _month - _vm.FromLeaveBalance;
                }

                _result[empId] = _vm;
            }

            return _result;
        }

        public async Task<bool> ReverseLeaveIfAttended(int masterEmployeeId, DateTime date, string? actedBy)
        {
            var _day = date.Date;

            var _leaveDays = await dbContext.LeaveDays
                .Include(x => x.Leave)
                .Where(x => x.DayStatus == LeaveDayStatus.Approved && x.DayFraction == 1.0m
                         && x.Date.Date == _day
                         && x.Leave!.MasterEmployeeId == masterEmployeeId)
                .ToListAsync();

            if (_leaveDays.Count == 0)
                return false;

            var _now = DateTime.UtcNow;
            var _touchedLeaveIds = new HashSet<int>();

            foreach (var _leaveDay in _leaveDays)
            {
                var _wasPaid = _leaveDay.IsPaid;
                var _fraction = _leaveDay.DayFraction;
                var _leave = _leaveDay.Leave!;

                _leaveDay.DayStatus = LeaveDayStatus.Cancelled;
                _leaveDay.IsAutoReversed = true;
                _leaveDay.ModificationDate = _now;
                _leaveDay.ModifiedBy = actedBy;

                if (_wasPaid && _leave.LeaveTypeId.HasValue)
                {
                    await dbContext.LeaveLedgers.AddAsync(new LeaveLedger
                    {
                        MasterEmployeeId = masterEmployeeId,
                        LeaveTypeId = _leave.LeaveTypeId.Value,
                        Year = LeaveYear.Of(_day, await LeaveYear.GetStartMonth(dbContext)),
                        EntryType = LeaveLedgerEntryType.CreditBack,
                        Days = _fraction,
                        RefLeaveId = _leave.Id,
                        Remarks = $"Leave #{_leave.Id} day {_day:yyyy-MM-dd} auto-reversed — employee attended despite approved leave",
                        CreationDate = _now,
                        CreatedBy = actedBy ?? "SYSTEM"
                    });
                }

                // New list instance: EF doesn't detect an in-place Add on this JSON-converted column.
                _leave.ChangeLogs = (_leave.ChangeLogs ?? new List<ChangeLog>()).Append(new ChangeLog
                {
                    DateTime = _now,
                    UpdatedBy = actedBy ?? "SYSTEM",
                    Details = new List<ChangeLogDetail>
                    {
                        new ChangeLogDetail
                        {
                            VariableName = "LeaveDay",
                            OldValue = "Approved",
                            NewValue = "Cancelled",
                            Type = ChangeLogType.UPDATE,
                            EntryType = "AUTO_REVERSAL",
                            Info = $"Day {_day:yyyy-MM-dd} auto-reversed — employee attended"
                        }
                    }
                }).ToList();

                _touchedLeaveIds.Add(_leave.Id);
            }

            foreach (var leaveId in _touchedLeaveIds)
            {
                var _leave = await dbContext.Leaves
                    .Include(x => x.LeaveDays)
                    .FirstOrDefaultAsync(x => x.Id == leaveId);

                if (_leave == null) continue;

                _leave.TotalDays = _leave.LeaveDays
                    .Where(x => x.DayStatus != LeaveDayStatus.Cancelled && x.DayStatus != LeaveDayStatus.Rejected)
                    .Sum(x => x.DayFraction);
                _leave.ModificationDate = _now;
                _leave.ModifiedBy = actedBy;
            }

            await dbContext.SaveChangesAsync();
            return true;
        }

        public async Task ReevaluateDeductions(int masterEmployeeId, int year, string? actedBy)
        {
            var _policy = await ResolveEmployeePolicyWithRules(masterEmployeeId);
            if (_policy == null || _policy.DeductionRules.Count == 0)
                return;

            // Whole LEAVE-year window (Global Settings start month) — the same year the
            // Allocation / Debit / CreditBack rows key on, so the diff below stays in sync.
            var _sm = await LeaveYear.GetStartMonth(dbContext);
            var _yearStart = LeaveYear.Start(year, _sm);
            var _yearEnd = LeaveYear.End(year, _sm);
            var _today = _DateTime.Now().Date;
            if (_yearEnd > _today) _yearEnd = _today;

            if (_yearEnd < _yearStart)
                return;

            // HR go-live inside (or after) this leave year: only attendance FROM go-live counts.
            // Anything charged earlier (before go-live was set) is refunded by the diff below,
            // so the window may be empty here — no early return on zero records.
            var _countFrom = _yearStart;
            var _liveFrom = await HRGoLive.GetDate(dbContext);
            if (_liveFrom.HasValue && _liveFrom.Value > _countFrom)
                _countFrom = _liveFrom.Value;

            var _hasAnyCharge = await dbContext.LeaveLedgers.AnyAsync(x => x.MasterEmployeeId == masterEmployeeId && x.Year == year
                                     && x.EntryType == LeaveLedgerEntryType.AttendanceDeduction)
                             || await dbContext.AttendanceSalaryDeductions.AnyAsync(x => x.MasterEmployeeId == masterEmployeeId && x.Year == year);

            var _records = _countFrom <= _yearEnd
                ? await dbContext.EmployeeAttendanceRecords
                    .Where(x => x.MasterEmployeeId == masterEmployeeId
                             && x.AttendanceDate >= _countFrom && x.AttendanceDate < _yearEnd.AddDays(1))
                    .AsNoTracking()
                    .ToListAsync()
                : new List<EmployeeAttendanceRecord>();

            // Nothing to count and nothing ever charged — nothing to do.
            if (_records.Count == 0 && !_hasAnyCharge)
                return;

            var _byMonth = _records.GroupBy(x => x.AttendanceDate.Month).ToList();
            var (_counts, _matches) = BuildCounterTallies(_records, _policy);

            decimal _expectedTotal = 0m;
            var _remarksParts = new List<string>();

            // Which record(s) actually caused a rule to fire, and the plain-words note for
            // each — independent of the financial ledger below (self-corrects every run:
            // every record in scope is cleared first, then only real triggers get a note).
            var _noteUpdates = new Dictionary<int, string?>();
            foreach (var r in _records)
                _noteUpdates[r.Id] = null;

            // Pre-go-live days of this leave year don't count — clear any old note on them.
            if (_countFrom > _yearStart)
            {
                var _preLiveNoted = await dbContext.EmployeeAttendanceRecords
                    .Where(x => x.MasterEmployeeId == masterEmployeeId && x.DeductionNote != null
                             && x.AttendanceDate >= _yearStart && x.AttendanceDate < _countFrom)
                    .Select(x => x.Id)
                    .ToListAsync();
                foreach (var id in _preLiveNoted)
                    _noteUpdates[id] = null;
            }

            foreach (var rule in _policy.DeductionRules.OrderBy(r => r.Sequence))
            {
                if (rule.Period == CounterPeriod.Month)
                {
                    foreach (var _monthGroup in _byMonth)
                    {
                        if (!_matches.TryGetValue((_monthGroup.Key, rule.CounterType), out var _monthMatches) || _monthMatches.Count == 0)
                            continue;

                        // Note every occurrence (StampTriggerNotes) regardless of whether one
                        // actually fired this month — only the financial total stays gated on
                        // a real fire.
                        var _count = _counts.TryGetValue((_monthGroup.Key, rule.CounterType), out var c) ? c : 0;
                        var _fired = CountRuleFirings(rule, _count);
                        if (_fired > 0)
                            _expectedTotal += _fired * rule.DeductionDays;

                        // Absolute month name, not "this month" — the note may well be read
                        // months later, when "this" no longer means anything.
                        // A leave year can span two calendar years (e.g. Mar 2026 – Feb 2027): months
                        // before the start month belong to the NEXT calendar year.
                        var _calYear = _monthGroup.Key >= _sm ? year : year + 1;
                        var _monthLabel = $"in {new DateTime(_calYear, _monthGroup.Key, 1):MMMM yyyy}";
                        foreach (var _trigger in StampTriggerNotes(_monthMatches, rule, _monthLabel, _noteUpdates))
                            _remarksParts.Add($"{_trigger.Record.AttendanceDate:dd MMM yyyy}: {_trigger.ShortText}");
                    }
                }
                else
                {
                    var _yearMatches = _matches.Where(kv => kv.Key.Counter == rule.CounterType)
                        .SelectMany(kv => kv.Value).ToList();
                    if (_yearMatches.Count == 0) continue;

                    var _yearCount = _counts.Where(kv => kv.Key.Counter == rule.CounterType).Sum(kv => kv.Value);
                    var _fired = CountRuleFirings(rule, _yearCount);
                    if (_fired > 0)
                        _expectedTotal += _fired * rule.DeductionDays;

                    foreach (var _trigger in StampTriggerNotes(_yearMatches, rule, $"in the {LeaveYear.Label(year, _sm)} leave year", _noteUpdates))
                        _remarksParts.Add($"{_trigger.Record.AttendanceDate:dd MMM yyyy}: {_trigger.ShortText}");
                }
            }

            // Counters that tallied occurrences this year but have NO configured rule at all
            // (e.g. Early Leave / Absent, until HR adds one) still deserve a plain "this
            // counted" note — otherwise those days look identical to any ordinary day even
            // though something was silently tallied.
            var _ruledCounters = _policy.DeductionRules.Select(r => r.CounterType).ToHashSet();
            foreach (var kv in _matches)
            {
                if (_ruledCounters.Contains(kv.Key.Counter) || kv.Value.Count == 0) continue;
                var _monthLabel = $"in {new DateTime(year, kv.Key.Month, 1):MMMM yyyy}";
                NoteUnruledOccurrences(kv.Value, kv.Key.Counter, _monthLabel, _noteUpdates, _policy);
            }

            await ApplyDeductionNotes(_noteUpdates);

            var _primaryRule = _policy.DeductionRules.OrderBy(r => r.Sequence).FirstOrDefault();
            if (_primaryRule == null)
                return;

            var _deductLeaveTypeId = _primaryRule.DeductLeaveTypeId
                ?? await dbContext.LeaveTypes.Where(t => t.IsActive && t.IsYearlyAllocation)
                    .OrderBy(t => t.Id).Select(t => (int?)t.Id).FirstOrDefaultAsync();

            if (!_deductLeaveTypeId.HasValue)
                return;

            // Scoped to THIS leave type only — an unscoped sum would mix in unrelated
            // ledger rows (e.g. the salary-side accrual below, or a different leave type's
            // own AttendanceDeduction entries) and corrupt the diff.
            var _alreadyCharged = -(await dbContext.LeaveLedgers
                .Where(x => x.MasterEmployeeId == masterEmployeeId && x.Year == year
                         && x.EntryType == LeaveLedgerEntryType.AttendanceDeduction
                         && x.LeaveTypeId == _deductLeaveTypeId.Value)
                .SumAsync(x => (decimal?)x.Days) ?? 0m);

            // Cumulative total already queued in the salary-accrual table (separate from
            // the leave ledger on purpose — see AttendanceSalaryDeduction's own doc comment).
            var _alreadySalaryCharged = await dbContext.AttendanceSalaryDeductions
                .Where(x => x.MasterEmployeeId == masterEmployeeId && x.Year == year)
                .SumAsync(x => (decimal?)x.Days) ?? 0m;

            // One clear, dated sentence per triggering day — same reasons whether a run is
            // charging (more is owed than before) or refunding (a day's status changed
            // since the last run, so less is owed) — the "why" is always the current set of
            // real triggers, never a bare "no longer justified" with no explanation.
            var _reason = _remarksParts.Count > 0
                ? string.Join(" | ", _remarksParts)
                : "No attendance deduction rule is currently triggered.";

            // Pure-salary rules never touch the leave ledger — everything owed goes
            // straight to the salary-accrual table. Tracked independently of the leave-side
            // diff below: that diff would never settle to zero for a salary-only policy
            // (nothing is ever written to LeaveLedger for it), which would re-fire this
            // block on every single call instead of only when something actually changed.
            if (_primaryRule.DeductionSource == DeductionSource.Salary)
            {
                var _salaryDiff = _expectedTotal - _alreadySalaryCharged;
                if (_salaryDiff != 0m)
                    await AccrueSalaryDeduction(masterEmployeeId, year, _salaryDiff, _reason, actedBy);
                return;
            }

            var _diff = _expectedTotal - _alreadyCharged;
            if (_diff == 0m)
                return;

            decimal _ledgerDays;
            if (_primaryRule.DeductionSource == DeductionSource.BalanceThenSalary && _diff > 0)
            {
                var _available = await GetAvailableBalance(masterEmployeeId, _deductLeaveTypeId.Value, year);
                _ledgerDays = Math.Min(_diff, Math.Max(_available, 0m));

                // Whatever the leave balance can't cover spills to the salary-accrual table.
                // Computed as a cumulative target (total owed minus total ever covered by
                // leave, including this run's write) rather than a raw one-off subtraction,
                // so it stays correct even if available balance fluctuates between runs.
                var _cumulativeSalaryNeeded = Math.Max(0m, _expectedTotal - (_alreadyCharged + _ledgerDays));
                var _salaryDiff = _cumulativeSalaryNeeded - _alreadySalaryCharged;
                if (_salaryDiff != 0m)
                    await AccrueSalaryDeduction(masterEmployeeId, year, _salaryDiff, _reason, actedBy);

                if (_ledgerDays <= 0)
                    return;
            }
            else
            {
                _ledgerDays = _diff;
            }

            var _now = DateTime.UtcNow;
            await dbContext.LeaveLedgers.AddAsync(new LeaveLedger
            {
                MasterEmployeeId = masterEmployeeId,
                LeaveTypeId = _deductLeaveTypeId.Value,
                Year = year,
                EntryType = LeaveLedgerEntryType.AttendanceDeduction,
                Days = -_ledgerDays,
                RefLeaveId = null,
                Remarks = _ledgerDays >= 0
                    ? $"Attendance deduction ({_ledgerDays:0.#}d): {_reason}"
                    : $"Attendance deduction corrected (+{-_ledgerDays:0.#}d restored) — recalculated: {_reason}",
                CreationDate = _now,
                CreatedBy = actedBy ?? "SYSTEM"
            });

            await dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Classifies every record into its counter type(s) (Late/HalfDay/Absent/
        /// MissingClockIn/MissingClockOut/ShortLeave/EarlyLeave), grouped by month.
        /// Nothing counter-related is stored anywhere — this is the single source of
        /// truth both ReevaluateDeductions (writes the ledger) and GetCounterStatus
        /// (read-only "where do I stand" query) derive from, so they can never disagree.
        /// _matches mirrors _counts one-for-one, so a rule's Nth-occurrence firing can
        /// be traced back to the exact record.
        /// </summary>
        private static (Dictionary<(int Month, AttendanceCounterType Counter), int> Counts,
                        Dictionary<(int Month, AttendanceCounterType Counter), List<EmployeeAttendanceRecord>> Matches)
            BuildCounterTallies(List<EmployeeAttendanceRecord> records, HRPolicy policy)
        {
            var _shiftMinutes = (policy.ShiftStartTime.HasValue && policy.ShiftEndTime.HasValue)
                ? (policy.ShiftEndTime.Value - policy.ShiftStartTime.Value).TotalMinutes
                : 0;
            // Short-leave threshold is now a direct minute value (was a fraction of the shift).
            var _shortLeaveMinutes = (double)policy.ShortLeaveMinutes;

            var _counts = new Dictionary<(int Month, AttendanceCounterType Counter), int>();
            var _matches = new Dictionary<(int Month, AttendanceCounterType Counter), List<EmployeeAttendanceRecord>>();

            void Track(int month, AttendanceCounterType counter, EmployeeAttendanceRecord record)
            {
                Increment(_counts, month, counter);
                var _key = (month, counter);
                if (!_matches.TryGetValue(_key, out var _list)) { _list = new List<EmployeeAttendanceRecord>(); _matches[_key] = _list; }
                _list.Add(record);
            }

            foreach (var _monthGroup in records.GroupBy(x => x.AttendanceDate.Month))
            {
                foreach (var r in _monthGroup)
                {
                    var _isWorkingDay = HRAttendanceClassifier.IsCountedDay(r.AttendanceStatus);

                    if (r.AttendanceStatus == AttendanceStatus.LATE)
                        Track(_monthGroup.Key, AttendanceCounterType.Late, r);

                    if (r.AttendanceStatus == AttendanceStatus.HALF_DAY)
                        Track(_monthGroup.Key, AttendanceCounterType.HalfDay, r);

                    if (r.AttendanceStatus == AttendanceStatus.ABSENT)
                        Track(_monthGroup.Key, AttendanceCounterType.Absent, r);

                    var _missingIn = _isWorkingDay && !r.ClockInTime.HasValue && r.ClockOutTime.HasValue;
                    if (_missingIn)
                        Track(_monthGroup.Key, AttendanceCounterType.MissingClockIn, r);

                    // One penalty per day (policy switch): an arrival that is already penalised —
                    // Late, a Half Day / Absent while late, or no clock-in at all — waives the
                    // departure side (missing clock-out, short / early leave) for that day.
                    if (policy.OnePenaltyPerDay
                        && HRAttendanceClassifier.ArrivalPenalised(r.AttendanceStatus, r.LateBy, r.ClockInTime, r.ClockOutTime))
                        continue;

                    // A clock-out isn't missing while the shift is still running (today's, or a
                    // night shift ending this morning) — counters re-run on every punch, so the
                    // morning clock-in must not already count as a missing clock-out.
                    if (_isWorkingDay && r.ClockInTime.HasValue && !r.ClockOutTime.HasValue
                        && !(HRAttendanceClassifier.ShiftEndsAt(r) > _DateTime.Now()))
                    {
                        Track(_monthGroup.Key, AttendanceCounterType.MissingClockOut, r);

                        // The policy's "Missing Clock-Out Counts As" feeds the matching counter, so
                        // its Early / Short Leave rule applies (the status stays Present either way).
                        var _countedAs = MissingOutCountedAs(policy, r);
                        if (_countedAs.HasValue)
                            Track(_monthGroup.Key, _countedAs.Value, r);
                    }

                    // Early departure is measured in WHOLE minutes (floored), the same way
                    // lateness uses (int)LateBy.TotalMinutes. A sub-minute early leave (e.g. 33s)
                    // is 0 min and must NOT count as an occurrence — otherwise it would silently
                    // feed the EarlyLeave/ShortLeave deduction counter while, on the late side, an
                    // equivalent 33s-late day is (correctly) treated as on time.
                    var _earlyMinutes = r.EarlyLeaveBy.HasValue ? (int)r.EarlyLeaveBy.Value.TotalMinutes : 0;
                    if (_isWorkingDay && _earlyMinutes >= 1 && _shiftMinutes > 0)
                    {
                        if (_earlyMinutes <= _shortLeaveMinutes)
                            Track(_monthGroup.Key, AttendanceCounterType.ShortLeave, r);
                        else
                            Track(_monthGroup.Key, AttendanceCounterType.EarlyLeave, r);
                    }
                }
            }

            return (_counts, _matches);
        }

        /// <summary>
        /// The counter a missing clock-out also counts on under this policy, if any. An off day
        /// has no shift to leave early from, so it stays only a missing clock-out.
        /// </summary>
        private static AttendanceCounterType? MissingOutCountedAs(HRPolicy policy, EmployeeAttendanceRecord record)
        {
            if (!record.ShiftEndTime.HasValue)
                return null;

            return policy.MissingClockOutOutcome switch
            {
                AttendanceEventOutcome.CountAsEarlyLeave => AttendanceCounterType.EarlyLeave,
                AttendanceEventOutcome.CountAsShortLeave => AttendanceCounterType.ShortLeave,
                _ => null
            };
        }

        private static void Increment(Dictionary<(int, AttendanceCounterType), int> counts, int month, AttendanceCounterType counter)
        {
            var _key = (month, counter);
            counts[_key] = counts.TryGetValue(_key, out var v) ? v + 1 : 1;
        }

        private static int CountRuleFirings(HRPolicyDeductionRule rule, int occurrences)
        {
            var _billable = occurrences - rule.FreeAllowance;
            if (_billable <= 0) return 0;

            if (rule.TriggerMode == DeductionTriggerMode.AtCount)
                return occurrences >= rule.FreeAllowance + rule.TriggerCount ? 1 : 0;

            return rule.TriggerCount > 0 ? _billable / rule.TriggerCount : 0;
        }

        /// <summary>
        /// Annotates EVERY occurrence in an ordered (chronological) list of matching records
        /// this period — not just the one(s) that actually cost something. An employee should
        /// see "this is your 2nd short leave, 2 more free" on day 2, not find out retroactively
        /// on day 4 when a deduction suddenly appears with no earlier warning. Returns a SHORT
        /// version of the trigger-day text only (no period phrase) so the ledger entry's
        /// Remarks can prefix the real date without repeating "in July 2026" right next to
        /// "24 Jul 2026" — non-trigger days never reach the ledger, only the attendance record.
        /// AtCount fires exactly once, at occurrence (FreeAllowance + TriggerCount), and never
        /// again that period no matter how many more occurrences pile up; EveryN fires once per
        /// full bundle of TriggerCount past the free allowance — mirrors CountRuleFirings
        /// exactly so a "deducted" note only ever appears where a charge was real.
        /// </summary>
        private static List<(EmployeeAttendanceRecord Record, string ShortText)> StampTriggerNotes(
            List<EmployeeAttendanceRecord> matches, HRPolicyDeductionRule rule,
            string periodLabel, Dictionary<int, string?> noteUpdates)
        {
            var _ordered = matches.OrderBy(r => r.AttendanceDate).ToList();
            var _triggered = new List<(EmployeeAttendanceRecord, string)>();
            var _periodWord = PeriodWord(rule.Period);

            for (int i = 1; i <= _ordered.Count; i++)
            {
                var _record = _ordered[i - 1];
                var _isTrigger = rule.TriggerMode == DeductionTriggerMode.AtCount
                    ? i == rule.FreeAllowance + rule.TriggerCount
                    : i > rule.FreeAllowance && rule.TriggerCount > 0 && (i - rule.FreeAllowance) % rule.TriggerCount == 0;

                string _text;
                if (_isTrigger)
                {
                    var _deductionClause = $"{rule.DeductionDays:0.#} day(s) deducted from your {SourceWord(rule.DeductionSource)}.";
                    _text = $"{Ordinal(i)} {CounterLabel(rule.CounterType)} {periodLabel} — {_deductionClause}";
                    // Short sentence (no period) — the ledger line already prefixes the exact date.
                    _triggered.Add((_record, $"{Ordinal(i)} {CounterLabel(rule.CounterType)} — {_deductionClause}"));
                }
                else if (i <= rule.FreeAllowance)
                {
                    var _left = rule.FreeAllowance - i;
                    _text = $"{Ordinal(i)} {CounterLabel(rule.CounterType)} {periodLabel} — free, no deduction"
                        + (_left > 0 ? $" ({_left} more free this {_periodWord})." : " (no more free this " + _periodWord + ").");
                }
                else if (rule.TriggerMode == DeductionTriggerMode.AtCount)
                {
                    // AtCount fires exactly once per period, at occurrence (FreeAllowance +
                    // TriggerCount) — occurrences BEFORE that point are still approaching it;
                    // only occurrences AFTER it are already covered by the one charge.
                    var _triggerPoint = rule.FreeAllowance + rule.TriggerCount;
                    _text = i < _triggerPoint
                        ? $"{Ordinal(i)} {CounterLabel(rule.CounterType)} {periodLabel} — no deduction yet ({_triggerPoint - i} more until a deduction fires)."
                        : $"{Ordinal(i)} {CounterLabel(rule.CounterType)} {periodLabel} — no further deduction (already charged once this {_periodWord}).";
                }
                else
                {
                    var _sinceLastTrigger = (i - rule.FreeAllowance - 1) % rule.TriggerCount;
                    var _until = rule.TriggerCount - _sinceLastTrigger - 1;
                    _text = _until > 0
                        ? $"{Ordinal(i)} {CounterLabel(rule.CounterType)} {periodLabel} — no deduction yet ({_until} more until next deduction)."
                        : $"{Ordinal(i)} {CounterLabel(rule.CounterType)} {periodLabel} — no deduction yet.";
                }

                noteUpdates[_record.Id] = noteUpdates.TryGetValue(_record.Id, out var _existing) && !string.IsNullOrEmpty(_existing)
                    ? _existing + " " + _text
                    : _text;
            }

            return _triggered;
        }

        /// <summary>Plain-words note for a counter that has NO configured deduction rule at
        /// all (e.g. Early Leave, Absent, until HR adds one) — every occurrence still deserves
        /// a "this counted" note, just with no deduction language since none applies.</summary>
        private static void NoteUnruledOccurrences(
            List<EmployeeAttendanceRecord> matches, AttendanceCounterType counter,
            string periodLabel, Dictionary<int, string?> noteUpdates, HRPolicy policy)
        {
            var _ordered = matches.OrderBy(r => r.AttendanceDate).ToList();
            for (int i = 1; i <= _ordered.Count; i++)
            {
                var _record = _ordered[i - 1];
                // Counted on another counter: say so FIRST (screens clamp Remarks to two lines) and
                // leave the numbering to that counter's own note, which follows.
                var _countedAs = counter == AttendanceCounterType.MissingClockOut ? MissingOutCountedAs(policy, _record) : null;
                if (_countedAs.HasValue)
                {
                    var _reason = $"Missing clock-out, counted as {(_countedAs == AttendanceCounterType.EarlyLeave ? "an" : "a")} {CounterLabel(_countedAs.Value)}.";
                    noteUpdates[_record.Id] = noteUpdates.TryGetValue(_record.Id, out var _others) && !string.IsNullOrEmpty(_others)
                        ? _reason + " " + _others
                        : _reason;
                    continue;
                }

                var _text = $"{Ordinal(i)} {CounterLabel(counter)} {periodLabel}.";
                noteUpdates[_record.Id] = noteUpdates.TryGetValue(_record.Id, out var _existing) && !string.IsNullOrEmpty(_existing)
                    ? _existing + " " + _text
                    : _text;
            }
        }

        private static string PeriodWord(CounterPeriod p) => p switch
        {
            CounterPeriod.LeaveYear => "leave year",
            _ => "month"
        };

        /// <summary>Persists the computed note set — only touches rows whose note actually
        /// changed, so an untouched year costs one extra indexed query and nothing else.</summary>
        private async Task ApplyDeductionNotes(Dictionary<int, string?> noteUpdates)
        {
            if (noteUpdates.Count == 0) return;

            var _ids = noteUpdates.Keys.ToList();
            var _tracked = await dbContext.EmployeeAttendanceRecords
                .Where(x => _ids.Contains(x.Id))
                .ToListAsync();

            var _changed = false;
            foreach (var _record in _tracked)
            {
                var _newNote = noteUpdates.TryGetValue(_record.Id, out var n) ? n : null;
                if (_record.DeductionNote == _newNote) continue;

                _record.DeductionNote = _newNote;
                _changed = true;
            }

            if (_changed)
                await dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Writes the incremental salary-side accrual (positive = more owed, negative = a
        /// correction giving days back) — insert-only, same convention as the leave ledger.
        /// A zero-diff call never reaches here (callers already guard on that).
        /// </summary>
        private async Task AccrueSalaryDeduction(int masterEmployeeId, int year, decimal days, string reason, string? actedBy)
        {
            await dbContext.AttendanceSalaryDeductions.AddAsync(new AttendanceSalaryDeduction
            {
                MasterEmployeeId = masterEmployeeId,
                Year = year,
                Days = days,
                Remarks = days >= 0
                    ? $"Salary deduction ({days:0.#}d): {reason}"
                    : $"Salary deduction corrected (+{-days:0.#}d restored): {reason}",
                CreationDate = DateTime.UtcNow,
                CreatedBy = actedBy ?? "SYSTEM"
            });

            await dbContext.SaveChangesAsync();
        }

        private static string Ordinal(int n)
        {
            if (n % 100 is 11 or 12 or 13) return $"{n}th";
            return (n % 10) switch { 1 => $"{n}st", 2 => $"{n}nd", 3 => $"{n}rd", _ => $"{n}th" };
        }

        private static string CounterLabel(AttendanceCounterType c) => c switch
        {
            AttendanceCounterType.Late => "late arrival",
            AttendanceCounterType.HalfDay => "half day",
            AttendanceCounterType.ShortLeave => "short leave",
            AttendanceCounterType.MissingClockIn => "missing clock-in",
            AttendanceCounterType.MissingClockOut => "missing clock-out",
            AttendanceCounterType.Absent => "absence",
            AttendanceCounterType.EarlyLeave => "early leave",
            _ => c.ToString()
        };

        private static string SourceWord(DeductionSource s) => s switch
        {
            DeductionSource.Salary => "salary",
            DeductionSource.LeaveBalance => "leave balance",
            _ => "leave balance (or salary once your balance runs out)"
        };

        /// <summary>Title-case counter name for a widget heading, e.g. "Short Leave".</summary>
        /// <summary>The rule in plain words: "2 free, then every 3 = 1 day", "At the 3rd = 0.5 day".</summary>
        private static string RuleText(HRPolicyDeductionRule rule)
        {
            var _days = $"{rule.DeductionDays:0.##} day";
            var _text = rule.TriggerMode == DeductionTriggerMode.AtCount
                ? $"At the {Ordinal(rule.FreeAllowance + rule.TriggerCount)} = {_days}"
                : (rule.FreeAllowance > 0 ? $"{rule.FreeAllowance} free, then " : "")
                  + (rule.TriggerCount <= 1 ? $"each = {_days}" : $"every {rule.TriggerCount} = {_days}");
            if (rule.Period == CounterPeriod.LeaveYear) _text += " (counted over the year)";
            return char.ToUpper(_text[0]) + _text[1..];
        }

        private static string SourceText(DeductionSource source) => source switch
        {
            DeductionSource.Salary => "salary",
            DeductionSource.LeaveBalance => "leave balance",
            DeductionSource.BalanceThenSalary => "leave, then salary",
            _ => "not deducted"
        };

        private static string CounterTitle(AttendanceCounterType c) => c switch
        {
            AttendanceCounterType.Late => "Late Arrival",
            AttendanceCounterType.HalfDay => "Half Day",
            AttendanceCounterType.ShortLeave => "Short Leave",
            AttendanceCounterType.MissingClockIn => "Missing Clock-In",
            AttendanceCounterType.MissingClockOut => "Missing Clock-Out",
            AttendanceCounterType.Absent => "Absence",
            AttendanceCounterType.EarlyLeave => "Early Leave",
            _ => c.ToString()
        };

        /// <summary>Plain-words "where you stand right now" for one rule — the live
        /// counterpart to StampTriggerNotes' per-occurrence history.</summary>
        private static string BuildCurrentStatusText(HRPolicyDeductionRule rule, int count)
        {
            var _periodWord = PeriodWord(rule.Period);
            if (count == 0)
                return $"None yet this {_periodWord}.";

            if (count <= rule.FreeAllowance)
            {
                var _left = rule.FreeAllowance - count;
                return _left > 0
                    ? $"{count} of {rule.FreeAllowance} free used this {_periodWord} ({_left} more free)."
                    : $"{count} of {rule.FreeAllowance} free used this {_periodWord} — next one starts a deduction.";
            }

            if (rule.TriggerMode == DeductionTriggerMode.AtCount)
            {
                return count >= rule.FreeAllowance + rule.TriggerCount
                    ? $"Already charged once this {_periodWord}."
                    : $"{rule.FreeAllowance + rule.TriggerCount - count} more until a deduction fires.";
            }

            if (rule.TriggerCount <= 0)
                return $"{count} this {_periodWord}.";

            var _sinceLastTrigger = (count - rule.FreeAllowance - 1) % rule.TriggerCount;
            var _until = rule.TriggerCount - _sinceLastTrigger - 1;
            return _until > 0
                ? $"{_until} more until the next deduction."
                : $"A deduction just triggered — {count} this {_periodWord}.";
        }

        private async Task<decimal> GetAvailableBalance(int masterEmployeeId, int leaveTypeId, int year)
        {
            var _type = await dbContext.LeaveTypes.AsNoTracking().FirstOrDefaultAsync(t => t.Id == leaveTypeId);
            // A per-request type (Death, Maternity) has no running balance to cut from —
            // attendance deductions against it fall through to salary.
            if (_type == null || _type.IsPerRequestQuota) return 0m;

            var _rows = await dbContext.LeaveLedgers
                .Where(x => x.MasterEmployeeId == masterEmployeeId && x.LeaveTypeId == leaveTypeId
                         && (!_type.IsYearlyAllocation || x.Year == year))
                .Select(x => x.Days)
                .ToListAsync();

            return _type.IsYearlyAllocation ? _rows.Sum() : _type.QuotaDays + _rows.Sum();
        }

        private async Task<HRPolicy?> ResolveEmployeePolicyWithRules(int masterEmployeeId)
        {
            var _policyId = await dbContext.MasterEmployees
                .Where(x => x.Id == masterEmployeeId)
                .Select(x => x.PolicyId)
                .FirstOrDefaultAsync();

            HRPolicy? _policy = null;
            if (_policyId.HasValue)
            {
                _policy = await dbContext.HRPolicies
                    .Include(p => p.DeductionRules)
                    .AsNoTracking()
                    .AsSplitQuery()
                    .FirstOrDefaultAsync(p => p.Id == _policyId.Value);

                if (_policy != null && !_policy.IsActive)
                    _policy = null;
            }

            return _policy ?? await dbContext.HRPolicies
                .Include(p => p.DeductionRules)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(p => p.IsDefault);
        }
    }
}
