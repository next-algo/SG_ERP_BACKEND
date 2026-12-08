namespace ERP.Common
{
    public class CostingItemVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;
        public double? ActualRate { get; set; }
        public double? AverageActualRate { get; set; }
        public double? PurchaseRate { get; set; }
        public double? RetailRate { get; set; }
        public double? SaleRate { get; set; }
        public double? GroupRate { get; set; }
        public double? MRPExlusiveOfSalesTax { get; set; }
        public double? SalesTax { get; set; }
        public double? DiscountOnInvoice { get; set; }
        public double? AdvanceIncomeTax { get; set; }
        public double? SalesmanCommission { get; set; }
        public double? EarlyPaymentDiscount { get; set; }
        public double? RebateDiscount { get; set; }
        public double? SpecialDiscount { get; set; }
        public double? SlabDiscount { get; set; }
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

        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? LockRate { get; set; }
        public double? HalafRate { get; set; }

        public double? CashCommission { get; set; }
        public double? FixCommission { get; set; }

        public int? Stock { get; set; } = 0;
        public int? BranchStock { get; set; } = 0;
    }
}
