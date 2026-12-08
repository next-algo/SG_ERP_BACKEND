using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Employee : BaseEntity
    {
        public int Id { get; set; }
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(4)]
        public string Code { get; set; } = string.Empty;

        [StringLength(40)]
        public string Name { get; set; } = string.Empty;

        [StringLength(3)]
        public string? DepartmentCode { get; set; }

        [ForeignKey("DepartmentCode")]
        public Department? Department { get; set; }


        // FK to MasterEmployees.Id — links this branch-level employee to the HR master record.
        public int? MasterEmployeeId { get; set; }

        [ForeignKey("MasterEmployeeId")]
        public MasterEmployee? MasterEmployees { get; set; }

        // The linked master's Emp No — what users see and type on the Employee screen.
        // MasterEmployeeId is the master's Id; the two are different numbers.
        [NotMapped]
        public int? MasterEmpNo { get; set; }

        [StringLength(3)]
        public string? DesignationCode { get; set; }

        [ForeignKey("DesignationCode")]
        public Designation? Designation { get; set; }

        [StringLength(15)]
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
        public double? CreditLimit { get; set; }
        [StringLength(9)]
        public string? AdvanceCode { get; set; }
        [StringLength(9)]
        public string? LoanCode { get; set; }
        [StringLength(9)]
        public string? IncentiveCode { get; set; }

        public double HoldCommissionPercentage { get; set; } = 0;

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

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();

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
