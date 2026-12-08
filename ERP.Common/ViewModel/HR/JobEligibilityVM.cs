namespace ERP.Common
{
    public class JobEligibilityVM
    {
        public decimal? SalaryMin { get; set; }
        public decimal? SalaryMax { get; set; }
        public int? AgeMin { get; set; }
        public int? AgeMax { get; set; }
        public int? ExperienceMin { get; set; }
        public int? ExperienceMax { get; set; }
        public string? Gender { get; set; }
        public string? WorkingHours { get; set; }
    }
}
