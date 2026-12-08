using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    /// <summary>
    /// Leave OPENING BALANCE (HR go-live) and manual ADJUSTMENTS.
    ///
    /// The opening is "as of" the day before the HR go-live date (Global Settings → HR Live
    /// From) and is written into the cut-off date's leave year. The ledger stays insert-only:
    ///   - entering a value writes an Opening row; changing it writes another Opening row
    ///     with the difference (14 → 12 = −2), so every change stays in the history;
    ///   - a yearly type's opening REPLACES that year's allocation — any auto Allocation /
    ///     CarryForward rows of the year are soft-deleted when the first opening lands, and
    ///     the year allocation skips employees that have one;
    ///   - once leaves / adjustments are posted against the balance it is LOCKED: later
    ///     corrections go through <see cref="Adjust"/> (+ / − with a mandatory reason).
    /// </summary>
    public partial class LeaveLedgerRepo
    {
        // Rows that mean LEAVE has been taken against the balance — the opening can't be
        // edited any more. Adjustments and attendance deductions don't lock it: they are
        // separate lines that still add up correctly whatever the opening becomes.
        private static readonly LeaveLedgerEntryType[] USAGE_ENTRY_TYPES =
            { LeaveLedgerEntryType.Debit, LeaveLedgerEntryType.CreditBack };

        private sealed class OpeningContext
        {
            public DateTime? LiveFrom;
            public DateTime Cutoff;
            public int Year;
            public int StartMonth;
            public bool AllowNegative;
            public List<(LeaveType Type, string Mode)> Types = new();
        }

        /// <summary>What a type's opening column holds (null = needs no opening).</summary>
        private static string? OpeningModeOf(LeaveType type)
        {
            if (!type.IsPaid) return null;
            if (type.IsYearlyAllocation) return LeaveOpeningMode.Left;
            if (type.OncePerEmployment) return LeaveOpeningMode.Availed;
            if (type.IsLifetimeQuota) return LeaveOpeningMode.Used;
            return null;   // per-request (Death, Maternity): fresh quota every time
        }

        private async Task<OpeningContext> LoadOpeningContext()
        {
            var _ctx = new OpeningContext
            {
                LiveFrom = await HRGoLive.GetDate(_dbContext),
                StartMonth = await LeaveYear.GetStartMonth(_dbContext),
                AllowNegative = await HRGoLive.AllowNegativeBalance(_dbContext),
            };
            _ctx.Cutoff = _ctx.LiveFrom.HasValue ? HRGoLive.Cutoff(_ctx.LiveFrom.Value) : _DateTime.Now().Date;
            _ctx.Year = LeaveYear.Of(_ctx.Cutoff, _ctx.StartMonth);

            var _types = await _dbContext.LeaveTypes.AsNoTracking()
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.IsYearlyAllocation).ThenBy(x => x.Name)
                .ToListAsync();
            _ctx.Types = _types.Select(t => (t, OpeningModeOf(t)))
                .Where(x => x.Item2 != null)
                .Select(x => (x.t, x.Item2!))
                .ToList();
            return _ctx;
        }

        // ── value <-> ledger sum ──────────────────────────────────────────────
        // Left: sum = days left.  Used: sum = −days used.  Availed: sum = −quota when availed.
        private static decimal DisplayValue(string mode, decimal openingSum)
            => mode switch
            {
                LeaveOpeningMode.Left => openingSum,
                LeaveOpeningMode.Used => -openingSum,
                _ => openingSum < 0 ? 1m : 0m,
            };

        private static decimal TargetSum(string mode, LeaveType type, decimal value)
            => mode switch
            {
                LeaveOpeningMode.Left => value,
                LeaveOpeningMode.Used => -value,
                _ => value > 0 ? -type.QuotaDays : 0m,
            };

        private static string DescribeValue(string mode, decimal value)
            => mode switch
            {
                LeaveOpeningMode.Left => $"{value:0.#} day(s) left",
                LeaveOpeningMode.Used => $"{value:0.#} day(s) used",
                _ => value > 0 ? "already availed" : "not availed",
            };

        /// <summary>"Imported" / "Manual" / "Edited" from the cell's opening rows (oldest first).</summary>
        private static string? SourceOf(IReadOnlyList<string?> remarksOldestFirst)
        {
            if (remarksOldestFirst.Count == 0) return null;
            var _anyImport = remarksOldestFirst.Any(r => r != null && r.Contains(LeaveOpeningSource.Import));
            var _last = remarksOldestFirst[^1] ?? "";
            if (_last.Contains(LeaveOpeningSource.Import)) return "Imported";
            return _anyImport ? "Edited" : "Manual";
        }

        private static bool InPool(LeaveType type, int rowYear, int openingYear)
            => !type.IsYearlyAllocation || rowYear == openingYear;

        // ═════════════════════════════ Grid ═════════════════════════════

        public async Task<LeaveOpeningGridVM> GetOpeningGrid(LeaveOpeningGridParameters p)
        {
            var _ctx = await LoadOpeningContext();
            var _vm = new LeaveOpeningGridVM
            {
                LiveFrom = _ctx.LiveFrom,
                Cutoff = _ctx.LiveFrom.HasValue ? _ctx.Cutoff : null,
                Year = _ctx.LiveFrom.HasValue ? _ctx.Year : null,
                YearLabel = _ctx.LiveFrom.HasValue ? LeaveYear.Label(_ctx.Year, _ctx.StartMonth) : null,
                AllowNegative = _ctx.AllowNegative,
                Types = _ctx.Types.Select(x => new LeaveOpeningTypeColumnVM
                {
                    LeaveTypeId = x.Type.Id,
                    Name = x.Type.Name,
                    Mode = x.Mode,
                    QuotaDays = x.Type.QuotaDays,
                    MaxSensible = x.Mode == LeaveOpeningMode.Left
                        ? (x.Type.AllowCarryForward
                            ? (x.Type.MaxCarryForwardDays.HasValue ? x.Type.QuotaDays + x.Type.MaxCarryForwardDays.Value : null)
                            : x.Type.QuotaDays)
                        : null,
                    GenderRestriction = x.Type.GenderRestriction,
                }).ToList(),
            };

            // No go-live date → nothing to enter against yet; the screen asks to set it.
            if (!_ctx.LiveFrom.HasValue || _ctx.Types.Count == 0)
                return _vm;

            var _cutoff = _ctx.Cutoff;
            var _eligible = _dbContext.MasterEmployees.AsNoTracking()
                .Where(x => (x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus))
                         && (x.JoinDate == null || x.JoinDate.Value.Date <= _cutoff));

            var _typeIds = _ctx.Types.Select(x => x.Type.Id).ToList();
            var _typeById = _ctx.Types.ToDictionary(x => x.Type.Id, x => x.Type);

            var _eligibleIds = await _eligible.Select(x => x.Id).ToListAsync();
            var _eligibleSet = _eligibleIds.ToHashSet();

            // Every opening row of these types (a few per employee at most).
            var _openingRows = (await _dbContext.LeaveLedgers.AsNoTracking()
                    .Where(x => x.EntryType == LeaveLedgerEntryType.Opening && _typeIds.Contains(x.LeaveTypeId))
                    .Select(x => new { x.Id, x.MasterEmployeeId, x.LeaveTypeId, x.Year, x.Days, x.Remarks, x.CreatedBy, x.CreationDate })
                    .ToListAsync())
                .Where(x => _eligibleSet.Contains(x.MasterEmployeeId) && InPool(_typeById[x.LeaveTypeId], x.Year, _ctx.Year))
                .ToList();

            var _usage = (await _dbContext.LeaveLedgers.AsNoTracking()
                    .Where(x => USAGE_ENTRY_TYPES.Contains(x.EntryType) && _typeIds.Contains(x.LeaveTypeId))
                    .Select(x => new { x.MasterEmployeeId, x.LeaveTypeId, x.Year })
                    .Distinct()
                    .ToListAsync())
                .Where(x => InPool(_typeById[x.LeaveTypeId], x.Year, _ctx.Year))
                .Select(x => (x.MasterEmployeeId, x.LeaveTypeId))
                .ToHashSet();

            var _enteredIds = _openingRows.Select(x => x.MasterEmployeeId).ToHashSet();
            var _lockedIds = _usage.Select(x => x.MasterEmployeeId).Where(_eligibleSet.Contains).ToHashSet();

            _vm.IsLive = HRGoLive.IsLive(_ctx.LiveFrom);
            _vm.CanClear = !_vm.IsLive && _openingRows.Count > 0
                        && !_openingRows.Any(o => _usage.Contains((o.MasterEmployeeId, o.LeaveTypeId)));

            _vm.AllCount = _eligibleIds.Count;
            _vm.EnteredCount = _enteredIds.Count;
            _vm.NotEnteredCount = _eligibleIds.Count - _enteredIds.Count;
            _vm.LockedCount = _lockedIds.Count;

            var _query = _eligible;
            if (!string.IsNullOrWhiteSpace(p.Search))
            {
                var _s = p.Search.Trim().ToUpper();
                // Same fields as the screen's search box: name, emp #, department, location.
                _query = _query.Where(x => x.FullName!.ToUpper().Contains(_s) || x.EmpNo.ToString().Contains(_s)
                                        || (x.Department != null && x.Department.Description!.ToUpper().Contains(_s))
                                        || (x.Location != null && x.Location.Name!.ToUpper().Contains(_s)));
            }
            if (!string.IsNullOrWhiteSpace(p.DepartmentCode))
                _query = _query.Where(x => x.DepartmentCode == p.DepartmentCode);
            if (p.LocationId.HasValue)
                _query = _query.Where(x => x.LocationId == p.LocationId);

            // Same department / location picks as the screen's drop-downs (by shown name).
            if (p.DepartmentName == LeaveOpeningGridParameters.NONE_FILTER)
                _query = _query.Where(x => x.Department == null || x.Department.Description == null || x.Department.Description == "");
            else if (!string.IsNullOrWhiteSpace(p.DepartmentName))
                _query = _query.Where(x => x.Department!.Description == p.DepartmentName);

            if (p.LocationName == LeaveOpeningGridParameters.NONE_FILTER)
                _query = _query.Where(x => x.Location == null || x.Location.Name == null || x.Location.Name == "");
            else if (!string.IsNullOrWhiteSpace(p.LocationName))
                _query = _query.Where(x => x.Location!.Name == p.LocationName);

            switch ((p.Filter ?? "ALL").ToUpper())
            {
                case "ENTERED":
                    var _e = _enteredIds.ToList();
                    _query = _query.Where(x => _e.Contains(x.Id));
                    break;
                case "NOTENTERED":
                    var _ne = _enteredIds.ToList();
                    _query = _query.Where(x => !_ne.Contains(x.Id));
                    break;
                case "LOCKED":
                    var _l = _lockedIds.ToList();
                    _query = _query.Where(x => _l.Contains(x.Id));
                    break;
            }

            _vm.TotalCount = await _query.CountAsync();

            var _page = await _query
                .OrderBy(x => x.EmpNo)
                .Skip(p.Skip)
                .Take(p.PageCount > 0 ? p.PageCount : 50)
                .Select(x => new
                {
                    x.Id, x.EmpNo, x.FullName, x.JoinDate, x.Gender,
                    DepartmentName = x.Department!.Description,
                    LocationName = x.Location!.Name,
                })
                .ToListAsync();

            var _openingByCell = _openingRows
                .GroupBy(x => (x.MasterEmployeeId, x.LeaveTypeId))
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.Id).ToList());

            foreach (var e in _page)
            {
                var _row = new LeaveOpeningRowVM
                {
                    MasterEmployeeId = e.Id,
                    EmpNo = e.EmpNo,
                    EmployeeName = e.FullName,
                    DepartmentName = e.DepartmentName,
                    LocationName = e.LocationName,
                    JoinDate = e.JoinDate,
                };

                foreach (var (type, mode) in _ctx.Types)
                {
                    var _cell = new LeaveOpeningCellVM
                    {
                        LeaveTypeId = type.Id,
                        NotApplicable = !type.AllowsGender(e.Gender),
                        Locked = _usage.Contains((e.Id, type.Id)),
                    };
                    if (_openingByCell.TryGetValue((e.Id, type.Id), out var _rows) && _rows.Count > 0)
                    {
                        _cell.Value = DisplayValue(mode, _rows.Sum(x => x.Days));
                        _cell.Source = SourceOf(_rows.Select(x => x.Remarks).ToList());
                        _cell.UpdatedBy = _rows[^1].CreatedBy;
                        _cell.UpdatedAt = _rows[^1].CreationDate;
                    }
                    _row.Cells.Add(_cell);
                }
                _vm.Rows.Add(_row);
            }

            return _vm;
        }

        // ═════════════════════════════ Save / preview ═════════════════════════════

        /// <summary>
        /// Validates and (unless DryRun) saves opening cells — used by the grid's inline edit
        /// and by the Excel import (DryRun = preview). Rows with errors are skipped, the rest
        /// are saved together in one SaveChanges.
        /// </summary>
        public async Task<LeaveOpeningSaveResultVM> SaveOpenings(LeaveOpeningSaveVM vm)
        {
            var _ctx = await LoadOpeningContext();
            if (!_ctx.LiveFrom.HasValue)
                throw new Exception("Set 'HR Live From' in Global Settings first — the opening balance is as of the day before it.");

            var _source = vm.Source == LeaveOpeningSource.Import ? LeaveOpeningSource.Import : LeaveOpeningSource.Manual;
            var _result = new LeaveOpeningSaveResultVM();
            var _entries = vm.Entries ?? new List<LeaveOpeningEntryVM>();
            if (_entries.Count == 0)
                return _result;

            // ── Employees (by Id from the grid, by EmpNo from Excel) ──
            var _ids = _entries.Where(x => x.MasterEmployeeId.HasValue).Select(x => x.MasterEmployeeId!.Value).Distinct().ToList();
            var _empNos = _entries.Where(x => !x.MasterEmployeeId.HasValue && x.EmpNo.HasValue).Select(x => x.EmpNo!.Value).Distinct().ToList();
            var _employees = await _dbContext.MasterEmployees.AsNoTracking()
                .Where(x => _ids.Contains(x.Id) || _empNos.Contains(x.EmpNo))
                .Select(x => new { x.Id, x.EmpNo, x.FullName, x.JoinDate, x.Gender, x.ApplicationStatus })
                .ToListAsync();
            var _byId = _employees.ToDictionary(x => x.Id);
            var _byEmpNo = _employees.GroupBy(x => x.EmpNo).ToDictionary(g => g.Key, g => g.First());

            var _typeById = _ctx.Types.ToDictionary(x => x.Type.Id);
            var _allTypeNames = await _dbContext.LeaveTypes.AsNoTracking().ToDictionaryAsync(x => x.Id, x => x.Name);
            var _empIds = _employees.Select(x => x.Id).ToList();
            var _typeIds = _ctx.Types.Select(x => x.Type.Id).ToList();

            var _ledger = await _dbContext.LeaveLedgers.AsNoTracking()
                .Where(x => _empIds.Contains(x.MasterEmployeeId) && _typeIds.Contains(x.LeaveTypeId)
                         && (x.EntryType == LeaveLedgerEntryType.Opening || USAGE_ENTRY_TYPES.Contains(x.EntryType)))
                .Select(x => new { x.MasterEmployeeId, x.LeaveTypeId, x.Year, x.EntryType, x.Days })
                .ToListAsync();

            // Next leave year already allocated? Then its carry forward was worked out without
            // this opening — HR must run that year's allocation again (it recalculates).
            var _nextYear = _ctx.Year + 1;
            var _nextAllocated = (await _dbContext.LeaveLedgers.AsNoTracking()
                    .Where(x => _empIds.Contains(x.MasterEmployeeId) && _typeIds.Contains(x.LeaveTypeId)
                             && x.Year == _nextYear && x.EntryType == LeaveLedgerEntryType.Allocation)
                    .Select(x => new { x.MasterEmployeeId, x.LeaveTypeId })
                    .ToListAsync())
                .Select(x => (x.MasterEmployeeId, x.LeaveTypeId)).ToHashSet();

            // Same employee + type twice in one batch (Excel) — ambiguous, both rejected.
            var _dupKeys = _entries
                .Select(x => (Emp: x.MasterEmployeeId ?? (x.EmpNo.HasValue && _byEmpNo.TryGetValue(x.EmpNo.Value, out var _d) ? _d.Id : (int?)null), x.LeaveTypeId))
                .Where(x => x.Emp.HasValue)
                .GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).ToHashSet();

            var _now = DateTime.UtcNow;
            var _toWrite = new List<LeaveLedger>();
            var _replaceAllocationFor = new List<(int Emp, int Type)>();

            foreach (var entry in _entries)
            {
                var _row = new LeaveOpeningEntryResultVM
                {
                    RowNo = entry.RowNo,
                    MasterEmployeeId = entry.MasterEmployeeId,
                    EmpNo = entry.EmpNo,
                    LeaveTypeId = entry.LeaveTypeId,
                    LeaveTypeName = _allTypeNames.TryGetValue(entry.LeaveTypeId, out var _tn) ? _tn : null,
                    NewValue = entry.Value,
                };
                _result.Rows.Add(_row);

                var _emp = entry.MasterEmployeeId.HasValue
                    ? (_byId.TryGetValue(entry.MasterEmployeeId.Value, out var _a) ? _a : null)
                    : (entry.EmpNo.HasValue && _byEmpNo.TryGetValue(entry.EmpNo.Value, out var _b) ? _b : null);

                if (_emp == null)
                {
                    _row.Errors.Add($"Employee {(entry.EmpNo.HasValue ? "# " + entry.EmpNo : "")} not found.".Replace("  ", " "));
                    _row.Result = "Error";
                    continue;
                }
                _row.MasterEmployeeId = _emp.Id;
                _row.EmpNo = _emp.EmpNo;
                _row.EmployeeName = _emp.FullName;

                if (!_typeById.TryGetValue(entry.LeaveTypeId, out var _t))
                {
                    _row.Errors.Add($"'{_row.LeaveTypeName ?? "This leave type"}' doesn't take an opening balance (it gets a fresh quota per request, or is unpaid / inactive).");
                    _row.Result = "Error";
                    continue;
                }
                var (type, mode) = _t;

                if (_dupKeys.Contains((_emp.Id, type.Id)))
                    _row.Errors.Add($"{type.Name} for employee # {_emp.EmpNo} appears more than once.");
                if (_emp.ApplicationStatus != null && EmployeeStatus.Separated.Contains(_emp.ApplicationStatus))
                    _row.Errors.Add("Employee has left the company.");
                if (_emp.JoinDate.HasValue && _emp.JoinDate.Value.Date > _ctx.Cutoff)
                    _row.Errors.Add($"Joined after {_ctx.Cutoff:dd MMM yyyy} — the normal joining allocation applies, no opening needed.");

                if (!entry.Value.HasValue)
                {
                    _row.Errors.Add("Value is required.");
                    _row.Result = "Error";
                    continue;
                }
                var _v = entry.Value.Value;

                if (_v * 2 != Math.Floor(_v * 2))
                    _row.Errors.Add("Use whole or half days (e.g. 3 or 3.5).");

                if (!type.AllowsGender(_emp.Gender) && _v != 0)
                    _row.Errors.Add($"{type.Name} doesn't apply to this employee ({type.GenderRestriction} only).");

                switch (mode)
                {
                    case LeaveOpeningMode.Left:
                        if (_v < 0 && !_ctx.AllowNegative)
                            _row.Errors.Add("Negative balance isn't allowed — switch on 'Allow Negative Leave Balance' in Global Settings.");
                        else if (_v < 0)
                            _row.Warnings.Add($"Negative balance ({_v:0.#}) — leave taken in advance.");
                        var _max = type.AllowCarryForward
                            ? (type.MaxCarryForwardDays.HasValue ? type.QuotaDays + type.MaxCarryForwardDays.Value : (decimal?)null)
                            : type.QuotaDays;
                        // The leave type's own ceiling is a hard limit — an opening can't start above it.
                        if (_max.HasValue && _v > _max.Value)
                            _row.Errors.Add($"{type.Name} allows at most {_max:0.#} days{(type.AllowCarryForward ? " (yearly quota + carry-forward cap)" : "")} — {_v:0.#} is too many.");
                        break;

                    case LeaveOpeningMode.Used:
                        if (_v < 0)
                            _row.Errors.Add("Days used can't be negative.");
                        else if (_v > type.QuotaDays && !_ctx.AllowNegative)
                            _row.Errors.Add($"More than the {type.QuotaDays:0.#}-day quota — switch on 'Allow Negative Leave Balance' in Global Settings to allow it.");
                        else if (_v > type.QuotaDays)
                            _row.Warnings.Add($"More than the {type.QuotaDays:0.#}-day quota — balance goes negative.");
                        break;

                    case LeaveOpeningMode.Availed:
                        if (_v != 0 && _v != 1)
                            _row.Errors.Add("Use 1 (already availed) or 0 (not availed).");
                        break;
                }

                // ── Current state of this cell ──
                var _cellRows = _ledger.Where(x => x.MasterEmployeeId == _emp.Id && x.LeaveTypeId == type.Id
                                               && InPool(type, x.Year, _ctx.Year)).ToList();
                var _openings = _cellRows.Where(x => x.EntryType == LeaveLedgerEntryType.Opening).ToList();
                var _hasOpening = _openings.Count > 0;
                var _currentSum = _openings.Sum(x => x.Days);
                _row.OldValue = _hasOpening ? DisplayValue(mode, _currentSum) : null;

                var _target = TargetSum(mode, type, _v);
                var _delta = _target - _currentSum;
                var _locked = _cellRows.Any(x => USAGE_ENTRY_TYPES.Contains(x.EntryType));

                if (_locked && (_delta != 0 || !_hasOpening))
                    _row.Errors.Add("Leave is already posted against this balance — use Adjust instead.");

                if (_row.Errors.Count > 0)
                {
                    _row.Result = "Error";
                    continue;
                }

                _row.Result = !_hasOpening ? "New" : _delta != 0 ? "Changed" : "Unchanged";
                if (_row.Result == "Unchanged")
                    continue;

                if (mode == LeaveOpeningMode.Left && type.AllowCarryForward && _nextAllocated.Contains((_emp.Id, type.Id)))
                    _row.Warnings.Add($"The {LeaveYear.Label(_nextYear, _ctx.StartMonth)} allocation already ran — run Year Allocation for " +
                                      $"{LeaveYear.Label(_nextYear, _ctx.StartMonth)} again so the carry forward includes this balance.");

                _toWrite.Add(new LeaveLedger
                {
                    MasterEmployeeId = _emp.Id,
                    LeaveTypeId = type.Id,
                    Year = _ctx.Year,
                    EntryType = LeaveLedgerEntryType.Opening,
                    Days = _delta,
                    Remarks = !_hasOpening
                        ? $"Opening balance as of {_ctx.Cutoff:dd MMM yyyy} — {DescribeValue(mode, _v)} ({_source})"
                        : $"Opening corrected {DescribeValue(mode, _row.OldValue!.Value)} → {DescribeValue(mode, _v)} ({_source})",
                    CreationDate = _now,
                    CreatedBy = vm.UserName,
                });

                // First opening of a yearly type replaces that year's auto allocation.
                if (!_hasOpening && type.IsYearlyAllocation)
                    _replaceAllocationFor.Add((_emp.Id, type.Id));
            }

            _result.NewCount = _result.Rows.Count(x => x.Result == "New");
            _result.ChangedCount = _result.Rows.Count(x => x.Result == "Changed");
            _result.UnchangedCount = _result.Rows.Count(x => x.Result == "Unchanged");
            _result.ErrorCount = _result.Rows.Count(x => x.Result == "Error");
            _result.WarningCount = _result.Rows.Count(x => x.Result != "Error" && x.Warnings.Count > 0);

            if (vm.DryRun || _toWrite.Count == 0)
                return _result;

            if (_replaceAllocationFor.Count > 0)
            {
                var _repEmp = _replaceAllocationFor.Select(x => x.Emp).Distinct().ToList();
                var _repSet = _replaceAllocationFor.ToHashSet();
                var _autoRows = (await _dbContext.LeaveLedgers
                        .Where(x => _repEmp.Contains(x.MasterEmployeeId) && x.Year == _ctx.Year
                                 && (x.EntryType == LeaveLedgerEntryType.Allocation || x.EntryType == LeaveLedgerEntryType.CarryForward))
                        .ToListAsync())
                    .Where(x => _repSet.Contains((x.MasterEmployeeId, x.LeaveTypeId)))
                    .ToList();
                foreach (var r in _autoRows)
                {
                    r.Status = (int)Status.Deleted;
                    r.ModificationDate = _now;
                    r.ModifiedBy = vm.UserName;
                    r.Remarks = $"{r.Remarks}{HRGoLive.REPLACED_MARKER}{_ctx.Cutoff:dd MMM yyyy}";
                }
            }

            await _dbContext.LeaveLedgers.AddRangeAsync(_toWrite);
            await _dbContext.SaveChangesAsync();
            _result.Saved = true;
            return _result;
        }

        // ═════════════════════════════ Clear (before go-live) ═════════════════════════════

        /// <summary>
        /// Removes EVERY opening balance (test runs, a wrong import…) — only before HR goes
        /// live and only while no leave / adjustment is posted against any of them. Opening
        /// rows are soft-deleted (kept for audit) and the auto allocations they replaced come
        /// back, so the ledger is exactly as before the first opening. Returns rows removed.
        /// </summary>
        public async Task<int> ClearOpenings(string? userName)
        {
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            if (HRGoLive.IsLive(_liveFrom))
                throw new Exception($"HR is live since {_liveFrom:dd MMM yyyy} — opening balances can't be cleared any more. Correct them with Adjust.");

            var _used = await HRGoLive.UsedOpeningCount(_dbContext);
            if (_used > 0)
                throw new Exception($"Leave is already posted against {_used} opening balance(s) — they can't be cleared.");

            var _now = DateTime.UtcNow;
            // Pre-go-live adjustments are test data too (Adjust is only open after go-live now,
            // but older test rows may exist) — they go with the openings.
            var _openings = await _dbContext.LeaveLedgers
                .Where(x => x.EntryType == LeaveLedgerEntryType.Opening || x.EntryType == LeaveLedgerEntryType.Adjustment)
                .ToListAsync();
            if (_openings.Count == 0)
                return 0;

            foreach (var r in _openings)
            {
                r.Status = (int)Status.Deleted;
                r.ModificationDate = _now;
                r.ModifiedBy = userName;
                r.Remarks = $"{r.Remarks} — cleared before go-live";
            }

            // Bring back the allocations the openings had replaced.
            var _replaced = await _dbContext.LeaveLedgers.IgnoreQueryFilters()
                .Where(x => x.Status == (int)Status.Deleted
                         && (x.EntryType == LeaveLedgerEntryType.Allocation || x.EntryType == LeaveLedgerEntryType.CarryForward)
                         && x.Remarks != null && x.Remarks.Contains(HRGoLive.REPLACED_MARKER))
                .ToListAsync();
            foreach (var r in _replaced)
            {
                r.Status = (int)Status.Active;
                r.ModificationDate = _now;
                r.ModifiedBy = userName;
                r.Remarks = r.Remarks!.Substring(0, r.Remarks.IndexOf(HRGoLive.REPLACED_MARKER, StringComparison.Ordinal));
            }

            await _dbContext.SaveChangesAsync();
            return _openings.Count;
        }

        // ═════════════════════════════ Adjust ═════════════════════════════

        /// <summary>HR correction (+ / − days) with a mandatory reason — always a new row.</summary>
        public async Task<LeaveLedger> Adjust(LeaveAdjustVM vm)
        {
            if (string.IsNullOrWhiteSpace(vm.Reason))
                throw new Exception("Reason is required for an adjustment.");
            if (vm.Days == 0)
                throw new Exception("Enter the days to add (+) or remove (−).");
            if (vm.Days * 2 != Math.Floor(vm.Days * 2))
                throw new Exception("Use whole or half days (e.g. 2 or −1.5).");

            // Before go-live the opening itself is still editable — fix it there instead of
            // stacking an adjustment on top (that would hide the real opening figure).
            var _liveFrom = await HRGoLive.GetDate(_dbContext);
            if (_liveFrom.HasValue && !HRGoLive.IsLive(_liveFrom))
                throw new Exception($"HR goes live on {_liveFrom:dd MMM yyyy} — before that, change the opening balance directly. Adjust is for corrections after go-live.");

            var _type = await _dbContext.LeaveTypes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == vm.LeaveTypeId)
                ?? throw new Exception("Leave Type not found!");
            if (_type.IsPerRequestQuota || !_type.IsPaid)
                throw new Exception($"'{_type.Name}' has no running balance (fresh quota per request / unpaid) — nothing to adjust.");

            var _emp = await _dbContext.MasterEmployees.AsNoTracking()
                .Where(x => x.Id == vm.MasterEmployeeId)
                .Select(x => new { x.Id, x.Gender })
                .FirstOrDefaultAsync()
                ?? throw new Exception("Employee not found!");
            if (!_type.AllowsGender(_emp.Gender))
                throw new Exception($"'{_type.Name}' doesn't apply to this employee.");

            var _sm = await LeaveYear.GetStartMonth(_dbContext);
            var _year = LeaveYear.Of(_DateTime.Now(), _sm);

            if (!await HRGoLive.AllowNegativeBalance(_dbContext))
            {
                var _sum = await _dbContext.LeaveLedgers.AsNoTracking()
                    .Where(x => x.MasterEmployeeId == vm.MasterEmployeeId && x.LeaveTypeId == _type.Id
                             && (!_type.IsYearlyAllocation || x.Year == _year))
                    .SumAsync(x => (decimal?)x.Days) ?? 0m;
                var _after = (_type.IsYearlyAllocation ? _sum : _type.QuotaDays + _sum) + vm.Days;
                if (_after < 0)
                    throw new Exception($"This would take the {_type.Name} balance to {_after:0.#} — negative balance isn't allowed (Global Settings → Allow Negative Leave Balance).");
            }

            var _row = new LeaveLedger
            {
                MasterEmployeeId = vm.MasterEmployeeId,
                LeaveTypeId = _type.Id,
                Year = _year,
                EntryType = LeaveLedgerEntryType.Adjustment,
                Days = vm.Days,
                Remarks = $"Adjustment {(vm.Days > 0 ? "+" : "")}{vm.Days:0.#} day(s): {vm.Reason!.Trim()}",
                CreationDate = DateTime.UtcNow,
                CreatedBy = vm.UserName,
            };
            await _dbContext.LeaveLedgers.AddAsync(_row);
            await _dbContext.SaveChangesAsync();
            return _row;
        }

        // ═════════════════════════════ History ═════════════════════════════

        /// <summary>Every opening / adjustment row of one employee, newest first.</summary>
        public async Task<List<LeaveOpeningHistoryVM>> GetOpeningHistory(int masterEmployeeId)
        {
            var _rows = await _dbContext.LeaveLedgers.AsNoTracking()
                .Where(x => x.MasterEmployeeId == masterEmployeeId
                         && (x.EntryType == LeaveLedgerEntryType.Opening || x.EntryType == LeaveLedgerEntryType.Adjustment))
                .OrderByDescending(x => x.Id)
                .Select(x => new { x.Id, TypeName = x.LeaveType!.Name, x.EntryType, x.Days, x.Remarks, x.CreatedBy, x.CreationDate })
                .ToListAsync();

            return _rows.Select(x => new LeaveOpeningHistoryVM
            {
                Id = x.Id,
                LeaveTypeName = x.TypeName,
                EntryType = x.EntryType.ToString(),
                Days = x.Days,
                Remarks = x.Remarks,
                CreatedBy = x.CreatedBy,
                CreationDate = x.CreationDate,
            }).ToList();
        }
    }
}
