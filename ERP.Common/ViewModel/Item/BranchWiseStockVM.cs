namespace ERP.Common
{
    public class BranchWiseStockVM
    {
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public double? Amount { get; set; }
        public int? Stock { get; set; } = 0;
    }
}
