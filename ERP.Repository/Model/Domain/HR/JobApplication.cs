using ERP.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain.HR
{
    public class JobApplication : BaseEntity
    {
        // ---------- Header Fields (jobInfo) ----------
        [Key]
        [StringLength(20)]
        public string TransactionNumber { get; set; } = string.Empty;

        public DateTime? TransactionDate { get; set; }

        // jobApplied -> comes from the related JobPosting (PositionTitle / title)
        [StringLength(20)]
        public string? JobPostingNumber { get; set; }

        [ForeignKey("JobPostingNumber")]
        public JobPosting? JobPosting { get; set; }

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

        public string? Attachment { get; set; }
        public string? ScreeningRemarks { get; set; }
        public string? ApplicationStatus { get; set; }
        public string? Platform { get; set; }

        // Separate change log stream for ApplicationStatus (ExperienceInfo.ApplicationStatus)
        public List<ChangeLog>? StatusChangeLogs { get; set; } = new List<ChangeLog>();

        // ---------- View Model Sections ----------
        public ApplicantPersonalVM? PersonalInfo { get; set; }
        public ApplicantExperienceVM? ExperienceInfo { get; set; }
        public ApplicantReferenceVM? ReferenceInfo { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
