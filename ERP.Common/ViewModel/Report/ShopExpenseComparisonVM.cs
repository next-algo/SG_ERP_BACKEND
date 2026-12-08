namespace ERP.Common.ViewModel
{
    public class ShopExpenseComparisonVM
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public double? PreviousExpense { get; set; } = 0;
        public double? CurrentExpense { get; set; } = 0;

        public double? Difference
        {
            get { return PreviousExpense - CurrentExpense; }
        }

        public double? DifferencePercentage
        {
            get { return (Difference / PreviousExpense) * 100; }
        }
    }
}
