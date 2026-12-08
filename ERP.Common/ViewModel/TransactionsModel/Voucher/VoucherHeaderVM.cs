using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class VoucherHeaderVM
    {
        //public int Id { get; set; }

        //[StringLength(4)]
        //public string? BranchCode { get; set; }

        //[StringLength(6)]
        //public string? TransactionNumber { get; set; }
        //public DateTime TransactionDate { get; set; }

        //[StringLength(3)]
        //public string? Type { get; set; }

        //[StringLength(9)]
        //public string? TransactionYear { get; set; }

        //[StringLength(9)]
        //public string? ReferenceCode { get; set; }

        //[StringLength(40)]
        //public string? Remarks { get; set; }
        //public double Total { get; set; }

        //public ICollection<VoucherDetailVM> Ledgers { get; set; } = new List<VoucherDetailVM>();
        //public int Status { get; set; }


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

        [StringLength(6)]
        public string? SubType
        {
            get => string.IsNullOrEmpty(_subType?.Trim()) ? null : _subType?.Trim();
            set => _subType = value;
        }
        private string? _subType;

        [StringLength(9)]
        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }
        private string? _referenceCode;

        [StringLength(200)]
        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        private double _total;
        public double Total
        {
            get => Math.Round(_total);
            set => _total = value;
        }

        [StringLength(25)]
        public string? ChequeNumber
        {
            get => string.IsNullOrEmpty(_chequeNumber?.Trim()) ? null : _chequeNumber?.Trim();
            set => _chequeNumber = value;
        }
        private string? _chequeNumber;

        public DateOnly? ChequeDate { get; set; }


        [StringLength(6)]
        public string? FromTransactionNumber
        {
            get => string.IsNullOrEmpty(_fromTransactionNumber?.Trim()) ? null : _fromTransactionNumber?.Trim();
            set => _fromTransactionNumber = value;
        }
        private string? _fromTransactionNumber;

        [StringLength(4)]
        public string? BranchCode1
        {
            get => string.IsNullOrEmpty(_branchCode1?.Trim()) ? null : _branchCode1?.Trim();
            set => _branchCode1 = value;
        }
        private string? _branchCode1;

        [StringLength(20)]
        public string? TrnId
        {
            get => string.IsNullOrEmpty(_trnId?.Trim()) ? null : _trnId?.Trim();
            set => _trnId = value;
        }
        private string? _trnId;
        public string? AccountTitle
        {
            get => string.IsNullOrEmpty(_accountTitle?.Trim()) ? null : _accountTitle?.Trim();
            set => _accountTitle = value;
        }
        private string? _accountTitle;
        public string? FromBankName
        {
            get => string.IsNullOrEmpty(_fromBankName?.Trim()) ? null : _fromBankName?.Trim();
            set => _fromBankName = value;
        }
        private string? _fromBankName;

        [StringLength(20)]
        public string? CNIC
        {
            get => string.IsNullOrEmpty(_CNIC?.Trim()) ? null : _CNIC?.Trim();
            set => _CNIC = value;
        }
        private string? _CNIC;

        [StringLength(9)]
        public string? HOCode
        {
            get => string.IsNullOrEmpty(_HOCode?.Trim()) ? null : _HOCode?.Trim();
            set => _HOCode = value;
        }
        private string? _HOCode;

        //To Store INV Id 
        public int? ReferenceTransactionId { get; set; }
        public string? InvoiceNumber { get; set; }
        public SaleTypeHeaderVM? CashPaymentDetail { get; set; }
        public SaleTypeHeaderVM? ChequePaymentDetail { get; set; }
        public SaleTypeHeaderVM? OnlinePaymentDetail { get; set; }
        public SaleTypeHeaderVM? CreditCardPaymentDetail { get; set; }

        public ICollection<VoucherDetailVM> Ledgers { get; set; } = new List<VoucherDetailVM>();

        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }

    }
}
