namespace ERP.Common
{
    public class ItemStatusVM
    {
        public int? OpeningBalance { get; set; }
        public int? Issue { get; set; }
        public int? Receive { get; set; }
        public int? MovIssue { get; set; }
        public int? MovReceive { get; set; }
        public int? Sale { get; set; }
        public int? SaleReturn { get; set; }
        public int? Purchase { get; set; }
        public int? PurchaseReturn { get; set; }
        public string ItemCode { get; set; } = string.Empty;
        public string ItemName { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public int? ClosingBalance { get; set; }
        public double? Percentage { get; set; }

        public string? Temp { get; set; }

        //For HeadOffice
        public int? SecondarySale { get; set; } = 0;
        public int? SecondarySaleReturn { get; set; } = 0;
        public double? FixCommission { get; set; } = 0;
        public double? CashCommission { get; set; } = 0;

        public double? ActualRate { get; set; } = 0;
        public double? ActualPercentage { get { return 100 - ((ActualRate / SalemanRate) * 100); } }


        public double? AverageActualRate { get; set; } = 0;
        public double? AverageActualPercentage { get { return 100 - ((AverageActualRate / SalemanRate) * 100); } }

        public double? SalemanRate { get; set; } = 0;
        public double? RetailRate { get; set; } = 0;
        public double? FixRate { get; set; } = 0;
        public double? LockRate { get; set; } = 0;
        public double? HalafRate { get; set; } = 0;
        public double? GroupRate { get; set; } = 0;

    }
}
