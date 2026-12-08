using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class FranchisePriceChangeDetail : BaseEntity
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(40)]
        public string? Description { get; set; }

        [StringLength(15)]
        public string? ItemCode { get; set; }
        public double? Rate { get; set; }

        public string? FranchiseCode { get; set; }
        [ForeignKey("FranchiseCode")]
        public Franchise? Franchise { get; set; }

        public int? FranchisePriceChangeHeaderId { get; set; }

        [ForeignKey("FranchisePriceChangeHeaderId")]
        public FranchisePriceChangeHeader? FranchisePriceChangeHeader { get; set; }
    }
}
