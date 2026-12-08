using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class CustomerBooking : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        [StringLength(40)]
        public string? Name { get; set; }

        [StringLength(40)]
        public string? FatherName { get; set; }

        [StringLength(11)]
        public string? MobileNumber { get; set; }

        [StringLength(15)]
        public string? CNIC { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }

        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        public string? BookingRemarks { get; set; }

        [StringLength(40)]
        public string? ItemDescription { get; set; }

        public double? ItemRate { get; set; }
        public double? AdvanceAmount { get; set; }
        public double? InstallmentAmount { get; set; }
        public double? InstallmentNumber { get; set; }

        public bool? OnlineForm { get; set; }

        [StringLength(15)]
        public string? BookingNumber { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        [StringLength(3)]
        public string? VerificationCode { get; set; }
        [ForeignKey("VerificationCode")]
        public Verification? Verification { get; set; }
        [StringLength(1)]
        public string? CustomerStatus { get; set; }
        public DateTime? StatusDate { get; set; }

        public string? Address { get; set; }

        public string? CustomerRemarks { get; set; }

        [StringLength(10)]
        public string? Source { get; set; }
    }
}
