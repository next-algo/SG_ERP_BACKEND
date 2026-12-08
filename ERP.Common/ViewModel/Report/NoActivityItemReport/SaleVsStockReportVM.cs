namespace ERP.Common
{
    public class NoActivityItemReportVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;

        public double Rate { get; set; }

        public int SlowMovingStock { get; set; }
        public double SlowMovingStockAmount { get { return Rate * SlowMovingStock; } }
        public double TotalSlowMovingStockAmount { get; set; }

        public int TotalStock { get; set; }
        public double StockAmount { get; set; }

        public DateTime LastActivityDate { get; set; }
    }
}
