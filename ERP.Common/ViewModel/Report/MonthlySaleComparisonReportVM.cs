namespace ERP.Common
{
    public class MonthlySaleComparisonReportVM
    {
        public string? ItemCode { get; set; }
        public string? ItemName { get; set; }

        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }

        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }

        public List<long>? SaleQuantity { get; set; }
        public long? TotalQuantity { get { return SaleQuantity != null ? SaleQuantity.Sum() : 0; } }
        public List<long>? SaleAmount { get; set; }
        public long? TotalSaleAmount { get { return SaleAmount != null ? SaleAmount.Sum() : 0; } }

        public double Stock { get; set; }
        public double StockAmount { get; set; }
    }

    public class MonthlySaleComparisonResult
    {
        public List<string>? MonthLabels { get; set; }
        public List<MonthlySaleComparisonReportVM>? Reports { get; set; }
    }
}
