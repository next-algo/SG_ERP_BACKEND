namespace ERP.Common
{
    public class GetDetailParameters
    {
        public string TransactionYear { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string? TransactionNumber { get; set; } = string.Empty;
        public int UpOrDown { get; set; }
    }
}
