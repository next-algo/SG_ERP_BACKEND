using ERP.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// One INSERT-ONLY balance transaction of an employee's leave account, per LeaveType
    /// and (for recurring types) per year. The balance is never stored anywhere — it is
    /// always SUM(Days) over the relevant rows, so it can never drift out of sync and every
    /// number on a balance card traces back to a row here.
    ///
    /// Rules:
    ///   - Rows are NEVER updated or deleted. A cancellation of an approved leave writes a
    ///     compensating CreditBack row (like a reversal voucher in the GL), keeping months
    ///     whose payroll already ran untouched.
    ///   - Yearly types (LeaveType.IsYearlyAllocation): the allocation job credits
    ///     Allocation (+quota) and CarryForward rows each year; balance is per-year.
    ///   - Event/once types (Hajj, Marriage, Maternity...): no yearly credit; balance =
    ///     QuotaDays - lifetime debits.
    ///   - Pending LeaveDay rows are NOT in the ledger; they "block" balance on the balance
    ///     card (pendingBlocked) so two overlapping requests can't spend the same quota.
    /// </summary>
    public class LeaveLedger : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // The employee this transaction belongs to (FK to MasterEmployees.Id).
        public int MasterEmployeeId { get; set; }

        [ForeignKey("MasterEmployeeId")]
        public MasterEmployee? MasterEmployees { get; set; }

        public int LeaveTypeId { get; set; }

        [ForeignKey("LeaveTypeId")]
        public LeaveType? LeaveType { get; set; }

        // The leave year the transaction belongs to (calendar year per policy 10.1.1).
        public int Year { get; set; }

        public LeaveLedgerEntryType EntryType { get; set; }

        // Signed day count: credits positive (+26 Allocation), debits negative (-3 Debit).
        // Decimal so half-day fractions flow through (0.5).
        public decimal Days { get; set; }

        // The leave request that caused a Debit / CreditBack row. null for allocations
        // and attendance deductions.
        public int? RefLeaveId { get; set; }

        [ForeignKey("RefLeaveId")]
        public Leave? RefLeave { get; set; }

        public string? Remarks { get; set; }
    }
}
