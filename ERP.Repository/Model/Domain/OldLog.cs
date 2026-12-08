using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class OldLog
    {
        public int Id { get; set; }
        public DateTime TransactionDate { get; set; }
        [StringLength(6)]
        public string? TransactionNumber { get; set; }
        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(9)]
        public string? AccountCode { get; set; }
        public string? Description { get; set; }
        public double TransactionAmount { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        [StringLength(3)]
        public string? EmployeeCode { get; set; }

        [StringLength(3)]
        public string? UserCode { get; set; }

        public double OldAmount { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }
    }
}
