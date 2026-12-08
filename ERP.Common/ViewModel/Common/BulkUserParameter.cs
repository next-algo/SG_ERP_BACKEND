namespace ERP.Common
{
    public class BulkUserParameter
    {
        public string BranchCode { get; set; } = string.Empty;
        public List<string>? UserNames { get; set; } = new();
        public string? ModifiedBy { get; set; } = string.Empty;
    }
}
