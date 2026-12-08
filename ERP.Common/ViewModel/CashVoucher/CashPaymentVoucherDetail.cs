namespace ERP.Common
{
    public class CashPaymentVoucherDetail
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string AccountCode { get; set; } = string.Empty;
        public string AccountDescription { get; set; } = string.Empty;
        public string VoucherDescription { get; set; } = string.Empty;
        public string VoucherNumber { get; set; } = string.Empty;
        public double Payment { get; set; }
        public double Total { get; set; }
    }
}
