namespace ERP.Common
{
    public class ItemSaleReportVM
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public double Amount { get; set; }
        public int Quantity { get; set; }
        public int IsHalaf { get; set; }
        public double Rate
        {
            get
            {
                return Amount / Quantity;
            }
        }
    }
}
