using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class LedgerDVM
    //{
    //    [StringLength(9)]
    //    public string? AccountCode { get; set; }

    //    [StringLength(9)]
    //    public string? ReferenceCode { get; set; }

    //    [StringLength(40)]
    //    public string? Description { get; set; }

    //    public double DebitAmount { get; set; }
    //    public double CreditAmount { get; set; }
    //    public double TaxPercentage { get; set; }
    //}

    public class LedgerDVM
    {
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

        [StringLength(40)]
        public string? Description
        {
            get => string.IsNullOrEmpty(_description?.Trim()) ? null : _description?.Trim();
            set => _description = value;
        }
        private string? _description;

        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public double TaxPercentage { get; set; }

        [StringLength(10)]
        public string? ReceiptNumber
        {
            get => string.IsNullOrEmpty(_receiptNumber?.Trim()) ? null : _receiptNumber?.Trim();
            set => _receiptNumber = value;
        }
        private string? _receiptNumber;

        [StringLength(1)]
        public string? TransactionStatus
        {
            get => string.IsNullOrEmpty(_transactionStatus?.Trim()) ? null : _transactionStatus?.Trim();
            set => _transactionStatus = value;
        }
        private string? _transactionStatus;


        //Employee Salary Fields
        public double? EmployeeDay { get; set; }
        public double? SalaryAmount { get; set; }
        public double? IncentiveAmount { get; set; }
        public double? OverTime { get; set; }
        public double? GrossAmount { get; set; }
        public double? EOBAmount { get; set; }
        public double? LoanDeduction { get; set; }
        public double? AdvanceAmount { get; set; }
    }

}
