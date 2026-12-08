namespace ERP.Common.ViewModel
{
    public class HOExpenseComparisonVM
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public double? PreviousExpense { get; set; } = 0;
        public double? CurrentExpense { get; set; } = 0;

        public double? Difference
        {
            get { return CurrentExpense - PreviousExpense; }
        }

        public double? DifferencePercentage
        {
            get { return (Difference / PreviousExpense) * 100; }
        }
    }
}
