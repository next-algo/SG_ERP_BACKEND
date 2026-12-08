namespace ERP.Common
{
    public class TaxDeductionRegisterVM
    {
        public DateTime? DateTime { get; set; }
        public string? TransactionNumber { get; set; }
        public string? AccountCode { get; set; }
        public string? AccountName { get; set; }
        public string? Remarks { get; set; }
        public double? PaidAmount { get; set; }
        public double? TaxPercentage { get; set; }
        public double? TaxAmount { get; set; }
        public double? NetAmount { get { return PaidAmount - TaxAmount; } }
    }
}
