using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class CommissionHeader : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }
        public DateTime? TransactionDate { get; set; }

        [StringLength(3)]
        public string? Type { get; set; }

        [StringLength(40)]
        public string? Remarks { get; set; }

        public ICollection<CommissionDetail> CommissionDetails { get; set; } = new List<CommissionDetail>();
        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
