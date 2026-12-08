using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Common
{
    public class ItemFullVM
    {
        [StringLength(15)]
        public string? ItemCode
        {
            get => string.IsNullOrEmpty(_itemCode?.Trim()) ? null : _itemCode?.Trim();
            set => _itemCode = value;
        }
        private string? _itemCode;

        [StringLength(60)]
        public string ItemDescription { get; set; } = string.Empty;

        [Column(Order = 3)]
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }

        [Column(Order = 4)]
        public string? CategoryCode { get; set; }
        public string? CategoryName { get; set; }

        [StringLength(4)]
        public string? CapacityCode { get; set; }
        public string? CapacityName { get; set; }

        [StringLength(4)]
        public string? TypeCode { get; set; }
        public string? TypeName { get; set; }

        public string? SeriesCode { get; set; }
        public string? SeriesName { get; set; }

        [StringLength(1)]
        public string TaxStatus { get; set; } = string.Empty;

        [StringLength(8)]
        public string? PCTCode { get; set; } = string.Empty;

        public double ActualRate { get; set; }
        public double PurchaseRate { get; set; }
        public double SalemanRate { get; set; }
        public double RetailRate { get; set; }
        public double SaleRate { get; set; }
        public double FixRate { get; set; }
        public double HalafRate { get; set; }
        public double LockRate { get; set; }
        public double GroupRate { get; set; }
        public double InstallmentRate { get; set; }
        public double InstallmentPercentage { get; set; }
        public int WebIndex { get; set; }


        public double? CashCommision { get; set; }
        public DateTime? CashDate { get; set; }
        public double? FixCommision { get; set; }
        public DateTime? FixDate { get; set; }

        public string? ItemWarranty { get; set; }
        public int OrderQuantity { get; set; }
        public int ReOrderLevel { get; set; }
        public string? ItemType { get; set; }

        public double TaxRate { get; set; }
        public int Status { get; set; }

        public double WebRate { get; set; }
        public double WebDiscountRate { get; set; }

        public bool IsSerialNumberRequired { get; set; }

        public double? SMTurnoverPercentage { get; set; }
        public double? BMTurnoverPercentage_Part1 { get; set; }


        private List<string>? _branchVisibility;

        public List<string>? BranchVisibility
        {
            get => _branchVisibility;
            set
            {
                if (value == null || value.Count == 0)
                    _branchVisibility = null;
                else
                    _branchVisibility = value;
            }
        }

        public string? IsRequiredMRPInSaleInvoicePrint { get; set; }

        public string? UserName { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
