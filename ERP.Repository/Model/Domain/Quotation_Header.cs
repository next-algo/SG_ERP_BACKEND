using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Quotation_Header : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        public string? CustomerName { get; set; }

        public string? Address { get; set; }

        public string? MobileNumber { get; set; }
        public string? NTN { get; set; }


        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        public double? GSTPercentage { get; set; }
        public double? GSTAmount { get; set; }
        public double? IncomeTaxPercentage { get; set; }
        public double? IncomeTaxAmount { get; set; }
        public double Total { get; set; }

        public ICollection<Quotation_Detail> Details { get; set; } = new List<Quotation_Detail>();

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();

    }
}
