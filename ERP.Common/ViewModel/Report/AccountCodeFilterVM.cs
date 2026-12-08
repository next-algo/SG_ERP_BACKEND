namespace ERP.Common.ViewModel.Report
{
    public class AccountCodeFilterVM
    {
        public string? BranchCode { get; set; }
        public string? Level { get; set; }

        public string? StartWith { get; set; }
        public string? Search { get; set; }
        public string? AccountCodeRange { get; set; }

        public string? AccountCodeIncludeL1 { get; set; }
        public string? AccountCodeIncludeL2 { get; set; }
        public string? AccountCodeIncludeL3 { get; set; }

        public string? AccountCodeExcludeL1 { get; set; }
        public string? AccountCodeExcludeL2 { get; set; }
        public string? AccountCodeExcludeL3 { get; set; }

        public string? GetReqFields { get; set; }
        public string? Status { get; set; }
    }
}
