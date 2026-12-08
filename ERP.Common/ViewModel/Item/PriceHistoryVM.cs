namespace ERP.Common
{
    public class PriceHistoryVM
    {
        public DateTime? Date { get; set; }
        public string? ItemCode { get; set; }
        public string? CompanyCode { get; set; }
        public string? CategoryCode { get; set; }
        public string? BranchCode { get; set; }
        public string? Filter { get; set; }
    }
}
