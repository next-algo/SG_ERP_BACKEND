using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class LedgerVM
    {
        public int Id { get; set; }

        [StringLength(9)]
        public string? AccountCode
        {
            get => string.IsNullOrEmpty(_accountCode?.Trim()) ? null : _accountCode?.Trim();
            set => _accountCode = value;
        }
        private string? _accountCode;

        [StringLength(9)]
        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }
        private string? _referenceCode;

        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }

        public double TaxPercentage { get; set; }
        public double TaxAmount { get; set; }
        public double NetAmount { get; set; }

        public string? ReceiptNumber
        {
            get => string.IsNullOrEmpty(_receiptNumber?.Trim()) ? null : _receiptNumber?.Trim();
            set => _receiptNumber = value;
        }
        private string? _receiptNumber;

        public string? TransactionStatus
        {
            get => string.IsNullOrEmpty(_transactionStatus?.Trim()) ? null : _transactionStatus?.Trim();
            set => _transactionStatus = value;
        }
        private string? _transactionStatus;
    }
}
