using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class BranchItemSaleHeaderVM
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

        [StringLength(6)]
        public string? SubType
        {
            get => string.IsNullOrEmpty(_subType?.Trim()) ? null : _subType?.Trim();
            set => _subType = value;
        }
        private string? _subType;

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

        //Backend Field is {ReferenceDescription}
        public string? CashCode
        {
            get => string.IsNullOrEmpty(_cashCode?.Trim()) ? null : _cashCode?.Trim();
            set => _cashCode = value;
        }
        private string? _cashCode;


        [StringLength(60)]
        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;

        public double Total { get; set; }

        [StringLength(3)]
        public string? EmployeeCode
        {
            get => string.IsNullOrEmpty(_employeeCode?.Trim()) ? null : _employeeCode?.Trim();
            set => _employeeCode = value;
        }
        private string? _employeeCode;

        [StringLength(40)]
        public string? CustomerName
        {
            get => string.IsNullOrEmpty(_customerName?.Trim()) ? null : _customerName?.Trim();
            set => _customerName = value;
        }
        private string? _customerName;

        public string? Address
        {
            get => string.IsNullOrEmpty(_address?.Trim()) ? null : _address?.Trim();
            set => _address = value;
        }
        private string? _address;

        [StringLength(11)]
        public string? MobileNumber
        {
            get => string.IsNullOrEmpty(_mobileNumber?.Trim()) ? null : _mobileNumber?.Trim();
            set => _mobileNumber = value;
        }
        private string? _mobileNumber;

        [StringLength(15)]
        public string? CNIC
        {
            get => string.IsNullOrEmpty(_CNIC?.Trim()) ? null : _CNIC?.Trim();
            set => _CNIC = value;
        }
        private string? _CNIC;

        [StringLength(9)]
        public string? NTN
        {
            get => string.IsNullOrEmpty(_NTN?.Trim()) ? null : _NTN?.Trim();
            set => _NTN = value;
        }
        private string? _NTN;

        [StringLength(30)]
        public string? UniqueCode
        {
            get => string.IsNullOrEmpty(_uniqueCode?.Trim()) ? null : _uniqueCode?.Trim();
            set => _uniqueCode = value;
        }
        private string? _uniqueCode;

        public string? OrderNumber
        {
            get => string.IsNullOrEmpty(_orderNumber?.Trim()) ? null : _orderNumber?.Trim();
            set => _orderNumber = value;
        }
        private string? _orderNumber;

        //To Store Financial Year of OrderNumber
        public string? Subject
        {
            get => string.IsNullOrEmpty(_subject?.Trim()) ? null : _subject?.Trim();
            set => _subject = value;
        }
        private string? _subject;

        public int? CreditDay { get; set; }

        private double _cardCharges;
        public double CardCharges
        {
            get => _cardCharges;
            set => _cardCharges = Math.Round(value);
        }

        public double? CashReceived { get; set; }
        public double? TotalInstallments { get; set; }
        public double? InstallmentAmount { get; set; }
        public DateTime? PromiseDate { get; set; }

        public ICollection<BranchItemSaleDetailVM> Transactions { get; set; } = new List<BranchItemSaleDetailVM>();
        public ICollection<LedgerVM>? Ledgers { get; set; } = new List<LedgerVM>();

        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
