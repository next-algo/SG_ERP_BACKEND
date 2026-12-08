using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class EmployeeDVM
    //{
    //    public string? BranchCode { get; set; }

    //    [StringLength(4)]
    //    public string Code { get; set; } = string.Empty;

    //    [StringLength(40)]
    //    public string Name { get; set; } = string.Empty;

    //    [StringLength(3)]
    //    public string? DepartmentCode { get; set; }

    //    [StringLength(3)]
    //    public string? DesignationCode { get; set; }

    //    [StringLength(15)]
    //    public string? Abbreviation { get; set; }

    //    [StringLength(40)]
    //    public string? FatherName { get; set; }

    //    [StringLength(100)]
    //    public string? Address { get; set; }

    //    [StringLength(40)]
    //    public string? PhoneNumber { get; set; }

    //    [StringLength(20)]
    //    public string? NICNumber { get; set; }

    //    [StringLength(30)]
    //    public string? BankAccount { get; set; }

    //    [StringLength(40)]
    //    public string? AccountTitle { get; set; }
    //    public DateTime? DOJ { get; set; }
    //    [StringLength(40)]
    //    public string? LeaveRemarks { get; set; }
    //    public DateTime? LeaveDate { get; set; }
    //    public double? Salary { get; set; }
    //    public double? IncentiveAmount { get; set; }
    //    public double? LoanDeduction { get; set; }
    //    public double? TaxAmount { get; set; }
    //    [StringLength(20)]
    //    public string? EOBNumber { get; set; }
    //    public double? EOBAmount { get; set; }
    //    public double? CreditCommission { get; set; }
    //    public double? CashCommission { get; set; }
    //    public double? InstallmentCommission { get; set; }
    //    [StringLength(9)]
    //    public string? CreditCode { get; set; }
    //    public double? CreditLimit { get; set; }
    //    [StringLength(9)]
    //    public string? AdvanceCode { get; set; }
    //    [StringLength(9)]
    //    public string? LoanCode { get; set; }
    //    [StringLength(9)]
    //    public string? IncentiveCode { get; set; }
    //    [StringLength(9)]
    //    public string? ExpenseCode { get; set; }
    //    [StringLength(9)]
    //    public string? ProfitCode { get; set; }
    //    [StringLength(9)]
    //    public string? DeliveryCode { get; set; }
    //    [StringLength(9)]
    //    public string? CreditCardCode { get; set; }
    //    [StringLength(9)]
    //    public string? OtherCode { get; set; }
    //    [StringLength(9)]
    //    public string? DiscountCode { get; set; }

    //    public string? EmployeeStatus { get; set; }
    //}




    public class EmployeeDVM
    {
        private string? _branchCode;
        public string? BranchCode
        {
            get => string.IsNullOrEmpty(_branchCode?.Trim()) ? null : _branchCode?.Trim();
            set => _branchCode = value;
        }

        private string _code = string.Empty;
        [StringLength(4)]
        public string Code
        {
            get => string.IsNullOrEmpty(_code?.Trim()) ? null : _code?.Trim();
            set => _code = value;
        }

        private string _name = string.Empty;
        [StringLength(40)]
        public string Name
        {
            get => string.IsNullOrEmpty(_name?.Trim()) ? null : _name?.Trim();
            set => _name = value;
        }

        private string? _departmentCode;
        [StringLength(3)]
        public string? DepartmentCode
        {
            get => string.IsNullOrEmpty(_departmentCode?.Trim()) ? null : _departmentCode?.Trim();
            set => _departmentCode = value;
        }

        private string? _designationCode;
        [StringLength(3)]
        public string? DesignationCode
        {
            get => string.IsNullOrEmpty(_designationCode?.Trim()) ? null : _designationCode?.Trim();
            set => _designationCode = value;
        }

        private string? _abbreviation;
        [StringLength(15)]
        public string? Abbreviation
        {
            get => string.IsNullOrEmpty(_abbreviation?.Trim()) ? null : _abbreviation?.Trim();
            set => _abbreviation = value;
        }

        private string? _fatherName;
        [StringLength(40)]
        public string? FatherName
        {
            get => string.IsNullOrEmpty(_fatherName?.Trim()) ? null : _fatherName?.Trim();
            set => _fatherName = value;
        }

        private string? _address;
        [StringLength(100)]
        public string? Address
        {
            get => string.IsNullOrEmpty(_address?.Trim()) ? null : _address?.Trim();
            set => _address = value;
        }

        private string? _phoneNumber;
        [StringLength(40)]
        public string? PhoneNumber
        {
            get => string.IsNullOrEmpty(_phoneNumber?.Trim()) ? null : _phoneNumber?.Trim();
            set => _phoneNumber = value;
        }

        private string? _nicNumber;
        [StringLength(20)]
        public string? NICNumber
        {
            get => string.IsNullOrEmpty(_nicNumber?.Trim()) ? null : _nicNumber?.Trim();
            set => _nicNumber = value;
        }

        private string? _bankAccount;
        [StringLength(30)]
        public string? BankAccount
        {
            get => string.IsNullOrEmpty(_bankAccount?.Trim()) ? null : _bankAccount?.Trim();
            set => _bankAccount = value;
        }

        private string? _accountTitle;
        [StringLength(40)]
        public string? AccountTitle
        {
            get => string.IsNullOrEmpty(_accountTitle?.Trim()) ? null : _accountTitle?.Trim();
            set => _accountTitle = value;
        }

        private DateTime? _doj;
        public DateTime? DOJ
        {
            get => _doj;
            set => _doj = value;
        }

        private string? _leaveRemarks;
        [StringLength(40)]
        public string? LeaveRemarks
        {
            get => string.IsNullOrEmpty(_leaveRemarks?.Trim()) ? null : _leaveRemarks?.Trim();
            set => _leaveRemarks = value;
        }

        private DateTime? _leaveDate;
        public DateTime? LeaveDate
        {
            get => _leaveDate;
            set => _leaveDate = value;
        }

        private double? _salary;
        public double? Salary
        {
            get => _salary;
            set => _salary = value;
        }

        private double? _incentiveAmount;
        public double? IncentiveAmount
        {
            get => _incentiveAmount;
            set => _incentiveAmount = value;
        }

        private double? _loanDeduction;
        public double? LoanDeduction
        {
            get => _loanDeduction;
            set => _loanDeduction = value;
        }

        private double? _taxAmount;
        public double? TaxAmount
        {
            get => _taxAmount;
            set => _taxAmount = value;
        }

        private string? _eobNumber;
        [StringLength(20)]
        public string? EOBNumber
        {
            get => string.IsNullOrEmpty(_eobNumber?.Trim()) ? null : _eobNumber?.Trim();
            set => _eobNumber = value;
        }

        private double? _eobAmount;
        public double? EOBAmount
        {
            get => _eobAmount;
            set => _eobAmount = value;
        }

        private double? _creditCommission;
        public double? CreditCommission
        {
            get => _creditCommission;
            set => _creditCommission = value;
        }

        private double? _cashCommission;
        public double? CashCommission
        {
            get => _cashCommission;
            set => _cashCommission = value;
        }

        private double? _installmentCommission;
        public double? InstallmentCommission
        {
            get => _installmentCommission;
            set => _installmentCommission = value;
        }

        private string? _creditCode;
        [StringLength(9)]
        public string? CreditCode
        {
            get => string.IsNullOrEmpty(_creditCode?.Trim()) ? null : _creditCode?.Trim();
            set => _creditCode = value;
        }

        private double? _creditLimit;
        public double? CreditLimit
        {
            get => _creditLimit;
            set => _creditLimit = value;
        }

        private string? _advanceCode;
        [StringLength(9)]
        public string? AdvanceCode
        {
            get => string.IsNullOrEmpty(_advanceCode?.Trim()) ? null : _advanceCode?.Trim();
            set => _advanceCode = value;
        }

        private string? _loanCode;
        [StringLength(9)]
        public string? LoanCode
        {
            get => string.IsNullOrEmpty(_loanCode?.Trim()) ? null : _loanCode?.Trim();
            set => _loanCode = value;
        }

        private string? _incentiveCode;
        [StringLength(9)]
        public string? IncentiveCode
        {
            get => string.IsNullOrEmpty(_incentiveCode?.Trim()) ? null : _incentiveCode?.Trim();
            set => _incentiveCode = value;
        }

        private string? _expenseCode;
        [StringLength(9)]
        public string? ExpenseCode
        {
            get => string.IsNullOrEmpty(_expenseCode?.Trim()) ? null : _expenseCode?.Trim();
            set => _expenseCode = value;
        }

        private string? _profitCode;
        [StringLength(9)]
        public string? ProfitCode
        {
            get => string.IsNullOrEmpty(_profitCode?.Trim()) ? null : _profitCode?.Trim();
            set => _profitCode = value;
        }

        private string? _deliveryCode;
        [StringLength(9)]
        public string? DeliveryCode
        {
            get => string.IsNullOrEmpty(_deliveryCode?.Trim()) ? null : _deliveryCode?.Trim();
            set => _deliveryCode = value;
        }

        private string? _creditCardCode;
        [StringLength(9)]
        public string? CreditCardCode
        {
            get => string.IsNullOrEmpty(_creditCardCode?.Trim()) ? null : _creditCardCode?.Trim();
            set => _creditCardCode = value;
        }

        private string? _otherCode;
        [StringLength(9)]
        public string? OtherCode
        {
            get => string.IsNullOrEmpty(_otherCode?.Trim()) ? null : _otherCode?.Trim();
            set => _otherCode = value;
        }

        private string? _discountCode;
        [StringLength(9)]
        public string? DiscountCode
        {
            get => string.IsNullOrEmpty(_discountCode?.Trim()) ? null : _discountCode?.Trim();
            set => _discountCode = value;
        }

        private string? _employeeStatus;
        public string? EmployeeStatus
        {
            get => string.IsNullOrEmpty(_employeeStatus?.Trim()) ? null : _employeeStatus?.Trim();
            set => _employeeStatus = value;
        }
    }

}
