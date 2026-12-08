namespace ERP.Common
{
    public class SalePurchaseItemWiseReportVM
    {
        public string? TransactionYear { get; set; } = string.Empty;
        public string? TransactionNumber { get; set; } = string.Empty;
        public string? RefNumber { get; set; } = string.Empty;
        public string? INV_DMD_Number { get; set; } = string.Empty;
        public DateTime TransactionDate { get; set; }
        public string BranchName { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string? Type { get; set; } = string.Empty;
        public double? Rate { get; set; }
        public int Quantity { get; set; }
        public double? Amount { get; set; }
        public bool Difference { get; set; } = true;
    }
}
