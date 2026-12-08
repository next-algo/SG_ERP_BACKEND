namespace ERP.Common
{
    public class ControlCodeBalanceReportVM
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? BranchCode { get; set; }
        public string? FinancialYear { get; set; }
        public string? ControlCode { get; set; }
    }
}
