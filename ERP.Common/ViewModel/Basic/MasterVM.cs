using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class MasterVM
    {
        public int Id { get; set; }

        [StringLength(9)]
        public required string AccountCode { get; set; }

        [StringLength(60)]
        public string? AccountDescription { get; set; }
        public string? BranchCode { get; set; }
        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public double CardPercentage { get; set; }
        public double CreditLimit { get; set; }
        public double CreditDays { get; set; }

        public double TaxPercentage { get; set; }

        [StringLength(4)]
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }

        [StringLength(3)]
        public string? ControlCode { get; set; }
        public string? ControlName { get; set; }

        [StringLength(15)]
        public string? NTNNumber { get; set; }

        [StringLength(20)]
        public string? STRNNumber { get; set; }

        public int Status { get; set; }

        public string? UserName { get; set; }

        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
