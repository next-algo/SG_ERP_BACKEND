namespace ERP.Common
{
    public class ItemReorderVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;

        public string? CompanyCode { get; set; } = string.Empty;
        public string? CompanyName { get; set; } = string.Empty;

        public string? CategoryCode { get; set; } = string.Empty;
        public string? CategoryName { get; set; } = string.Empty;

        public int? PrimarySaleQuantity { get; set; }
        public int? SecondarySaleQuantity { get; set; }
        public int[]? GDStockArray { get; set; }
        public int? Stock { get; set; }
        public int? ReOrder
        {
            get
            {
                return PrimarySaleQuantity - Stock;
            }
        }
    }
}
