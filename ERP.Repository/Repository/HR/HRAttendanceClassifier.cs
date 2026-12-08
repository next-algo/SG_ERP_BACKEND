using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    /// <summary>
    /// Shared punch-time / day classification engine. Originally lived inside
    /// AttendanceRecordRepo (Step 9); extracted so the EOD engine (Step 10) can run the
    /// exact same classification pass over non-punched days without duplicating it —
    /// this was the original intent noted in <see cref="HRPolicyCalendar"/>.
    /// </summary>
    internal static class HRAttendanceClassifier
    {
        /// <summary>Everything needed to classify any (employee, date) in a batch.</summary>
        public sealed class DayClassificationRules
        {
            public Dictionary<int, int?> EmployeePolicyId = new();
            /// <summary>Employees ticked "Overtime Allowed" on Master Employee (overtime is per employee).</summary>
            public HashSet<int> OvertimeAllowedEmployees = new();
            public Dictionary<int, HRPolicy> PoliciesById = new();
            public HRPolicy? DefaultPolicy;
            public List<HRPolicySeasonalWindow> Windows = new();
            public List<Holiday> Holidays = new();
        }

        public static async Task<DayClassificationRules> LoadDayClassificationRules(
            DbContext dbContext, List<int> employeeIds, DateTime minDate, DateTime maxDate)
        {
            var rules = new DayClassificationRules();

            var _employees = await dbContext.MasterEmployees
                .Where(x => employeeIds.Contains(x.Id))
                .Select(x => new { x.Id, x.PolicyId, x.OvertimeAllowed })
                .ToListAsync();

            rules.EmployeePolicyId = _employees.ToDictionary(x => x.Id, x => x.PolicyId);
            rules.OvertimeAllowedEmployees = _employees.Where(x => x.OvertimeAllowed).Select(x => x.Id).ToHashSet();

            var _assignedIds = rules.EmployeePolicyId.Values
                .Where(x => x.HasValue).Select(x => x!.Value).Distinct().ToList();

            var _policies = await dbContext.HRPolicies
                .Where(p => p.IsDefault || _assignedIds.Contains(p.Id))
                .Include(p => p.LateBands)
                .Include(p => p.WeeklyOffs)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();

            rules.PoliciesById = _policies.ToDictionary(p => p.Id);
            rules.DefaultPolicy = _policies.FirstOrDefault(p => p.IsDefault);

            rules.Windows = await dbContext.HRPolicySeasonalWindows
                .Where(w => w.FromDate <= maxDate && w.ToDate >= minDate)
                .Include(w => w.WindowOffs)
                .AsNoTracking()
                .AsSplitQuery()
                .ToListAsync();

            // Active, non-optional holidays: dated rows overlapping the range, plus every
            // annually-recurring row (their month/day is checked per date).
            rules.Holidays = await dbContext.Holidays
                .Where(h => h.HolidayStatus == HolidayStatus.Active && !h.IsOptional)
                .Where(h => h.IsRecurringAnnually
                         || (h.FromDate <= maxDate && (h.ToDate ?? h.FromDate) >= minDate))
                .AsNoTracking()
                .ToListAsync();

            return rules;
        }

        /// <summary>
        /// Sums real worked time by pairing a day's punches chronologically — open a session on
        /// ClockIn, close it on the next ClockOut. A gap between a ClockOut and the next ClockIn
        /// (left and came back later) is excluded, unlike a naive first-punch-to-last-punch span.
        /// Further ClockIns while a session is already open (pressing the machine again, or a
        /// device that sends every punch as ClockIn) are ignored: the session keeps counting
        /// from its FIRST ClockIn. A session left open at the end of the day (no final ClockOut)
        /// contributes nothing — that day already falls into the MissingClockOut handling.
        /// </summary>
        public static TimeSpan ComputeNetWorkedTime(IEnumerable<AttendanceLog> dayPunches)
        {
            var _total = TimeSpan.Zero;
            DateTime? _openSince = null;

            foreach (var punch in dayPunches.OrderBy(x => x.Timestamp))
            {
                if (punch.AttendanceState == 0 /* ClockIn */)
                {
                    // Keep the first ClockIn of an open session; repeats don't restart it.
                    _openSince ??= punch.Timestamp;
                }
                else if (punch.AttendanceState == 1 /* ClockOut */ && _openSince.HasValue)
                {
                    _total += punch.Timestamp!.Value - _openSince.Value;
                    _openSince = null;
                }
            }

            return _total;
        }

        // ═══════════════ Overnight (night) shifts ═══════════════
        // A shift that ends after midnight (e.g. 21:00 → 09:00) belongs to the date it STARTS on.
        // Its next-morning punches are moved back onto that date's record, split at the middle of
        // the off-duty gap (09:00 end, 21:00 start → 15:00): a punch before 15:00 closes last
        // night's shift, a punch after it opens tonight's. Day shifts are never affected.

        /// <summary>True when the shift ends on the clock before it starts (crosses midnight).</summary>
        public static bool IsOvernight(TimeSpan? shiftStart, TimeSpan? shiftEnd) =>
            shiftStart.HasValue && shiftEnd.HasValue && shiftEnd.Value < shiftStart.Value;

        /// <summary>Time of day that splits two overnight shifts — the middle of the off-duty gap.</summary>
        public static TimeSpan OvernightCutoff(TimeSpan shiftStart, TimeSpan shiftEnd) =>
            shiftEnd + TimeSpan.FromTicks((shiftStart - shiftEnd).Ticks / 2);

        /// <summary>
        /// The date whose attendance record a punch belongs to: the calendar date, except a
        /// next-morning punch of an overnight shift, which belongs to the previous date.
        /// Uses the previous date's shift (seasonal window aware) since that is the shift it closes.
        /// </summary>
        public static DateTime ShiftDateOf(int masterEmployeeId, DateTime timestamp, DayClassificationRules rules)
        {
            var _day = timestamp.Date;
            var _policy = ResolvePolicy(masterEmployeeId, rules);
            if (_policy == null || !_policy.AttendanceRequired)
                return _day;

            var _previous = _day.AddDays(-1);
            var _window = HRPolicyCalendar.PickWindow(rules.Windows, _policy.Id, _previous);
            var _start = _window?.ShiftStartTime ?? _policy.ShiftStartTime;
            var _end = _window?.ShiftEndTime ?? _policy.ShiftEndTime;
            if (!IsOvernight(_start, _end))
                return _day;

            return timestamp.TimeOfDay < OvernightCutoff(_start!.Value, _end!.Value) ? _previous : _day;
        }

        /// <summary>
        /// Manual edits send times on the record's own date. On an overnight-shift record a time
        /// before the cutoff can only be the next morning, so it is moved there.
        /// </summary>
        public static DateTime? AnchorToShiftDate(DateTime? time, EmployeeAttendanceRecord record)
        {
            if (!time.HasValue || !IsOvernight(record.ShiftStartTime, record.ShiftEndTime))
                return time;

            var _day = record.AttendanceDate.Date;
            var _cutoff = OvernightCutoff(record.ShiftStartTime!.Value, record.ShiftEndTime!.Value);
            return time.Value.Date == _day && time.Value.TimeOfDay < _cutoff ? time.Value.AddDays(1) : time;
        }

        /// <summary>
        /// Remarks for a finished day with only one punch and no counter note of its own: days
        /// before go-live never reach the counters, and One Penalty Per Day can waive a day.
        /// Null while the shift is still running (the clock-out isn't missing yet). An early leave
        /// before go-live says so too: it has no status of its own to explain the day.
        /// </summary>
        public static string? MissingPunchRemark(DateTime date, string? status, DateTime? clockIn, DateTime? clockOut,
            TimeSpan? shiftStart, TimeSpan? shiftEnd, DateTime? liveFrom, TimeSpan? earlyLeaveBy = null)
        {
            if (!IsCountedDay(status))
                return null;

            if (clockIn.HasValue && clockOut.HasValue)
                return liveFrom.HasValue && date.Date < liveFrom.Value.Date && earlyLeaveBy >= TimeSpan.FromMinutes(1)
                    ? $"Left {(int)earlyLeaveBy.Value.TotalMinutes} min early (before HR go-live, not counted)."
                    : null;

            if (!clockIn.HasValue && !clockOut.HasValue)
                return null;

            var _now = _DateTime.Now();
            var _shiftEndsAt = ShiftEndsAt(new EmployeeAttendanceRecord { AttendanceDate = date, ShiftStartTime = shiftStart, ShiftEndTime = shiftEnd });
            if (date.Date >= _now.Date || _shiftEndsAt > _now)
                return null;

            var _punch = clockIn.HasValue ? "clock-out" : "clock-in";
            return liveFrom.HasValue && date.Date < liveFrom.Value.Date
                ? $"Missing {_punch} (before HR go-live, not counted)."
                : $"Missing {_punch}.";
        }

        /// <summary>When the record's shift actually ends (next morning for an overnight shift).</summary>
        public static DateTime? ShiftEndsAt(EmployeeAttendanceRecord record)
        {
            if (!record.ShiftEndTime.HasValue)
                return null;
            var _end = record.AttendanceDate.Date + record.ShiftEndTime.Value;
            return IsOvernight(record.ShiftStartTime, record.ShiftEndTime) ? _end.AddDays(1) : _end;
        }

        /// <summary>
        /// The day's ARRIVAL is already penalised: Late, a Half Day / Absent while late, or no
        /// clock-in at all. With the policy's "One Penalty Per Day" on, that day's departure side
        /// (short / early leave, missing clock-out) is not counted. One rule for the EOD deduction
        /// counters AND the reports, so the two can never disagree.
        /// </summary>
        public static bool ArrivalPenalised(string? status, TimeSpan? lateBy, DateTime? clockIn, DateTime? clockOut)
        {
            var _lateMinutes = lateBy.HasValue ? (int)lateBy.Value.TotalMinutes : 0;
            return status == AttendanceStatus.LATE
                || (_lateMinutes >= 1 && (status == AttendanceStatus.HALF_DAY || status == AttendanceStatus.ABSENT))
                || (!clockIn.HasValue && clockOut.HasValue);
        }

        /// <summary>A day that can carry attendance counters at all (not leave / weekly off / holiday / exempt).</summary>
        public static bool IsCountedDay(string? status) =>
            status != AttendanceStatus.LEAVE && status != AttendanceStatus.WEEK_END
            && status != AttendanceStatus.HOLIDAY && status != AttendanceStatus.EXEMPT;

        /// <summary>
        /// Overtime eligibility is per employee (Master Employee "Overtime Allowed" tick); the
        /// policy only supplies the overtime rules. An exempt policy never has overtime.
        /// </summary>
        public static bool IsOvertimeAllowed(int? masterEmployeeId, HRPolicy? policy, DayClassificationRules rules) =>
            masterEmployeeId.HasValue
            && policy != null && policy.AttendanceRequired
            && rules.OvertimeAllowedEmployees.Contains(masterEmployeeId.Value);

        /// <summary>Effective policy for an employee: assigned-and-active ?? default (same rule as GetPolicyForEmployee).</summary>
        public static HRPolicy? ResolvePolicy(int? masterEmployeeId, DayClassificationRules rules)
        {
            HRPolicy? policy = null;
            if (masterEmployeeId.HasValue
                && rules.EmployeePolicyId.TryGetValue(masterEmployeeId.Value, out var policyId)
                && policyId.HasValue
                && rules.PoliciesById.TryGetValue(policyId.Value, out var assigned)
                && assigned.IsActive)
            {
                policy = assigned;
            }
            return policy ?? rules.DefaultPolicy;
        }

        /// <summary>
        /// Stamps the record's allowed times from the effective policy (+ seasonal window),
        /// recomputes hours/late/overtime, and sets the live status:
        /// exempt policy => EX; off day / holiday => P (no lateness concept);
        /// working day => the late-band outcome (P / LT / HD / A).
        /// </summary>
        /// <param name="netWorkedTimeOverride">
        /// Real worked time summed from paired ClockIn/ClockOut sessions across the whole day
        /// (e.g. in at 9, out at 10, in at 4, out at 6 => 3h, not the 9h first-to-last span).
        /// Only the punch-sync caller can compute this (it has the raw punch log); EOD and
        /// manual-correction callers pass null and keep CalculateAttendance's span-based value,
        /// since neither has a punch log to pair sessions from.
        /// </param>
        public static void ApplyPolicyClassification(EmployeeAttendanceRecord record, DayClassificationRules rules, TimeSpan? netWorkedTimeOverride = null)
        {
            // Reset every call — see MinimumHoursNote's own doc comment for why it can't
            // piggyback on DeductionNote's separate (EOD-owned) self-correcting cycle.
            record.MinimumHoursNote = null;

            // Approved-leave days are owned by the leave-reversal pipeline (see
            // AttendanceRecordRepo), which runs BEFORE this and already decides whether a
            // punch reverses the leave. A day left as LEAVE here must stay LEAVE — a punch
            // never silently downgrades it back to a worked-day status.
            if (record.AttendanceStatus == AttendanceStatus.LEAVE)
                return;

            var day = record.AttendanceDate.Date;

            var policy = ResolvePolicy(record.MasterEmployeeId, rules);

            // No policy configured at all: keep the raw PRESENT behaviour.
            if (policy == null)
            {
                record.CalculateAttendance();
                record.AttendanceStatus = AttendanceStatus.PRESENT;
                return;
            }

            // Attendance-exempt staff: punches are recorded but never classified.
            if (!policy.AttendanceRequired)
            {
                record.ClockInAllowedTime = null;
                record.ClockOutAllowedTime = null;
                record.ShiftStartTime = null;
                record.ShiftEndTime = null;
                record.CalculateAttendance();
                record.AttendanceStatus = AttendanceStatus.EXEMPT;
                record.Overtime = TimeSpan.Zero;
                record.IsOvertime = false;
                return;
            }

            // Seasonal window for this date: policy-specific beats global (All policies).
            var window = HRPolicyCalendar.PickWindow(rules.Windows, policy.Id, day);

            var shiftStart = window?.ShiftStartTime ?? policy.ShiftStartTime;
            var shiftEnd = window?.ShiftEndTime ?? policy.ShiftEndTime;
            var graceMinutes = window?.LateGraceMinutes ?? policy.LateGraceMinutes;
            var earlyGraceMinutes = window?.EarlyLeaveGraceMinutes ?? policy.EarlyLeaveGraceMinutes;

            // Weekly offs: the window's rows REPLACE the policy's while it is in force.
            var offs = HRPolicyCalendar.EffectiveOffs(policy, window);

            // Half-day weekly off (e.g. Saturday half day): only the first half of the shift is
            // worked, so the day ends at the shift's midpoint and the minimum-hours bar is halved.
            // Without this the half day was judged against the full shift and the full minimum
            // (a normal 5h Saturday came out Late/Absent for "not reaching 7h30m").
            // HR may set the end themselves ("Half Day Ends At", e.g. Saturday till 4:00 PM): the bar
            // is then the same share of the shift, and never more than a day worked within both
            // graces — staying inside what the policy allows must not count as a short day.
            var isHalfOff = HRPolicyCalendar.IsHalfWeeklyOff(day, offs);
            var minimumHours = policy.MinimumWorkingHours;
            if (isHalfOff && shiftStart.HasValue && shiftEnd.HasValue)
            {
                var setEnd = SetHalfDayEnd(day, policy, window, shiftStart.Value, shiftEnd.Value);
                if (setEnd.HasValue)
                {
                    var fullShift = HRPolicyCalendar.SinceShiftStart(shiftStart.Value, shiftEnd.Value);
                    var halfShift = HRPolicyCalendar.SinceShiftStart(shiftStart.Value, setEnd.Value);
                    var withinGrace = halfShift - TimeSpan.FromMinutes(graceMinutes + earlyGraceMinutes);
                    shiftEnd = setEnd;
                    if (minimumHours.HasValue)
                        minimumHours = Math.Min(minimumHours.Value * (decimal)(halfShift.TotalMinutes / fullShift.TotalMinutes),
                                                (decimal)withinGrace.TotalHours);
                }
                else
                {
                    shiftEnd = HalfShiftEnd(shiftStart.Value, shiftEnd.Value);
                    if (minimumHours.HasValue) minimumHours = minimumHours.Value / 2;
                }
            }

            // Off day / holiday / no shift configured: the punch still records worked time,
            // but there is no lateness concept — status stays PRESENT. (Day-type overtime
            // rates are payroll's concern, not classification's.)
            if (HRPolicyCalendar.IsHoliday(day, rules.Holidays) || HRPolicyCalendar.IsFullWeeklyOff(day, offs) || !shiftStart.HasValue)
            {
                record.ClockInAllowedTime = null;
                record.ClockOutAllowedTime = null;
                record.ShiftStartTime = null;
                record.ShiftEndTime = null;
                record.CalculateAttendance();
                record.AttendanceStatus = AttendanceStatus.PRESENT;
            }
            else
            {
                // Grace is absorbed into the allowed time, so LateBy measures minutes PAST
                // grace — exactly the scale the policy's late bands are defined on. The same on the
                // way out: the early grace is pulled off the allowed clock-out so EarlyLeaveBy only
                // measures departures MORE than the grace before shift end (0 grace = as before).
                // The REAL shift is stamped alongside: it is what every screen shows as Shift
                // Start / Shift End (grace never appears there) and what overtime is measured from.
                record.ShiftStartTime = shiftStart.Value;
                record.ShiftEndTime = shiftEnd;
                // Kept as a time of day (0–24h) — an overnight shift's grace can cross midnight
                // (23:55 + 10 min, or 00:15 − 30 min); CalculateAttendance puts it on the right day.
                record.ClockInAllowedTime = WrapTimeOfDay(shiftStart.Value + TimeSpan.FromMinutes(graceMinutes));
                record.ClockOutAllowedTime = shiftEnd.HasValue
                    ? WrapTimeOfDay(shiftEnd.Value - TimeSpan.FromMinutes(earlyGraceMinutes))
                    : shiftEnd;
                record.CalculateAttendance();

                // Replace the naive first-punch-to-last-punch span with the real worked time,
                // if the caller had a punch log to compute it from. LateBy/EarlyLeaveBy/Overtime
                // above are unaffected — they only ever read ClockInTime/ClockOutTime directly.
                if (netWorkedTimeOverride.HasValue)
                    record.TotalWorkingHours = netWorkedTimeOverride.Value;

                // Official late (HR, Update Attendance Record): the day counts as on time EVERYWHERE.
                // Clearing LateBy / IsLate here (not just the status) is what keeps every report,
                // counter, deduction and the One-Penalty-Per-Day check from seeing it as late.
                var _official = record.IsOfficialLate && record.ClockInTime.HasValue;
                if (_official)
                {
                    var _wasLate = record.LateBy ?? TimeSpan.Zero;
                    record.LateBy = TimeSpan.Zero;
                    record.IsLate = false;
                    record.MinimumHoursNote = "Official late" +
                        (_wasLate > TimeSpan.Zero ? $" (arrived {FormatHoursMinutes(_wasLate)} late)" : "") +
                        (string.IsNullOrWhiteSpace(record.OfficialLateReason) ? "." : " — " + record.OfficialLateReason!.Trim());
                }

                var lateMinutes = (int)(record.LateBy?.TotalMinutes ?? 0);

                var status = AttendanceStatus.PRESENT;
                if (lateMinutes > 0)
                {
                    var band = policy.LateBands
                        .FirstOrDefault(b => lateMinutes >= b.FromMinutes
                                          && (b.ToMinutes == null || lateMinutes <= b.ToMinutes));

                    status = band?.Result switch
                    {
                        AttendanceEventOutcome.CountAsLate => AttendanceStatus.LATE,
                        AttendanceEventOutcome.CountAsHalfDay => AttendanceStatus.HALF_DAY,
                        AttendanceEventOutcome.CountAsAbsent => AttendanceStatus.ABSENT,
                        // CountAsShortLeave / Ignore / no band hit => present; the short-leave
                        // COUNTER (and any deduction) is the EOD engine's job.
                        _ => AttendanceStatus.PRESENT
                    };

                    // A late-band outcome that costs more than a plain "Late" tag deserves an
                    // explanation on the record itself — otherwise a day with real punch times
                    // showing Absent/Half Day looks unexplained next to an ordinary Present day.
                    // Plain "Late" doesn't need this — the status name already says why.
                    if (band != null && (status == AttendanceStatus.HALF_DAY || status == AttendanceStatus.ABSENT))
                    {
                        var _bandRange = band.ToMinutes.HasValue ? $"{band.FromMinutes}–{band.ToMinutes} min" : $"{band.FromMinutes}+ min";
                        record.MinimumHoursNote =
                            $"Marked {StatusLabel(status)} — arrived {FormatHoursMinutes(record.LateBy!.Value)} late " +
                            $"(policy marks {_bandRange} late as {StatusLabel(status)}).";
                    }
                }

                // Both punches present, but the day's total hours still fell short of the
                // policy's minimum (e.g. arrived very late AND left at the usual time) — a
                // different problem than lateness, so it's checked last and can override
                // whatever the late band above decided; it's the final word on the day.
                if (!_official && minimumHours.HasValue && record.ClockInTime.HasValue && record.ClockOutTime.HasValue
                    && record.TotalWorkingHours.HasValue
                    && (decimal)record.TotalWorkingHours.Value.TotalHours < minimumHours.Value)
                {
                    var _statusBeforeOverride = status;
                    status = policy.MinimumWorkingHoursOutcome switch
                    {
                        AttendanceEventOutcome.CountAsAbsent => AttendanceStatus.ABSENT,
                        AttendanceEventOutcome.CountAsHalfDay => AttendanceStatus.HALF_DAY,
                        AttendanceEventOutcome.CountAsLate => AttendanceStatus.LATE,
                        _ => status
                    };

                    // Only worth explaining when the outcome actually changed something visible
                    // — Outcome=Ignore (or an unmapped raw value) leaves status untouched, so
                    // there is nothing on the day the employee would find confusing.
                    if (status != _statusBeforeOverride)
                    {
                        record.MinimumHoursNote =
                            $"Marked {StatusLabel(status)} — only {FormatHoursMinutes(record.TotalWorkingHours.Value)} worked " +
                            $"(policy requires {FormatHoursMinutes(TimeSpan.FromHours((double)minimumHours.Value))} minimum" +
                            (isHalfOff ? " on a half day" : "") + ").";
                    }
                }

                record.AttendanceStatus = status;
            }

            // Employee not ticked for overtime: staying late counts for nothing.
            if (!IsOvertimeAllowed(record.MasterEmployeeId, policy, rules))
            {
                record.Overtime = TimeSpan.Zero;
                record.IsOvertime = false;
            }
        }

        private static TimeSpan WrapTimeOfDay(TimeSpan t)
        {
            var _day = TimeSpan.FromDays(1);
            if (t < TimeSpan.Zero) return t + _day;
            return t >= _day ? t - _day : t;
        }

        /// <summary>
        /// The half-day end HR set for this date, when it falls inside the shift in force. A
        /// seasonal window can change the shift while the policy's rows stay: a time left outside
        /// it is ignored, and the day ends at the middle of the shift instead.
        /// </summary>
        private static TimeSpan? SetHalfDayEnd(DateTime day, HRPolicy policy, HRPolicySeasonalWindow? window, TimeSpan start, TimeSpan end)
        {
            var setEnd = HRPolicyCalendar.HalfDayEndTime(day, policy, window);
            return setEnd.HasValue && HRPolicyCalendar.IsInsideShift(start, end, setEnd.Value) ? setEnd : null;
        }

        /// <summary>End of a half-day shift: the midpoint of the full shift (overnight-safe).</summary>
        private static TimeSpan HalfShiftEnd(TimeSpan start, TimeSpan end)
        {
            var span = end - start;
            if (span < TimeSpan.Zero) span += TimeSpan.FromDays(1);   // overnight shift
            var half = start + TimeSpan.FromTicks(span.Ticks / 2);
            return half >= TimeSpan.FromDays(1) ? half - TimeSpan.FromDays(1) : half;
        }

        /// <summary>
        /// The REAL shift (no grace) an employee is expected to work on a date under their effective
        /// policy — seasonal window and half-day weekly offs applied exactly as
        /// <see cref="ApplyPolicyClassification"/> does. Null when the day has no shift to work:
        /// attendance-exempt policy, holiday, full weekly off, or no shift configured. Used where a
        /// day has no punched record to read the stamped shift from (e.g. an absent day).
        /// </summary>
        public static (TimeSpan Start, TimeSpan? End)? ResolveWorkingShift(HRPolicy policy, DayClassificationRules rules, DateTime day)
        {
            if (!policy.AttendanceRequired)
                return null;

            var window = HRPolicyCalendar.PickWindow(rules.Windows, policy.Id, day);
            var shiftStart = window?.ShiftStartTime ?? policy.ShiftStartTime;
            var shiftEnd = window?.ShiftEndTime ?? policy.ShiftEndTime;
            var offs = HRPolicyCalendar.EffectiveOffs(policy, window);

            if (!shiftStart.HasValue || HRPolicyCalendar.IsHoliday(day, rules.Holidays) || HRPolicyCalendar.IsFullWeeklyOff(day, offs))
                return null;

            if (shiftEnd.HasValue && HRPolicyCalendar.IsHalfWeeklyOff(day, offs))
                shiftEnd = SetHalfDayEnd(day, policy, window, shiftStart.Value, shiftEnd.Value)
                           ?? HalfShiftEnd(shiftStart.Value, shiftEnd.Value);

            return (shiftStart.Value, shiftEnd);
        }

        private static string StatusLabel(string status) => status switch
        {
            AttendanceStatus.ABSENT => "Absent",
            AttendanceStatus.HALF_DAY => "Half Day",
            AttendanceStatus.LATE => "Late",
            _ => status
        };

        private static string FormatHoursMinutes(TimeSpan t)
        {
            var _hours = (int)t.TotalHours;
            var _minutes = t.Minutes;
            return _minutes == 0 ? $"{_hours}h" : $"{_hours}h{_minutes:D2}m";
        }
    }
}
