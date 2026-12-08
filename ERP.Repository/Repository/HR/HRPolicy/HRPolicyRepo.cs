using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Text.Json;
using HRPolicyEntity = ERP.Repository.Model.Domain.HR.HRPolicy;

namespace ERP.Repository
{
    public class HRPolicyRepo : IHRPolicyRepo
    {
        private readonly DbContext _dbContext;

        public HRPolicyRepo(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        /// <summary>
        /// Blocks any policy setting that would make attendance or deductions come out wrong.
        /// Every message names the field as the form shows it, says what is wrong in plain words
        /// and what to change — HR reads these, not developers.
        /// </summary>
        private static void ValidateRuleRows(HRPolicyEntity entity)
        {
            var bands = (entity.LateBands ?? new List<HRPolicyLateBand>())
                .OrderBy(b => b.FromMinutes).ToList();
            var rules = entity.DeductionRules ?? new List<HRPolicyDeductionRule>();
            // Every problem is collected and shown together, so HR fixes them in one go.
            var _errors = new List<string>();

            // ---- Shift (only when attendance is tracked) ----
            if (entity.AttendanceRequired)
            {
                if (!entity.ShiftStartTime.HasValue || !entity.ShiftEndTime.HasValue)
                    _errors.Add("Please enter both Shift Start and Shift End. Attendance is required for this policy, so the shift times are needed to work out late arrivals and early leaves.");
                else if (entity.ShiftStartTime == entity.ShiftEndTime)
                    _errors.Add("Shift Start and Shift End are the same time. Please enter the time the shift ends.");
                else
                {
                    // A night shift (ends after midnight, e.g. 9:00 PM to 9:00 AM) is allowed.
                    var _start = entity.ShiftStartTime!.Value;
                    var _end = entity.ShiftEndTime!.Value;
                    var _shift = _end > _start ? _end - _start : _end + TimeSpan.FromDays(1) - _start;
                    var _shiftText = HoursText(_shift);

                    if (entity.LateGraceMinutes >= _shift.TotalMinutes)
                        _errors.Add($"Late Arrival Grace ({entity.LateGraceMinutes} min) is as long as the whole shift ({_shiftText}). Please enter a smaller grace.");
                    if (entity.EarlyLeaveGraceMinutes >= _shift.TotalMinutes)
                        _errors.Add($"Early Out Grace ({entity.EarlyLeaveGraceMinutes} min) is as long as the whole shift ({_shiftText}). Please enter a smaller grace.");
                }

                // ---- Late Classification Bands ----
                if (bands.Count == 0)
                    _errors.Add("Please add at least one Late Classification Band. Without it, late arrivals are never counted.");
            }

            foreach (var band in bands)
                if (band.ToMinutes != null && band.ToMinutes < band.FromMinutes)
                    _errors.Add($"Late Classification Band {band.FromMinutes} to {band.ToMinutes} min is the wrong way round. \"To\" must be bigger than \"From\".");

            for (int i = 1; i < bands.Count; i++)
            {
                var prev = bands[i - 1];
                if (prev.ToMinutes == null || bands[i].FromMinutes <= prev.ToMinutes)
                {
                    _errors.Add($"Two Late Classification Bands cover the same minutes (around {bands[i].FromMinutes} min). Each minute may belong to one band only.");
                    break;
                }
            }

            if (entity.AttendanceRequired && bands.Count > 0 && bands[^1].ToMinutes != null)
                _errors.Add($"The last Late Classification Band ends at {bands[^1].ToMinutes} min, so anyone later than that is counted as on time. Please leave \"To\" empty on the last band (no upper limit).");

            // Arriving later can never count lighter than arriving less late.
            for (int i = 1; i < bands.Count; i++)
            {
                if (OutcomeWeight(bands[i].Result) < OutcomeWeight(bands[i - 1].Result))
                {
                    _errors.Add($"Late Classification Bands get lighter as lateness grows: {BandText(bands[i - 1])} counts as {OutcomeText(bands[i - 1].Result)}, but {BandText(bands[i])} counts only as {OutcomeText(bands[i].Result)}. A later arrival must count the same or worse.");
                    break;
                }
            }

            // ---- Minimum Working Hours ----
            if (entity.MinimumWorkingHours.HasValue)
            {
                var _min = entity.MinimumWorkingHours.Value;
                if (_min <= 0)
                    _errors.Add("Minimum Hours must be more than 0. Leave it empty if you don't want a minimum.");
                else if (entity.MinimumWorkingHoursOutcome == AttendanceEventOutcome.Ignore)
                    _errors.Add($"Minimum Hours is set to {_min:0.##} h, but \"If Not Met, Counts As\" is Ignore, so it has no effect. Please choose what a short day counts as, or clear Minimum Hours.");
                else if (entity.AttendanceRequired && entity.ShiftStartTime.HasValue && entity.ShiftEndTime.HasValue
                         && entity.ShiftStartTime != entity.ShiftEndTime)
                {
                    var _start = entity.ShiftStartTime.Value;
                    var _end = entity.ShiftEndTime.Value;
                    var _shift = _end > _start ? _end - _start : _end + TimeSpan.FromDays(1) - _start;
                    // The shortest day someone can work while staying inside BOTH graces.
                    var _withinGrace = _shift - TimeSpan.FromMinutes(entity.LateGraceMinutes + entity.EarlyLeaveGraceMinutes);
                    if ((double)_min > _withinGrace.TotalHours)
                        _errors.Add($"Minimum Hours ({_min:0.##} h) is more than an employee works when they stay within the grace: {HoursText(_shift)} shift minus {entity.LateGraceMinutes} min late grace and {entity.EarlyLeaveGraceMinutes} min early-out grace = {HoursText(_withinGrace)}. They would be marked {OutcomeText(entity.MinimumWorkingHoursOutcome)} even though the policy allows it. Please set Minimum Hours to {HoursText(_withinGrace)} or less.");
                }
            }

            // ---- Deduction Rules ----
            if (entity.AttendanceRequired && rules.Count == 0)
                _errors.Add("Please add at least one Deduction Rule. Without it, late arrivals, half days and early leaves never deduct anything.");

            foreach (var rule in rules)
            {
                var _counter = CounterLabel(rule.CounterType);
                if (rule.TriggerCount < 1)
                    _errors.Add($"Deduction Rule for {_counter}: N must be 1 or more.");
                if (rule.DeductionDays <= 0)
                    _errors.Add($"Deduction Rule for {_counter}: Deduct (Days) must be more than 0.");
                if (rule.FreeAllowance < 0)
                    _errors.Add($"Deduction Rule for {_counter}: Free cannot be below 0.");
                if (rule.DeductionSource == DeductionSource.None)
                    _errors.Add($"Deduction Rule for {_counter}: please choose where the days are deducted From.");
            }

            // Same counter + same window: two "Every N" rules, or two "At count" rules firing at the
            // same count, charge the same occurrences twice (e.g. three Late rows = 3x deduction).
            // Different "At count" points on one counter stay allowed — that is how tiers are built.
            foreach (var _group in rules.GroupBy(r => new { r.CounterType, r.Period }))
            {
                var _counter = CounterLabel(_group.Key.CounterType);
                var _window = _group.Key.Period == CounterPeriod.LeaveYear ? "Per Leave Year" : "Per Month";

                if (_group.Count(r => r.TriggerMode == DeductionTriggerMode.EveryN) > 1)
                    _errors.Add($"There is more than one \"Every N\" Deduction Rule for {_counter} ({_window}), so the same {_counter.ToLower()} would be deducted twice. Please keep one, or change the Counter on the extra rule (for example to Half Days or Early Leaves).");

                var _sameFirePoint = _group.Where(r => r.TriggerMode == DeductionTriggerMode.AtCount)
                    .GroupBy(r => r.FreeAllowance + r.TriggerCount)
                    .FirstOrDefault(g => g.Count() > 1);
                if (_sameFirePoint != null)
                    _errors.Add($"Two \"At count\" Deduction Rules for {_counter} ({_window}) both fire at number {_sameFirePoint.Key}, so that one would be deducted twice. Please remove one or change its N.");
            }

            // ---- Weekly offs ----
            var offs = entity.WeeklyOffs ?? new List<HRPolicyWeeklyOff>();
            if (offs.GroupBy(o => new { o.DayOfWeek, o.WeekPattern }).Any(g => g.Count() > 1))
                _errors.Add("The same weekly off day is added twice (same day and same weeks). Please remove the extra row.");

            foreach (var off in offs)
            {
                // A full-day off has no end time (a row switched back to Full Day may still carry one).
                if (off.OffType != WeeklyOffType.HalfDay)
                {
                    off.HalfDayEndTime = null;
                    continue;
                }

                if (off.HalfDayEndTime.HasValue && entity.AttendanceRequired)
                {
                    var _problem = HalfDayEndProblem(off.DayOfWeek, off.HalfDayEndTime.Value, entity.ShiftStartTime, entity.ShiftEndTime);
                    if (_problem != null)
                        _errors.Add(_problem);
                }
            }

            if (_errors.Count == 1)
                throw new Exception(_errors[0]);
            if (_errors.Count > 1)
                throw new Exception($"Please fix these {_errors.Count} things before saving:" + Environment.NewLine
                    + string.Join(Environment.NewLine, _errors.Select((e, i) => $"{i + 1}. {e}")));
        }

        // Why a half-day end time can't be used with this shift (null = it can).
        private static string? HalfDayEndProblem(int dayOfWeek, TimeSpan end, TimeSpan? shiftStart, TimeSpan? shiftEnd)
        {
            var _day = (System.DayOfWeek)dayOfWeek;
            if (!shiftStart.HasValue || !shiftEnd.HasValue)
                return $"{_day} half day ends at {ClockText(end)}, but there is no shift to compare it with. Please enter Shift Start and Shift End, or clear the time.";
            if (!HRPolicyCalendar.IsInsideShift(shiftStart.Value, shiftEnd.Value, end))
                return $"{_day} half day ends at {ClockText(end)}, which is outside the shift ({ClockText(shiftStart.Value)} to {ClockText(shiftEnd.Value)}). Please pick a time inside the shift, or clear it to end at the middle of the shift.";
            return null;
        }

        // 16:00 → "4:00 PM".
        private static string ClockText(TimeSpan t) => new DateTime(1, 1, 1).Add(t).ToString("h:mm tt");

        // How heavy an arrival outcome is — bands must never get lighter as lateness grows.
        private static int OutcomeWeight(AttendanceEventOutcome o) => o switch
        {
            AttendanceEventOutcome.CountAsLate => 1,
            AttendanceEventOutcome.CountAsHalfDay => 2,
            AttendanceEventOutcome.CountAsAbsent => 3,
            _ => 0   // Ignore / Short Leave: the day stays Present
        };

        // Same wording as the policy form's dropdowns.
        private static string OutcomeText(AttendanceEventOutcome o) => o switch
        {
            AttendanceEventOutcome.CountAsLate => "Late",
            AttendanceEventOutcome.CountAsHalfDay => "Half Day",
            AttendanceEventOutcome.CountAsAbsent => "Absent",
            AttendanceEventOutcome.CountAsShortLeave => "Short Leave",
            AttendanceEventOutcome.CountAsEarlyLeave => "Early Leave",
            _ => "Ignore"
        };

        private static string BandText(HRPolicyLateBand b) =>
            b.ToMinutes.HasValue ? $"{b.FromMinutes} to {b.ToMinutes} min late" : $"{b.FromMinutes}+ min late";

        // 8h30m → "8 h 30 min", 9h → "9 h".
        private static string HoursText(TimeSpan t)
        {
            var _h = (int)t.TotalHours;
            return t.Minutes == 0 ? $"{_h} h" : $"{_h} h {t.Minutes} min";
        }

        // Same wording as the policy form's Counter dropdown, so the error points at what HR sees.
        private static string CounterLabel(AttendanceCounterType counter) => counter switch
        {
            AttendanceCounterType.Late => "Lates",
            AttendanceCounterType.HalfDay => "Half Days",
            AttendanceCounterType.ShortLeave => "Short Leaves",
            AttendanceCounterType.MissingClockIn => "Missing Clock-Ins",
            AttendanceCounterType.MissingClockOut => "Missing Clock-Outs",
            AttendanceCounterType.Absent => "Absents",
            AttendanceCounterType.EarlyLeave => "Early Leaves",
            _ => counter.ToString()
        };

        /// <summary>Compact JSON snapshots of the rule rows for the change log.</summary>
        private static string SnapshotWeeklyOffs(IEnumerable<HRPolicyWeeklyOff> rows) =>
            JsonSerializer.Serialize(rows.OrderBy(x => x.DayOfWeek).ThenBy(x => x.WeekPattern)
                .Select(x => new { x.DayOfWeek, x.OffType, x.WeekPattern, HalfDayEndTime = x.HalfDayEndTime?.ToString(@"hh\:mm") }));

        private static string SnapshotLateBands(IEnumerable<HRPolicyLateBand> rows) =>
            JsonSerializer.Serialize(rows.OrderBy(x => x.FromMinutes)
                .Select(x => new { x.FromMinutes, x.ToMinutes, x.Result }));

        private static string SnapshotDeductionRules(IEnumerable<HRPolicyDeductionRule> rows) =>
            JsonSerializer.Serialize(rows.OrderBy(x => x.CounterType).ThenBy(x => x.Sequence).ThenBy(x => x.TriggerCount)
                .Select(x => new { x.CounterType, x.Period, x.FreeAllowance, x.TriggerMode, x.TriggerCount, x.DeductionDays, x.DeductionSource, x.DeductLeaveTypeId }));

        public async Task<HRPolicyEntity?> Insert(HRPolicyEntity entity)
        {
            // Policy names must stay unique - assignments and audit refer to them.
            var _isDuplicate = await _dbContext.HRPolicies
                .AsNoTracking()
                .AnyAsync(x => x.Name!.ToUpper() == entity.Name!.ToUpper());

            if (_isDuplicate)
                throw new Exception($"HR Policy '{entity.Name}' already exists!");

            // The very first policy is forced to be the default - unassigned employees
            // must always resolve to SOME policy.
            var _anyPolicyExists = await _dbContext.HRPolicies.AsNoTracking().AnyAsync();

            if (!_anyPolicyExists)
                entity.IsDefault = true;

            if (entity.IsDefault && !entity.IsActive)
                throw new Exception("The default policy must be active!");

            ValidateRuleRows(entity);

            entity.CreationDate = DateTime.UtcNow;

            // Exactly one default: demote the current default BEFORE the unique
            // filtered index sees two TRUE rows.
            if (entity.IsDefault && _anyPolicyExists)
                await _dbContext.HRPolicies
                    .Where(x => x.IsDefault)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDefault, false));

