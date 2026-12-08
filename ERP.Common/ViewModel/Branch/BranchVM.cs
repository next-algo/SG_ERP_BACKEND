namespace ERP.Common
{
    public class BranchVM
    {
        public string? Code { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Abbreviation { get; set; }
        public string? Zone { get; set; }
        public string? ZoneCode { get; set; }
        public string? BranchAccount { get; set; }
        public int? POSId { get; set; }
        public string? FBRToken { get; set; }
        public string? NTN { get; set; }
        public string? STRN { get; set; }
        public string? GroupCode { get; set; }
        //Branch Manager Turnover
        public double? BMTurnoverPercentage_Part2 { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; } = new List<ChangeLogVM>();
        public int Status { get; set; }

        public int UserCount { get; set; }
        public List<string?>? Users { get; set; }
    }
}
