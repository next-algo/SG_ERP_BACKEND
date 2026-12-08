using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    //public class CustomerDVM
    //{
    //    [StringLength(9)]
    //    public string? Code { get; set; }

    //    [StringLength(4)]
    //    public string? BranchCode { get; set; }
    //    public string? Name { get; set; }
    //    public string? FatherName { get; set; }
    //    public string? Address { get; set; }
    //    public string? PermanentAddress { get; set; }
    //    public string? PhoneNumber { get; set; }
    //    public string? MobileNumber { get; set; }
    //    public string? EmailAddress { get; set; }
    //    public string? Profession { get; set; }
    //    public string? CNIC { get; set; }

    //    public string? GuarantorName { get; set; }
    //    public string? GuarantorAddress { get; set; }
    //    public string? GuarantorPhoneNumber { get; set; }
    //    public string? GuarantorMobileNumber { get; set; }

    //    public string? EngineNumber { get; set; }
    //    public string? ChassisNumber { get; set; }
    //    public string? RegistrationNumber { get; set; }

    //    public string? Remarks { get; set; }

    //    [StringLength(3)]
    //    public string? EmployeeCode { get; set; }
    //    public string? AreaCode { get; set; }
    //    public string? CollectorCode { get; set; }
    //    public string? GroupCode { get; set; }
    //    public string? VerificationCode { get; set; }

    //    public string? CustomerStatus { get; set; }
    //}


    public class CustomerDVM
    {
        private string? _code;

        [StringLength(9)]
        public string? Code
        {
            get => string.IsNullOrEmpty(_code.Trim()) ? null : _code.Trim();
            set => _code = value;
        }

        private string? _branchCode;

        [StringLength(4)]
        public string? BranchCode
        {
            get => string.IsNullOrEmpty(_branchCode.Trim()) ? null : _branchCode.Trim();
            set => _branchCode = value;
        }

        private string? _name;

        public string? Name
        {
            get => string.IsNullOrEmpty(_name.Trim()) ? null : _name.Trim();
            set => _name = value;
        }

        private string? _fatherName;

        public string? FatherName
        {
            get => string.IsNullOrEmpty(_fatherName.Trim()) ? null : _fatherName.Trim();
            set => _fatherName = value;
        }

        private string? _address;

        public string? Address
        {
            get => string.IsNullOrEmpty(_address.Trim()) ? null : _address.Trim();
            set => _address = value;
        }

        private string? _permanentAddress;

        public string? PermanentAddress
        {
            get => string.IsNullOrEmpty(_permanentAddress.Trim()) ? null : _permanentAddress.Trim();
            set => _permanentAddress = value;
        }

        private string? _phoneNumber;

        public string? PhoneNumber
        {
            get => string.IsNullOrEmpty(_phoneNumber.Trim()) ? null : _phoneNumber.Trim();
            set => _phoneNumber = value;
        }

        private string? _mobileNumber;

        public string? MobileNumber
        {
            get => string.IsNullOrEmpty(_mobileNumber.Trim()) ? null : _mobileNumber.Trim();
            set => _mobileNumber = value;
        }

        private string? _emailAddress;

        public string? EmailAddress
        {
            get => string.IsNullOrEmpty(_emailAddress.Trim()) ? null : _emailAddress.Trim();
            set => _emailAddress = value;
        }

        private string? _profession;

        public string? Profession
        {
            get => string.IsNullOrEmpty(_profession.Trim()) ? null : _profession.Trim();
            set => _profession = value;
        }

        private string? _cnic;

        public string? CNIC
        {
            get => string.IsNullOrEmpty(_cnic.Trim()) ? null : _cnic.Trim();
            set => _cnic = value;
        }

        private string? _guarantorName;

        public string? GuarantorName
        {
            get => string.IsNullOrEmpty(_guarantorName.Trim()) ? null : _guarantorName.Trim();
            set => _guarantorName = value;
        }

        private string? _guarantorAddress;

        public string? GuarantorAddress
        {
            get => string.IsNullOrEmpty(_guarantorAddress.Trim()) ? null : _guarantorAddress.Trim();
            set => _guarantorAddress = value;
        }

        private string? _guarantorPhoneNumber;

        public string? GuarantorPhoneNumber
        {
            get => string.IsNullOrEmpty(_guarantorPhoneNumber.Trim()) ? null : _guarantorPhoneNumber.Trim();
            set => _guarantorPhoneNumber = value;
        }

        private string? _guarantorMobileNumber;

        public string? GuarantorMobileNumber
        {
            get => string.IsNullOrEmpty(_guarantorMobileNumber.Trim()) ? null : _guarantorMobileNumber.Trim();
            set => _guarantorMobileNumber = value;
        }

        private string? _engineNumber;

        public string? EngineNumber
        {
            get => string.IsNullOrEmpty(_engineNumber.Trim()) ? null : _engineNumber.Trim();
            set => _engineNumber = value;
        }

        private string? _chassisNumber;

        public string? ChassisNumber
        {
            get => string.IsNullOrEmpty(_chassisNumber.Trim()) ? null : _chassisNumber.Trim();
            set => _chassisNumber = value;
        }

        private string? _registrationNumber;

        public string? RegistrationNumber
        {
            get => string.IsNullOrEmpty(_registrationNumber.Trim()) ? null : _registrationNumber.Trim();
            set => _registrationNumber = value;
        }

        private string? _remarks;

        public string? Remarks
        {
            get => string.IsNullOrEmpty(_remarks.Trim()) ? null : _remarks.Trim();
            set => _remarks = value;
        }

        private string? _employeeCode;

        [StringLength(3)]
        public string? EmployeeCode
        {
            get => string.IsNullOrEmpty(_employeeCode.Trim()) ? null : _employeeCode.Trim();
            set => _employeeCode = value;
        }

        private string? _areaCode;

        public string? AreaCode
        {
            get => string.IsNullOrEmpty(_areaCode.Trim()) ? null : _areaCode.Trim();
            set => _areaCode = value;
        }

        private string? _collectorCode;

        public string? CollectorCode
        {
            get => string.IsNullOrEmpty(_collectorCode.Trim()) ? null : _collectorCode.Trim();
            set => _collectorCode = value;
        }

        private string? _groupCode;

        public string? GroupCode
        {
            get => string.IsNullOrEmpty(_groupCode.Trim()) ? null : _groupCode.Trim();
            set => _groupCode = value;
        }

        private string? _verificationCode;

        public string? VerificationCode
        {
            get => string.IsNullOrEmpty(_verificationCode.Trim()) ? null : _verificationCode.Trim();
            set => _verificationCode = value;
        }

        private string? _customerStatus;

        public string? CustomerStatus
        {
            get => string.IsNullOrEmpty(_customerStatus.Trim()) ? null : _customerStatus.Trim();
            set => _customerStatus = value;
        }
    }

}
