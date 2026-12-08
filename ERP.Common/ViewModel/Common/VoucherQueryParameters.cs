namespace ERP.Common
{
    public class VoucherQueryParameters
    {
        public string Type { get; set; } = string.Empty;
        public string AccountCode { get; set; } = string.Empty;
        public int InvoiceId { get; set; }
    }
}
