namespace ERP.Common
{
    public class PurchaseTaxRegisterVM
    {
        public DateTime? TransactionDate { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }

        public string? InvoiceNumber { get; set; }
        public DateTime? InvoiceDate { get; set; }

        public string? AccountCode { get; set; }
        public string? Reference { get; set; }

        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }

        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }

        public string? DigitalInvoiceNumber { get; set; }

        public int? Quantity { get; set; }

        public double? RetailRatePerUnit { get; set; }
        public double? PurchaseRatePerUnit { get; set; }
        public double? PurchaseAmount { get { return PurchaseRatePerUnit * Quantity; } }
        public double? RetailAmount { get { return RetailRatePerUnit * Quantity; } }
        public double? SalesTaxAmount { get; set; }
        public double? IncomeTaxAmount { get; set; }
        public double? DiscountAmount { get; set; }

        public double? MRP_Exc_Sale_Tax { get { return RetailAmount - SalesTaxAmount; } }
        public double? Diff_Between_MRP_And_Inv { get { return (RetailAmount - DiscountAmount + IncomeTaxAmount) - PurchaseAmount; } }
        public double? Inv_Inc_SaleTax { get { return (RetailAmount - Diff_Between_MRP_And_Inv); } }
        public double? TotalDiscount { get { return (Diff_Between_MRP_And_Inv + DiscountAmount); } }
        public double? NetPurchaseCost { get { return (MRP_Exc_Sale_Tax - TotalDiscount); } }
    }
}
