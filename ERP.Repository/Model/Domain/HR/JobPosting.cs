using ERP.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    public class JobPosting : BaseEntity
    {
        // ---------- Header Fields (postingInfo) ----------
        [Key]
        [StringLength(20)]
        public string TransactionNumber { get; set; } = string.Empty;

        [StringLength(100)]
        public string? PositionTitle { get; set; }

        [StringLength(3)]
        public string? DepartmentCode { get; set; }

        [ForeignKey("DepartmentCode")]
        public Department? Department { get; set; }

        [StringLength(3)]
        public string? BranchCode { get; set; }

        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(2)]
        public string? GoDownCode { get; set; }

        [ForeignKey("GoDownCode")]
        public Store? GoDown { get; set; }

        public DateTime? PostedDate { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int NumberOfVacancies { get; set; }

        [StringLength(20)]
        public string? PostingStatus { get; set; }
        public string? Platform { get; set; }
        public List<ChangeLog>? StatusChangeLogs { get; set; } = new List<ChangeLog>();

        // ---------- View Model Sections ----------
        public JobEligibilityVM? EligibilityInfo { get; set; }
        public JobRoleVM? RoleInfo { get; set; }
        public JobDetailVM? DetailInfo { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
        public List<JobApplication>? JobApplications { get; set; } = new List<JobApplication>();

    }
}
