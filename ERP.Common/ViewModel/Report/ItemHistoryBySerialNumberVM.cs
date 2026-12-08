namespace ERP.Common
{
    public class ItemHistoryBySerialNumberVM
    {
        public int Id { get; set; }

        public DateTime? CreationDateTime { get; set; }

        public DateTime? TransactionDateTime { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }

        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }

        public string? StoreCode { get; set; }
        public string? StoreName { get; set; }

        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }

        //Movement of this row as stock sees it: +1 came IN, -1 went OUT.
        //The running Balance on the report is the running sum of this column.
        public int Quantity { get; set; }

        public string? SerialNumber { get; set; }

        public string? CreatedBy { get; set; }
        public string? ModifiedBy { get; set; }
    }
}
