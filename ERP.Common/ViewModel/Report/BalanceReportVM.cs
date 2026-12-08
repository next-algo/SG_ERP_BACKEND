namespace ERP.Common.ViewModel.Report
{
    public class BalanceReportVM
    {
        public DateTime? From { get; set; }
        public DateTime? To { get; set; }
        public string? BranchCode { get; set; }
        public string? Level { get; set; }
        public string? FinancialYear { get; set; }

        public string? AccountCodeRange { get; set; }

        public string? AccountCodeIncludeL1 { get; set; }
        public string? AccountCodeIncludeL2 { get; set; }
        public string? AccountCodeIncludeL3 { get; set; }

        public string? AccountCodeExcludeL1 { get; set; }
        public string? AccountCodeExcludeL2 { get; set; }
        public string? AccountCodeExcludeL3 { get; set; }

        public string? FilterData { get; set; }

        public bool? IsBranchWise { get; set; }
    }
}
