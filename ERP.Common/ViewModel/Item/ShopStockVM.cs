namespace ERP.Common
{
    public class ShopStockVM
    {
        public string? ItemCode { get; set; }
        public string? Description { get; set; }
        public string? CategoryName { get; set; }
        public string? CompanyName { get; set; }
        public int[]? Stock { get; set; }
        public int? GDStock { get; set; } = 0;
        public int? Total { get; set; } = 0;
    }
}
