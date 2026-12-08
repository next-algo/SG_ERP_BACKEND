using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.PriceChange
{
    public class CostSheetHeaderVM
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(40)]
        public string? Description { get; set; }

        public DateTime? UpdatePricesOn { get; set; }

        public DateOnly? ApplicableFrom { get; set; }
        public DateOnly? ApplicableTo { get; set; }
        //Invoice Date / Transaction Date
        public string? ApplicableDateField { get; set; }
        public string? SheetType { get; set; }
        public string? CostSheetType { get; set; }

        public double HeadOfficeOverhead { get; set; }

        public DateTime CreationDate { get; set; }
        public int Status { get; set; }

        public bool IsPosted { get; set; } = false;

        public string? Type { get; set; }

        public string? UserName { get; set; }

        public ICollection<CostSheetDetailVM> PriceChangeDetails { get; set; } = new List<CostSheetDetailVM>();
        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
