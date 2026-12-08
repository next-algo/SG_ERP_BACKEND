namespace ERP.Common
{
    public class GetSaleDetailParameters
    {
        public string TransactionYear { get; set; } = string.Empty;
        public string SaleType { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string? TransactionNumber { get; set; } = string.Empty;
        public int UpOrDown { get; set; }
        public string? AccountCode { get; set; }
    }
}
