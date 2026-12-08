using System.ComponentModel.DataAnnotations;
namespace ERP.Common.ViewModel.Header
{
    public class ItemMovementHeaderVM
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode
        {
            get => string.IsNullOrEmpty(_branchCode?.Trim()) ? null : _branchCode?.Trim();
            set => _branchCode = value;
        }
        private string? _branchCode;

        [StringLength(6)]
        public string? TransactionNumber
        {
            get => string.IsNullOrEmpty(_transactionNumber?.Trim()) ? null : _transactionNumber?.Trim();
            set => _transactionNumber = value;
        }
        private string? _transactionNumber;

        public DateTime TransactionDate { get; set; }

        [StringLength(3)]
        public string? Type
        {
            get => string.IsNullOrEmpty(_type?.Trim()) ? null : _type?.Trim();
            set => _type = value;
        }
        private string? _type;

        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        public double Total { get; set; }

        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
            set => _storeCode = value;
        }
        private string? _storeCode;

        public ICollection<ItemMovementDetailVM> Transactions { get; set; } = new List<ItemMovementDetailVM>();

        public int Status { get; set; }

        public string? TransactionStatus
        {
            get => Transactions.Where(x => x.TransactionStatus == Common.TransactionStatus.PENDING).Count() > 0 ? "P" : null;
        }


        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
