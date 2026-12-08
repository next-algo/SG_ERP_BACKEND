namespace ERP.Common
{
    /// <summary>
    /// One balance card: an employee's position in ONE leave type. Everything derives
    /// from the LeaveLedger rows (+ pending LeaveDay rows for the blocked figure).
    /// </summary>
    public class LeaveBalanceVM
    {
        public int LeaveTypeId { get; set; }
        public string? LeaveTypeName { get; set; }

        // Config echoes (drive the card's display rules on the apply screen).
        public bool IsYearlyAllocation { get; set; }
        public bool OncePerEmployment { get; set; }
        // Fresh QuotaDays on every request (Death / Maternity) — Used is history only.
        public bool IsPerRequestQuota { get; set; }
        public bool IsPaid { get; set; }
        public decimal QuotaDays { get; set; }

        // ---------- Ledger figures (current year for yearly types, lifetime otherwise) ----------
        // Allocation + CarryForward credits.
        public decimal Allocated { get; set; }

        // CarryForward portion of Allocated (display: "26 + 10 carried").
        public decimal CarriedForward { get; set; }

        // Debits from approved leave days (positive number for display).
        public decimal Used { get; set; }

        // Deductions written by the attendance engine (lates/half-days policy 9.8).
        public decimal AttendanceDeducted { get; set; }

        // Credited back from cancellations.
        public decimal CreditedBack { get; set; }

        // Go-live opening balance (signed). Yearly: days left on the cut-off date (already
        // inside Allocated). Event types: minus the days used before go-live.
        public decimal Opening { get; set; }

        // Net manual HR adjustments (signed).
        public decimal Adjusted { get; set; }

        // Net ledger balance = SUM(all rows). For event/once types: Quota - lifetime used.
        public decimal Balance { get; set; }

        // Day fractions sitting in PENDING requests — not yet in the ledger but reserved,
        // so a second overlapping request can't spend the same quota.
        public decimal PendingBlocked { get; set; }

        // What the employee can actually apply for as PAID right now.
        public decimal Available { get; set; }
    }
}
