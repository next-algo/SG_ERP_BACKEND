namespace ERP.Common
{
    /// <summary>
    /// What the Edit Item screen shows beside the form: how much the item is used, whether it has
    /// gone dormant, and how its rates have moved. Stock comes from GetItemStockByLocation.
    /// </summary>
    public class ItemInsightVM
    {
        public string ItemCode { get; set; } = string.Empty;

        public DateTime? LastSaleDate { get; set; }
        public DateTime? LastPurchaseDate { get; set; }
        public DateTime? LastTransactionDate { get; set; }

        /// <summary>Pending (not yet received) movement lines - stock in transit.</summary>
        public int InTransitLines { get; set; }

        /// <summary>
        /// Active, older than 12 months, no transaction in the last 12 months, no stock in any
        /// branch and nothing in transit. Rate changes do not count as use.
        /// </summary>
        public bool IsDormant { get; set; }

        public List<ItemYearActivityVM> YearWise { get; set; } = new();

        public int RateChangesLast12Months { get; set; }
        public List<ItemRateChangeVM> RateChanges { get; set; } = new();
    }

    /// <summary>Transaction lines of one financial year, by kind. Year-end opening entries are left out.</summary>
    public class ItemYearActivityVM
    {
        public string FinancialYear { get; set; } = string.Empty;
        public int Sales { get; set; }
        public int Purchases { get; set; }
        public int Returns { get; set; }
        public int Movements { get; set; }
        public int Total { get; set; }
    }

    /// <summary>One price/cost sheet that touched the item, with the rates it actually changed.</summary>
    public class ItemRateChangeVM
    {
        public DateTime Date { get; set; }
        public string? SheetNumber { get; set; }
        public string? SheetType { get; set; }
        public List<ItemRateDifferenceVM> Changes { get; set; } = new();
    }

    public class ItemRateDifferenceVM
    {
        public string Rate { get; set; } = string.Empty;
        public double? Before { get; set; }
        public double Now { get; set; }
    }
}
