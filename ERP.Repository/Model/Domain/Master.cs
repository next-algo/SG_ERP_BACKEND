using ERP.Repository.Model.Domain;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Master : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(9)]
        public required string AccountCode { get; set; }

        [StringLength(60)]
        public string? AccountDescription { get; set; }
        [StringLength(5)]
        public string AccountLevel { get; set; } = "User";

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(4)]
        public string? CompanyCode { get; set; }
        [ForeignKey("CompanyCode")]
        public Company? Company { get; set; }

        public double DebitAmount { get; set; }
        public double CreditAmount { get; set; }
        public double CardPercentage { get; set; }
        public double CreditLimit { get; set; }
        public double CreditDays { get; set; }

        public double TaxPercentage { get; set; }

        [StringLength(4)]
        public string? ControlCode { get; set; }
        [ForeignKey("ControlCode")]
        public Control? Control { get; set; }

        [StringLength(15)]
        public string? NTNNumber { get; set; }

        [StringLength(20)]
        public string? STRNNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
