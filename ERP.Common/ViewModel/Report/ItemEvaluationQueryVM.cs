namespace ERP.Common
{
    public class ItemEvaluationQueryVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string? BranchCode { get; set; }
        public string? ItemCode { get; set; }
        public string? RateType { get; set; }
        public string? FinancialYear { get; set; }
        public string? AverageType { get; set; }
    }
}
