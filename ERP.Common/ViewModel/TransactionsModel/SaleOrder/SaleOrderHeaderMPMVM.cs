using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class SaleOrderHeaderMPMVM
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

        public string? MobileNumber
        {
            get => string.IsNullOrEmpty(_mobileNumber?.Trim()) ? null : _mobileNumber?.Trim();
            set => _mobileNumber = value;
        }
        private string? _mobileNumber;

        public double? CashReceived { get; set; }
        public DateTime? PromiseDate { get; set; }

        private double _cardCharges;
        public double CardCharges
        {
            get => _cardCharges;
            set => _cardCharges = Math.Round(value);
        }

        public SaleTypeHeaderVM? CashPaymentDetail { get; set; }
        public SaleTypeHeaderVM? ChequePaymentDetail { get; set; }
        public SaleTypeHeaderVM? OnlinePaymentDetail { get; set; }
        public SaleTypeHeaderVM? CreditCardPaymentDetail { get; set; }

        public ICollection<SaleOrderDetailVM> Details { get; set; } = new List<SaleOrderDetailVM>();
        public ICollection<LedgerVM> Ledgers { get; set; } = new List<LedgerVM>();

        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
