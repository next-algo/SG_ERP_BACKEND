namespace ERP.Common
{
    public class CompanyVM
    {
        public required string Code { get; set; }
        public string? Description { get; set; }
        public string? Abbreviation { get; set; }
        public string? IncentiveAbbreviation { get; set; }
        public string? ControlCode { get; set; }
        public string? ControlName { get; set; }
        public string? IncentiveDebitCode { get; set; }
        public string? IncentiveCreditCode { get; set; }
        public bool IsIncentiveAllowed { get; set; }
        public string? IncentiveApplicableOn { get; set; }
        public int? Status { get; set; }
    }
}
