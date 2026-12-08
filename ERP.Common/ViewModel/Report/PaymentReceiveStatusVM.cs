namespace ERP.Common
{
    public class PaymentReceiveStatusVM
    {
        public int? Id { get; set; }
        public DateTime? Date { get; set; }
        public string? TransactionYear { get; set; }
        public string? TransactionNumber { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? HeadOffice_Debit_AccountCode { get; set; }
        public string? HeadOffice_Debit_AccountName { get; set; }
        public string? HeadOffice_Credit_AccountCode { get; set; }
        public double? Amount { get; set; }
        public string? Remarks { get; set; }
        public string? CNIC { get; set; }
        public string? TrnId { get; set; }
        public string? FromBankName { get; set; }
        public string? AccountTitle { get; set; }
        public string? ChequeNumber { get; set; }
        public string? BRV_Number { get; set; }
    }
}
