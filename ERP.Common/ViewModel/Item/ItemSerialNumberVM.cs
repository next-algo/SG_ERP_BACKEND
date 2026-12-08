namespace ERP.Common
{
    public class ItemSerialNumberVM
    {
        public required string FinancialYear { get; set; }
        public required string BranchCode { get; set; }
        public string? StoreCode { get; set; }
        public required string ItemCode { get; set; }
        public required List<string> SerialNumbers { get; set; }
    }
}
