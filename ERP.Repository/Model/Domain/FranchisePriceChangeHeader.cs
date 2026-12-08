using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class FranchisePriceChangeHeader : BaseEntity
    {
        [Column(Order = 1)]
        public int Id { get; set; }

        [Column(Order = 2)]
        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [Column(Order = 3)]
        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [Column(Order = 4)]
        [StringLength(40)]
        public string? Description { get; set; }

        [Column(Order = 5)]
        public DateTime? UpdatePricesOn { get; set; }

        public string? FranchiseCode { get; set; }
        [ForeignKey("FranchiseCode")]
        public Franchise? Franchise { get; set; }

        public ICollection<FranchisePriceChangeDetail> FranchisePriceChangeDetails { get; set; } = new List<FranchisePriceChangeDetail>();
    }
}
