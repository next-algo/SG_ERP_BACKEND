namespace ERP.Common.ViewModel.Header
{
    public class IncentiveAutoJVVM
    {
        public string? UserName { get; set; }
        public string? UserRole { get; set; }
        public int Month { get; set; }
        public string Year { get; set; } = string.Empty;
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public required string CompanyCode { get; set; }
        public required string PurchaseField { get; set; }
        public List<IncentiveReport> IncentiveReport { get; set; } = new();
    }
}
