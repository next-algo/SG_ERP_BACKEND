namespace ERP.Common
{
    public class IncomeStatementVM
    {
        //Sales
        public double TotalSale { get; set; }

        //Purchases
        public double OpeningStockValue { get; set; }
        public double TotalPurchases { get; set; }
        public double StockAvailableForSale { get { return OpeningStockValue + TotalPurchases; } }
        public double ClosingStockValue { get; set; }
        public double CostOfGoodsSold { get { return StockAvailableForSale - ClosingStockValue; } }
        public double GrossProfit { get { return TotalSale - CostOfGoodsSold; } }

        //Expense
        public double ShopExpense { get; set; }
        public double InstallmentExpense { get; set; }
        public double HeadOfficeExpense { get; set; }
        public double TotalExpense { get { return ShopExpense + InstallmentExpense + HeadOfficeExpense; } }
        public double NetProfit { get { return GrossProfit - TotalExpense; } }

        //Other Income
        public double IncentiveIncome { get; set; }
        public double ShopMixProfit { get; set; }
        public double ExternalIncome { get; set; }
        public double Welfare { get; set; }
        public double H_ZAccount { get; set; }
        public double TotalOtherIncome { get { return IncentiveIncome + ShopMixProfit + ExternalIncome + Welfare + H_ZAccount; } }
        public double InvestmentProfit { get; set; }

        public double TotalProfit { get { return NetProfit + TotalOtherIncome + InvestmentProfit; } }
    }
}
