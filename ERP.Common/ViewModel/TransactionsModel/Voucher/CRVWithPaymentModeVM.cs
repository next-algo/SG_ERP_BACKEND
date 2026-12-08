namespace ERP.Common.ViewModel.Header
{
    public class CRVWithPaymentModeVM
    {
        public string? InvoiceNumber { get; set; }
        public int InvoiceId { get; set; }
        public string? CreditAccountCode { get; set; }
        public string? BranchCode { get; set; }
        public SaleTypeHeaderVM? CashPaymentDetail { get; set; }
        public SaleTypeHeaderVM? ChequePaymentDetail { get; set; }
        public SaleTypeHeaderVM? OnlinePaymentDetail { get; set; }
        public SaleTypeHeaderVM? CreditCardPaymentDetail { get; set; }
        public string? CollectionType { get; set; }
        public string? EmployeeCode { get; set; }
        public string? UserName { get; set; }
    }
}
