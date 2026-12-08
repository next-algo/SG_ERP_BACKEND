namespace ERP.Common
{
    public class BankRegisterVM
    {
        public DateTime? DateTime { get; set; }
        public string? Reference { get; set; }
        public string? TransactionNumber { get; set; }
        public string? Type { get; set; }
        public string? Description { get; set; }
        public string? TransactionId { get; set; }
        public string? AccountTitle { get; set; }
        public string? FromBankName { get; set; }
        public string? ChequeNumber { get; set; }
        public DateOnly? ChequeDate { get; set; }
        public double? Debit { get; set; } = 0;
        public double? Credit { get; set; } = 0;
        public double? Balance { get; set; } = 0;
    }
}
