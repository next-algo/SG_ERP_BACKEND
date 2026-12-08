namespace ERP.Common
{
    public class IncentiveComparisonReport
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int PurchaseQuantity { get; set; }
        public double PurchaseAmount { get; set; }

        public double BookedIncentive { get; set; }
        public double BookedIncentivePercentage { get { return (PurchaseAmount == 0 ? 0 : (BookedIncentive / PurchaseAmount) * 100); } }

        public double ReceivedIncentive { get; set; }

        public double PendingIncentive { get { return BookedIncentive - ReceivedIncentive; } }
        public double PendingIncentivePercentage { get { return (BookedIncentive == 0 ? 0 : (PendingIncentive / BookedIncentive) * 100); } }
    }
}