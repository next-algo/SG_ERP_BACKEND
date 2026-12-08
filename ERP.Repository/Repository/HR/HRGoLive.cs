using ERP.Common;
using ERP.Common.Helper;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace ERP.Repository
{
    /// <summary>
    /// The HR module's GO-LIVE date and the leave settings tied to it (Global Settings → HR).
    ///
    /// Before go-live everything lived in the previous system, so:
    ///   - leave balances come in as an OPENING balance as of <see cref="Cutoff"/> (the day before);
    ///   - attendance day-close and deduction counters start AT the go-live date — prod holds
    ///     attendance going back years, which must never turn into deductions;
    ///   - leaves can't be applied for days before it (they're inside the opening balance).
    /// Unset = no cut-off anywhere (the old behaviour).
    /// </summary>
    public static class HRGoLive
    {
        private const string DATE_FORMAT = "yyyy-MM-dd";

        /// <summary>Go-live date, or null when not set.</summary>
        public static async Task<DateTime?> GetDate(DbContext dbContext)
        {
            var _raw = await dbContext.GlobalVariables.AsNoTracking()
                .Where(x => x.Key == Constants.HR_LIVE_FROM)
                .Select(x => x.Value)
                .FirstOrDefaultAsync();
            return Parse(_raw);
        }

        /// <summary>The opening-balance "as of" date — the last day in the previous system.</summary>
        public static DateTime Cutoff(DateTime liveFrom) => liveFrom.Date.AddDays(-1);

        /// <summary>Whether a leave balance may go below zero through an opening / adjustment.</summary>
        public static async Task<bool> AllowNegativeBalance(DbContext dbContext)
        {
            var _raw = await dbContext.GlobalVariables.AsNoTracking()
                .Where(x => x.Key == Constants.ALLOW_NEGATIVE_LEAVE_BALANCE)
                .Select(x => x.Value)
                .FirstOrDefaultAsync();
            return string.Equals(_raw?.Trim(), "true", StringComparison.OrdinalIgnoreCase);
        }

        /// <summary>Marker the opening save appends to an allocation it replaces (so Clear can restore it).</summary>
        public const string REPLACED_MARKER = " — replaced by the opening balance as of ";

        /// <summary>Has the HR module gone live (today on / after the go-live date)?</summary>
        public static bool IsLive(DateTime? liveFrom) => liveFrom.HasValue && _DateTime.Now().Date >= liveFrom.Value.Date;

        /// <summary>
        /// Why the go-live date can't move any more (null = it still can). Before go-live HR
        /// may enter / import / test openings and still shift the date; it locks once HR is
        /// live, or once leave / adjustments are posted against an opening balance.
        /// </summary>
        public static async Task<string?> LockReason(DbContext dbContext)
        {
            var _hasOpenings = await dbContext.LeaveLedgers.AsNoTracking()
                .AnyAsync(x => x.EntryType == LeaveLedgerEntryType.Opening);
            if (!_hasOpenings)
                return null;

            var _current = await GetDate(dbContext);
            if (IsLive(_current))
                return $"HR is live since {_current:dd MMM yyyy} and opening balances are in use.";

            if (await UsedOpeningCount(dbContext) > 0)
                return "leave is already posted against opening balances.";

            return null;
        }

        /// <summary>Employee + leave type cells whose opening already has LEAVE posted (approved / cancelled).</summary>
        public static async Task<int> UsedOpeningCount(DbContext dbContext)
        {
            var _usage = new[] { LeaveLedgerEntryType.Debit, LeaveLedgerEntryType.CreditBack };
            return await dbContext.LeaveLedgers.AsNoTracking()
                .Where(o => o.EntryType == LeaveLedgerEntryType.Opening
                         && dbContext.LeaveLedgers.Any(u => u.MasterEmployeeId == o.MasterEmployeeId
                                                         && u.LeaveTypeId == o.LeaveTypeId
                                                         && _usage.Contains(u.EntryType)))
                .Select(o => new { o.MasterEmployeeId, o.LeaveTypeId })
                .Distinct()
                .CountAsync();
        }

        /// <summary>
        /// Rejects an invalid go-live date, or a change that would leave entered opening
        /// balances on the wrong footing: once HR is live / openings are in use (see
        /// <see cref="LockReason"/>), or a move into a DIFFERENT leave year (openings are keyed
        /// on the cut-off's leave year — clear them first). Called by the Global-Settings save.
        /// </summary>
        public static async Task EnsureCanSet(DbContext dbContext, string? value)
        {
            var _new = Parse(value);
            if (!string.IsNullOrWhiteSpace(value) && _new == null)
                throw new Exception("HR Live From must be a valid date.");

            var _current = await GetDate(dbContext);
            if (_new == _current)
                return;

            var _hasOpenings = await dbContext.LeaveLedgers.AsNoTracking()
                .AnyAsync(x => x.EntryType == LeaveLedgerEntryType.Opening);
            if (!_hasOpenings)
                return;

            var _reason = await LockReason(dbContext);
            if (_reason != null)
                throw new Exception($"HR Live From can't be changed — {_reason}");

            if (_new == null)
                throw new Exception("HR Live From can't be cleared while opening balances exist — clear them first (Leave Opening Balance → Clear all).");

            if (_current.HasValue)
            {
                var _sm = await LeaveYear.GetStartMonth(dbContext);
                if (LeaveYear.Of(Cutoff(_new.Value), _sm) != LeaveYear.Of(Cutoff(_current.Value), _sm))
                    throw new Exception("The new date moves the opening balances into a different leave year — " +
                                        "clear them first (Leave Opening Balance → Clear all), then change the date.");
            }
        }

        /// <summary>Normalised storage form of a date.</summary>
        public static string Format(DateTime date) => date.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);

        private static DateTime? Parse(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return null;
            var _s = raw.Trim();
            // Stored as yyyy-MM-dd; tolerate an ISO timestamp from a date picker.
            if (_s.Length > 10) _s = _s.Substring(0, 10);
            return DateTime.TryParseExact(_s, DATE_FORMAT, CultureInfo.InvariantCulture, DateTimeStyles.None, out var _d)
                ? _d.Date : null;
        }
    }
}
