namespace ERP.Common
{
    public class SaleVsStockReportVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }
        public int SaleQuantity { get; set; }
        public double SaleAmount { get; set; }
        public int StockQuantity { get; set; }
        public double StockAmount { get; set; }
    }
}
