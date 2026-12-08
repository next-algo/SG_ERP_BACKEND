namespace ERP.Common
{
    public class ItemMovementHOVM
    {
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }

        public string? StoreCode { get; set; }
        public string? StoreName { get; set; }
        public DateTime? TransactionDate { get; set; }

        public int? IssueQuantity { get; set; }
        public int? ReceiveQuantity { get; set; }

    }
}
