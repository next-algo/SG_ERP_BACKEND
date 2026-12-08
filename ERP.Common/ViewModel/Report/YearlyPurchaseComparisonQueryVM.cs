namespace ERP.Common
{
    public class YearlyPurchaseComparisonQueryVM
    {
        public DateTime PreviousFrom { get; set; }
        public DateTime PreviousTo { get; set; }
        public DateTime CurrentFrom { get; set; }
        public DateTime CurrentTo { get; set; }

        public string BranchCode { get; set; } = string.Empty;
        public int Count { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
        public string Search { get; set; } = string.Empty;
        public string? SeriesCode { get; set; } = string.Empty;

        // Grouping level for the comparison: CATEGORY | COMPANY | ITEM
        public string Level { get; set; } = string.Empty;
    }
}
