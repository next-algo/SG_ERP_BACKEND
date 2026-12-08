namespace ERP.Common
{
    public class LeaveDayVM
    {
        public int Id { get; set; }
        public int LeaveId { get; set; }

        // The calendar day this row represents (date-only).
        public DateTime Date { get; set; }

        // Enum name (Pending / Approved / Rejected / Cancelled). AutoMapper converts
        // to/from the LeaveDayStatus enum on the entity.
        public string? DayStatus { get; set; }

        // true => deducted from the leave balance; false => unpaid (salary deduction).
        public bool IsPaid { get; set; } = true;

        // 1.0 = full day, 0.5 = half day.
        public decimal DayFraction { get; set; } = 1.0m;

        // True when the EOD engine auto-cancelled this day (employee attended despite
        // approved leave) rather than HR manually cancelling it.
        public bool IsAutoReversed { get; set; } = false;
    }
}
