using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    /// <summary>
    /// The leave balance engine. The ledger is INSERT-ONLY (see <see cref="LeaveLedger"/>);
    /// this repo owns the yearly allocation run, the per-employee (new joiner) allocation
    /// and the balance/card queries. Debit / CreditBack rows are written by the approval
    /// flow (Step 5) and the EOD attendance job (Step 10) — not here.
    /// </summary>
    public partial class LeaveLedgerRepo : ILeaveLedgerRepo
    {
        private readonly DbContext _dbContext;

        public LeaveLedgerRepo(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        /// <summary>
        /// Credits the yearly quota (+ carry forward) of every recurring leave type to every
        /// employee for the given year. IDEMPOTENT: employees/types that already carry an
        /// Allocation row for the year are skipped (also enforced by a DB unique index), so
        /// the job may run again safely — it only fills the gaps, and brings an existing
        /// carry forward up to date when the previous year's closing has changed since.
        /// Returns the number of ledger rows written or recalculated.
        /// </summary>
        public async Task<int> RunYearAllocation(int year, string? createdBy)
        {
            var _yearlyTypes = await _dbContext.LeaveTypes
                .AsNoTracking()
                .Where(x => x.IsActive && x.IsYearlyAllocation)
                .ToListAsync();

            if (_yearlyTypes.Count == 0)
                return 0;

            // `year` is a LEAVE year (see LeaveYear): Jan–Dec or e.g. Jul–Jun per Global Settings.
            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _yearStart = LeaveYear.Start(year, _sm);
            var _yearEnd = LeaveYear.End(year, _sm);
            var _label = LeaveYear.Label(year, _sm);

            // HR go-live: leave up to the cut-off lives in the OPENING balance. Years before it
            // aren't allocated at all; in the cut-off year only people who joined after the
            // cut-off get an allocation (everyone else gets their balance from the opening).
            var _cutoff = await OpeningCutoffFor(year, _sm, _label);

            var _employees = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Select(x => new { x.Id, x.JoinDate })
                .ToListAsync();

            // What the year already has. Allocation and carry forward are checked SEPARATELY:
            // a carry forward can be missing (or stale) even when the allocation ran — e.g. the
            // previous year's opening balance was entered after this year's run. An OPENING
            // balance for this year (go-live) replaces both, so those employees are skipped.
            var _typeIds = _yearlyTypes.Select(t => t.Id).ToList();
            var _existing = await _dbContext.LeaveLedgers
                .AsNoTracking()
                .Where(x => x.Year == year
                         && (x.EntryType == LeaveLedgerEntryType.Allocation || x.EntryType == LeaveLedgerEntryType.Opening)
                         && _typeIds.Contains(x.LeaveTypeId))
                .Select(x => new { x.MasterEmployeeId, x.LeaveTypeId, x.EntryType })
                .ToListAsync();
            var _hasAllocation = _existing.Where(x => x.EntryType == LeaveLedgerEntryType.Allocation)
                .Select(x => (x.MasterEmployeeId, x.LeaveTypeId)).ToHashSet();
            var _hasOpening = _existing.Where(x => x.EntryType == LeaveLedgerEntryType.Opening)
                .Select(x => (x.MasterEmployeeId, x.LeaveTypeId)).ToHashSet();

            // Carry-forward rows of the year (tracked — recalculated in place when the previous
            // year's closing has changed; the unique index allows only one per employee/type/year).
            var _cfRows = (await _dbContext.LeaveLedgers
                    .Where(x => x.Year == year && x.EntryType == LeaveLedgerEntryType.CarryForward && _typeIds.Contains(x.LeaveTypeId))
                    .ToListAsync())
                .GroupBy(x => (x.MasterEmployeeId, x.LeaveTypeId))
                .ToDictionary(g => g.Key, g => g.First());
            var _cfUpdated = 0;

            // Previous-year closing balances (for carry forward), one query for everyone.
            var _prevYearClosings = await _dbContext.LeaveLedgers
                .AsNoTracking()
                .Where(x => x.Year == year - 1 && _typeIds.Contains(x.LeaveTypeId))
                .GroupBy(x => new { x.MasterEmployeeId, x.LeaveTypeId })
                .Select(g => new { g.Key.MasterEmployeeId, g.Key.LeaveTypeId, Closing = g.Sum(x => x.Days) })
                .ToListAsync();
            var _closingMap = _prevYearClosings.ToDictionary(
                x => (x.MasterEmployeeId, x.LeaveTypeId), x => x.Closing);

            var _now = DateTime.UtcNow;
            var _rows = new List<LeaveLedger>();

            foreach (var emp in _employees)
            {
                // Not employed in this leave year yet.
                if (emp.JoinDate.HasValue && emp.JoinDate.Value.Date > _yearEnd)
                    continue;

                // Go-live year: employed on the cut-off date → their opening balance covers it.
                if (_cutoff.HasValue && (!emp.JoinDate.HasValue || emp.JoinDate.Value.Date <= _cutoff.Value))
                    continue;

                foreach (var type in _yearlyTypes)
                {
                    var _key = (emp.Id, type.Id);

                    // The opening balance already IS this year's position (go-live year).
                    if (_hasOpening.Contains(_key))
                        continue;

                    // ---------------- Allocation ----------------
                    if (!_hasAllocation.Contains(_key))
                    {
                        var _quota = type.QuotaDays;

                        // Mid-year joiner pro-rata: first leave year only, by the months left in
                        // that leave year (join month inclusive), rounded to the nearest half day.
                        if (type.IsProRata && emp.JoinDate.HasValue && emp.JoinDate.Value.Date > _yearStart)
                        {
                            var _remainingMonths = LeaveYear.MonthsRemaining(emp.JoinDate.Value.Date, year, _sm);
                            _quota = Math.Round(type.QuotaDays * _remainingMonths / 12m * 2m, MidpointRounding.AwayFromZero) / 2m;
                        }

                        _rows.Add(new LeaveLedger
                        {
                            MasterEmployeeId = emp.Id,
                            LeaveTypeId = type.Id,
                            Year = year,
                            EntryType = LeaveLedgerEntryType.Allocation,
                            Days = _quota,
                            Remarks = $"Yearly allocation {_label}",
                            CreationDate = _now,
                            CreatedBy = createdBy
                        });
                    }

                    // ---------------- Carry forward ----------------
                    // Positive previous-year closing only; capped by MaxCarryForwardDays
                    // (null = no cap: ALL remaining days carry).
                    var _closing = _closingMap.TryGetValue(_key, out var _c) ? _c : 0m;
                    var _carry = type.AllowCarryForward && _closing > 0
                        ? (type.MaxCarryForwardDays.HasValue ? Math.Min(_closing, type.MaxCarryForwardDays.Value) : _closing)
                        : 0m;
                    var _cfRemark = $"Carried forward from {LeaveYear.Label(year - 1, _sm)} (closing {_closing:0.#})";

                    if (_cfRows.TryGetValue(_key, out var _cf))
                    {
                        // Previous year's closing changed since the last run (a late opening
                        // balance, a cancelled leave…) — bring the carry forward up to date.
                        if (_cf.Days != _carry)
                        {
                            _cf.Remarks = $"{_cfRemark} — recalculated from {_cf.Days:0.#}";
                            _cf.Days = _carry;
                            _cf.ModificationDate = _now;
                            _cf.ModifiedBy = createdBy;
                            _cfUpdated++;
                        }
                    }
                    else if (_carry > 0)
                    {
                        _rows.Add(new LeaveLedger
                        {
                            MasterEmployeeId = emp.Id,
                            LeaveTypeId = type.Id,
                            Year = year,
                            EntryType = LeaveLedgerEntryType.CarryForward,
                            Days = _carry,
                            Remarks = _cfRemark,
                            CreationDate = _now,
                            CreatedBy = createdBy
                        });
                    }
                }
            }

            if (_rows.Count > 0)
                await _dbContext.LeaveLedgers.AddRangeAsync(_rows);
            if (_rows.Count > 0 || _cfUpdated > 0)
                await _dbContext.SaveChangesAsync();

            return _rows.Count + _cfUpdated;
        }

        /// <summary>
        /// HR go-live rule for allocating leave year <paramref name="year"/>: null = allocate
        /// normally; a date = the go-live cut-off inside this year (only people who joined after
        /// it are allocated). Throws for a year that ends before go-live.
        /// </summary>
        private async Task<DateTime?> OpeningCutoffFor(int year, int startMonth, string label)
        {
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            if (!_liveFrom.HasValue)
                return null;
            var _cutoff = HRGoLive.Cutoff(_liveFrom.Value);
            var _openingYear = LeaveYear.Of(_cutoff, startMonth);
            if (year < _openingYear)
                throw new Exception($"Leave year {label} is before HR go-live ({_liveFrom:dd MMM yyyy}) — balances up to then come from the Leave Opening Balance.");
            return year == _openingYear ? _cutoff : null;
        }

        /// <summary>
        /// New-joiner hook: allocate the given employee's yearly quotas for the LEAVE year they
        /// join in (derived from the join date, today when blank). Same rules (pro-rata /
        /// idempotency) as the year run, scoped to one person.
        /// </summary>
        public async Task<int> AllocateForEmployee(int masterEmployeeId, string? createdBy)
        {
            var _employee = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.Id == masterEmployeeId)
                .Select(x => new { x.Id, x.JoinDate })
                .FirstOrDefaultAsync();

            if (_employee == null)
                return 0;

            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _joinDay = (_employee.JoinDate ?? _DateTime.Now()).Date;
            var year = LeaveYear.Of(_joinDay, _sm);
            var _yearStart = LeaveYear.Start(year, _sm);

            // Joined on / before the HR go-live cut-off → their balance comes from the
            // Leave Opening Balance, not a fresh quota.
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            if (_liveFrom.HasValue && _joinDay <= HRGoLive.Cutoff(_liveFrom.Value))
                return 0;

            var _yearlyTypes = await _dbContext.LeaveTypes
                .AsNoTracking()
                .Where(x => x.IsActive && x.IsYearlyAllocation)
                .ToListAsync();

            var _typeIds = _yearlyTypes.Select(t => t.Id).ToList();
            var _alreadyAllocated = await _dbContext.LeaveLedgers
                .AsNoTracking()
                .Where(x => x.MasterEmployeeId == masterEmployeeId
                         && x.Year == year
                         && (x.EntryType == LeaveLedgerEntryType.Allocation || x.EntryType == LeaveLedgerEntryType.Opening)
                         && _typeIds.Contains(x.LeaveTypeId))
                .Select(x => x.LeaveTypeId)
                .ToListAsync();

            var _now = DateTime.UtcNow;
            var _rows = new List<LeaveLedger>();

            foreach (var type in _yearlyTypes)
            {
                if (_alreadyAllocated.Contains(type.Id))
                    continue;

                var _quota = type.QuotaDays;

                if (type.IsProRata && _employee.JoinDate.HasValue && _joinDay > _yearStart)
                {
                    var _remainingMonths = LeaveYear.MonthsRemaining(_joinDay, year, _sm);
                    _quota = Math.Round(type.QuotaDays * _remainingMonths / 12m * 2m, MidpointRounding.AwayFromZero) / 2m;
                }

                _rows.Add(new LeaveLedger
                {
                    MasterEmployeeId = masterEmployeeId,
                    LeaveTypeId = type.Id,
                    Year = year,
                    EntryType = LeaveLedgerEntryType.Allocation,
                    Days = _quota,
                    Remarks = $"Allocation on joining ({LeaveYear.Label(year, _sm)})",
                    CreationDate = _now,
                    CreatedBy = createdBy
                });
            }

            if (_rows.Count > 0)
            {
                await _dbContext.LeaveLedgers.AddRangeAsync(_rows);
                await _dbContext.SaveChangesAsync();
            }

            return _rows.Count;
        }

        /// <summary>Current leave year + whether its start month is locked (see LeaveYear).</summary>
        public async Task<LeaveYearInfoVM> GetLeaveYearInfo()
        {
            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _year = LeaveYear.Of(_DateTime.Now(), _sm);
            var _rows = await LeaveYear.AllocatedRowCount(_dbContext);
            var _openingRows = await _dbContext.LeaveLedgers.AsNoTracking()
                .CountAsync(x => x.EntryType == LeaveLedgerEntryType.Opening);
            var _lockReason = await HRGoLive.LockReason(_dbContext);
            return new LeaveYearInfoVM
            {
                OpeningRows = _openingRows,
                IsLiveFromLocked = _lockReason != null,
                LiveFromLockReason = _lockReason,
                StartMonth = _sm,
                CurrentYear = _year,
                Label = LeaveYear.Label(_year, _sm),
                From = LeaveYear.Start(_year, _sm),
                To = LeaveYear.End(_year, _sm),
                AllocationRows = _rows,
                IsLocked = _rows > 0,
            };
        }

        /// <summary>
        /// The balance cards: one row per ACTIVE leave type with the employee's position.
        /// Yearly types read the current year's ledger; event/once types read lifetime.
        /// PendingBlocked comes from LeaveDay rows still awaiting approval.
        /// </summary>
        public async Task<List<LeaveBalanceVM>> GetBalance(int masterEmployeeId)
        {
            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _year = LeaveYear.Of(_DateTime.Now(), _sm);
            var _yearFrom = LeaveYear.Start(_year, _sm);
            var _yearToExcl = LeaveYear.End(_year, _sm).AddDays(1);

            // The employee's gender decides which gender-restricted leave types are visible.
            var _employeeGender = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.Id == masterEmployeeId)
                .Select(x => x.Gender)
                .FirstOrDefaultAsync();

            var _types = await _dbContext.LeaveTypes
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            // Hide gender-restricted types that don't match this employee's gender.
            // Same rule the apply flow enforces in LeaveRepo (LeaveType.AllowsGender: first
            // letter, so "F" matches "Female"); null/empty restriction = available to all.
            _types = _types.Where(x => x.AllowsGender(_employeeGender)).ToList();

            // All of this employee's ledger rows in one round-trip; split in memory.
            var _ledger = await _dbContext.LeaveLedgers
                .AsNoTracking()
                .Where(x => x.MasterEmployeeId == masterEmployeeId)
                .Select(x => new { x.LeaveTypeId, x.Year, x.EntryType, x.Days })
                .ToListAsync();

            // Day fractions reserved by requests still Pending — for yearly types only the days
            // inside the CURRENT leave year (a pending day next leave year draws on next year's
            // quota, not this card's); event / once types count every pending day.
            var _yearlyTypeIds = _types.Where(t => t.IsYearlyAllocation).Select(t => t.Id).ToList();
            var _pending = await _dbContext.LeaveDays
                .AsNoTracking()
                .Where(x => x.Leave!.MasterEmployeeId == masterEmployeeId
                         && x.DayStatus == LeaveDayStatus.Pending
                         && x.Leave.LeaveTypeId != null
                         && (!_yearlyTypeIds.Contains(x.Leave.LeaveTypeId!.Value)
                             || (x.Date >= _yearFrom && x.Date < _yearToExcl)))
                .GroupBy(x => x.Leave!.LeaveTypeId!.Value)
                .Select(g => new { LeaveTypeId = g.Key, Blocked = g.Sum(x => x.DayFraction) })
                .ToDictionaryAsync(x => x.LeaveTypeId, x => x.Blocked);

            var _cards = new List<LeaveBalanceVM>();

            foreach (var type in _types)
            {
                // Yearly types: current-year window. Event/once types: lifetime.
                var _rows = _ledger.Where(x => x.LeaveTypeId == type.Id
                                            && (!type.IsYearlyAllocation || x.Year == _year)).ToList();

                var _opening = _rows.Where(x => x.EntryType == LeaveLedgerEntryType.Opening).Sum(x => x.Days);
                var _adjusted = _rows.Where(x => x.EntryType == LeaveLedgerEntryType.Adjustment).Sum(x => x.Days);
                // Yearly: the go-live opening stands in for that year's allocation, so it is
                // part of the card's total. Event types: a (negative) "used before go-live".
                var _allocated = _rows.Where(x => x.EntryType == LeaveLedgerEntryType.Allocation
                                               || x.EntryType == LeaveLedgerEntryType.CarryForward).Sum(x => x.Days)
                               + (type.IsYearlyAllocation ? _opening : 0m);
                var _carried = _rows.Where(x => x.EntryType == LeaveLedgerEntryType.CarryForward).Sum(x => x.Days);
                var _used = -_rows.Where(x => x.EntryType == LeaveLedgerEntryType.Debit).Sum(x => x.Days);
                var _attnDeducted = -_rows.Where(x => x.EntryType == LeaveLedgerEntryType.AttendanceDeduction).Sum(x => x.Days);
                var _creditBack = _rows.Where(x => x.EntryType == LeaveLedgerEntryType.CreditBack).Sum(x => x.Days);

                // Yearly: pure ledger sum. Once / lifetime-quota: quota is implicit (never
                // credited), so balance = QuotaDays + lifetime ledger movements. Per-request
                // (Death, Maternity): every request gets the full quota — past use is history.
                var _balance = type.IsYearlyAllocation
                    ? _rows.Sum(x => x.Days)
                    : type.IsPerRequestQuota
                        ? type.QuotaDays
                        : type.QuotaDays + _rows.Sum(x => x.Days);

                var _blocked = _pending.TryGetValue(type.Id, out var b) ? b : 0m;

                _cards.Add(new LeaveBalanceVM
                {
                    LeaveTypeId = type.Id,
                    LeaveTypeName = type.Name,
                    IsYearlyAllocation = type.IsYearlyAllocation,
                    OncePerEmployment = type.OncePerEmployment,
                    IsPerRequestQuota = type.IsPerRequestQuota,
                    IsPaid = type.IsPaid,
                    QuotaDays = type.QuotaDays,
                    Allocated = _allocated,
                    CarriedForward = _carried,
                    Used = _used,
                    AttendanceDeducted = _attnDeducted,
                    CreditedBack = _creditBack,
                    Opening = _opening,
                    Adjusted = _adjusted,
                    Balance = _balance,
                    PendingBlocked = _blocked,
                    // A pending per-request leave doesn't eat into the NEXT request's quota.
                    Available = type.IsPerRequestQuota ? _balance : _balance - _blocked
                });
            }

            return _cards;
        }

        /// <summary>
        /// The raw statement of one employee's ledger (audit trail behind the balance card).
        /// </summary>
        public async Task<(IEnumerable<LeaveLedger> List, int TotalCount)> GetLedgerEntries(int masterEmployeeId, QueryParameters queryParameters)
        {
            IQueryable<LeaveLedger> _query = _dbContext.LeaveLedgers
                .Where(x => x.MasterEmployeeId == masterEmployeeId)
                .Include(x => x.LeaveType)
                .Include(x => x.MasterEmployees)
                .OrderByDescending(x => x.CreationDate);

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount);
        }

        /// <summary>
        /// Balance report drop-downs: the department / location names tagged on employees (all
        /// employees, past ones too — the report can look at earlier years). "__none__" is added
        /// when some people aren't tagged.
        /// </summary>
        public async Task<LeaveReportFilterOptionsVM> GetReportFilterOptions()
        {
            const string NONE = LeaveOpeningGridParameters.NONE_FILTER;
            var _rows = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Select(x => new { Department = x.Department!.Description, Location = x.Location!.Name })
                .Distinct()
                .ToListAsync();

            List<string> Group(IEnumerable<string?> names) => names
                // Kept as stored (not trimmed) — the report filter matches the exact name.
                .Select(n => string.IsNullOrWhiteSpace(n) ? NONE : n!)
                .Distinct()
                .OrderBy(n => n == NONE).ThenBy(n => n)
                .ToList();

            return new LeaveReportFilterOptionsVM
            {
                Departments = Group(_rows.Select(r => r.Department)),
                Locations = Group(_rows.Select(r => r.Location)),
            };
        }

        /// <summary>
        /// HR Leave Dashboard's company-wide balance grid: one row per employee for a SINGLE
        /// selected leave type, for a chosen LEAVE YEAR (yearly types; event types are lifetime).
        /// Shows how each balance was built — Opening + Allocated + Carried − Used − Deducted +
        /// Adjusted — with location / department filters, sorting on every column and totals
        /// over the whole filtered set. Everyone employed at any point of that leave year is
        /// listed (people who left during it stay visible for that year).
        /// Batched: one employee query, one ledger query, one pending query — no N+1.
        /// </summary>
        public async Task<(IEnumerable<LeaveBalanceReportRowVM> List, int TotalCount, LeaveBalanceReportTotalsVM Totals)> GetBalanceReport(
            LeaveBalanceReportFilterVM filter, QueryParameters queryParameters)
        {
            var _type = await _dbContext.LeaveTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == filter.LeaveTypeId)
                ?? throw new Exception("Leave Type not found!");

            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _year = filter.Year ?? LeaveYear.Of(_DateTime.Now(), _sm);
            var _yearFrom = LeaveYear.Start(_year, _sm);
            var _yearToExcl = LeaveYear.End(_year, _sm).AddDays(1);

            // Employed at some point of the leave year: joined before it ended, and not
            // separated before it started (no separation date known → treated as gone).
            // Gender: first letter only ("F" employees match a "Female" restriction).
            var _genderLetter = string.IsNullOrWhiteSpace(_type.GenderRestriction)
                ? null : _type.GenderRestriction.Trim().Substring(0, 1).ToUpper();

            IQueryable<MasterEmployee> _empQuery = _dbContext.MasterEmployees
                .Where(x => x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus)
                         || (x.SeparationDate != null && x.SeparationDate >= _yearFrom))
                .Where(x => x.JoinDate == null || x.JoinDate < _yearToExcl)
                .Where(x => _genderLetter == null
                         || x.Gender == null || x.Gender.Trim().ToUpper().StartsWith(_genderLetter));

            const string NONE = LeaveOpeningGridParameters.NONE_FILTER;
            if (filter.DepartmentName == NONE)
                _empQuery = _empQuery.Where(x => x.Department == null || x.Department.Description == null || x.Department.Description == "");
            else if (!string.IsNullOrWhiteSpace(filter.DepartmentName))
                _empQuery = _empQuery.Where(x => x.Department!.Description == filter.DepartmentName);
            if (filter.LocationName == NONE)
                _empQuery = _empQuery.Where(x => x.Location == null || x.Location.Name == null || x.Location.Name == "");
            else if (!string.IsNullOrWhiteSpace(filter.LocationName))
                _empQuery = _empQuery.Where(x => x.Location!.Name == filter.LocationName);

            if (queryParameters.HasQuery())
            {
                var _s = queryParameters.Search.Trim().ToUpper();
                _empQuery = _empQuery.Where(x => x.FullName!.ToUpper().Contains(_s) || x.EmpNo.ToString().Contains(_s)
                                              || (x.Department != null && x.Department.Description!.ToUpper().Contains(_s))
                                              || (x.Location != null && x.Location.Name!.ToUpper().Contains(_s)));
            }

            // Whole filtered set (a company is ~1k people): totals + sorting need every row.
            var _employees = await _empQuery
                .Select(x => new
                {
                    x.Id,
                    x.EmpNo,
                    x.FullName,
                    DepartmentName = x.Department!.Description,
                    DesignationName = x.Designation!.Description,
                    LocationName = x.Location!.Name,
                })
                .AsNoTracking()
                .ToListAsync();
            var _empIds = _employees.Select(e => e.Id).ToList();

            var _ledger = (await _dbContext.LeaveLedgers
                    .AsNoTracking()
                    .Where(x => _empIds.Contains(x.MasterEmployeeId) && x.LeaveTypeId == filter.LeaveTypeId
                             && (!_type.IsYearlyAllocation || x.Year == _year))
                    .Select(x => new { x.MasterEmployeeId, x.EntryType, x.Days })
                    .ToListAsync())
                .GroupBy(x => x.MasterEmployeeId)
                .ToDictionary(g => g.Key, g => g.ToList());

            var _pending = await _dbContext.LeaveDays
                .AsNoTracking()
                .Where(d => d.Leave!.LeaveTypeId == filter.LeaveTypeId
                         && _empIds.Contains(d.Leave.MasterEmployeeId!.Value)
                         && d.DayStatus == LeaveDayStatus.Pending
                         // Yearly type: only pending days inside the selected leave year.
                         && (!_type.IsYearlyAllocation || (d.Date >= _yearFrom && d.Date < _yearToExcl)))
                .GroupBy(d => d.Leave!.MasterEmployeeId!.Value)
                .Select(g => new { EmployeeId = g.Key, Blocked = g.Sum(x => x.DayFraction) })
                .ToDictionaryAsync(x => x.EmployeeId, x => x.Blocked);

            var _rows = _employees.Select(e =>
            {
                var _l = _ledger.TryGetValue(e.Id, out var _x) ? _x : null;
                decimal S(LeaveLedgerEntryType t) => _l == null ? 0m : _l.Where(r => r.EntryType == t).Sum(r => r.Days);
                var _sum = _l == null ? 0m : _l.Sum(r => r.Days);

                var _balance = _type.IsYearlyAllocation ? _sum
                             : _type.IsPerRequestQuota ? _type.QuotaDays
                             : _type.QuotaDays + _sum;
                var _blocked = _pending.TryGetValue(e.Id, out var b) ? b : 0m;

                return new LeaveBalanceReportRowVM
                {
                    MasterEmployeeId = e.Id,
                    EmpNo = e.EmpNo,
                    EmployeeName = e.FullName,
                    DepartmentName = e.DepartmentName,
                    DesignationName = e.DesignationName,
                    LocationName = e.LocationName,
                    LeaveTypeName = _type.Name,
                    QuotaDays = _type.QuotaDays,
                    Opening = S(LeaveLedgerEntryType.Opening),
                    Allocated = _type.IsYearlyAllocation ? S(LeaveLedgerEntryType.Allocation) : _type.QuotaDays,
                    CarriedForward = S(LeaveLedgerEntryType.CarryForward),
                    Used = -(S(LeaveLedgerEntryType.Debit) + S(LeaveLedgerEntryType.CreditBack)),
                    Deducted = -S(LeaveLedgerEntryType.AttendanceDeduction),
                    Adjusted = S(LeaveLedgerEntryType.Adjustment),
                    PendingBlocked = _blocked,
                    Balance = _balance,
                    Available = _type.IsPerRequestQuota ? _balance : _balance - _blocked
                };
            }).ToList();

            var _totals = new LeaveBalanceReportTotalsVM
            {
                Employees = _rows.Count,
                Opening = _rows.Sum(r => r.Opening),
                Allocated = _rows.Sum(r => r.Allocated),
                CarriedForward = _rows.Sum(r => r.CarriedForward),
                Used = _rows.Sum(r => r.Used),
                Deducted = _rows.Sum(r => r.Deducted),
                Adjusted = _rows.Sum(r => r.Adjusted),
                PendingBlocked = _rows.Sum(r => r.PendingBlocked),
                Balance = _rows.Sum(r => r.Balance),
                Available = _rows.Sum(r => r.Available),
            };

            // Sort on any column the grid sends (order: 1 asc, -1 desc; default name asc).
            Func<LeaveBalanceReportRowVM, object?> _key = (queryParameters.OrderBy ?? "").ToLower() switch
            {
                "empno" => r => r.EmpNo,
                "departmentname" => r => r.DepartmentName,
                "locationname" => r => r.LocationName,
                "opening" => r => r.Opening,
                "allocated" => r => r.Allocated,
                "carriedforward" => r => r.CarriedForward,
                "used" => r => r.Used,
                "deducted" => r => r.Deducted,
                "adjusted" => r => r.Adjusted,
                "pendingblocked" => r => r.PendingBlocked,
                "balance" => r => r.Balance,
                "available" => r => r.Available,
                _ => r => r.EmployeeName,
            };
            var _sorted = queryParameters.Order == -1
                ? _rows.OrderByDescending(_key).ThenBy(r => r.EmployeeName)
                : _rows.OrderBy(_key).ThenBy(r => r.EmployeeName);

            var _page = _sorted.Skip(queryParameters.Skip).Take(queryParameters.PageCount > 0 ? queryParameters.PageCount : 20).ToList();
            return (_page, _rows.Count, _totals);
        }
    }
}
