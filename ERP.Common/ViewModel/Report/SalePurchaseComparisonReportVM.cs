namespace ERP.Common
{
    public class SalePurchaseComparisonReportVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;

        public int HO_Quantity { get; set; }
        public double HO_Amount { get; set; }

        public int BR_Quantity { get; set; }
        public double BR_Amount { get; set; }

        public double AmountDifference { get { return HO_Amount - BR_Amount; } }
        public double QuantityDifference { get { return HO_Quantity - BR_Quantity; } }
    }
}
