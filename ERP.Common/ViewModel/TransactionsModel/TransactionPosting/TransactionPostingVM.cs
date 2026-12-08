using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class TransactionPostingVM
    {
        public int Id { get; set; }

        public DateTime TransactionDate { get; set; }

        [StringLength(6)]
        public string? TransactionNumber
        {
            get => string.IsNullOrEmpty(_transactionNumber?.Trim()) ? null : _transactionNumber?.Trim();
            set => _transactionNumber = value;
        }
        private string? _transactionNumber;

        [StringLength(3)]
        public string? Type
        {
            get => string.IsNullOrEmpty(_type?.Trim()) ? null : _type?.Trim();
            set => _type = value;
        }
        private string? _type;

        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public double Total { get; set; }
        public bool IsPosted { get; set; }
    }
}
