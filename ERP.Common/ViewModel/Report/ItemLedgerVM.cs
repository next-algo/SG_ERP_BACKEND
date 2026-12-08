namespace ERP.Common
{
    public class ItemLedgerVM
    {
        public DateTime? DateTime { get; set; }
        public string? Reference { get; set; }
        public string? TransactionNumber { get; set; }
        public string? GRNNumber { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public double? Purchase { get; set; } = 0;
        public double? PurchaseReturn { get; set; } = 0;
        public double? MovementIss { get; set; } = 0;
        public double? MovementRec { get; set; } = 0;
        public double? Issue { get; set; } = 0;
        public double? Receive { get; set; } = 0;
        public double? Sale { get; set; } = 0;
        public double? SaleReturn { get; set; } = 0;
        public double? Balance { get; set; } = 0;
        public string? StoreCode { get; set; } = string.Empty;
        public string? StoreName { get; set; } = string.Empty;
        public string? AccountCode { get; set; } = string.Empty;
    }
}
