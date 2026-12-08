namespace ERP.Common
{
    public class PurchaseOrderReportVM
    {
        public DateTime DateTime { get; set; }
        public string TransactionNumber { get; set; } = string.Empty;
        public string TransactionYear { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;
        public double Rate { get; set; }
        public double OrderQuantity { get; set; }
        public double PurchaseQuantity { get; set; }

        public double Balance
        {
            get
            {
                return OrderQuantity - PurchaseQuantity;
            }
        }
    }
}
