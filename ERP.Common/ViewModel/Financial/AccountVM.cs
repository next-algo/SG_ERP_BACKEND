namespace ERP.Common
{
    public class AccountVM
    {
        public string AccountCode { get; set; } = string.Empty;
        public string? AccountName { get; set; }
        public string? BranchCode { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public double OpeningAmount { get; set; } = 0;
        public double DebitAmount { get; set; } = 0;
        public double CreditAmount { get; set; } = 0;

        public double Balance
        {
            get
            {
                return OpeningAmount + (DebitAmount - CreditAmount);
            }

            set { Balance = value; }
        }

        public double TotalBalance { get; set; } = 0;

    }
}
