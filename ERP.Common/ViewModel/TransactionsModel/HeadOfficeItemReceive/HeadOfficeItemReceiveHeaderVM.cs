using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class HeadOfficeItemReceiveHeaderVM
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

        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }
        private string? _referenceCode;

        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        public double Total { get; set; }

        public DateOnly? IssueDate { get; set; }

        //To Store Branch Item Issue Number
        [StringLength(6)]
        public string? IssueNumber
        {
            get => string.IsNullOrEmpty(_issueNumber?.Trim()) ? null : _issueNumber?.Trim();
            set => _issueNumber = value;
        }
        private string? _issueNumber;
        //If Issue By Inv Then OrderNumber Will be Used.

        [StringLength(4)]
        public string? BranchCode1
        {
            get => string.IsNullOrEmpty(_branchCode1?.Trim()) ? null : _branchCode1?.Trim();
            set => _branchCode1 = value;
        }
        private string? _branchCode1;

        //To Store Sale Return Number
        [StringLength(6)]
        public string? FromTransactionNumber { get; set; }

        [StringLength(2)]
        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_storeCode?.Trim()) ? null : _storeCode?.Trim();
            set => _storeCode = value;
        }
        private string? _storeCode;

        /// <summary>
        /// Sale Return Status / Item Receive Auto only: the listed document's GodownSourceStamp and financial year.
        /// When set, the save is refused if the branch changed the sale return / issue after the list was loaded.
        /// </summary>
        public string? SourceStamp { get; set; }
        public string? SourceYear { get; set; }

        public ICollection<HeadOfficeItemReceiveDetailVM> Transactions { get; set; } = new List<HeadOfficeItemReceiveDetailVM>();
        public ICollection<LedgerVM> Ledgers { get; set; } = new List<LedgerVM>();

        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
