using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    //public class BranchItemSaleReturnDetailVM
    //{
    //    public int Id { get; set; }

    //    public string? ReferenceCode
    //    {
    //        get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
    //        set => _referenceCode = value;
    //    }
    //    private string? _referenceCode;

    //    public string? Description
    //    {
    //        get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
    //        set => _description = value;
    //    }
    //    private string? _description;

    //    public double DebitAmount { get; set; }
    //    public double CreditAmount { get; set; }

    //    public string? ItemCode
    //    {
    //        get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
    //        set => _itemCode = value;
    //    }
    //    private string? _itemCode;

    //    public int Quantity { get; set; }

    //    public double? PurchaseRate { get; set; }
    //    public double? SaleRate { get; set; }
    //    public double? SalemanRate { get; set; }
    //    public double? FixRate { get; set; }
    //    public double? ActualRate { get; set; }
    //    public double? HalafRate { get; set; }
    //    public double? LockRate { get; set; }
    //    public double? RetailRate { get; set; }

    //    public double? CashCommission { get; set; }
    //    public double? FixCommission { get; set; }

    //    public string? StoreCode
    //    {
    //        get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
    //        set => _storeCode = value;
    //    }
    //    private string? _storeCode;

    //    [StringLength(3)]
    //    public string? EmployeeCode
    //    {
    //        get => string.IsNullOrEmpty(_employeeCode?.Trim()) ? null : _employeeCode?.Trim();
    //        set => _employeeCode = value;
    //    }
    //    private string? _employeeCode;

    //    public double TaxAmount { get; set; }
    //    public int TaxRate { get; set; }

    //    public List<ChangeLogVM>? ChangeLogs { get; set; }
    //}


    //Updated Model having all values rounded
    public class BranchItemSaleReturnDetailVM
    {
        public int Id { get; set; }

        private string? _referenceCode;
        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }

        private string? _description;
        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }

        private double _debitAmount;
        public double DebitAmount
        {
            get => _debitAmount;
            set => _debitAmount = Math.Round(value);
        }

        private double _creditAmount;
        public double CreditAmount
        {
            get => _creditAmount;
            set => _creditAmount = Math.Round(value);
        }

        private double _discountAmount;
        public double DiscountAmount
        {
            get => _discountAmount;
            set => _discountAmount = Math.Round(value);
        }

        private string? _itemCode;
        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }

        private string? _itemCompanyCode;
        public string? ItemCompanyCode
        {
            get => string.IsNullOrEmpty(_itemCompanyCode?.Trim()) ? null : _itemCompanyCode?.Trim();
            set => _itemCompanyCode = value;
        }

        private string? _categoryCode;
        public string? CategoryCode
        {
            get => string.IsNullOrEmpty(_categoryCode?.Trim()) ? null : _categoryCode?.Trim();
            set => _categoryCode = value;
        }

        private string? _categoryName;
        public string? CategoryName
        {
            get => string.IsNullOrEmpty(_categoryName?.Trim()) ? null : _categoryName?.Trim();
            set => _categoryName = value;
        }

        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set => _quantity = value;
        }

        private double? _purchaseRate;
        public double? PurchaseRate
        {
            get => _purchaseRate;
            set => _purchaseRate = Math.Round(value ?? 0);
        }

        private double? _saleRate;
        public double? SaleRate
        {
            get => _saleRate;
            set => _saleRate = Math.Round(value ?? 0);
        }

        private double? _salemanRate;
        public double? SalemanRate
        {
            get => _salemanRate;
            set => _salemanRate = Math.Round(value ?? 0);
        }

        private double? _fixRate;
        public double? FixRate
        {
            get => _fixRate;
            set => _fixRate = Math.Round(value ?? 0);
        }

        private double? _actualRate;
        public double? ActualRate
        {
            get => _actualRate;
            set => _actualRate = Math.Round(value ?? 0);
        }

        private double? _halafRate;
        public double? HalafRate
        {
            get => _halafRate;
            set => _halafRate = Math.Round(value ?? 0);
        }

        private double? _lockRate;
        public double? LockRate
        {
            get => _lockRate;
            set => _lockRate = Math.Round(value ?? 0);
        }

        private double? _retailRate;
        public double? RetailRate
        {
            get => _retailRate;
            set => _retailRate = Math.Round(value ?? 0);
        }

        private double? _cashCommission;
        public double? CashCommission
        {
            get => _cashCommission;
            set => _cashCommission = Math.Round(value ?? 0);
        }

        private double? _fixCommission;
        public double? FixCommission
        {
            get => _fixCommission;
            set => _fixCommission = Math.Round(value ?? 0);
        }

        private double? _SMTurnoverPercentage;
        public double? SMTurnoverPercentage
        {
            get => _SMTurnoverPercentage;
            set => _SMTurnoverPercentage = value;
        }

        private double? _BMTurnoverPercentage_Part1;
        public double? BMTurnoverPercentage_Part1
        {
            get => _BMTurnoverPercentage_Part1;
            set => _BMTurnoverPercentage_Part1 = value;
        }

        private double? _BMTurnoverPercentage_Part2;
        public double? BMTurnoverPercentage_Part2
        {
            get => _BMTurnoverPercentage_Part2;
            set => _BMTurnoverPercentage_Part2 = value;
        }

        private string? _storeCode;
        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
            set => _storeCode = value;
        }

        private string? _employeeCode;
        [StringLength(3)]
        public string? EmployeeCode
        {
            get => string.IsNullOrEmpty(_employeeCode?.Trim()) ? null : _employeeCode?.Trim();
            set => _employeeCode = value;
        }

        private double _taxAmount;
        public double TaxAmount
        {
            get => _taxAmount;
            set => _taxAmount = Math.Round(value);
        }

        private int _taxRate;
        public int TaxRate
        {
            get => _taxRate;
            set => _taxRate = value;
        }
        private double _salesmanCommission { get; set; }
        public double SalesmanCommission
        {
            get => _salesmanCommission;
            set => _salesmanCommission = Math.Round(value);
        }

        //Discount Columns
        private double _earlyPaymentDiscount;
        public double EarlyPaymentDiscount
        {
            get => _earlyPaymentDiscount;
            set => _earlyPaymentDiscount = Math.Round(value);
        }

        private double _rebateDiscount;
        public double RebateDiscount
        {
            get => _rebateDiscount;
            set => _rebateDiscount = Math.Round(value);
        }

        private double _specialDiscount;
        public double SpecialDiscount
        {
            get => _specialDiscount;
            set => _specialDiscount = Math.Round(value);
        }

        private double _slabDiscount;
        public double SlabDiscount
        {
            get => _slabDiscount;
            set => _slabDiscount = Math.Round(value);
        }

        private double _sellInIncentive;
        public double SellInIncentive
        {
            get => _sellInIncentive;
            set => _sellInIncentive = Math.Round(value);
        }

        private double _sellOutIncentive;
        public double SellOutIncentive
        {
            get => _sellOutIncentive;
            set => _sellOutIncentive = Math.Round(value);
        }

        private double _quarterDiscount;
        public double QuarterDiscount
        {
            get => _quarterDiscount;
            set => _quarterDiscount = Math.Round(value);
        }

        private double _tourDiscount;
        public double TourDiscount
        {
            get => _tourDiscount;
            set => _tourDiscount = Math.Round(value);
        }

        private double _other1;
        public double Other1
        {
            get => _other1;
            set => _other1 = Math.Round(value);
        }

        private double _other2;
        public double Other2
        {
            get => _other2;
            set => _other2 = Math.Round(value);
        }

        private double _other3;
        public double Other3
        {
            get => _other3;
            set => _other3 = Math.Round(value);
        }

        private double _other4;
        public double Other4
        {
            get => _other4;
            set => _other4 = Math.Round(value);
        }

        private double _other5;
        public double Other5
        {
            get => _other5;
            set => _other5 = Math.Round(value);
        }

        private double _annualIncentive;
        public double AnnualIncentive
        {
            get => _annualIncentive;
            set => _annualIncentive = Math.Round(value);
        }

        private double _headOfficeOverhead;
        public double HeadOfficeOverhead
        {
            get => _headOfficeOverhead;
            set => _headOfficeOverhead = Math.Round(value);
        }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
        public List<string>? SerialNumbers { get; set; }

        private bool _isSerialNumberRequired;
        public bool IsSerialNumberRequired
        {
            get => _isSerialNumberRequired;
            set => _isSerialNumberRequired = value;
        }
    }
}