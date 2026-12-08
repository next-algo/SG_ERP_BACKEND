namespace ERP.Common
{
    public class GetDetailsParameters
    {
        public string BranchCode { get; set; } = string.Empty;
        public string? TransactionNumber { get; set; } = string.Empty;
        public int UpOrDown { get; set; }
    }
}
