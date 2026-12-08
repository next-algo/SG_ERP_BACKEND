namespace ERP.Common
{
    public class YearlyProfitSummaryReportVM
    {
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public int? PreviousQuantity { get; set; } = 0;
        public int? CurrentQuantity { get; set; } = 0;
        public double? PreviousCost { get; set; } = 0;
        public double? CurrentCost { get; set; } = 0;
        public double? PreviousSale { get; set; } = 0;
        public double? CurrentSale { get; set; } = 0;
        public double? PreviousMargin
        {
            get
            {
                return PreviousSale - PreviousCost;
            }
        }
        public double? CurrentMargin
        {
            get
            {
                return CurrentSale - CurrentCost;
            }
        }
        public double? PreviousExpense { get; set; } = 0;
        public double? CurrentExpense { get; set; } = 0;
        public double? PreviousExpensePercentage { get; set; } = 0;
        public double? CurrentExpensePercentage { get; set; } = 0;
        public double? PreviousOtherProfit { get; set; } = 0;
        public double? CurrentOtherProfit { get; set; } = 0;
        public double? PreviousOtherProfitAdjustment { get; set; } = 0;
        public double? CurrentOtherProfitAdjustment { get; set; } = 0;
        public double? PreviousNetMargin
        {
            get
            {
                return PreviousMargin - PreviousExpense + PreviousOtherProfit;
            }
        }

        public double? CurrentNetMargin
        {
            get
            {
                return CurrentMargin - CurrentExpense + CurrentOtherProfit;
            }
        }

        public double? PreviousNetMarginPercentage { get; set; } = 0;
        public double? CurrentNetMarginPercentage { get; set; } = 0;
    }
}
