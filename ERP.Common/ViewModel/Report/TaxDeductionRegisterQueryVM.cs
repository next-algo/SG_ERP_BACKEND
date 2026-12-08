namespace ERP.Common
{
    public class TaxDeductionRegisterQueryVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string? BankCode { get; set; }
        public string? AccountCode { get; set; }
        public string? TaxType { get; set; }
        public double SearchAmount { get; set; }
    }
}
