using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Detail : BaseEntity
    {
        public int Id { get; set; }
        public int? HeaderId { get; set; }

        [ForeignKey("HeaderId")]
        public Header? Header { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(9)]
        public string? AccountCode { get; set; }

        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        public string? Description { get; set; }

        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public double TaxAmount { get; set; }
        public double NetAmount { get; set; }


        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        //Employee Salary Fields
        public double? EmployeeDay { get; set; }
        public double? SalaryAmount { get; set; }
        public double? IncentiveAmount { get; set; }
        public double? OverTime { get; set; }
        public double? GrossAmount { get; set; }
        public double? EOBAmount { get; set; }
        public double? InsuranceAmount { get; set; }
        public double? OtherDeduction { get; set; }
        public double? LoanDeduction { get; set; }
        public double? AdvanceAmount { get; set; }
        public double DiscountAmount { get; set; }
        public double IncomeTax { get; set; }

        public string? OrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public int Quantity { get; set; }

        public double? PurchaseRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }

        public double? SalesmanCommission { get; set; }

        //Discount Columns
        public double EarlyPaymentDiscount { get; set; }
        public double RebateDiscount { get; set; }
        public double SpecialDiscount { get; set; }
        public double SlabDiscount { get; set; }
        public double SellInIncentive { get; set; }
        public double SellOutIncentive { get; set; }
        public double QuarterDiscount { get; set; }
        public double TourDiscount { get; set; }
        public double Other1 { get; set; }
        public double Other2 { get; set; }
        public double Other3 { get; set; }
        public double Other4 { get; set; }
        public double Other5 { get; set; }
        public double AnnualIncentive { get; set; }
        public double HeadOfficeOverhead { get; set; }

        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }
        public double? RetailRate { get; set; }

        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }

        //Salesman Turnover
        public double SMTurnoverPercentage { get; set; }

        //Branch Manager Turnover
        public double BMTurnoverPercentage_Part1 { get; set; }
        public double BMTurnoverPercentage_Part2 { get; set; }

        public double? TaxRate { get; set; }

        [StringLength(2)]
        public string? StoreCode { get; set; }

        [ForeignKey("StoreCode")]
        public Store? Store { get; set; }

        [NotMapped]
        public bool IsSerialNumberRequired { get; set; }

        public List<string>? SerialNumbers { get; set; } = new List<string>();

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
