namespace ERP.Common
{
    /// <summary>
    /// Screen Applicants view: the JobPosting header (above) + its Applications (below).
    /// </summary>
    public class JobPostingApplicantsVM
    {
        // ---------- Above details (JobPosting table) ----------
        public JobPostingVM? JobPosting { get; set; }

        // ---------- Below details (JobApplication table) ----------
        public List<JobApplicationVM>? Applications { get; set; } = new List<JobApplicationVM>();
    }
}
