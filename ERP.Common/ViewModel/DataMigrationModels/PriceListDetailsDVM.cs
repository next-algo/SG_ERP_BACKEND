using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class PriceListDetailsDVM
    //{
    //    [StringLength(15)]
    //    public string ItemCode { get; set; } = string.Empty;

    //    [StringLength(40)]
    //    public string Description { get; set; } = string.Empty;

    //    public double? ActualRate { get; set; }
    //    public double? PurchaseRate { get; set; }
    //    public double? SalemanRate { get; set; }
    //    public double? RetailRate { get; set; }
    //    public double? SaleRate { get; set; }
    //    public double? FixRate { get; set; }
    //    public double? HalafRate { get; set; }
    //    public double? LockRate { get; set; }
    //}


    public class PriceListDetailsDVM
    {
        [StringLength(15)]
        public string ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        [StringLength(40)]
        public string Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public double? ActualRate { get; set; }
        public double? PurchaseRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? RetailRate { get; set; }
        public double? SaleRate { get; set; }
        public double? FixRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }
    }

}
