using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.PriceChange
{
    public class LocalCostSheetDetailVM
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

        public int BranchStock { get; set; } = 0;
        public int HeadOfficeStock { get; set; } = 0;

        private double? _retailRate;
        public double? RetailRate
        {
            get => _retailRate;
            set => _retailRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _purchaseRate;
        public double? PurchaseRate
        {
            get => _purchaseRate;
            set => _purchaseRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        // Discount Column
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

        public int Status { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
