using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class HeaderDVM
    //{
    //    [StringLength(4)]
    //    public string? BranchCode { get; set; }

    //    [StringLength(6)]
    //    public string? TransactionNumber { get; set; }
    //    public DateTime Date { get; set; }

    //    [StringLength(3)]
    //    public string? Type { get; set; }

    //    [StringLength(9)]
    //    public string? TransactionYear { get; set; }

    //    [StringLength(9)]
    //    public string? ReferenceCode { get; set; }

    //    [StringLength(40)]
    //    public string? Remarks { get; set; }
    //    public double Total { get; set; }

    //    [StringLength(3)]
    //    public string? EmployeeCode { get; set; }


    //    [StringLength(40)]
    //    public string? CustomerName { get; set; }

    //    [StringLength(40)]
    //    public string? Address1 { get; set; }

    //    [StringLength(40)]
    //    public string? Address2 { get; set; }

    //    [StringLength(11)]
    //    public string? MobileNumber { get; set; }

    //    public double? CashReceived { get; set; }
    //    public double? TotalInstallments { get; set; }
    //    public double? InstallmentAmount { get; set; }
    //    public DateTime? PromiseDate { get; set; }

    //    [StringLength(25)]
    //    public string? ChequeNumber { get; set; }
    //    public DateOnly? ChequeDate { get; set; }

    //    public ICollection<TransactionDVM> Transactions { get; set; } = new List<TransactionDVM>();
    //    public ICollection<LedgerDVM> Ledgers { get; set; } = new List<LedgerDVM>();

    //    public string? HeaderStatus { get; set; }
    //}

    public class HeaderDVM
    {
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

        public DateTime Date { get; set; }

        public string? Time
        {
            get => string.IsNullOrEmpty(_time?.Trim()) ? null : _time?.Trim();
            set => _time = value;
        }
        private string? _time;

        [StringLength(3)]
        public string? Type
        {
            get => string.IsNullOrEmpty(_type?.Trim()) ? null : _type?.Trim();
            set => _type = value;
        }
        private string? _type;

        [StringLength(9)]
        public string? TransactionYear
        {
            get => string.IsNullOrEmpty(_transactionYear?.Trim()) ? null : _transactionYear?.Trim();
            set => _transactionYear = value;
        }
        private string? _transactionYear;

        [StringLength(9)]
        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }
        private string? _referenceCode;

        [StringLength(40)]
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
            get => string.IsNullOrEmpty(_GSTInv?.Trim()) ? null : _GSTInv?.Trim();
            set => _GSTInv = value;
        }
        private string? _GSTInv;
        public DateTime? InvDate { get; set; }

        public int? CreditDay { get; set; }

        public string? OrderNumber
        {
            get => string.IsNullOrEmpty(_OrderNumber?.Trim()) ? null : _OrderNumber?.Trim();
            set => _OrderNumber = value;
        }
        private string? _OrderNumber;

        public DateTime? OrderDate { get; set; }

        [StringLength(40)]
        public string? Address1
        {
            get => string.IsNullOrEmpty(_address1?.Trim()) ? null : _address1?.Trim();
            set => _address1 = value;
        }
        private string? _address1;

        [StringLength(40)]
        public string? Address2
        {
            get => string.IsNullOrEmpty(_address2?.Trim()) ? null : _address2?.Trim();
            set => _address2 = value;
        }
        private string? _address2;

        [StringLength(11)]
        public string? MobileNumber
        {
            get => string.IsNullOrEmpty(_mobileNumber?.Trim()) ? null : _mobileNumber?.Trim();
            set => _mobileNumber = value;
        }
        private string? _mobileNumber;

        public double? CashReceived { get; set; }
        public double? TotalInstallments { get; set; }
        public double? InstallmentAmount { get; set; }
        public DateTime? PromiseDate { get; set; }

        [StringLength(25)]
        public string? ChequeNumber
        {
            get => string.IsNullOrEmpty(_chequeNumber?.Trim()) ? null : _chequeNumber?.Trim();
            set => _chequeNumber = value;
        }
        private string? _chequeNumber;

        public DateOnly? ChequeDate { get; set; }


        [StringLength(6)]
        public string? IssueNumber
        {
            get => string.IsNullOrEmpty(_IssueNumber?.Trim()) ? null : _IssueNumber?.Trim();
            set => _IssueNumber = value;
        }
        private string? _IssueNumber;

        public DateOnly? IssueDate { get; set; }

        [StringLength(9)]
        public string? HOCode
        {
            get => string.IsNullOrEmpty(_HOCode?.Trim()) ? null : _HOCode?.Trim();
            set => _HOCode = value;
        }
        private string? _HOCode;

        [StringLength(20)]
        public string? TrnId
        {
            get => string.IsNullOrEmpty(_TrnId?.Trim()) ? null : _TrnId?.Trim();
            set => _TrnId = value;
        }
        private string? _TrnId;


        [StringLength(2)]
        public string? StoreCode
        {
            get => string.IsNullOrEmpty(_StoreCode?.Trim()) ? null : _StoreCode?.Trim();
            set => _StoreCode = value;
        }
        private string? _StoreCode;

        [StringLength(20)]
        public string? CNIC
        {
            get => string.IsNullOrEmpty(_CNIC?.Trim()) ? null : _CNIC?.Trim();
            set => _CNIC = value;
        }
        private string? _CNIC;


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

        public string? SalaryCode
        {
            get => string.IsNullOrEmpty(_SalaryCode?.Trim()) ? null : _SalaryCode?.Trim();
            set => _SalaryCode = value;
        }
        private string? _SalaryCode;

        public string? SalaryType
        {
            get => string.IsNullOrEmpty(_SalaryType?.Trim()) ? null : _SalaryType?.Trim();
            set => _SalaryType = value;
        }
        private string? _SalaryType;


        public ICollection<TransactionDVM> Transactions { get; set; } = new List<TransactionDVM>();
        public ICollection<LedgerDVM> Ledgers { get; set; } = new List<LedgerDVM>();

        public string? HeaderStatus
        {
            get => string.IsNullOrEmpty(_headerStatus?.Trim()) ? null : _headerStatus?.Trim();
            set => _headerStatus = value;
        }
        private string? _headerStatus;
    }


}
