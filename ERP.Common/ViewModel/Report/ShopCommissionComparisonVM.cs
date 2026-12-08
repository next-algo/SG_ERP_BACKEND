namespace ERP.Common.ViewModel
{
    public class ShopCommissionComparisonVM
    {
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;

        public int? Quantity { get; set; } = 0;
        public double? Amount { get; set; } = 0;

        public double? CashCommissionAmt { get; set; } = 0;
        public double? FixCommissionAmt { get; set; } = 0;

        public double? TotalCommissionAmt
        {
            get { return CashCommissionAmt + FixCommissionAmt; }
        }

        public double? CommissionPercentage
        {
            get { return (TotalCommissionAmt / Amount) * 100; }
        }
    }
}
