using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class EmployeeVM
    {
        public int Id { get; set; }
        [StringLength(4)]
        public string? Code { get; set; }
        public string? BranchCode { get; set; }

        private string? _branchName;
        [StringLength(40)]
        public string? BranchName
        {
            get => string.IsNullOrEmpty(_branchName?.Trim()) ? null : _branchName?.Trim();
            set => _branchName = value;
        }
        public int? MasterEmployeeId { get; set; }
        // Linked master's Emp No (read-only, for display) — not the same number as MasterEmployeeId.
        public int? MasterEmpNo { get; set; }

        [StringLength(40)]
        public string Name { get; set; } = string.Empty;

        [StringLength(3)]
        public string? DepartmentCode { get; set; }
        public string? Department { get; set; }

        [StringLength(3)]
        public string? DesignationCode { get; set; }
        public string? Designation { get; set; }

        [StringLength(10)]
        public string? Abbreviation { get; set; }

        [StringLength(40)]
        public string? FatherName { get; set; }

        [StringLength(100)]
        public string? Address { get; set; }

        [StringLength(40)]
        public string? PhoneNumber { get; set; }

        [StringLength(20)]
        public string? NICNumber { get; set; }

        [StringLength(30)]
        public string? BankAccount { get; set; }

        [StringLength(40)]
        public string? AccountTitle { get; set; }

        [StringLength(30)]
        public string? BankAccount2 { get; set; }

        [StringLength(40)]
        public string? AccountTitle2 { get; set; }

        public DateTime? DOJ { get; set; }
        [StringLength(40)]
        public string? LeaveRemarks { get; set; }
        public DateTime? LeaveDate { get; set; }
        public double? Salary { get; set; }
        public double? IncentiveAmount { get; set; }
        public char? AutoIncentiveStatus { get; set; }
        public double? LoanDeduction { get; set; }
        public double? TaxAmount { get; set; }
        public char? AutoTaxAmountStatus { get; set; }
        [StringLength(20)]
        public string? EOBNumber { get; set; }
        public double? EOBAmount { get; set; }
        public double? InsuranceAmount { get; set; }
        public double? CreditCommission { get; set; }
        public double? CashCommission { get; set; }
        public double? InstallmentCommission { get; set; }
        [StringLength(9)]
        public string? CreditCode { get; set; }
        public string? CreditCodeName { get; set; }
        public double? CreditLimit { get; set; }
        [StringLength(9)]
        public string? AdvanceCode { get; set; }
        public string? AdvanceCodeName { get; set; }
        [StringLength(9)]
        public string? LoanCode { get; set; }
        public string? LoanCodeName { get; set; }
        [StringLength(9)]
        public string? IncentiveCode { get; set; }
        public string? IncentiveCodeName { get; set; }
        public double? HoldCommissionPercentage { get; set; }

        [StringLength(9)]
        public string? ExpenseCode { get; set; }
        public string? ExpenseCodeName { get; set; }
        [StringLength(9)]
        public string? ProfitCode { get; set; }
        public string? ProfitCodeName { get; set; }
        [StringLength(9)]
        public string? DeliveryCode { get; set; }
        public string? DeliveryCodeName { get; set; }
        [StringLength(9)]
        public string? CreditCardCode { get; set; }
        public string? CreditCardCodeName { get; set; }
        [StringLength(9)]
        public string? OtherCode { get; set; }
        [StringLength(9)]
        public string? DiscountCode { get; set; }
        public string? DiscountCodeName { get; set; }

        [StringLength(1)]
        public string? WelfareStatus { get; set; }
        public double? WelfareAmount { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; }

        [StringLength(1)]
        public string? SalemanStatus { get; set; }

        [StringLength(1)]
        public string? SalesCommissionStatus { get; set; }

        [StringLength(1)]
        public string? InstallmentCommissionStatus { get; set; }

        [StringLength(1)]
        public string? TurnOverCommissionStatus { get; set; }

        [StringLength(1)]
        public string? FixCommissionStatus { get; set; }
        [StringLength(1)]
        public string? CashHOCommissionStatus { get; set; }

        [StringLength(1)]
        public string? GreaterThanFixStatus { get; set; }
    }
}
