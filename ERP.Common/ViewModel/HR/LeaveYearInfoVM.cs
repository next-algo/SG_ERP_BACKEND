namespace ERP.Common
{
    /// <summary>
    /// The company's current leave year (Global Settings start month) and whether the start
    /// month is locked — locked once any allocation / carry-forward row exists in the ledger.
    /// </summary>
    public class LeaveYearInfoVM
    {
        public int StartMonth { get; set; }
        public int CurrentYear { get; set; }       // leave year label number (year it starts in)
        public string Label { get; set; } = "";    // "2026" or "2026-27"
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public int AllocationRows { get; set; }
        public bool IsLocked { get; set; }

        // HR go-live date — still movable before go-live (within the same leave year), locked
        // once HR is live or leave is posted against an opening balance.
        public int OpeningRows { get; set; }
        public bool IsLiveFromLocked { get; set; }
        public string? LiveFromLockReason { get; set; }
    }
}
