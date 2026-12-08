namespace ERP.Common.ViewModel.ReceivableAgeing
{
    public class BalanceAccount
    {
        public string AccountCode { get; set; } = string.Empty;
        public string? AccountName { get; set; }
        public string? BranchCode { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public double BalanceAmount { get; set; } = 0;
        public double DebitAmount { get; set; } = 0;
        public double CreditAmount { get; set; } = 0;
        public List<AccountLedger> Ledgers { get; set; } = new List<AccountLedger>();
    }
}
