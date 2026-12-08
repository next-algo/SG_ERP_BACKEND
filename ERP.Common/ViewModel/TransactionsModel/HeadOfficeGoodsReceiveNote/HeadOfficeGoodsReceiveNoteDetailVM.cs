namespace ERP.Common.ViewModel.Header
{
    public class HeadOfficeGoodsReceiveNoteDetailVM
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
