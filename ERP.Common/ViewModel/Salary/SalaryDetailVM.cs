using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class SalaryDetailVM
    {
        public int Id { get; set; }

        public string? Description { get; set; }
        public double TaxAmount { get; set; }
        public double NetAmount { get; set; }


        //Employee Salary Fields
        [StringLength(3)]
        public string? EmployeeCode { get; set; }
        public string? EmployeeName { get; set; }
        public double? EmployeeDay { get; set; }
        public double? MonthlySalaryAmount { get; set; }
        public double? SalaryAmount { get; set; }
        public double? IncentiveAmount { get; set; }
        public double? OverTime { get; set; }
        public double? GrossAmount { get; set; }
        public double? EOBAmount { get; set; }
        public double? InsuranceAmount { get; set; }
        public double? OtherDeduction { get; set; }
        public double? LoanDeduction { get; set; }
        public double? AdvanceAmount { get; set; }
        //Only use while creating Salary
        public double? TotalAdvanceAmount { get; set; }

        public string? AccountNumber { get; set; }
        public string? AccountTitle { get; set; }
        public string? AccountNumber2 { get; set; }
        public string? AccountTitle2 { get; set; }
        public string? CNIC { get; set; }
        public string? IncentiveCode { get; set; }
        public string? AdvanceCode { get; set; }
        public string? LoanCode { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
