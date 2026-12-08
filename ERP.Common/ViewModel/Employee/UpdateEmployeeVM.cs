using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class UpdateEmployeeVM
    {
        public int Id { get; set; }
        [StringLength(40)]
        public string Name { get; set; } = string.Empty;

        [StringLength(3)]
        public string? DepartmentCode { get; set; }

        [StringLength(3)]
        public string? DesignationCode { get; set; }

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

        [StringLength(20)]
        public string? BankAccount { get; set; }

        [StringLength(40)]
        public string? AccountTitle { get; set; }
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
        public double? CreditCommission { get; set; }
        public double? CashCommission { get; set; }
        public double? InstallmentCommission { get; set; }
        [StringLength(9)]
        public string? CreditCode { get; set; }
        public double? CreditLimit { get; set; }
        [StringLength(9)]
        public string? AdvanceCode { get; set; }
        [StringLength(9)]
        public string? LoanCode { get; set; }
        [StringLength(9)]
        public string? IncentiveCode { get; set; }
        [StringLength(9)]
        public string? ExpenseCode { get; set; }
        [StringLength(9)]
        public string? ProfitCode { get; set; }
        [StringLength(9)]
        public string? DeliveryCode { get; set; }
        [StringLength(9)]
        public string? CreditCardCode { get; set; }
        [StringLength(9)]
        public string? OtherCode { get; set; }
        [StringLength(9)]
        public string? DiscountCode { get; set; }
        [StringLength(1)]
        public string? WelfareStatus { get; set; }
        public double? WelfareAmount { get; set; }
        public int Status { get; set; }
    }
}
