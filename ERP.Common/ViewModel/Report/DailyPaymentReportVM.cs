namespace ERP.Common
{
    public class DailyPaymentReportVM
    {
        public string AccountCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double Payment { get; set; }
        public double Balance { get; set; }
    }
}
