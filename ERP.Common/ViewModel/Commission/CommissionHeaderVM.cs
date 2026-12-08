using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class CommissionHeaderVM
    {
        public int Id { get; set; }
        [StringLength(6)]
        public string? TransactionNumber
        {
            get => string.IsNullOrEmpty(_transactionNumber?.Trim()) ? null : _transactionNumber?.Trim();
            set => _transactionNumber = value;
        }
        private string? _transactionNumber;

        public DateTime? TransactionDate { get; set; }

        [StringLength(9)]
        public string? TransactionYear
        {
            get => string.IsNullOrEmpty(_transactionYear?.Trim()) ? null : _transactionYear?.Trim();
            set => _transactionYear = value;
        }
        private string? _transactionYear;

        [StringLength(3)]
        public string? Type
        {
            get => string.IsNullOrEmpty(_type?.Trim()) ? null : _type?.Trim();
            set => _type = value;
        }
        private string? _type;

        [StringLength(40)]
        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        public List<CommissionDetailVM>? CommissionDetails { get; set; }

        public int? Status { get; set; }

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }

}
