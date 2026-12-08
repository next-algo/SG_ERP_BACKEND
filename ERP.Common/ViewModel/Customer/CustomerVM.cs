namespace ERP.Common
{
    public class CustomerVM
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }
        public string? Name { get; set; }
        public string? FatherName { get; set; }
        public string? Address { get; set; }

        public string? AreaCode { get; set; }
        public string? AreaName { get; set; }

        public string? PhoneNumber { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? Profession { get; set; }
        public string? CNIC { get; set; }
        public string? Type { get; set; }
        public string? Mode { get; set; }

        public string? PermanentAddress { get; set; }

        public string? CollectorCode { get; set; }
        public string? CollectorName { get; set; }

        public string? EmployeeCode { get; set; }

        public string? GuarantorName { get; set; }
        public string? GuarantorAddress { get; set; }
        public string? GuarantorPhoneNumber { get; set; }
        public string? GuarantorMobileNumber { get; set; }
        public string? GuarantorFatherName { get; set; }
        public string? GuarantorProfession { get; set; }
        public string? GuarantorCNIC { get; set; }

        public string? EngineNumber { get; set; }
        public string? ChassisNumber { get; set; }
        public string? RegistrationNumber { get; set; }

        public string? VerificationCode { get; set; }
        public string? VerificationName { get; set; }

        public string? SMSStatus { get; set; }

        public string? GroupCode { get; set; }
        public string? GroupName { get; set; }

        public string? Remarks { get; set; }


        public string? UserName { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; }
        public int? Status { get; set; }
    }
}
