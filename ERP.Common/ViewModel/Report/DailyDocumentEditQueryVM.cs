namespace ERP.Common.ViewModel.Report
{
    public class DailyDocumentEditQueryVM
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? Type { get; set; }
        public string? UserCode { get; set; }
        public string? BranchCode { get; set; }
    }
}
