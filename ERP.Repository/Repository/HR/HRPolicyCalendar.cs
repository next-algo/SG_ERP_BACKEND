using ERP.Common;
using ERP.Repository.Model.Domain.HR;

namespace ERP.Repository
{
    /// <summary>
    /// Shared calendar math over a policy's weekly offs, seasonal windows and the Holiday
    /// table. Consumers: punch-time classification (AttendanceRecordRepo), the leave Apply
    /// day-expansion (LeaveRepo) and later the EOD engine — one implementation for all.
    /// </summary>
    internal static class HRPolicyCalendar
    {
        /// <summary>Dated rows cover [FromDate, ToDate ?? FromDate]; recurring rows match month/day.</summary>
        public static bool IsHoliday(DateTime day, IEnumerable<Holiday> holidays)
        {
            foreach (var h in holidays)
            {
                if (h.IsRecurringAnnually)
                {
                    if (h.RecurMonth == day.Month && h.RecurDay == day.Day)
                        return true;
                }
                else if (h.FromDate.Date <= day && day <= (h.ToDate ?? h.FromDate).Date)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// The seasonal window in force for this policy on this date; a policy-specific
        /// window beats a global (PolicyId null) one.
        /// </summary>
        public static HRPolicySeasonalWindow? PickWindow(IEnumerable<HRPolicySeasonalWindow> windows, int policyId, DateTime day)
        {
            return windows
                .Where(w => w.FromDate.Date <= day && day <= w.ToDate.Date)
                .Where(w => w.PolicyId == null || w.PolicyId == policyId)
                .OrderByDescending(w => w.PolicyId.HasValue)
                .FirstOrDefault();
        }

        /// <summary>
        /// The weekly-off rows in force: the window's rows REPLACE the policy's while it
        /// is active (replace, not merge — so offs can also be removed for the window).
        /// </summary>
        public static IEnumerable<(int DayOfWeek, WeeklyOffType OffType, WeekPattern WeekPattern)> EffectiveOffs(
            HRPolicy policy, HRPolicySeasonalWindow? window)
        {
            return (window != null && window.WindowOffs.Count > 0)
                ? window.WindowOffs.Select(o => (o.DayOfWeek, o.OffType, o.WeekPattern))
                : policy.WeeklyOffs.Select(o => (o.DayOfWeek, o.OffType, o.WeekPattern));
        }

        /// <summary>
        /// Does any FULL-day weekly-off row match this date? Half-day offs still count as
        /// working days for classification (the morning shift starts as usual).
        /// WeekPattern maps to the day's occurrence within its month (2nd Saturday etc.).
        /// </summary>
        public static bool IsFullWeeklyOff(DateTime day, IEnumerable<(int DayOfWeek, WeeklyOffType OffType, WeekPattern WeekPattern)> offs)
            => MatchesOff(day, offs, WeeklyOffType.FullDay);

        /// <summary>
        /// Does a HALF-day weekly-off row match this date (and no full-day row)? The employee
        /// works the first half of the shift only, so the classifier shortens the shift end
        /// and the minimum-hours bar for that day.
        /// </summary>
        public static bool IsHalfWeeklyOff(DateTime day, IEnumerable<(int DayOfWeek, WeeklyOffType OffType, WeekPattern WeekPattern)> offs)
            => !MatchesOff(day, offs, WeeklyOffType.FullDay) && MatchesOff(day, offs, WeeklyOffType.HalfDay);

        /// <summary>
        /// The time HR set for this date's half-day row ("Half Day Ends At"), from the rows in
        /// force (same replace rule as <see cref="EffectiveOffs"/>). Null = none set.
        /// </summary>
        public static TimeSpan? HalfDayEndTime(DateTime day, HRPolicy policy, HRPolicySeasonalWindow? window)
        {
            var rows = (window != null && window.WindowOffs.Count > 0)
                ? window.WindowOffs.Select(o => (o.DayOfWeek, o.OffType, o.WeekPattern, o.HalfDayEndTime))
                : policy.WeeklyOffs.Select(o => (o.DayOfWeek, o.OffType, o.WeekPattern, o.HalfDayEndTime));

            foreach (var row in rows)
            {
                if (row.HalfDayEndTime.HasValue && row.OffType == WeeklyOffType.HalfDay
                    && row.DayOfWeek == (int)day.DayOfWeek && MatchesWeek(day, row.WeekPattern))
                    return row.HalfDayEndTime;
            }
            return null;
        }

        /// <summary>How far into the shift a time of day falls (a night shift crosses midnight).</summary>
        public static TimeSpan SinceShiftStart(TimeSpan shiftStart, TimeSpan time)
        {
            var since = time - shiftStart;
            return since < TimeSpan.Zero ? since + TimeSpan.FromDays(1) : since;
        }

        /// <summary>Does this time of day fall strictly between the shift's start and end?</summary>
        public static bool IsInsideShift(TimeSpan shiftStart, TimeSpan shiftEnd, TimeSpan time)
        {
            var since = SinceShiftStart(shiftStart, time);
            return since > TimeSpan.Zero && since < SinceShiftStart(shiftStart, shiftEnd);
        }

        private static bool MatchesOff(DateTime day, IEnumerable<(int DayOfWeek, WeeklyOffType OffType, WeekPattern WeekPattern)> offs, WeeklyOffType offType)
        {
            foreach (var off in offs)
            {
                if (off.DayOfWeek != (int)day.DayOfWeek || off.OffType != offType)
                    continue;

                if (MatchesWeek(day, off.WeekPattern))
                    return true;
            }
            return false;
        }

        private static bool MatchesWeek(DateTime day, WeekPattern weekPattern)
        {
            // 1-based occurrence of this weekday within the month (11th => 2nd occurrence).
            var occurrence = (day.Day - 1) / 7 + 1;
            var isLastOccurrence = day.Day + 7 > DateTime.DaysInMonth(day.Year, day.Month);

            return weekPattern switch
            {
                WeekPattern.All => true,
                WeekPattern.First => occurrence == 1,
                WeekPattern.Second => occurrence == 2,
                WeekPattern.Third => occurrence == 3,
                WeekPattern.Fourth => occurrence == 4,
                WeekPattern.Last => isLastOccurrence,
                WeekPattern.Odd => occurrence % 2 == 1,
                WeekPattern.Even => occurrence % 2 == 0,
                _ => false
            };
        }
    }
}
