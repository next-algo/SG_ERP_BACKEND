using ERP.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Item : BaseEntity
    {
        [Column(Order = 1)]
        [StringLength(15)]
        [Key]
        public string ItemCode { get; set; } = string.Empty;

        [Column(Order = 2)]
        [StringLength(60)]
        public string ItemDescription { get; set; } = string.Empty;

        [Column(Order = 3)]
        [StringLength(4)]
        public string? CompanyCode { get; set; }
        [ForeignKey("CompanyCode")]
        public Company? Company { get; set; }

        [Column(Order = 4)]
        [StringLength(4)]
        public string? CategoryCode { get; set; }
        [ForeignKey("CategoryCode")]
        public Category? Category { get; set; }

        [Column(Order = 5)]
        [StringLength(4)]
        public string? CapacityCode { get; set; }
        [ForeignKey("CapacityCode")]
        public Capacity? Capacity { get; set; }

        [Column(Order = 6)]
        [StringLength(4)]
        public string? TypeCode { get; set; }
        [ForeignKey("TypeCode")]
        public Type? Type { get; set; }

        public string? SeriesCode { get; set; }
        [ForeignKey("SeriesCode")]
        public Series? Series { get; set; }

        [Column(Order = 7)]
        [StringLength(1)]
        public string? TaxStatus { get; set; } = string.Empty;

        [StringLength(8)]
        public string? PCTCode { get; set; } = string.Empty;

        //Price List
        [Column(Order = 8)]
        public double? ActualRate { get; set; }

        [Column(Order = 9)]
        public double? PurchaseRate { get; set; }

        [Column(Order = 10)]
        public double? SalemanRate { get; set; }

        [Column(Order = 11)]
        public bool? IsSGSM { get; set; }

        [Column(Order = 12)]
        public double? RetailRate { get; set; }

        [Column(Order = 13)]
        public double? SaleRate { get; set; }

        [Column(Order = 14)]
        public double? FixRate { get; set; }

        [Column(Order = 15)]
        public double? HalafRate { get; set; }

        [Column(Order = 16)]
        public double? LockRate { get; set; }

        [Column(Order = 17)]
        public double? GroupRate { get; set; }

        [Column(Order = 18)]
        public double? InstallmentRate { get; set; }

        [Column(Order = 19)]
        public double? InstallmentPercentage { get; set; }

        [Column(Order = 20)]
        public int? WebIndex { get; set; }

        [Column(Order = 21)]
        public double? CashCommision { get; set; }

        [Column(Order = 22)]
        public DateTime? CashDate { get; set; }

        [Column(Order = 23)]
        public double? FixCommision { get; set; }

        [Column(Order = 24)]
        public DateTime? FixDate { get; set; }

        public string? ItemWarranty { get; set; }
        public int? OrderQuantity { get; set; }
        public int? ReOrderLevel { get; set; }
        public string? ItemType { get; set; }
        public double? TaxRate { get; set; }

        public double? WebRate { get; set; }
        public double? WebDiscountRate { get; set; }

        //Salesman Turnover
        public double? SMTurnoverPercentage { get; set; } = 0.3;

        //Branch Manager Turnover
        public double? BMTurnoverPercentage_Part1 { get; set; } = 1;

        //Costing Columns
        public double? MRPExlusiveOfSalesTax { get; set; }
        public double? SalesTax { get; set; }
        public double? DiscountOnInvoice { get; set; }
        public double? AdvanceIncomeTax { get; set; }
        public double? SalesmanCommission { get; set; }
        public double? EarlyPaymentDiscount { get; set; }
        public double? RebateDiscount { get; set; }
        public double? SlabDiscount { get; set; }
        public double? SpecialDiscount { get; set; }
        public double? SellInIncentive { get; set; }
        public double? SellOutIncentive { get; set; }
        public double? QuarterDiscount { get; set; }
        public double? TourDiscount { get; set; }
        public double? Other1 { get; set; }
        public double? Other2 { get; set; }
        public double? Other3 { get; set; }
        public double? Other4 { get; set; }
        public double? Other5 { get; set; }
        public double? Total { get; set; }
        public double? AnnualIncentive { get; set; }
        public double? TotalDiscount { get; set; }
        public double? NetCost { get; set; }
        public double? HeadOfficeOverhead { get; set; }

        public bool IsSerialNumberRequired { get; set; }

        [NotMapped]
        public int? BranchStock { get; set; }
        [NotMapped]
        public int? HeadOfficeStock { get; set; }

        public List<string>? BranchVisibility { get; set; }

        public string? IsRequiredMRPInSaleInvoicePrint { get; set; } = string.Empty;

        public List<ShopifyProductIds>? ShopifyIds { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
