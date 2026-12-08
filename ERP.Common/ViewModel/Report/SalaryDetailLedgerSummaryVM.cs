namespace ERP.Common
{
    public class SalaryDetailLedgerSummaryVM
    {
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public string? EmployeeStatus { get; set; }
        public string? TransactionNumber { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? TransactionType { get; set; }

        public string? BankAccountNumber { get; set; }
        public string? AccountTitle { get; set; }
        public string? CNIC { get; set; }

        public double? MonthlySalary { get; set; } = 0;
        public double? Days { get; set; } = 0;
        public double? SalaryAmount { get; set; } = 0;
        public double? IncentiveAmount { get; set; } = 0;
        public double? OverTime { get; set; } = 0;
        public double? Welfare { get; set; } = 0;
        public double? ExtraWelfare { get; set; } = 0;
        public double GrossAmount
        {
            get
            {
                return (MonthlySalary ?? 0)
                     + (SalaryAmount ?? 0)
                     + (IncentiveAmount ?? 0)
                     + (OverTime ?? 0)
                     + (Welfare ?? 0)
                     + (ExtraWelfare ?? 0);
            }
        }

        public double TaxAmount { get; set; } = 0;
        public double? EOBAmount { get; set; } = 0;
        public double? InsuranceAmount { get; set; } = 0;
        public double? AdvanceAmount { get; set; } = 0;
        public double? LoanDeduction { get; set; } = 0;
        public double? OtherDeductionAmount { get; set; } = 0;
        public double NetAmount
        {
            get
            {
                return GrossAmount
                     - TaxAmount
                     - (EOBAmount ?? 0)
                     - (InsuranceAmount ?? 0)
                     - (AdvanceAmount ?? 0)
                     - (LoanDeduction ?? 0)
                     - (OtherDeductionAmount ?? 0);
            }
        }
    }
}
