using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.PriceChange
{
    public class WebSheetDetailVM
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

        public int HeadOfficeStock { get; set; } = 0;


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

        private double? _webRate;
        public double? WebRate
        {
            get => _webRate;
            set => _webRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        private double? _webDiscountRate;
        public double? WebDiscountRate
        {
            get => _webDiscountRate;
            set => _webDiscountRate = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        public int Status { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
