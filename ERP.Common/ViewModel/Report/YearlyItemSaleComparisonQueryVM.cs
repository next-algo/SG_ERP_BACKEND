namespace ERP.Common
{
    public class YearlyItemSaleComparisonQueryVM
    {
        public DateTime PreviousFrom { get; set; }
        public DateTime PreviousTo { get; set; }
        public DateTime CurrentFrom { get; set; }
        public DateTime CurrentTo { get; set; }

        public string BranchCode { get; set; } = string.Empty;
        public string SaleType { get; set; } = string.Empty;
        public int Count { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
        public string RateType { get; set; } = string.Empty;
        public string Search { get; set; } = string.Empty;
        public string CustomerCode { get; set; } = string.Empty;
        public string? SeriesCode { get; set; } = string.Empty;
    }
}
