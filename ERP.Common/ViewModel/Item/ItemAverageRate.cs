namespace ERP.Common
{
    public class ItemAverageRate
    {
        public string ItemCode { get; set; } = string.Empty;
        public double? AveragePurchaseRate { get; set; } = 0;
        public double? AverageActualRate { get; set; } = 0;
        public double? AverageSalemanRate { get; set; } = 0;
        public List<ItemTransaction> Transactions { get; set; } = new List<ItemTransaction>();
    }

    public class ItemTransaction
    {
        public int Id { get; set; }
        public DateTime? TransactionDate { get; set; }
        public string Type { get; set; } = string.Empty;
        public double? PurchaseRate { get; set; } = 0;
        public double? ActualRate { get; set; } = 0;
        public double? SalemanRate { get; set; } = 0;
        public int Quantity { get; set; } = 0;
        public int BalanceQuantity { get; set; } = 0;
        public double? Balance { get; set; } = 0;
        public double? AmountWRTPurchaseRate { get { return Quantity * PurchaseRate; } }
        public double? AmountWRTActualRate { get { return Quantity * ActualRate; } }
        public double? AmountWRTSalemanRate { get { return Quantity * SalemanRate; } }
        public double? AveragePurchaseRate { get; set; } = 0;
        public double? AverageActualRate { get; set; } = 0;
        public double? AverageSalemanRate { get; set; } = 0;

        //Added this field to calculate simple Weighted Average
        public double? Amount { get; set; } = 0;
    }
}