            // Child rule rows are inserted with the policy graph.
            await _dbContext.HRPolicies.AddAsync(entity);

            await _dbContext.SaveChangesAsync();

            return await GetWithRules(entity.Id);
        }

        public async Task<HRPolicyEntity?> Update(HRPolicyEntity entity)
        {
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.HRPolicies
                .Include(x => x.WeeklyOffs)
                .Include(x => x.LateBands)
                .Include(x => x.DeductionRules)
                .FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            // Renaming must not collide with another policy.
            var _isDuplicate = await _dbContext.HRPolicies
                .AsNoTracking()
                .AnyAsync(x => x.Id != entity.Id && x.Name!.ToUpper() == entity.Name!.ToUpper());

            if (_isDuplicate)
                throw new Exception($"HR Policy '{entity.Name}' already exists!");

            // The default flag can only MOVE to another policy, never be switched off -
            // otherwise unassigned employees would have no rule-set at all.
            if (_existingEntity.IsDefault && !entity.IsDefault && entity.Status != (int)Status.Deleted)
                throw new Exception("This is the default policy. Mark another policy as default instead of un-setting this one.");

            if (_existingEntity.IsDefault && entity.Status == (int)Status.Deleted)
                throw new Exception("The default policy cannot be deleted — mark another policy as default first.");

            if (entity.IsDefault && !entity.IsActive)
                throw new Exception("The default policy must be active!");

            // Soft delete needs no rule checks - a broken policy must still be deletable.
            if (entity.Status != (int)Status.Deleted)
                ValidateRuleRows(entity);

            if (entity.IsDefault && !_existingEntity.IsDefault)
                await _dbContext.HRPolicies
                    .Where(x => x.IsDefault && x.Id != entity.Id)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.IsDefault, false));

            _existingEntity.Name = _ValueComparison.IsUpdatedValue(_existingEntity.Name, _existingEntity.Name, entity.Name, entity.Name, "Name", ref headerChangeLog, "", "HEADER");
            _existingEntity.Description = _ValueComparison.IsUpdatedValue(_existingEntity.Description, _existingEntity.Description, entity.Description, entity.Description, "Description", ref headerChangeLog, "", "HEADER");

            _existingEntity.IsDefault = _ValueComparison.IsUpdatedValue(_existingEntity.IsDefault, _existingEntity.IsDefault, entity.IsDefault, entity.IsDefault, "IsDefault", ref headerChangeLog, "", "HEADER");
            _existingEntity.IsActive = _ValueComparison.IsUpdatedValue(_existingEntity.IsActive, _existingEntity.IsActive, entity.IsActive, entity.IsActive, "IsActive", ref headerChangeLog, "", "HEADER");

            // ---- Attendance ----
            _existingEntity.AttendanceRequired = _ValueComparison.IsUpdatedValue(_existingEntity.AttendanceRequired, _existingEntity.AttendanceRequired, entity.AttendanceRequired, entity.AttendanceRequired, "AttendanceRequired", ref headerChangeLog, "", "HEADER");

            // ---- Shift ----
            // TimeSpan is not a "simple type" for the changelog helper (it would reflect
            // into Ticks/Hours/...), so shift times are logged as HH:mm strings.
            var _oldShiftStart = _existingEntity.ShiftStartTime.HasValue ? _existingEntity.ShiftStartTime.Value.ToString(@"hh\:mm") : null;
            var _newShiftStart = entity.ShiftStartTime.HasValue ? entity.ShiftStartTime.Value.ToString(@"hh\:mm") : null;
            _ValueComparison.IsUpdatedValue(_oldShiftStart, _oldShiftStart, _newShiftStart, _newShiftStart, "ShiftStartTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ShiftStartTime = entity.ShiftStartTime;

            var _oldShiftEnd = _existingEntity.ShiftEndTime.HasValue ? _existingEntity.ShiftEndTime.Value.ToString(@"hh\:mm") : null;
            var _newShiftEnd = entity.ShiftEndTime.HasValue ? entity.ShiftEndTime.Value.ToString(@"hh\:mm") : null;
            _ValueComparison.IsUpdatedValue(_oldShiftEnd, _oldShiftEnd, _newShiftEnd, _newShiftEnd, "ShiftEndTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ShiftEndTime = entity.ShiftEndTime;

            _existingEntity.LateGraceMinutes = _ValueComparison.IsUpdatedValue(_existingEntity.LateGraceMinutes, _existingEntity.LateGraceMinutes, entity.LateGraceMinutes, entity.LateGraceMinutes, "LateGraceMinutes", ref headerChangeLog, "", "HEADER");
            _existingEntity.EarlyLeaveGraceMinutes = _ValueComparison.IsUpdatedValue(_existingEntity.EarlyLeaveGraceMinutes, _existingEntity.EarlyLeaveGraceMinutes, entity.EarlyLeaveGraceMinutes, entity.EarlyLeaveGraceMinutes, "EarlyLeaveGraceMinutes", ref headerChangeLog, "", "HEADER");
            _existingEntity.ShortLeaveMinutes = _ValueComparison.IsUpdatedValue(_existingEntity.ShortLeaveMinutes, _existingEntity.ShortLeaveMinutes, entity.ShortLeaveMinutes, entity.ShortLeaveMinutes, "ShortLeaveMinutes", ref headerChangeLog, "", "HEADER");
            _existingEntity.OnePenaltyPerDay = _ValueComparison.IsUpdatedValue(_existingEntity.OnePenaltyPerDay, _existingEntity.OnePenaltyPerDay, entity.OnePenaltyPerDay, entity.OnePenaltyPerDay, "OnePenaltyPerDay", ref headerChangeLog, "", "HEADER");

            // ---- Event outcomes ----
            _existingEntity.MissingClockInOutcome = _ValueComparison.IsUpdatedValue(_existingEntity.MissingClockInOutcome, _existingEntity.MissingClockInOutcome, entity.MissingClockInOutcome, entity.MissingClockInOutcome, "MissingClockInOutcome", ref headerChangeLog, "", "HEADER");
            _existingEntity.MissingClockOutOutcome = _ValueComparison.IsUpdatedValue(_existingEntity.MissingClockOutOutcome, _existingEntity.MissingClockOutOutcome, entity.MissingClockOutOutcome, entity.MissingClockOutOutcome, "MissingClockOutOutcome", ref headerChangeLog, "", "HEADER");
            _existingEntity.MinimumWorkingHours = _ValueComparison.IsUpdatedValue(_existingEntity.MinimumWorkingHours, _existingEntity.MinimumWorkingHours, entity.MinimumWorkingHours, entity.MinimumWorkingHours, "MinimumWorkingHours", ref headerChangeLog, "", "HEADER");
            _existingEntity.MinimumWorkingHoursOutcome = _ValueComparison.IsUpdatedValue(_existingEntity.MinimumWorkingHoursOutcome, _existingEntity.MinimumWorkingHoursOutcome, entity.MinimumWorkingHoursOutcome, entity.MinimumWorkingHoursOutcome, "MinimumWorkingHoursOutcome", ref headerChangeLog, "", "HEADER");

            // ---- Overtime / late sitting ----
            _existingEntity.MinOvertimeUnitMinutes = _ValueComparison.IsUpdatedValue(_existingEntity.MinOvertimeUnitMinutes, _existingEntity.MinOvertimeUnitMinutes, entity.MinOvertimeUnitMinutes, entity.MinOvertimeUnitMinutes, "MinOvertimeUnitMinutes", ref headerChangeLog, "", "HEADER");
            _existingEntity.MaxOvertimeMinutesPerDay = _ValueComparison.IsUpdatedValue(_existingEntity.MaxOvertimeMinutesPerDay, _existingEntity.MaxOvertimeMinutesPerDay, entity.MaxOvertimeMinutesPerDay, entity.MaxOvertimeMinutesPerDay, "MaxOvertimeMinutesPerDay", ref headerChangeLog, "", "HEADER");
            _existingEntity.OvertimeAllowed = _ValueComparison.IsUpdatedValue(_existingEntity.OvertimeAllowed, _existingEntity.OvertimeAllowed, entity.OvertimeAllowed, entity.OvertimeAllowed, "OvertimeAllowed", ref headerChangeLog, "", "HEADER");
            _existingEntity.OvertimeRateWorkingDay = _ValueComparison.IsUpdatedValue(_existingEntity.OvertimeRateWorkingDay, _existingEntity.OvertimeRateWorkingDay, entity.OvertimeRateWorkingDay, entity.OvertimeRateWorkingDay, "OvertimeRateWorkingDay", ref headerChangeLog, "", "HEADER");
            _existingEntity.OvertimeRateOffDay = _ValueComparison.IsUpdatedValue(_existingEntity.OvertimeRateOffDay, _existingEntity.OvertimeRateOffDay, entity.OvertimeRateOffDay, entity.OvertimeRateOffDay, "OvertimeRateOffDay", ref headerChangeLog, "", "HEADER");
            _existingEntity.OvertimeRateHoliday = _ValueComparison.IsUpdatedValue(_existingEntity.OvertimeRateHoliday, _existingEntity.OvertimeRateHoliday, entity.OvertimeRateHoliday, entity.OvertimeRateHoliday, "OvertimeRateHoliday", ref headerChangeLog, "", "HEADER");

            // ---- Leave workflow ----
            _existingEntity.SandwichMode = _ValueComparison.IsUpdatedValue(_existingEntity.SandwichMode, _existingEntity.SandwichMode, entity.SandwichMode, entity.SandwichMode, "SandwichMode", ref headerChangeLog, "", "HEADER");
            _existingEntity.MaxLeavesPerMonth = _ValueComparison.IsUpdatedValue(_existingEntity.MaxLeavesPerMonth, _existingEntity.MaxLeavesPerMonth, entity.MaxLeavesPerMonth, entity.MaxLeavesPerMonth, "MaxLeavesPerMonth", ref headerChangeLog, "", "HEADER");
            _existingEntity.BackdatedLeaveAllowedDays = _ValueComparison.IsUpdatedValue(_existingEntity.BackdatedLeaveAllowedDays, _existingEntity.BackdatedLeaveAllowedDays, entity.BackdatedLeaveAllowedDays, entity.BackdatedLeaveAllowedDays, "BackdatedLeaveAllowedDays", ref headerChangeLog, "", "HEADER");
            _existingEntity.BackdatedNeedsHrApproval = _ValueComparison.IsUpdatedValue(_existingEntity.BackdatedNeedsHrApproval, _existingEntity.BackdatedNeedsHrApproval, entity.BackdatedNeedsHrApproval, entity.BackdatedNeedsHrApproval, "BackdatedNeedsHrApproval", ref headerChangeLog, "", "HEADER");
            _existingEntity.HalfDayNoShowDeductionSource = _ValueComparison.IsUpdatedValue(_existingEntity.HalfDayNoShowDeductionSource, _existingEntity.HalfDayNoShowDeductionSource, entity.HalfDayNoShowDeductionSource, entity.HalfDayNoShowDeductionSource, "HalfDayNoShowDeductionSource", ref headerChangeLog, "", "HEADER");
            // LeaveYearStartMonth is no longer a policy setting — the leave year is company-wide
            // (Global Settings → HR, see LeaveYear). The column stays only for old data.

            // ---- Probation ----
            _existingEntity.ProbationMonths = _ValueComparison.IsUpdatedValue(_existingEntity.ProbationMonths, _existingEntity.ProbationMonths, entity.ProbationMonths, entity.ProbationMonths, "ProbationMonths", ref headerChangeLog, "", "HEADER");
            _existingEntity.ProbationLeavesAllowed = _ValueComparison.IsUpdatedValue(_existingEntity.ProbationLeavesAllowed, _existingEntity.ProbationLeavesAllowed, entity.ProbationLeavesAllowed, entity.ProbationLeavesAllowed, "ProbationLeavesAllowed", ref headerChangeLog, "", "HEADER");
            _existingEntity.ProbationDeductionSource = _ValueComparison.IsUpdatedValue(_existingEntity.ProbationDeductionSource, _existingEntity.ProbationDeductionSource, entity.ProbationDeductionSource, entity.ProbationDeductionSource, "ProbationDeductionSource", ref headerChangeLog, "", "HEADER");

            // ---- Approval ----
            _existingEntity.ApprovalLevels = _ValueComparison.IsUpdatedValue(_existingEntity.ApprovalLevels, _existingEntity.ApprovalLevels, entity.ApprovalLevels, entity.ApprovalLevels, "ApprovalLevels", ref headerChangeLog, "", "HEADER");
            _existingEntity.StaleApprovalReminderDays = _ValueComparison.IsUpdatedValue(_existingEntity.StaleApprovalReminderDays, _existingEntity.StaleApprovalReminderDays, entity.StaleApprovalReminderDays, entity.StaleApprovalReminderDays, "StaleApprovalReminderDays", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            // ---- Rule rows: replace-all per save (config data, not transactions) ----
            // Logged as compact JSON snapshots so the change history stays readable.
            var _oldOffs = SnapshotWeeklyOffs(_existingEntity.WeeklyOffs);
            var _newOffs = SnapshotWeeklyOffs(entity.WeeklyOffs ?? new List<HRPolicyWeeklyOff>());
            _ValueComparison.IsUpdatedValue(_oldOffs, _oldOffs, _newOffs, _newOffs, "WeeklyOffs", ref headerChangeLog, "", "HEADER");

            var _oldBands = SnapshotLateBands(_existingEntity.LateBands);
            var _newBands = SnapshotLateBands(entity.LateBands ?? new List<HRPolicyLateBand>());
            _ValueComparison.IsUpdatedValue(_oldBands, _oldBands, _newBands, _newBands, "LateBands", ref headerChangeLog, "", "HEADER");

            var _oldRules = SnapshotDeductionRules(_existingEntity.DeductionRules);
            var _newRules = SnapshotDeductionRules(entity.DeductionRules ?? new List<HRPolicyDeductionRule>());
            _ValueComparison.IsUpdatedValue(_oldRules, _oldRules, _newRules, _newRules, "DeductionRules", ref headerChangeLog, "", "HEADER");

            _dbContext.HRPolicyWeeklyOffs.RemoveRange(_existingEntity.WeeklyOffs);
            _existingEntity.WeeklyOffs = (entity.WeeklyOffs ?? new List<HRPolicyWeeklyOff>())
                .Select(x => { x.Id = 0; x.PolicyId = _existingEntity.Id; return x; }).ToList();

            _dbContext.HRPolicyLateBands.RemoveRange(_existingEntity.LateBands);
            _existingEntity.LateBands = (entity.LateBands ?? new List<HRPolicyLateBand>())
                .Select(x => { x.Id = 0; x.PolicyId = _existingEntity.Id; return x; }).ToList();

            _dbContext.HRPolicyDeductionRules.RemoveRange(_existingEntity.DeductionRules);
            _existingEntity.DeductionRules = (entity.DeductionRules ?? new List<HRPolicyDeductionRule>())
                .Select(x => { x.Id = 0; x.PolicyId = _existingEntity.Id; x.DeductLeaveType = null; return x; }).ToList();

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
            _dbContext.HRPolicies.Update(_existingEntity);
            await _dbContext.SaveChangesAsync();

            return await GetWithRules(entity.Id);
        }

        /// <summary>Full policy graph (rule rows included) — the shape every consumer reads.</summary>
        private async Task<HRPolicyEntity?> GetWithRules(int id)
        {
            return await _dbContext.HRPolicies
                .Include(x => x.WeeklyOffs)
                .Include(x => x.LateBands)
                .Include(x => x.DeductionRules)
                    .ThenInclude(x => x.DeductLeaveType)
                .AsNoTracking()
                .AsSplitQuery()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<(IEnumerable<HRPolicyEntity> List, int TotalCount, int All, int Active, int Inactive, Dictionary<int, int> AssignedCounts)> GetAllHRPolicies(QueryParameters queryParameters)
        {
            IQueryable<HRPolicyEntity> _query = _dbContext.HRPolicies
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == "ACTIVE",
                    x => x.IsActive)
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == "INACTIVE",
                    x => !x.IsActive);

            var All = await _query.CountAsync();

            var Active = await _query.CountAsync(x => x.IsActive);

            var Inactive = await _query.CountAsync(x => !x.IsActive);

            if (queryParameters.OrderBy != "null")
            {
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.Name.ToUpper().Contains(search) ||
                    x.Description.ToUpper().Contains(search));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .Include(x => x.WeeklyOffs)
                .Include(x => x.LateBands)
                .Include(x => x.DeductionRules)
                    .ThenInclude(x => x.DeductLeaveType)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();

            // Active-employee headcount per policy on this page (config grid column).
            var _pageIds = list.Select(x => x.Id).ToList();

            var assignedCounts = await _dbContext.MasterEmployees
                .Where(x => x.PolicyId != null && _pageIds.Contains(x.PolicyId.Value))
                .GroupBy(x => x.PolicyId!.Value)
                .Select(g => new { PolicyId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(g => g.PolicyId, g => g.Count);

            return (list, totalCount, All, Active, Inactive, assignedCounts);
        }

        /// <summary>
        /// Active policies only, for the assignment dropdown and other lookups.
        /// </summary>
        public async Task<IEnumerable<HRPolicyEntity>> GetActiveHRPolicies()
        {
            return await _dbContext.HRPolicies
                .Where(x => x.IsActive)
                .OrderByDescending(x => x.IsDefault)
                .ThenBy(x => x.Name)
                .Include(x => x.WeeklyOffs)
                .Include(x => x.LateBands)
                .Include(x => x.DeductionRules)
                    .ThenInclude(x => x.DeductLeaveType)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<HRPolicyEntity?> GetPolicyForEmployee(int masterEmployeeId)
        {
            var _employee = await _dbContext.MasterEmployees
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == masterEmployeeId);

            if (_employee == null)
                throw new Exception("Employee not found!");

            HRPolicyEntity? _policy = null;

            if (_employee.PolicyId != null)
            {
                var _assigned = await GetWithRules(_employee.PolicyId.Value);

                // An inactive/removed assignment falls back to the default policy.
                if (_assigned != null && _assigned.IsActive)
                    _policy = _assigned;
            }

            if (_policy == null)
            {
                var _default = await _dbContext.HRPolicies
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.IsDefault)
                    ?? throw new Exception("No default HR Policy is configured!");

                _policy = await GetWithRules(_default.Id);
            }

            // Overtime is per employee: this person's tick, not the policy's switch (the policy
            // still supplies the rules). Untracked copy, so nothing is written back.
            if (_policy != null)
                _policy.OvertimeAllowed = _employee.OvertimeAllowed && _policy.AttendanceRequired;

            return _policy;
        }

        /// <summary>
        /// Everything currently in effect for one employee (ESS "My Policy" tab): the
        /// resolved base policy (same rule as GetPolicyForEmployee), plus — if a seasonal
        /// window is active today for that policy — a second, IN-MEMORY entry representing
        /// the override. A window is never a full second HRPolicy row in this schema; it only
        /// carries shift/grace/weekly-off overrides, so the synthesized entry copies every
        /// other field (late bands, deduction rules, overtime, leave workflow...) straight
        /// from the base policy, exactly as HRPolicyCalendar resolves it for real attendance.
        /// </summary>
        public async Task<List<HRPolicyEntity>> GetPoliciesForEmployee(int masterEmployeeId)
        {
            var _base = await GetPolicyForEmployee(masterEmployeeId)
                ?? throw new Exception("No HR Policy could be resolved for this employee!");

            var _result = new List<HRPolicyEntity> { _base };

            var _today = DateTime.UtcNow.Date;

            var _windows = await _dbContext.HRPolicySeasonalWindows
                .Where(w => w.FromDate.Date <= _today && _today <= w.ToDate.Date)
                .Where(w => w.PolicyId == null || w.PolicyId == _base.Id)
                .Include(w => w.WindowOffs)
                .AsNoTracking()
                .ToListAsync();

            var _window = HRPolicyCalendar.PickWindow(_windows, _base.Id, _today);

            if (_window != null)
            {
                _result.Add(new HRPolicyEntity
                {
                    Id = _base.Id,
                    Name = _window.Name ?? _base.Name,
                    Description = _window.Description
                        ?? $"Seasonal override of {_base.Name}, active {_window.FromDate:dd MMM} – {_window.ToDate:dd MMM}.",
                    IsDefault = false,
                    IsActive = true,
                    AttendanceRequired = _base.AttendanceRequired,

                    // Window values win when present; otherwise the base policy's own keep applying.
                    ShiftStartTime = _window.ShiftStartTime ?? _base.ShiftStartTime,
                    ShiftEndTime = _window.ShiftEndTime ?? _base.ShiftEndTime,
                    LateGraceMinutes = _window.LateGraceMinutes ?? _base.LateGraceMinutes,
                    EarlyLeaveGraceMinutes = _window.EarlyLeaveGraceMinutes ?? _base.EarlyLeaveGraceMinutes,

                    ShortLeaveMinutes = _base.ShortLeaveMinutes,
                    OnePenaltyPerDay = _base.OnePenaltyPerDay,
                    MissingClockInOutcome = _base.MissingClockInOutcome,
                    MissingClockOutOutcome = _base.MissingClockOutOutcome,
                    OvertimeAllowed = _base.OvertimeAllowed,
                    MinOvertimeUnitMinutes = _base.MinOvertimeUnitMinutes,
                    MaxOvertimeMinutesPerDay = _base.MaxOvertimeMinutesPerDay,
                    OvertimeRateWorkingDay = _base.OvertimeRateWorkingDay,
                    OvertimeRateOffDay = _base.OvertimeRateOffDay,
                    OvertimeRateHoliday = _base.OvertimeRateHoliday,
                    SandwichMode = _base.SandwichMode,
                    MaxLeavesPerMonth = _base.MaxLeavesPerMonth,
                    BackdatedLeaveAllowedDays = _base.BackdatedLeaveAllowedDays,
                    BackdatedNeedsHrApproval = _base.BackdatedNeedsHrApproval,
                    HalfDayNoShowDeductionSource = _base.HalfDayNoShowDeductionSource,
                    LeaveYearStartMonth = _base.LeaveYearStartMonth,
                    ProbationMonths = _base.ProbationMonths,
                    ProbationLeavesAllowed = _base.ProbationLeavesAllowed,
                    ProbationDeductionSource = _base.ProbationDeductionSource,
                    ApprovalLevels = _base.ApprovalLevels,
                    StaleApprovalReminderDays = _base.StaleApprovalReminderDays,

                    // Late bands / deduction rules: a window never carries its own.
                    LateBands = _base.LateBands,
                    DeductionRules = _base.DeductionRules,

                    // Window rows REPLACE the base policy's weekly offs while active (same
                    // rule HRPolicyCalendar.EffectiveOffs applies for real classification).
                    WeeklyOffs = _window.WindowOffs.Count > 0
                        ? _window.WindowOffs.Select(o => new HRPolicyWeeklyOff
                            {
                                DayOfWeek = o.DayOfWeek,
                                OffType = o.OffType,
                                HalfDayEndTime = o.HalfDayEndTime,
                                WeekPattern = o.WeekPattern,
                            }).ToList()
                        : _base.WeeklyOffs,
                });
            }

            // The leave year is company-wide (Global Settings) — report THAT on every entry so
            // screens showing the policy (ESS My Policy) state the year the system really uses.
            var _leaveYearStart = await LeaveYear.GetStartMonth(_dbContext);
            foreach (var _p in _result) _p.LeaveYearStartMonth = _leaveYearStart;

            return _result;
        }

        public async Task<int> AssignPolicy(int? policyId, List<int> masterEmployeeIds, string? userName)
        {
            if (masterEmployeeIds == null || masterEmployeeIds.Count == 0)
                throw new Exception("No employees selected!");

            if (policyId != null)
            {
                var _policy = await _dbContext.HRPolicies
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == policyId);

                if (_policy == null)
                    throw new Exception("HR Policy not found!");

                if (!_policy.IsActive)
                    throw new Exception($"HR Policy '{_policy.Name}' is inactive and cannot be assigned!");
            }

            // Set-based bulk assignment; null clears the assignment so the default applies.
            return await _dbContext.MasterEmployees
                .Where(x => masterEmployeeIds.Contains(x.Id))
                .ExecuteUpdateAsync(s => s
                    .SetProperty(x => x.PolicyId, policyId)
                    .SetProperty(x => x.ModificationDate, DateTime.UtcNow)
                    .SetProperty(x => x.ModifiedBy, userName));
        }

        // ═══════════════ Seasonal windows (Ramzan / winter timings ...) ═══════════════

        /// <summary>
        /// Windows of the SAME scope (same PolicyId, or both global) must not overlap —
        /// two different answers for one date would be ambiguous. A policy-specific
        /// window overlapping a global one is fine (specific wins at resolution).
        /// </summary>
        private async Task ValidateSeasonalWindow(HRPolicySeasonalWindow entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Name))
                throw new Exception("Window name is required!");

            if (entity.ToDate.Date < entity.FromDate.Date)
                throw new Exception("To Date cannot be before From Date!");

            // Shift override must be a complete pair (or absent altogether).
            if (entity.ShiftStartTime.HasValue != entity.ShiftEndTime.HasValue)
                throw new Exception("Please enter both Shift Start and Shift End, or leave both empty to keep the policy's own shift.");

            // A night shift (ends after midnight, e.g. 9:00 PM to 9:00 AM) is allowed; zero length is not.
            if (entity.ShiftStartTime.HasValue && entity.ShiftStartTime == entity.ShiftEndTime)
                throw new Exception("Shift Start and Shift End are the same time. Please enter the time the shift ends.");

            if (entity.LateGraceMinutes is < 0)
                throw new Exception("Grace minutes cannot be negative!");

            if (entity.EarlyLeaveGraceMinutes is < 0)
                throw new Exception("Early-out grace minutes cannot be negative!");

            if (entity.PolicyId != null)
            {
                var _policyExists = await _dbContext.HRPolicies.AsNoTracking().AnyAsync(x => x.Id == entity.PolicyId);
                if (!_policyExists)
                    throw new Exception("HR Policy not found!");
            }

            var _overlap = await _dbContext.HRPolicySeasonalWindows
                .AsNoTracking()
                .AnyAsync(x => x.Id != entity.Id
                            && x.PolicyId == entity.PolicyId
                            && x.FromDate <= entity.ToDate
                            && entity.FromDate <= x.ToDate);

            if (_overlap)
                throw new Exception("Another window with the same scope already covers part of these dates!");

            var offs = entity.WindowOffs ?? new List<HRPolicySeasonalWindowOff>();
            if (offs.GroupBy(o => new { o.DayOfWeek, o.WeekPattern }).Any(g => g.Count() > 1))
                throw new Exception("Duplicate weekly off rows (same day and week pattern)!");

            // The shift in force during the window: its own, else the policy's. An "All policies"
            // window without its own shift has none to check against — the classifier ignores a
            // time outside whichever policy's shift applies, and uses the middle of that shift.
            var _shiftStart = entity.ShiftStartTime;
            var _shiftEnd = entity.ShiftEndTime;
            if (!_shiftStart.HasValue && entity.PolicyId != null && offs.Any(o => o.HalfDayEndTime.HasValue))
            {
                var _shift = await _dbContext.HRPolicies.AsNoTracking()
                    .Where(x => x.Id == entity.PolicyId)
                    .Select(x => new { x.ShiftStartTime, x.ShiftEndTime })
                    .FirstAsync();
                _shiftStart = _shift.ShiftStartTime;
                _shiftEnd = _shift.ShiftEndTime;
            }

            foreach (var off in offs)
            {
                // A full-day off has no end time (a row switched back to Full Day may still carry one).
                if (off.OffType != WeeklyOffType.HalfDay)
                {
                    off.HalfDayEndTime = null;
                    continue;
                }

                if (off.HalfDayEndTime.HasValue && _shiftStart.HasValue)
                {
                    var _problem = HalfDayEndProblem(off.DayOfWeek, off.HalfDayEndTime.Value, _shiftStart, _shiftEnd);
                    if (_problem != null)
                        throw new Exception(_problem);
                }
            }
        }

        private static string SnapshotWindowOffs(IEnumerable<HRPolicySeasonalWindowOff> rows) =>
            JsonSerializer.Serialize(rows.OrderBy(x => x.DayOfWeek).ThenBy(x => x.WeekPattern)
                .Select(x => new { x.DayOfWeek, x.OffType, x.WeekPattern, HalfDayEndTime = x.HalfDayEndTime?.ToString(@"hh\:mm") }));

        public async Task<HRPolicySeasonalWindow?> InsertSeasonalWindow(HRPolicySeasonalWindow entity)
        {
            await ValidateSeasonalWindow(entity);

            entity.CreationDate = DateTime.UtcNow;

            await _dbContext.HRPolicySeasonalWindows.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.HRPolicySeasonalWindows
                .Include(x => x.Policy)
                .Include(x => x.WindowOffs)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<HRPolicySeasonalWindow?> UpdateSeasonalWindow(HRPolicySeasonalWindow entity)
        {
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.HRPolicySeasonalWindows
                .Include(x => x.WindowOffs)
                .FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            // Soft delete needs no structural checks.
            if (entity.Status != (int)Status.Deleted)
                await ValidateSeasonalWindow(entity);

            _existingEntity.Name = _ValueComparison.IsUpdatedValue(_existingEntity.Name, _existingEntity.Name, entity.Name, entity.Name, "Name", ref headerChangeLog, "", "HEADER");
            _existingEntity.Description = _ValueComparison.IsUpdatedValue(_existingEntity.Description, _existingEntity.Description, entity.Description, entity.Description, "Description", ref headerChangeLog, "", "HEADER");
            _existingEntity.PolicyId = _ValueComparison.IsUpdatedValue(_existingEntity.PolicyId, _existingEntity.PolicyId, entity.PolicyId, entity.PolicyId, "PolicyId", ref headerChangeLog, "", "HEADER");
            _existingEntity.FromDate = _ValueComparison.IsUpdatedValue(_existingEntity.FromDate, _existingEntity.FromDate, entity.FromDate, entity.FromDate, "FromDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.ToDate = _ValueComparison.IsUpdatedValue(_existingEntity.ToDate, _existingEntity.ToDate, entity.ToDate, entity.ToDate, "ToDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.LateGraceMinutes = _ValueComparison.IsUpdatedValue(_existingEntity.LateGraceMinutes, _existingEntity.LateGraceMinutes, entity.LateGraceMinutes, entity.LateGraceMinutes, "LateGraceMinutes", ref headerChangeLog, "", "HEADER");
            _existingEntity.EarlyLeaveGraceMinutes = _ValueComparison.IsUpdatedValue(_existingEntity.EarlyLeaveGraceMinutes, _existingEntity.EarlyLeaveGraceMinutes, entity.EarlyLeaveGraceMinutes, entity.EarlyLeaveGraceMinutes, "EarlyLeaveGraceMinutes", ref headerChangeLog, "", "HEADER");

            // TimeSpan → logged as HH:mm strings (same reason as HRPolicy shift times).
            var _oldStart = _existingEntity.ShiftStartTime.HasValue ? _existingEntity.ShiftStartTime.Value.ToString(@"hh\:mm") : null;
            var _newStart = entity.ShiftStartTime.HasValue ? entity.ShiftStartTime.Value.ToString(@"hh\:mm") : null;
            _ValueComparison.IsUpdatedValue(_oldStart, _oldStart, _newStart, _newStart, "ShiftStartTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ShiftStartTime = entity.ShiftStartTime;

            var _oldEnd = _existingEntity.ShiftEndTime.HasValue ? _existingEntity.ShiftEndTime.Value.ToString(@"hh\:mm") : null;
            var _newEnd = entity.ShiftEndTime.HasValue ? entity.ShiftEndTime.Value.ToString(@"hh\:mm") : null;
            _ValueComparison.IsUpdatedValue(_oldEnd, _oldEnd, _newEnd, _newEnd, "ShiftEndTime", ref headerChangeLog, "", "HEADER");
            _existingEntity.ShiftEndTime = entity.ShiftEndTime;

            // Off rows: replace-all per save, logged as a compact snapshot.
            var _oldOffs = SnapshotWindowOffs(_existingEntity.WindowOffs);
            var _newOffs = SnapshotWindowOffs(entity.WindowOffs ?? new List<HRPolicySeasonalWindowOff>());
            _ValueComparison.IsUpdatedValue(_oldOffs, _oldOffs, _newOffs, _newOffs, "WindowOffs", ref headerChangeLog, "", "HEADER");

            _dbContext.HRPolicySeasonalWindowOffs.RemoveRange(_existingEntity.WindowOffs);
            _existingEntity.WindowOffs = (entity.WindowOffs ?? new List<HRPolicySeasonalWindowOff>())
                .Select(x => { x.Id = 0; x.WindowId = _existingEntity.Id; return x; }).ToList();

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = entity.ModifiedBy;

            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                headerChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.ChangeLogs.Add(headerChangeLog);
            }

            _dbContext.HRPolicySeasonalWindows.Update(_existingEntity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.HRPolicySeasonalWindows
                .Include(x => x.Policy)
                .Include(x => x.WindowOffs)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<IEnumerable<HRPolicySeasonalWindow>> GetSeasonalWindows()
        {
            return await _dbContext.HRPolicySeasonalWindows
                .Include(x => x.Policy)
                .Include(x => x.WindowOffs)
                .OrderByDescending(x => x.FromDate)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();
        }

        public async Task<IEnumerable<HRPolicyEmployeeAssignmentVM>> GetEmployeeAssignments()
        {
            var _default = await _dbContext.HRPolicies
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.IsDefault);

            // Everyone still employed; separated employees keep their stored PolicyId
            // for history but are not assignable.
            return await _dbContext.MasterEmployees
                .Where(x => x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus))
                .OrderBy(x => x.EmpNo)
                .Select(x => new HRPolicyEmployeeAssignmentVM
                {
                    MasterEmployeeId = x.Id,
                    EmpNo = x.EmpNo,
                    FullName = x.FullName,
                    DepartmentName = x.Department != null ? x.Department.Description : null,
                    DesignationName = x.Designation != null ? x.Designation.Description : null,
                    PolicyId = x.PolicyId,
                    PolicyName = x.Policy != null ? x.Policy.Name : null,
                    EffectivePolicyId = x.PolicyId ?? (_default != null ? _default.Id : (int?)null),
                    EffectivePolicyName = x.Policy != null ? x.Policy.Name : (_default != null ? _default.Name : null)
                })
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
