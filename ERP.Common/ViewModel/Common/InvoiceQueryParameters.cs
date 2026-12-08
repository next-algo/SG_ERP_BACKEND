namespace ERP.Common
{
    public class InvoiceQueryParameters
    {
        public int Skip { get; set; }
        public int PageCount { get; set; }
        public string? Search { get; set; }
        public int? InvoiceType { get; set; }
        public int Order { get; set; }
        public string OrderBy { get; set; }
    }

}
