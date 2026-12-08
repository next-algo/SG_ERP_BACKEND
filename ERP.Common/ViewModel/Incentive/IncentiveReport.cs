namespace ERP.Common
{
    public class IncentiveReport
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string AccountCode { get; set; } = string.Empty;

        public int PurchaseQuantity { get; set; }
        public double PurchaseAmount { get; set; }
        public int SaleQuantity { get; set; }
        public double SaleAmount { get; set; }

        public double? SalesmanCommission { get; set; }
        //Incentive Columns - Linked With Purchase
        public double EarlyPaymentDiscount { get; set; }
        public double RebateDiscount { get; set; }
        public double SpecialDiscount { get; set; }
        public double SlabDiscount { get; set; }
        public double SellInIncentive { get; set; }
        public double QuarterDiscount { get; set; }
        public double TourDiscount { get; set; }
        public double Other1 { get; set; }
        public double Other2 { get; set; }
        public double Other3 { get; set; }
        public double Other4 { get; set; }
        public double Other5 { get; set; }
        public double AnnualIncentive { get; set; }

        //Incentive Columns - Linked With Secondary Sale
        public double SellOutIncentive { get; set; }

        public double Total { get { return EarlyPaymentDiscount + RebateDiscount + SpecialDiscount + SlabDiscount + SellInIncentive + QuarterDiscount + TourDiscount + Other1 + Other2 + Other3 + Other4 + Other5 + AnnualIncentive + SellOutIncentive; } }
    }
}