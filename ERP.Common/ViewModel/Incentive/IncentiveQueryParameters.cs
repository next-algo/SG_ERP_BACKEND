namespace ERP.Common
{
    public class IncentiveQueryParameters
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string CompanyCode { get; set; } = string.Empty;
        public int Month { get; set; }
        public string Year { get; set; } = string.Empty;
        public string PurchaseDate { get; set; } = string.Empty;
    }
}
