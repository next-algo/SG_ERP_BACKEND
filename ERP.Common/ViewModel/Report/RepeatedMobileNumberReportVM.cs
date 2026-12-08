namespace ERP.Common
{
    public class RepeatedMobileNumberReportVM
    {
        public string MobileNumber { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int RepeatCount { get; set; }
        public DateTime TransactionDate { get; set; }
        public string? TransactionNumber { get; set; }

        public double TotalSaleAmount { get; set; }
    }
}
