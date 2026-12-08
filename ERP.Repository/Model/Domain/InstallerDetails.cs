using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository.Model.Domain
{
    public class InstallerDetails : BaseEntity
    {
        public int Id { get; set; }
        public required string TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }

        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }
        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public int? HeaderId { get; set; }
        [ForeignKey("HeaderId")]
        public InstallerHeader? InstallerHeader { get; set; }

        public double? Rate { get; set; }
        public int? Quantity { get; set; }
        public double? Amount { get; set; }
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
