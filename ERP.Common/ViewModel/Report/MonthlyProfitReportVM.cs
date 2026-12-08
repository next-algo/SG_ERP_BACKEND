namespace ERP.Common
{
    public class MonthlyProfitReportVM
    {
        public DateTime? DateTime { get; set; }
        public string? Date { get; set; }
        public string? Day { get; set; }
        public int? Quantity { get; set; } = 0;
        public double? Cost { get; set; } = 0;
        public double? Sale { get; set; } = 0;
        public double? Margin
        {
            get
            {
                return Sale - Cost;
            }
        }
        public double? Expense { get; set; } = 0;
        public double? OtherProfit { get; set; } = 0;
        public double? OtherProfitAdjustment { get; set; } = 0;
        public double? NetMargin
        {
            get
            {
                return Margin - Expense + OtherProfit;
            }
        }

    }
}
