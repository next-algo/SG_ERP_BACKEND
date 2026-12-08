using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class Quotation_Detail : BaseEntity
    {
        public int Id { get; set; }

        public int? HeaderId { get; set; }

        [ForeignKey("HeaderId")]
        public Quotation_Header? Header { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        [StringLength(4)]
        public string? BranchCode { get; set; }

        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }


        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public string? Description { get; set; }
        public int Quantity { get; set; }
        public double? SalemanRate { get; set; }
        public double? LockRate { get; set; }
        public double? SaleRate { get; set; }
        public double TotalAmount { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();

    }
}
