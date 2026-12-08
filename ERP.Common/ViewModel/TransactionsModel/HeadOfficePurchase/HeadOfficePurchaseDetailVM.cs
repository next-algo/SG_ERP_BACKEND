namespace ERP.Common.ViewModel.Header
{
    public class HeadOfficePurchaseDetailVM
    {
        public int Id { get; set; }

        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }
        private string? _referenceCode;

        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public string? DigitalInvoiceNumber
        {
            get => string.IsNullOrEmpty(_digitalInvoiceNumber?.Trim()) ? null : _digitalInvoiceNumber?.Trim();
            set => _digitalInvoiceNumber = value;
        }
        private string? _digitalInvoiceNumber;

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

        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        public string? ItemDescription
        {
            get => string.IsNullOrEmpty(_itemDescription?.Trim()) ? null : _itemDescription?.Trim();
            set => _itemDescription = value;
        }
        private string? _itemDescription;

        public int Quantity { get; set; }

        private double? _purchaseRate;
        public double? PurchaseRate
        {
            get => _purchaseRate;
            set => _purchaseRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }
        private double? _actualRate;
        public double? ActualRate
        {
            get => _actualRate;
            set => _actualRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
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

        private double? _retailRate;
        public double? RetailRate
        {
            get => _retailRate;
            set => _retailRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
            set => _storeCode = value;
        }
        private string? _storeCode;

        public string? OrderNumber
        {
            get => string.IsNullOrEmpty(_orderNumber?.Trim()) ? null : _orderNumber?.Trim();
            set => _orderNumber = value;
        }
        private string? _orderNumber;
        public DateTime? OrderDate { get; set; }

        private double _taxAmount;
        public double TaxAmount
        {
            get => _taxAmount;
            set => _taxAmount = Math.Round(value);
        }

        private double _taxAmountPerUnit;
        public double TaxAmountPerUnit
        {
            get => _taxAmountPerUnit;
            set => _taxAmountPerUnit = Math.Round(value);
        }

        private double _furtherTax;
        public double FurtherTax
        {
            get => _furtherTax;
            set => _furtherTax = Math.Round(value);
        }

        private double _furtherTaxPerUnit;
        public double FurtherTaxPerUnit
        {
            get => _furtherTaxPerUnit;
            set => _furtherTaxPerUnit = Math.Round(value);
        }

        private double _incomeTax;
        public double IncomeTax
        {
            get => _incomeTax;
            set => _incomeTax = Math.Round(value);
        }

        private double _incomeTaxPerUnit;
        public double IncomeTaxPerUnit
        {
            get => _incomeTaxPerUnit;
            set => _incomeTaxPerUnit = Math.Round(value);
        }

        private double _discountAmount;
        public double DiscountAmount
        {
            get => _discountAmount;
            set => _discountAmount = Math.Round(value);
        }

        private double _discountAmountPerUnit;
        public double DiscountAmountPerUnit
        {
            get => _discountAmountPerUnit;
            set => _discountAmountPerUnit = Math.Round(value);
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
