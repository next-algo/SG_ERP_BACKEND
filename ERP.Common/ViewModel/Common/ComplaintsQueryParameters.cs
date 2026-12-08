namespace ERP.Common
{
    public class ComplaintsQueryParameters
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public bool? AllowDate { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Type { get; set; }
        public string? Search { get; set; }
    }
}
