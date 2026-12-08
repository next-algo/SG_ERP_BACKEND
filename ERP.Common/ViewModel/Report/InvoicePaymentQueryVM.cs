namespace ERP.Common
{
    public class InvoicePaymentQueryVM
    {
        public string? FinancialYear { get; set; }
        public string? BranchCode { get; set; }
        public string? SalemanCode { get; set; }
        public string? InvoiceStatus { get; set; }
        public int? DueDays { get; set; }
        public string? SaleType { get; set; }

    }
}
