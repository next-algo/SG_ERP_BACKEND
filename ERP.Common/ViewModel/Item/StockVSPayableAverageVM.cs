namespace ERP.Common
{
    public class StockVSPayableAverageVM
    {
        public string? CompanyCode { get; set; }
        public string? CompanyName { get; set; }

        //public double? HeadOfficeStock { get; set; }
        //public double? BranchStock { get; set; }
        //public double? TotalStock { get { return HeadOfficeStock + BranchStock; }}

        public double? TotalStock { get; set; }

        public double? TotalSaleAmount { get; set; }

        public List<double> StockAmount { get; set; } = new();
        public double StockAmount_Average { get { return StockAmount.Sum() / StockAmount.Count; } }

        public List<double> StockStandInReceivableAmount { get; set; } = new();
        public double StockStandInReceivableAmount_Average { get { return StockStandInReceivableAmount.Sum() / StockStandInReceivableAmount.Count; } }

        public double NetStockAmount_Average { get { return (StockAmount_Average + StockStandInReceivableAmount_Average); } }

        public List<double> PayableAmount { get; set; } = new();
        public double? PayableAmount_Average { get { return (PayableAmount.Sum()) / PayableAmount.Count; } }

        public List<double> DifferenceAmount { get; set; } = new();
        //public double? Difference { get { return (DifferenceAmount.Sum()) / DifferenceAmount.Count; } }
        public double? DifferenceAmount_Average { get { return (DifferenceAmount.Sum()) / DifferenceAmount.Count; } }

        public double? InvestmentOverStockPercentage { get { return (NetStockAmount_Average == 0) ? 100 : ((DifferenceAmount_Average / NetStockAmount_Average) * 100); } }

        public double? Profit { get; set; } = 0;
        public double? CompanyFeasibilityPercentage { get { return (DifferenceAmount_Average <= 0) ? 100 : ((Profit / DifferenceAmount_Average) * 100); } }

    }
}
