namespace ERP.Common
{
    public class SaleVM
    {
        public string? Name { get; set; }
        public string? Code { get; set; }
        public long Count { get; set; }
        public long Count2 { get; set; }
        public long Total { get; set; }
        public string? Field1 { get; set; }
        public string? Field2 { get; set; }
        public string? Field3 { get; set; }
        public string? Field4 { get; set; }
        public double? Count3 { get; set; }
        public double? Count4 { get; set; }
        public double? Margin1 { get; set; }
        public double? Margin2 { get; set; }
        public double? MPP
        {
            get
            {
                if (Count2 == 0)
                    return 0;

                return Count3 / Count2;
            }
        }
    }
}
