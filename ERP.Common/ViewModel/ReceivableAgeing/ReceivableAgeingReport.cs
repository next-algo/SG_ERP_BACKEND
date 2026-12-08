namespace ERP.Common.ViewModel.ReceivableAgeing
{
    public class ReceivableAgeingReport
    {
        public string AccountCode { get; set; } = string.Empty;
        public string? AccountName { get; set; }
        public string? BranchCode { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public double BalanceAmount { get; set; } = 0;
        public List<double> BalanceAgeing { get; set; } = new List<double>(6);
    }
}
