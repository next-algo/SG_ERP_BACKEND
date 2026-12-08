namespace ERP.Common
{
    public class ItemSaleHOVM
    {
        public string? ItemCode { get; set; }
        public string? ItemDescription { get; set; }
        public string? TransactionNumber { get; set; }
        public string? CategoryName { get; set; }
        public string? ReferenceCode { get; set; }
        public string? Type { get; set; }
        public DateTime? TransactionDate { get; set; }

        public string? SaleStore { get; set; }
        public double? SaleRate
        {
            get
            {
                return SaleAmount / SaleQuantity;
            }
        }
        public int? SaleQuantity { get; set; }
        public double? SaleAmount { get; set; }

        public string? SaleReturnStore { get; set; }
        public double? SaleReturnRate
        {
            get
            {
                return SaleReturnAmount / SaleReturnQuantity;
            }
        }
        public int? SaleReturnQuantity { get; set; }
        public double? SaleReturnAmount { get; set; }

    }
}
