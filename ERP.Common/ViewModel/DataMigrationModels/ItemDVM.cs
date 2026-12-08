using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class ItemDVM
    //{
    //    [StringLength(15)]
    //    public string ItemCode { get; set; } = string.Empty;

    //    [StringLength(40)]
    //    public string ItemDescription { get; set; } = string.Empty;

    //    [StringLength(4)]
    //    public string? CompanyCode { get; set; }

    //    [StringLength(4)]
    //    public string? CategoryCode { get; set; }

    //    [StringLength(4)]
    //    public string? CapacityCode { get; set; }

    //    [StringLength(4)]
    //    public string? TypeCode { get; set; }

    //    [StringLength(4)]
    //    public string? SeriesCode { get; set; }

    //    [StringLength(1)]
    //    public string? TaxStatus { get; set; } = string.Empty;
    //    public string? PCTCode { get; set; } = string.Empty;
    //    public double? ActualRate { get; set; }
    //    public double? PurchaseRate { get; set; }
    //    public double? SalemanRate { get; set; }
    //    public double? RetailRate { get; set; }
    //    public double? SaleRate { get; set; }
    //    public double? FixRate { get; set; }
    //    public double? HalafRate { get; set; }
    //    public double? LockRate { get; set; }
    //    public double? GroupRate { get; set; }
    //    public double? InstallmentRate { get; set; }
    //    public double? InstallmentPercentage { get; set; }
    //    public int? WebIndex { get; set; }
    //    public double? CashCommision { get; set; }
    //    public DateOnly? CashDate { get; set; }
    //    public double? FixCommision { get; set; }
    //    public DateOnly? FixDate { get; set; }
    //    public string? ItemStatus { get; set; }

    //}


    public class ItemDVM
    {
        private string _itemCode;

        [StringLength(15)]
        public string ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }

        private string _itemDescription;

        [StringLength(40)]
        public string ItemDescription
        {
            get => string.IsNullOrEmpty(_itemDescription?.Trim()) ? null : _itemDescription?.Trim();
            set => _itemDescription = value;
        }

        private string? _companyCode;

        [StringLength(4)]
        public string? CompanyCode
        {
            get => string.IsNullOrEmpty(_companyCode?.Trim()) ? null : _companyCode?.Trim();
            set => _companyCode = value;
        }

        private string? _categoryCode;

        [StringLength(4)]
        public string? CategoryCode
        {
            get => string.IsNullOrEmpty(_categoryCode?.Trim()) ? null : _categoryCode?.Trim();
            set => _categoryCode = value;
        }

        private string? _capacityCode;

        [StringLength(4)]
        public string? CapacityCode
        {
            get => string.IsNullOrEmpty(_capacityCode?.Trim()) ? null : _capacityCode?.Trim();
            set => _capacityCode = value;
        }

        private string? _typeCode;

        [StringLength(4)]
        public string? TypeCode
        {
            get => string.IsNullOrEmpty(_typeCode?.Trim()) ? null : _typeCode?.Trim();
            set => _typeCode = value;
        }

        private string? _seriesCode;

        [StringLength(4)]
        public string? SeriesCode
        {
            get => string.IsNullOrEmpty(_seriesCode?.Trim()) ? null : _seriesCode?.Trim();
            set => _seriesCode = value;
        }

        private string _taxStatus;

        [StringLength(1)]
        public string TaxStatus
        {
            get => string.IsNullOrEmpty(_taxStatus?.Trim()) ? null : _taxStatus?.Trim();
            set => _taxStatus = value;
        }

        private string _pctCode;

        public string PCTCode
        {
            get => string.IsNullOrEmpty(_pctCode?.Trim()) ? null : _pctCode?.Trim();
            set => _pctCode = value;
        }

        private double? _actualRate;
        public double? ActualRate
        {
            get => _actualRate;
            set => _actualRate = value;
        }

        private double? _purchaseRate;
        public double? PurchaseRate
        {
            get => _purchaseRate;
            set => _purchaseRate = value;
        }

        private double? _salemanRate;
        public double? SalemanRate
        {
            get => _salemanRate;
            set => _salemanRate = value;
        }

        private double? _retailRate;
        public double? RetailRate
        {
            get => _retailRate;
            set => _retailRate = value;
        }

        private double? _saleRate;
        public double? SaleRate
        {
            get => _saleRate;
            set => _saleRate = value;
        }

        private double? _fixRate;
        public double? FixRate
        {
            get => _fixRate;
            set => _fixRate = value;
        }

        private double? _halafRate;
        public double? HalafRate
        {
            get => _halafRate;
            set => _halafRate = value;
        }

        private double? _lockRate;
        public double? LockRate
        {
            get => _lockRate;
            set => _lockRate = value;
        }

        private double? _groupRate;
        public double? GroupRate
        {
            get => _groupRate;
            set => _groupRate = value;
        }

        private double? _installmentRate;
        public double? InstallmentRate
        {
            get => _installmentRate;
            set => _installmentRate = value;
        }

        private double? _installmentPercentage;
        public double? InstallmentPercentage
        {
            get => _installmentPercentage;
            set => _installmentPercentage = value;
        }

        private int? _webIndex;
        public int? WebIndex
        {
            get => _webIndex;
            set => _webIndex = value;
        }

        private double? _cashCommision;
        public double? CashCommision
        {
            get => _cashCommision;
            set => _cashCommision = value;
        }

        private DateTime? _cashDate;
        public DateTime? CashDate
        {
            get => _cashDate;
            set => _cashDate = value;
        }

        private double? _fixCommision;
        public double? FixCommision
        {
            get => _fixCommision;
            set => _fixCommision = value;
        }

        private DateTime? _fixDate;
        public DateTime? FixDate
        {
            get => _fixDate;
            set => _fixDate = value;
        }

        private string? _itemStatus;
        public string? ItemStatus
        {
            get => string.IsNullOrEmpty(_itemStatus?.Trim()) ? null : _itemStatus?.Trim();
            set => _itemStatus = value;
        }
    }

}
