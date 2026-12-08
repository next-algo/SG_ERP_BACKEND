using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class HOPaymentVM
    {
        [StringLength(4)]
        public string BranchCode { get; set; } = string.Empty;

        public DateTime TransactionDate { get; set; }


        [StringLength(9)]
        public string Branch_DebitCode { get; set; } = string.Empty;


        [StringLength(9)]
        public string Branch_CreditCode { get; set; } = string.Empty;


        [StringLength(100)]
        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks?.Trim()) ? null : _remarks?.Trim();
            set => _remarks = value;
        }
        private string? _remarks;


        [StringLength(20)]
        public string? CNIC
        {
            get => string.IsNullOrEmpty(_cNIC?.Trim()) ? null : _cNIC?.Trim();
            set => _cNIC = value;
        }
        private string? _cNIC;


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

        [StringLength(25)]
        public string? ChequeNumber
        {
            get => string.IsNullOrEmpty(_chequeNumber?.Trim()) ? null : _chequeNumber?.Trim();
            set => _chequeNumber = value;
        }
        private string? _chequeNumber;

        public double Total { get; set; }

        [StringLength(9)]
        public string HeadOffice_DebitCode { get; set; } = string.Empty;

        public int? ReferenceTransactionId { get; set; }
    }
}
