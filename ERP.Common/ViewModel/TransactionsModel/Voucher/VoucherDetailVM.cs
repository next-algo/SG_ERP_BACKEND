using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Header
{
    public class VoucherDetailVM
    {
        //public int Id { get; set; }
        //[StringLength(9)]
        //public string? AccountCode { get; set; }
        //[StringLength(9)]
        //public string? ReferenceCode { get; set; }
        //[StringLength(40)]
        //public string? Description { get; set; }
        //public double DebitAmount { get; set; }
        //public double CreditAmount { get; set; }
        //public double TaxPercentage { get; set; }
        //public double TaxAmount { get; set; }
        //public double NetAmount { get; set; }
        //public string? ReceiptNumber { get; set; }
        //public string? TransactionStatus { get; set; }


        //public int Id { get; set; }

        //[StringLength(9)]
        //public string? AccountCode
        //{
        //    get => string.IsNullOrEmpty(_accountCode?.Trim()) ? null : _accountCode?.Trim();
        //    set => _accountCode = value;
        //}
        //private string? _accountCode;

        //[StringLength(9)]
        //public string? ReferenceCode
        //{
        //    get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
        //    set => _referenceCode = value;
        //}
        //private string? _referenceCode;

        //public string? Description
        //{
        //    get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
        //    set => _description = value;
        //}
        //private string? _description;

        //public double DebitAmount { get; set; }
        //public double CreditAmount { get; set; }
        //public double TaxPercentage { get; set; }
        //public double TaxAmount { get; set; }
        //public double NetAmount { get; set; }

        //public string? ReceiptNumber
        //{
        //    get => string.IsNullOrEmpty(_receiptNumber?.Trim()) ? null : _receiptNumber?.Trim();
        //    set => _receiptNumber = value;
        //}
        //private string? _receiptNumber;

        //public string? TransactionStatus
        //{
        //    get => string.IsNullOrEmpty(_transactionStatus?.Trim()) ? null : _transactionStatus?.Trim();
        //    set => _transactionStatus = value;
        //}
        //private string? _transactionStatus;


        //[StringLength(9)]
        //public string? InstallmentCode
        //{
        //    get => string.IsNullOrEmpty(_installmentCode?.Trim()) ? null : _installmentCode?.Trim();
        //    set => _installmentCode = value;
        //}
        //private string? _installmentCode;

        //public double InstallmentAmount { get; set; }

        //public List<ChangeLogVM>? ChangeLogs { get; set; }


        public int Id { get; set; }

        [StringLength(9)]
        private string? _accountCode;
        public string? AccountCode
        {
            get => string.IsNullOrEmpty(_accountCode?.Trim()) ? null : _accountCode?.Trim();
            set => _accountCode = value;
        }

        [StringLength(9)]
        private string? _referenceCode;
        public string? ReferenceCode
        {
            get => string.IsNullOrEmpty(_referenceCode?.Trim()) ? null : _referenceCode?.Trim();
            set => _referenceCode = value;
        }

        private string? _description;
        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }

        private double _debitAmount;
        public double DebitAmount
        {
            get => _debitAmount;
            set => _debitAmount = Math.Round(value);
        }

        private double _creditAmount;
        public double CreditAmount
        {
            get => _creditAmount;
            set => _creditAmount = Math.Round(value);
        }

        private double _taxPercentage;
        public double TaxPercentage
        {
            get => _taxPercentage;
            //set => _taxPercentage = Math.Round(value);
            //Tax Percentage can be in Decimals
            set => _taxPercentage = value;
        }

        private double _taxAmount;
        public double TaxAmount
        {
            get => _taxAmount;
            set => _taxAmount = Math.Round(value);
        }

        private double _netAmount;
        public double NetAmount
        {
            get => _netAmount;
            set => _netAmount = Math.Round(value);
        }

        private string? _receiptNumber;
        public string? ReceiptNumber
        {
            get => string.IsNullOrEmpty(_receiptNumber?.Trim()) ? null : _receiptNumber?.Trim();
            set => _receiptNumber = value;
        }

        private string? _transactionStatus;
        public string? TransactionStatus
        {
            get => string.IsNullOrEmpty(_transactionStatus?.Trim()) ? null : _transactionStatus?.Trim();
            set => _transactionStatus = value;
        }

        [StringLength(9)]
        private string? _installmentCode;
        public string? InstallmentCode
        {
            get => string.IsNullOrEmpty(_installmentCode?.Trim()) ? null : _installmentCode?.Trim();
            set => _installmentCode = value;
        }

        private double? _installmentAmount;
        public double? InstallmentAmount
        {
            get => _installmentAmount;
            set => _installmentAmount = value.HasValue ? Math.Round(value.Value) : (double?)null;
        }

        public int? ReferenceLedgerId { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }

        [StringLength(6)]
        public string? InvoiceNumber { get; set; }


        private string? _incentiveCategory;
        public string? IncentiveCategory
        {
            get => string.IsNullOrEmpty(_incentiveCategory?.Trim()) ? null : _incentiveCategory?.Trim();
            set => _incentiveCategory = value;
        }

        private string? _incentiveType;
        public string? IncentiveType
        {
            get => string.IsNullOrEmpty(_incentiveType?.Trim()) ? null : _incentiveType?.Trim();
            set => _incentiveType = value;
        }

        private string? _incentiveRemarks;
        public string? IncentiveRemarks
        {
            get => string.IsNullOrEmpty(_incentiveRemarks?.Trim()) ? null : _incentiveRemarks?.Trim();
            set => _incentiveRemarks = value;
        }
    }
}
