using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class FranchiseItem : BaseEntity
    {
        public int Id { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;
        public double? Rate { get; set; }
        public string? FranchiseCode { get; set; }
        [ForeignKey("FranchiseCode")]
        public Franchise? Franchise { get; set; }
    }
}
