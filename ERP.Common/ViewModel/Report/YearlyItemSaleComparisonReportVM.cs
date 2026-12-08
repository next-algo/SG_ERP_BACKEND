namespace ERP.Common
{
    public class YearlyItemSaleComparisonReportVM
    {
        public string? Code { get; set; }
        public string? Name { get; set; }

        public double PreviousQuantity { get; set; }
        public double CurrentQuantity { get; set; }
        public double QuantityDifference { get { return CurrentQuantity - PreviousQuantity; } }
        public double QuantityDifferencePercentage { get { return (PreviousQuantity == 0) ? 0 : (QuantityDifference / PreviousQuantity) * 100; } }

        public double PreviousAmount { get; set; }
        public double CurrentAmount { get; set; }
        public double AmountDifference { get { return CurrentAmount - PreviousAmount; } }
        public double AmountDifferencePercentage { get { return (PreviousAmount == 0) ? 0 : (AmountDifference / PreviousAmount) * 100; } }
        public double Rate
        {
            get
            {
                return (CurrentAmount == 0
                    ? 0
                    : CurrentAmount / CurrentQuantity);
            }
        }
    }
}
