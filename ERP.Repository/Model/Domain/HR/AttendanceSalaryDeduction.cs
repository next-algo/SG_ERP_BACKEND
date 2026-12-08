using ERP.Common;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    /// <summary>
    /// Insert-only accrual of attendance-driven SALARY deductions — days owed against the
    /// employee's next payroll run. Deliberately separate from LeaveLedger: leave-balance
    /// rows there track leave ENTITLEMENT (labour-law-auditable), while this table tracks
    /// PAYROLL money owed — mixing the two (even under a dedicated "unpaid" leave type)
    /// muddies both audit trails and ties the deduction to the wrong cycle (leave year vs
    /// pay period). Matches how mature HR/payroll systems bridge attendance to pay: a
    /// pending-adjustment queue, consumed once per pay run — no payroll module exists here
    /// yet (Step 14), so rows just accrue until a future Salary Sheet step reads them.
    /// </summary>
    public class AttendanceSalaryDeduction : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // FK to MasterEmployees.Id (same FK convention as every other HR table).
        public int MasterEmployeeId { get; set; }

        [ForeignKey("MasterEmployeeId")]
        public MasterEmployee? MasterEmployees { get; set; }

        // The leave-year window this accrual was computed against (matches
        // ReevaluateDeductions' own Year parameter, not a pay period — the future Salary
        // Sheet step decides which pay period consumes an outstanding row).
        public int Year { get; set; }

        // Signed day count: positive = owed, negative = a correction giving days back
        // (e.g. a day's status changed after the fact and less is owed than before).
        public decimal Days { get; set; }

        public string? Remarks { get; set; }

        // Set once a future Salary Sheet step subtracts this row from that month's paid
        // days and finalizes payroll — null means still outstanding.
        public DateTime? ConsumedForPayrollDate { get; set; }
    }
}
