using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class HeadOfficeItemSaleReturnHeaderVM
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

        public ICollection<HeadOfficeItemSaleReturnDetailVM> Transactions { get; set; } = new List<HeadOfficeItemSaleReturnDetailVM>();
        public ICollection<LedgerVM>? Ledgers { get; set; } = new List<LedgerVM>();

        public bool IsPosted { get; set; } = false;
        public int Status { get; set; }
        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
