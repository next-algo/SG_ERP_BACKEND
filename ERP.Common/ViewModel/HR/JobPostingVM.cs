using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class JobPostingVM
    {
        // ---------- Header Fields (postingInfo) ----------
        public string? TransactionNumber { get; set; }

        public string? PositionTitle { get; set; }

        public string? DepartmentCode { get; set; }
        public string? DepartmentName { get; set; }

        public string? BranchCode { get; set; }
        public string? BranchName { get; set; }

        public string? GoDownCode { get; set; }
        public string? GoDownName { get; set; }

        public DateTime? PostedDate { get; set; }
        public DateTime? ApplicationDeadline { get; set; }
        public int NumberOfVacancies { get; set; }

        public string? PostingStatus { get; set; }
        public string? Platform { get; set; }
        public List<ChangeLogVM>? StatusChangeLogs { get; set; } = new List<ChangeLogVM>();

          public int ApplicantCount { get; set; }

        // ---------- View Model Sections ----------
        public JobEligibilityVM? EligibilityInfo { get; set; }
        public JobRoleVM? RoleInfo { get; set; }
        public JobDetailVM? DetailInfo { get; set; }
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
