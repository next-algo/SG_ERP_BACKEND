namespace ERP.Common.ViewModel.Header
{
    public class SaleOrderDetailVM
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

        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }

        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        public int Quantity { get; set; }

        public double? PurchaseRate { get; set; }
        public double? SaleRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? FixRate { get; set; }
        public double? ActualRate { get; set; }
        public double? RetailRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }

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

        private bool _isSerialNumberRequired;
        public bool IsSerialNumberRequired
        {
            get => _isSerialNumberRequired;
            set => _isSerialNumberRequired = value;
        }

        public double? FixCommission { get; set; }
        public double? CashCommission { get; set; }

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

        public double? TaxRate { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
