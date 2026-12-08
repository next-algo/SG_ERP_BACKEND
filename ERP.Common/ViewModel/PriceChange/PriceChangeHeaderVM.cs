using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.PriceChange
{
    public class PriceChangeHeaderVM
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(40)]
        public string? Description { get; set; }

        public DateTime? UpdatePricesOn { get; set; }

        public DateTime CreationDate { get; set; }
        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? UserName { get; set; }

        public ICollection<PriceChangeDetailVM> PriceChangeDetails { get; set; } = new List<PriceChangeDetailVM>();
        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
