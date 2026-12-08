using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class PriceChangeHeader : BaseEntity
    {
        [Column(Order = 1)]
        public int Id { get; set; }

        [Column(Order = 2)]
        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        public DateTime TransactionDate { get; set; }

        [Column(Order = 3)]
        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [Column(Order = 4)]
        [StringLength(40)]
        public string? Description { get; set; }

        [Column(Order = 5)]
        public DateTime? UpdatePricesOn { get; set; }

        public DateOnly? ApplicableFrom { get; set; }
        public DateOnly? ApplicableTo { get; set; }
        public string? ApplicableDateField { get; set; }
        public string? SheetType { get; set; }
        public string? CostSheetType { get; set; }

        public double HeadOfficeOverhead { get; set; }

        public string? Type { get; set; }

        public bool IsPosted { get; set; } = false;


        public bool IsSyncOnShopifyStore { get; set; } = false;

        public ICollection<PriceChangeDetail> PriceChangeDetails { get; set; } = new List<PriceChangeDetail>();

        public List<ChangeLog>? ChangeLogs { get; set; } = new List<ChangeLog>();
    }
}
