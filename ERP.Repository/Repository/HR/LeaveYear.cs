using ERP.Common;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    /// <summary>
    /// The company's LEAVE YEAR — one place for every piece of leave maths (allocation, carry
    /// forward, balance, apply / approve / cancel, attendance-deduction counters).
    ///
    /// The start month is a company-wide Global Setting (<see cref="Constants.LEAVE_YEAR_START_MONTH"/>,
    /// default January). A leave year is labelled by the calendar year it STARTS in:
    ///   start = January → 2026 = 01 Jan 2026 – 31 Dec 2026   (label "2026")
    ///   start = July    → 2026 = 01 Jul 2026 – 30 Jun 2027   (label "2026-27")
    /// LeaveLedger.Year stores that label number, so with a January start nothing changes
    /// from the old calendar-year behaviour.
    /// </summary>
    public static class LeaveYear
    {
        /// <summary>Configured start month (1–12); January when unset or invalid.</summary>
        public static async Task<int> GetStartMonth(DbContext dbContext)
        {
            var _raw = await dbContext.GlobalVariables
                .AsNoTracking()
                .Where(x => x.Key == Constants.LEAVE_YEAR_START_MONTH)
                .Select(x => x.Value)
                .FirstOrDefaultAsync();

            return int.TryParse(_raw?.Trim(), out var _m) && _m >= 1 && _m <= 12 ? _m : 1;
        }

        /// <summary>
        /// Allocation / carry-forward rows already in the leave ledger. Once there is ANY, the
        /// start month is LOCKED: those rows' Year would silently change meaning (Jan–Dec ↔
        /// Jul–Jun …), shifting balances, carry forward and deductions. A real change of leave
        /// year needs a transition (short / long year), not a settings flip.
        /// </summary>
        public static Task<int> AllocatedRowCount(DbContext dbContext)
            => dbContext.LeaveLedgers.AsNoTracking()
                .CountAsync(x => x.EntryType == LeaveLedgerEntryType.Allocation
                              || x.EntryType == LeaveLedgerEntryType.CarryForward
                              || x.EntryType == LeaveLedgerEntryType.Opening);

        /// <summary>
        /// Rejects an invalid or locked change of the start month (throws with a user-facing
        /// message). Called by the generic Global-Settings save, so no path can bypass it.
        /// </summary>
        public static async Task EnsureCanSetStartMonth(DbContext dbContext, string? value)
        {
            if (!int.TryParse(value?.Trim(), out var _month) || _month < 1 || _month > 12)
                throw new Exception("Leave Year Starts In must be a month from 1 (January) to 12 (December).");

            var _current = await GetStartMonth(dbContext);
            if (_month == _current)
                return;

            var _rows = await AllocatedRowCount(dbContext);
            if (_rows > 0)
                throw new Exception($"The leave year can't be changed after leaves are allocated ({_rows} allocation entries exist). " +
                                    "Changing it would move existing balances, carry forward and deductions into a different leave year.");
        }

        /// <summary>The leave year a date falls in.</summary>
        public static int Of(DateTime date, int startMonth)
            => date.Month >= startMonth ? date.Year : date.Year - 1;

        /// <summary>First day of a leave year.</summary>
        public static DateTime Start(int year, int startMonth) => new DateTime(year, startMonth, 1);

        /// <summary>Last day of a leave year.</summary>
        public static DateTime End(int year, int startMonth) => Start(year, startMonth).AddYears(1).AddDays(-1);

        /// <summary>"2026" for a January start, "2026-27" otherwise.</summary>
        public static string Label(int year, int startMonth)
            => startMonth == 1 ? year.ToString() : $"{year}-{(year + 1) % 100:00}";

        /// <summary>
        /// Months of the leave year left from a joining date — the join month counts as a full
        /// month (same rule the pro-rata always used). 12 when the date is on / before the start.
        /// </summary>
        public static int MonthsRemaining(DateTime joinDate, int year, int startMonth)
        {
            var _start = Start(year, startMonth);
            if (joinDate <= _start) return 12;
            var _elapsed = (joinDate.Year - _start.Year) * 12 + joinDate.Month - _start.Month;
            return Math.Clamp(12 - _elapsed, 0, 12);
        }
    }
}
