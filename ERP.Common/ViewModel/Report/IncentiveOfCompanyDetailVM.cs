namespace ERP.Common
{
    public class IncentiveOfCompanyDetailVM
    {

        public int? Id { get; set; }

        public string? PurchaseField { get; set; }
        public DateTime? Date { get; set; }

        public string? TransactionNumber { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string? Type { get; set; }

        public string? AccountCode { get; set; }
        public string? RefOrDO { get; set; }

        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }

        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }

        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }
        public string? CategoryIncentiveAbbreviation { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }

        public int Quantity { get; set; }

        public double? RetailRatePerUnit { get; set; }
        public double? PurchaseRatePerUnit { get; set; }
        public double? SaleRatePerUnit { get; set; }
        public double? PurchaseAmount { get { return PurchaseRatePerUnit * Quantity; } }
        public double? SaleAmount { get { return SaleRatePerUnit * Quantity; } }
        public double? MRP_Exc_Sale_Tax { get { return RetailAmount - SalesTaxAmount; } }
        public double? SalesTaxAmount { get; set; }
        public double? RetailAmount { get { return RetailRatePerUnit * Quantity; } }
        public double? Inv_Inc_SaleTax { get { return (RetailAmount - Diff_Between_MRP_And_Inv); } }
        public double? Diff_Between_MRP_And_Inv { get { return (RetailAmount - DiscountAmount + IncomeTaxAmount) - PurchaseAmount; } }
        public double? DiscountAmount { get; set; }
        public double? TotalDiscount { get { return (Diff_Between_MRP_And_Inv + DiscountAmount); } }
        public double? IncomeTaxAmount { get; set; }
        public double? NetPurchaseCost { get { return (MRP_Exc_Sale_Tax - TotalDiscount); } }

        public double EarlyPaymentDiscount { get; set; }
        public double RebateDiscount { get; set; }
        public double SpecialDiscount { get; set; }
        public double SlabDiscount { get; set; }
        public double SellInIncentive { get; set; }
        public double QuarterDiscount { get; set; }
        public double TourDiscount { get; set; }
        public double Other1 { get; set; }
        public double Other2 { get; set; }
        public double Other3 { get; set; }
        public double Other4 { get; set; }
        public double Other5 { get; set; }
        public double AnnualIncentive { get; set; }
        public double SellOutIncentive { get; set; }
        public double SalesmanCommission { get; set; }

        public double TotalEarlyPaymentDiscount { get { return (EarlyPaymentDiscount * Quantity); } }
        public double TotalRebateDiscount { get { return (RebateDiscount * Quantity); } }
        public double TotalSpecialDiscount { get { return (SpecialDiscount * Quantity); } }
        public double TotalSlabDiscount { get { return (SlabDiscount * Quantity); } }
        public double TotalSellInIncentive { get { return (SellInIncentive * Quantity); } }
        public double TotalQuarterDiscount { get { return (QuarterDiscount * Quantity); } }
        public double TotalTourDiscount { get { return (TourDiscount * Quantity); } }
        public double TotalOther1 { get { return (Other1 * Quantity); } }
        public double TotalOther2 { get { return (Other2 * Quantity); } }
        public double TotalOther3 { get { return (Other3 * Quantity); } }
        public double TotalOther4 { get { return (Other4 * Quantity); } }
        public double TotalOther5 { get { return (Other5 * Quantity); } }
        public double TotalAnnualIncentive { get { return (AnnualIncentive * Quantity); } }
        public double TotalSellOutIncentive { get { return (SellOutIncentive * Quantity); } }
        public double TotalSalesmanCommission { get { return (SalesmanCommission * Quantity); } }
    }
}
