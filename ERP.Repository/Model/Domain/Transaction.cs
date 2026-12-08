using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Transaction : BaseEntity
    {
        [Column(Order = 1)]
        public int Id { get; set; }

        public int? HeaderId { get; set; }

        [ForeignKey("HeaderId")]
        public Header? Header { get; set; }

        [Column(Order = 2)]
        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }
        [Column(Order = 3)]
        [StringLength(4)]
        public string? CompanyCode { get; set; }
        [ForeignKey("CompanyCode")]
        public Branch? Company { get; set; }

        [Column(Order = 4)]
        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [Column(Order = 5)]
        [StringLength(3)]
        public string? Type { get; set; }

        [Column(Order = 6)]
        [StringLength(9)]
        public string? AccountCode { get; set; }

        [Column(Order = 7)]
        [StringLength(9)]
        public string? ReferenceCode { get; set; }

        [Column(Order = 8)]
        public string? Description { get; set; }

        [Column(Order = 9)]
        public double DebitAmount { get; set; }

        [Column(Order = 10)]
        public double CreditAmount { get; set; }

        public string? DigitalInvoiceNumber { get; set; }

        public double TaxAmount { get; set; }
        public double TaxAmountPerUnit { get; set; }

        public double FurtherTax { get; set; }
        public double FurtherTaxPerUnit { get; set; }

        public double IncomeTax { get; set; }
        public double IncomeTaxPerUnit { get; set; }

        public double DiscountAmount { get; set; }
        public double DiscountAmountPerUnit { get; set; }

        public string? OrderNumber { get; set; }
        public DateTime? OrderDate { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public string? ItemSerial { get; set; }

        public int Quantity { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        public double PurchaseRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }
        public double? AverageRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }
        public double? RetailRate { get; set; }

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

        //[NotMapped]
        //public double? CalculatedActualRate
        //{
        //    get
        //    {
        //        return
        //            PurchaseRate + HeadOfficeOverhead
        //            - (EarlyPaymentDiscount + SpecialDiscount + SlabDiscount + SellInIncentive + SellOutIncentive + Other1 + Other2 + AnnualIncentive);
        //    }
        //}

        public double CalculatedActualRate { get; private set; } // Read-only

        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }

        //Salesman Turnover
        public double SMTurnoverPercentage { get; set; }

        //Branch Manager Turnover
        public double BMTurnoverPercentage_Part1 { get; set; }
        public double BMTurnoverPercentage_Part2 { get; set; }

        [StringLength(2)]
        public string? StoreCode { get; set; }

        [ForeignKey("StoreCode")]
        public Store? Store { get; set; }

        //This fields is used in Item Movement
        public string? TransactionStatus { get; set; }

        [NotMapped]
        public bool IsSerialNumberRequired { get; set; }

        public List<string>? SerialNumbers { get; set; } = new List<string>();
        public ICollection<ItemSerialNumberHistory> ItemSerialNumberHistories { get; set; } = new List<ItemSerialNumberHistory>();

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
