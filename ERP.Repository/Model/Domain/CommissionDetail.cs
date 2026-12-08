using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class CommissionDetail : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }
        public DateTime? TransactionDate { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        public string? ItemCode { get; set; }
        [ForeignKey("ItemCode")]
        public Item? Item { get; set; }

        public double? Amount { get; set; }
        public int? CommissionHeaderId { get; set; }

        [ForeignKey("CommissionHeaderId")]
        public CommissionHeader? CommissionHeader { get; set; }

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
