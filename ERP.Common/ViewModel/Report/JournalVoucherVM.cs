namespace ERP.Common.ViewModel.Report
{
    public class JournalVoucherVM
    {
        public string TransactionNumber { get; set; } = string.Empty;
        public string AccountCode { get; set; } = string.Empty;
        public string AccountDescription { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public string CreationDate { get; set; } = string.Empty;
    }
}
