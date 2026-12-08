namespace ERP.Common
{
    public class ItemStockVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;

        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string CapacityCode { get; set; } = string.Empty;
        public string CapacityName { get; set; } = string.Empty;

        public string SeriesCode { get; set; } = string.Empty;
        public string SeriesName { get; set; } = string.Empty;

        public double? Rate { get; set; }
        public double? Amount { get { return Rate * Stock; } }
        public int? Stock { get; set; } = 0;
        public int? SerialNumberStock { get; set; } = 0;
        public string? BranchCode { get; set; }

        public List<SerialStockVM>? SerialNumbers { get; set; } = new();
    }
    public class SerialStockVM
    {
        public string? SerialNumber { get; set; }
        public int Stock { get; set; }   // +ve or -ve
    }

}
