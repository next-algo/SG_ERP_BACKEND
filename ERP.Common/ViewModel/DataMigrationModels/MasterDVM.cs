using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class MasterDVM
    //{
    //    [StringLength(9)]
    //    public required string AccountCode { get; set; }

    //    [StringLength(40)]
    //    public string? AccountDescription { get; set; }

    //    [StringLength(4)]
    //    public string? BranchCode { get; set; }

    //    public double DebitAmount { get; set; }
    //    public double CreditAmount { get; set; }
    //    public double CreditPercentage { get; set; }
    //    public double CreditLimit { get; set; }
    //    public double CreditDays { get; set; }

    //    public double TaxPercentage { get; set; }

    //    [StringLength(3)]
    //    public string? ControlCode { get; set; }

    //    [StringLength(15)]
    //    public string? NTNNumber { get; set; }

    //    [StringLength(20)]
    //    public string? STRNNumber { get; set; }

    //    [StringLength(9)]
    //    public string? TransactionYear { get; set; }

    //    public string? MasterStatus { get; set; }
    //}

    public class MasterDVM
    {
        [StringLength(9)]
        public required string AccountCode { get; set; }

        private string? _accountDescription;

        [StringLength(40)]
        public string? AccountDescription
        {
            get => string.IsNullOrEmpty(_accountDescription?.Trim()) ? null : _accountDescription?.Trim();
            set => _accountDescription = value;
        }

        private string? _branchCode;

        [StringLength(4)]
        public string? BranchCode
        {
            get => string.IsNullOrEmpty(_branchCode?.Trim()) ? null : _branchCode?.Trim();
            set => _branchCode = value;
        }

        private double _debitAmount;
        public double DebitAmount
        {
            get => _debitAmount;
            set => _debitAmount = value;
        }

        private double _creditAmount;
        public double CreditAmount
        {
            get => _creditAmount;
            set => _creditAmount = value;
        }

        private double _cardPercentage;
        public double CardPercentage
        {
            get => _cardPercentage;
            set => _cardPercentage = value;
        }

        private double _creditLimit;
        public double CreditLimit
        {
            get => _creditLimit;
            set => _creditLimit = value;
        }

        private double _creditDays;
        public double CreditDays
        {
            get => _creditDays;
            set => _creditDays = value;
        }

        private double _taxPercentage;
        public double TaxPercentage
        {
            get => _taxPercentage;
            set => _taxPercentage = value;
        }

        private string? _controlCode;

        [StringLength(3)]
        public string? ControlCode
        {
            get => string.IsNullOrEmpty(_controlCode?.Trim()) ? null : _controlCode?.Trim();
            set => _controlCode = value;
        }

        private string? _ntnNumber;

        [StringLength(15)]
        public string? NTNNumber
        {
            get => string.IsNullOrEmpty(_ntnNumber?.Trim()) ? null : _ntnNumber?.Trim();
            set => _ntnNumber = value;
        }

        private string? _strnNumber;

        [StringLength(20)]
        public string? STRNNumber
        {
            get => string.IsNullOrEmpty(_strnNumber?.Trim()) ? null : _strnNumber?.Trim();
            set => _strnNumber = value;
        }

        private string? _transactionYear;

        [StringLength(9)]
        public string? TransactionYear
        {
            get => string.IsNullOrEmpty(_transactionYear?.Trim()) ? null : _transactionYear?.Trim();
            set => _transactionYear = value;
        }

        private string? _masterStatus;
        public string? MasterStatus
        {
            get => string.IsNullOrEmpty(_masterStatus?.Trim()) ? null : _masterStatus?.Trim();
            set => _masterStatus = value;
        }
    }


}
