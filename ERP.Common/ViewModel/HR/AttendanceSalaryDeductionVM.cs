namespace ERP.Common
{
    /// <summary>One row of the attendance-driven salary-deduction accrual — days owed
    /// against the employee's next payroll run, still unconsumed by any Salary Sheet.</summary>
    public class AttendanceSalaryDeductionVM
    {
        public int Id { get; set; }
        public int MasterEmployeeId { get; set; }
        public int Year { get; set; }
        public decimal Days { get; set; }
        public string? Remarks { get; set; }
        public DateTime CreationDate { get; set; }
        public DateTime? ConsumedForPayrollDate { get; set; }
    }
}
