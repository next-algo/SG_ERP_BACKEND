namespace ERP.Common
{
    public class JobApplicationVM
    {
        // ---------- Header Fields (jobInfo) ----------
        public string? TransactionNumber { get; set; }

        public DateTime? TransactionDate { get; set; }

        // jobApplied -> resolved from the related JobPosting title (PositionTitle)
        public string? JobPostingNumber { get; set; }
        public string? JobApplied { get; set; }

        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }

        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }

        public string? GoDownCode { get; set; }
        public string? GoDownName { get; set; }

        public string? Attachment { get; set; }
        public string? ScreeningRemarks { get; set; }
        public string? ApplicationStatus { get; set; }

        public string? Platform { get; set; }

        // Separate change log stream for ApplicationStatus (ExperienceInfo.ApplicationStatus)
        public List<ChangeLogVM>? StatusChangeLogs { get; set; } = new List<ChangeLogVM>();

        // ---------- View Model Sections ----------
        public ApplicantPersonalVM? PersonalInfo { get; set; }
        public ApplicantExperienceVM? ExperienceInfo { get; set; }
        public ApplicantReferenceVM? ReferenceInfo { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
        // ---------- Audit (BaseEntity) ----------
        public DateTime CreationDate { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModificationDate { get; set; }
        public string? ModifiedBy { get; set; }
        public int Status { get; set; }

        public string? UserName { get; set; }
    }
}
