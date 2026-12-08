namespace ERP.Common
{
    public class MobileLedgerVM
    {
        public DateTime? Date { get; set; }
        public string? TransactionNumber { get; set; }
        public string? TransactionType { get; set; }
        public string? Description { get; set; }
        public double? Rate { get; set; }
        public int? Quantity { get; set; }
        public double? Total { get; set; }
    }
}
