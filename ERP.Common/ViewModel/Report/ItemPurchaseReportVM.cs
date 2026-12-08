namespace ERP.Common
{
    public class ItemPurchaseReportVM
    {
        public double Cash { get; set; }
        public double Credit { get; set; }
        public double? Amount { get; set; }
        public int? Quantity { get; set; }
        public double? Rate { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string TransactionNumber { get; set; } = string.Empty;
        public string GRNNumber { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public DateTime? Date { get; set; }
        public string CompanyName { get; set; } = string.Empty;

        public string StoreCode { get; set; } = string.Empty;
        public string StoreName { get; set; } = string.Empty;
    }
}
