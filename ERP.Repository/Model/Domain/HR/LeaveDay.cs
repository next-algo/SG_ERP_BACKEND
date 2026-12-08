using ERP.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// DETAIL row of a leave application: ONE requested day of the parent <see cref="Leave"/>.
    ///
    /// The apply flow expands the requested range into one row per day so that:
    ///   - HR can approve/reject each day independently (partial approval: 1-3 approved,
    ///     4-5 rejected => header becomes PartiallyApproved);
    ///   - paid/unpaid is resolved per day against the LeaveLedger balance (days within
    ///     the balance are paid, days beyond it unpaid — policy 9.7.4);
    ///   - the EOD attendance job reads THESE rows (never the header) when classifying a
    ///     closed day: Approved day => LEAVE, Rejected day + no punch => ABSENT.
    ///
    /// Pending rows also block the employee's available balance ("pendingBlocked") so two
    /// overlapping requests can't spend the same quota twice.
    /// </summary>
    public class LeaveDay : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        public int LeaveId { get; set; }

        [ForeignKey("LeaveId")]
        public Leave? Leave { get; set; }

        // The calendar day this row represents (date-only; one row per day of the range).
        public DateTime Date { get; set; }

        // Independent per-day state — the whole point of the header/detail split.
        public LeaveDayStatus DayStatus { get; set; } = LeaveDayStatus.Pending;

        // Resolved against the LeaveLedger balance: true => deducted from the leave balance,
        // false => unpaid (salary deduction: balance exhausted / probation, policy 10.7.2).
        public bool IsPaid { get; set; } = true;

        // 1.0 = full day, 0.5 = half day (policy 9.9). Ledger debits use this value.
        public decimal DayFraction { get; set; } = 1.0m;

        // True only when the EOD engine flipped this day from Approved to Cancelled
        // because a punch showed the employee actually attended — distinguishes a
        // system-driven reversal from a manual HR cancellation in the change log.
        public bool IsAutoReversed { get; set; } = false;
    }
}
