namespace ERP.Common
{
    public class CustomerSaleHOVM
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public double? Rate
        {
            get
            {
                return Amount / Quantity;
            }
        }
        public int? Quantity { get; set; }
        public double? Amount { get; set; }
        public double? Margin { get; set; }
        public double? MarginPercentage
        {
            get
            {
                return (Margin / Amount) * 100;
            }
        }
        public double Discount { get; set; } = 0;
        public double? NetMargin { get { return Margin - Discount; } }
        public double? NetMarginPercentage
        {
            get
            {
                return (NetMargin / Amount) * 100;
            }
        }
    }
}
