namespace ERP.Common.ViewModel.Report
{
    public class ShopBalanceReportVM
    {
        public string? BranchCode { get; set; }
        public string? AccountCode { get; set; }
        public string? AccountName { get; set; }
        public double? STM_Balance { get; set; }
        public double? Branch_Balance { get; set; }

        public double? Balance
        {
            get
            {
                return STM_Balance + Branch_Balance;
            }
        }
    }
}
