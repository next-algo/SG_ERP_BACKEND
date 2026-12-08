namespace ERP.Common
{
    public class ItemVM
    {
        public string ItemCode { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;
        public string? CategoryName { get; set; } = string.Empty;
        public string? CompanyName { get; set; } = string.Empty;
        public string? CapacityName { get; set; } = string.Empty;
        public double? ActualRate { get; set; }
        public double? PurchaseRate { get; set; }
        public double? SalemanRate { get; set; }
        public double? RetailRate { get; set; }
        public double? SaleRate { get; set; }
        public double? FixRate { get; set; }
        public double? HalafRate { get; set; }
        public double? LockRate { get; set; }
        public double? GroupRate { get; set; }
        public double? InstallmentRate { get; set; }
        public bool? IsSGSM { get; set; }
        public double? CashCommision { get; set; }
        public double? FixCommision { get; set; }
        public double? WebRate { get; set; }
        public double? WebDiscountRate { get; set; }
        public double? NetCost { get; set; }
        public double? SMTurnoverPercentage { get; set; }
        public double? BMTurnoverPercentage_Part1 { get; set; }
        public double? BMTurnoverPercentage_Part2 { get; set; }
        public int? Stock { get; set; } = 0;

        public int? BranchStock { get; set; } = 0;
        public int? ModernCenterStock { get; set; } = 0;
        public int? MMKStock { get; set; } = 0;
        public int? KNSStock { get; set; } = 0;
    }
}
