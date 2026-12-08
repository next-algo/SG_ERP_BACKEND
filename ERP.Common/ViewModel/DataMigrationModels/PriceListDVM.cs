using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class PriceListDVM
    {
        [StringLength(9)]
        public string? TransactionNumber
        {
            get => string.IsNullOrEmpty(_transactionNumber?.Trim()) ? null : _transactionNumber?.Trim();
            set => _transactionNumber = value;
        }
        private string? _transactionNumber;

        public DateTime? TransactionDate { get; set; }

        public string? Time
        {
            get => string.IsNullOrEmpty(_time?.Trim()) ? null : _time?.Trim();
            set => _time = value;
        }
        private string? _time;

        public string? TransactionYear
        {
            get => string.IsNullOrEmpty(_transactionYear?.Trim()) ? null : _transactionYear?.Trim();
            set => _transactionYear = value;
        }
        private string? _transactionYear;

        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public string? PriceListStatus
        {
            get => string.IsNullOrEmpty(_priceListStatus?.Trim()) ? null : _priceListStatus?.Trim();
            set => _priceListStatus = value;
        }
        private string? _priceListStatus;
        public List<PriceListDetailsDVM>? PriceChangeDetails { get; set; }

    }
}
