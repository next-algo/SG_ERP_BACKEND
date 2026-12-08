using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class Customer : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(9)]
        public string? Code { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }
        public string? Name { get; set; }
        public string? FatherName { get; set; }
        public string? Address { get; set; }

        public string? AreaCode { get; set; }
        [ForeignKey("AreaCode")]
        public Area? Area { get; set; }


        public string? PhoneNumber { get; set; }
        public string? MobileNumber { get; set; }
        public string? EmailAddress { get; set; }
        public string? Profession { get; set; }
        public string? CNIC { get; set; }
        public string? Mode { get; set; }
        public string? Type { get; set; }


        public string? PermanentAddress { get; set; }


        public string? CollectorCode { get; set; }
        [ForeignKey("CollectorCode")]
        public Collector? Collector { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }


        public string? GuarantorName { get; set; }
        public string? GuarantorFatherName { get; set; }
        public string? GuarantorAddress { get; set; }
        public string? GuarantorPhoneNumber { get; set; }
        public string? GuarantorMobileNumber { get; set; }
        public string? GuarantorProfession { get; set; }
        public string? GuarantorCNIC { get; set; }


        public string? EngineNumber { get; set; }
        public string? ChassisNumber { get; set; }
        public string? RegistrationNumber { get; set; }


        public string? VerificationCode { get; set; }
        [ForeignKey("VerificationCode")]
        public Verification? Verification { get; set; }

        public string? SMSStatus { get; set; }

        public string? GroupCode { get; set; }
        [ForeignKey("GroupCode")]
        public Group? Group { get; set; }

        public string? Remarks { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
