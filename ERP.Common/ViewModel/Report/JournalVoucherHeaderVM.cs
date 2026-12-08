namespace ERP.Common.ViewModel.Report
{
    public class JournalVoucherHeaderVM
    {
        public string TransactionNumber { get; set; } = string.Empty;
        public string CreationDate { get; set; } = string.Empty;
        public List<JournalVoucherVM> JournalVouchers { get; set; } = new List<JournalVoucherVM>();
    }
}
