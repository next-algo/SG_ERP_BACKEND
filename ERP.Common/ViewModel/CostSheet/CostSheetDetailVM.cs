using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.PriceChange
{
    public class CostSheetDetailVM
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(60)]
        public string? Description { get; set; }

        [StringLength(15)]
        public string? ItemCode { get; set; }

        private double? _mrpExlusiveOfSalesTax;
        public double? MRPExlusiveOfSalesTax
        {
            get => _mrpExlusiveOfSalesTax;
            set => _mrpExlusiveOfSalesTax = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _salesTax;
        public double? SalesTax
        {
            get => _salesTax;
            set => _salesTax = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _retailRate;
        public double? RetailRate
        {
            get => _retailRate;
            set => _retailRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _saleRate;
        public double? SaleRate
        {
            get => _saleRate;
            set => _saleRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _discountOnInvoice;
        public double? DiscountOnInvoice
        {
            get => _discountOnInvoice;
            set => _discountOnInvoice = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _advanceIncomeTax;
        public double? AdvanceIncomeTax
        {
            get => _advanceIncomeTax;
            set => _advanceIncomeTax = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _purchaseRate;
        public double? PurchaseRate
        {
            get => _purchaseRate;
            set => _purchaseRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _salesmanCommission { get; set; }
        public double? SalesmanCommission
        {
            get => _salesmanCommission;
            set => _salesmanCommission = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _earlyPaymentDiscount;
        public double? EarlyPaymentDiscount
        {
            get => _earlyPaymentDiscount;
            set => _earlyPaymentDiscount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _rebateDiscount;
        public double? RebateDiscount
        {
            get => _rebateDiscount;
            set => _rebateDiscount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _slabDiscount;
        public double? SlabDiscount
        {
            get => _slabDiscount;
            set => _slabDiscount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _specialDiscount;
        public double? SpecialDiscount
        {
            get => _specialDiscount;
            set => _specialDiscount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _sellInIncentive;
        public double? SellInIncentive
        {
            get => _sellInIncentive;
            set => _sellInIncentive = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _sellOutIncentive;
        public double? SellOutIncentive
        {
            get => _sellOutIncentive;
            set => _sellOutIncentive = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _quarterDiscount;
        public double? QuarterDiscount
        {
            get => _quarterDiscount;
            set => _quarterDiscount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _tourDiscount;
        public double? TourDiscount
        {
            get => _tourDiscount;
            set => _tourDiscount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _other1;
        public double? Other1
        {
            get => _other1;
            set => _other1 = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _other2;
        public double? Other2
        {
            get => _other2;
            set => _other2 = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _other3;
        public double? Other3
        {
            get => _other3;
            set => _other3 = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _other4;
        public double? Other4
        {
            get => _other4;
            set => _other4 = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _other5;
        public double? Other5
        {
            get => _other5;
            set => _other5 = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _total;
        public double? Total
        {
            get => _total;
            set => _total = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _annualIncentive;
        public double? AnnualIncentive
        {
            get => _annualIncentive;
            set => _annualIncentive = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _totalDiscount;
        public double? TotalDiscount
        {
            get => _totalDiscount;
            set => _totalDiscount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _netCost;
        public double? NetCost
        {
            get => _netCost;
            set => _netCost = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _headOfficeOverhead;
        public double? HeadOfficeOverhead
        {
            get => _headOfficeOverhead;
            set => _headOfficeOverhead = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _actualRate;
        public double? ActualRate
        {
            get => _actualRate;
            set => _actualRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _salemanRate;
        public double? SalemanRate
        {
            get => _salemanRate;
            set => _salemanRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _fixRate;
        public double? FixRate
        {
            get => _fixRate;
            set => _fixRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _halafRate;
        public double? HalafRate
        {
            get => _halafRate;
            set => _halafRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _lockRate;
        public double? LockRate
        {
            get => _lockRate;
            set => _lockRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _groupRate;
        public double? GroupRate
        {
            get => _groupRate;
            set => _groupRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _cashCommission;
        public double? CashCommission
        {
            get => _cashCommission;
            set => _cashCommission = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _fixCommission;
        public double? FixCommission
        {
            get => _fixCommission;
            set => _fixCommission = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        public int Status { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
