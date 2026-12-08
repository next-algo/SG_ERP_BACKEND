namespace ERP.Common
{
    public class SalaryTaxVM
    {
        public string? BranchCode { get; set; }
        public string? EmployeeCode { get; set; }
        public double? GrossAmount { get; set; }
        public double? TaxAmount { get; set; }
    }
}
