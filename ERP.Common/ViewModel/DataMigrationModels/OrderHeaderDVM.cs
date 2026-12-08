using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class OrderHeaderDVM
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

        public DateTime TransactionDate { get; set; }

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

        public DateTime? PromiseDate { get; set; }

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

        public double? GSTPercentage { get; set; }
        public double? GSTAmount { get; set; }
        public double? IncomeTaxPercentage { get; set; }
        public double? IncomeTaxAmount { get; set; }

        public ICollection<OrderTransactionDVM> Transactions { get; set; } = new List<OrderTransactionDVM>();
        public string? HeaderStatus
        {
            get => string.IsNullOrEmpty(_headerStatus?.Trim()) ? null : _headerStatus?.Trim();
            set => _headerStatus = value;
        }
        private string? _headerStatus;
    }
}
