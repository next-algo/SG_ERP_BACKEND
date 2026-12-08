namespace ERP.Common.ViewModel.ReceivableAgeing
{
    public class AccountLedger
    {
        public string AccountCode { get; set; } = string.Empty;
        public string? AccountName { get; set; }
        public string? BranchCode { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public double DebitAmount { get; set; } = 0;
        public double CreditAmount { get; set; } = 0;
        public bool IsCollected { get; set; } = false;
        public DateTime? CreationDate { get; set; }
        public DateTime? ToDate { get; set; }
        public double TotalDays
        {
            get
            {
                return (ToDate.Value - CreationDate.Value).TotalDays;
            }

            set { TotalDays = value; }
        }
    }
}
