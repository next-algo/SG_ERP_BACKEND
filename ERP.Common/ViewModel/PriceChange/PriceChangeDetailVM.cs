using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.PriceChange
{
    public class PriceChangeDetailVM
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

        private double? _purchaseRate;
        public double? PurchaseRate
        {
            get => _purchaseRate;
            set => _purchaseRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        //public double? SaleRate { get; set; }
        //public double? SalemanRate { get; set; }
        //public double? FixRate { get; set; }
        //public double? ActualRate { get; set; }
        //public double? AverageRate { get; set; }
        //public double? HalafRate { get; set; }
        //public double? LockRate { get; set; }
        //public double? RetailRate { get; set; }
        //public double? GroupRate { get; set; }

        private double? _saleRate;
        public double? SaleRate
        {
            get => _saleRate;
            set => _saleRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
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

        private double? _actualRate;
        public double? ActualRate
        {
            get => _actualRate;
            set => _actualRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _averageRate;
        public double? AverageRate
        {
            get => _averageRate;
            set => _averageRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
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

        private double? _retailRate;
        public double? RetailRate
        {
            get => _retailRate;
            set => _retailRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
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
