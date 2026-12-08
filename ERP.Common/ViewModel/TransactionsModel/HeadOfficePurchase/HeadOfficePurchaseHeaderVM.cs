using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class HeadOfficePurchaseHeaderVM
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

        public string? ReferenceAccountName
        {
            get => string.IsNullOrEmpty(_referenceAccountName?.Trim()) ? null : _referenceAccountName?.Trim();
            set => _referenceAccountName = value;
        }
        private string? _referenceAccountName;

        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        public double Total { get; set; }

        public string? Address
        {
            get => string.IsNullOrEmpty(_address?.Trim()) ? null : _address?.Trim();
            set => _address = value;
        }
        private string? _address;

        public string? Subject
        {
            get => string.IsNullOrEmpty(_subject?.Trim()) ? null : _subject?.Trim();
            set => _subject = value;
        }
        private string? _subject;

        public string? GRNNumber
        {
            get => string.IsNullOrEmpty(_grnNumber?.Trim()) ? null : _grnNumber?.Trim();
            set => _grnNumber = value;
        }
        private string? _grnNumber;

        public DateTime? GRNDate { get; set; }

        public string? OrderNumber
        {
            get => string.IsNullOrEmpty(_orderNumber?.Trim()) ? null : _orderNumber?.Trim();
            set => _orderNumber = value;
        }
        private string? _orderNumber;
        public int? CreditDay { get; set; }
        public DateTime? OrderDate { get; set; }

        [StringLength(40)]
        public string? ReferenceDescription
        {
            get => string.IsNullOrEmpty(_referenceDescription?.Trim()) ? null : _referenceDescription?.Trim();
            set => _referenceDescription = value;
        }
        private string? _referenceDescription;

        [StringLength(40)]
        public string? GSTInv
        {
            get => string.IsNullOrEmpty(_gSTInv?.Trim()) ? null : _gSTInv?.Trim();
            set => _gSTInv = value;
        }
        private string? _gSTInv;

        public DateTime? InvDate { get; set; }

        [StringLength(20)]
        public string? NTN
        {
            get => string.IsNullOrEmpty(_NTN?.Trim()) ? null : _NTN?.Trim();
            set => _NTN = value;
        }
        private string? _NTN;


        [StringLength(20)]
        public string? STN
        {
            get => string.IsNullOrEmpty(_STN?.Trim()) ? null : _STN?.Trim();
            set => _STN = value;
        }
        private string? _STN;

        public string? IsIncentiveApplicable
        {
            get => string.IsNullOrEmpty(_isIncentiveApplicable?.Trim()) ? null : _isIncentiveApplicable?.Trim();
            set => _isIncentiveApplicable = value;
        }
        private string? _isIncentiveApplicable;

        public string? IncentiveNotApplicableReason
        {
            get => string.IsNullOrEmpty(_incentiveNotApplicableReason?.Trim()) ? null : _incentiveNotApplicableReason?.Trim();
            set => _incentiveNotApplicableReason = value;
        }
        private string? _incentiveNotApplicableReason;

        public string? IncentiveNotApplicableReasonRemarks
        {
            get => string.IsNullOrEmpty(_incentiveNotApplicableReasonRemarks?.Trim()) ? null : _incentiveNotApplicableReasonRemarks?.Trim();
            set => _incentiveNotApplicableReasonRemarks = value;
        }
        private string? _incentiveNotApplicableReasonRemarks;

        public ICollection<HeadOfficePurchaseDetailVM> Transactions { get; set; } = new List<HeadOfficePurchaseDetailVM>();
        public ICollection<LedgerVM> Ledgers { get; set; } = new List<LedgerVM>();

        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
