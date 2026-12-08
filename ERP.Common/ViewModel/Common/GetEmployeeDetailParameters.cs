namespace ERP.Common
{
    public class GetEmployeeDetailParameters
    {
        public string BranchCode { get; set; } = string.Empty;
        public string? EmployeeCode { get; set; } = string.Empty;
        public int UpOrDown { get; set; }
    }
}