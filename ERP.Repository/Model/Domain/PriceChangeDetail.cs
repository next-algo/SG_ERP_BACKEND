using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class PriceChangeDetail : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(60)]
        public string? Description { get; set; }

        [StringLength(15)]
        public string? ItemCode { get; set; }

        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }
        public double? PurchaseRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }
        public double? AverageRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }
        public double? RetailRate { get; set; }
        public double? GroupRate { get; set; }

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

        public double? WebRate { get; set; }
        public double? WebDiscountRate { get; set; }

        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }

        //Salesman Turnover
        public double? SMTurnoverPercentage { get; set; }

        //Branch Manager Turnover
        public double? BMTurnoverPercentage_Part1 { get; set; }

        public int? PriceChangeHeaderId { get; set; }

        [ForeignKey("PriceChangeHeaderId")]
        public PriceChangeHeader? PriceChangeHeader { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
