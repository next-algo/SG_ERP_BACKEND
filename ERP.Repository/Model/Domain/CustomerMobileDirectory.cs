using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class CustomerMobileDirectory : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(11)]
        public string? MobileNumber { get; set; }

        public string? CustomerName { get; set; }
        public string? Address { get; set; }

        [StringLength(20)]
        public string? CNIC { get; set; }

        [StringLength(20)]
        public string? NTN { get; set; }

        [StringLength(20)]
        public string? STN { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }

        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        public DateOnly? Date { get; set; }
    }
}
