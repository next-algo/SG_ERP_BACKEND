using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class SalaryLedgerReportVM
    {
        public DateTime? DateTime { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }

        public string? BankAccountNumber { get; set; }
        public string? AccountTitle { get; set; }
        public string? CNIC { get; set; }

        //Employee Salary Fields
        [StringLength(3)]
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public double? MonthlySalary { get; set; } = 0;
        public double? SalaryAmount { get; set; } = 0;
        public double? EmployeeDay { get; set; } = 0;
        public double? IncentiveAmount { get; set; } = 0;
        public double? OverTime { get; set; } = 0;
        public double? GrossAmount { get; set; } = 0;
        public double TaxAmount { get; set; } = 0;
        public double? EOBAmount { get; set; } = 0;
        public double? InsuranceAmount { get; set; } = 0;
        public double? AdvanceAmount { get; set; } = 0;
        public double? LoanDeduction { get; set; } = 0;
        public double NetAmount { get; set; } = 0;
    }
}
