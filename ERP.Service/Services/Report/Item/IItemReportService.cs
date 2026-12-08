using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IItemReportService
    {
        public Task<List<dynamic>> ItemStatus(ItemFilterVM salesFilter);
        public Task<List<dynamic>> ItemStatusWithAverageRates(ItemFilterVM salesFilter);
        public Task<List<ItemStockVM>> ItemStock(ItemFilterVM salesFilter);
        public Task<List<ItemStockVM>> ItemStock_SerialNumberWise(ItemFilterVM salesFilter);
        public Task<List<ItemStockVM>> ItemStock_SerialNumberWise_OpeningStock(ItemFilterVM filter);
        public Task<bool> SerialNumberChecking(string TransactionType, string BranchCode, string? StoreCode, string SerialNumber, string ItemCode);
        public Task<dynamic> ItemStock_CompanyWise(ItemFilterVM salesFilter);
        public Task<dynamic> ItemStock_CategoryWise(ItemFilterVM salesFilter);
        public Task<MonthlySaleComparisonResult> MonthlySaleComparisonReport(ItemFilterVM salesFilter);
        public Task<List<SaleVsStockReportVM>> ItemStockVsSaleComparison(ItemFilterVM salesFilter);
        public Task<dynamic> ItemStockVsSaleComparison_CompanyWise(ItemFilterVM salesFilter);
        public Task<dynamic> ItemStockVsSaleComparison_CategoryWise(ItemFilterVM salesFilter);

        public Task<List<BranchWiseStockVM>> BranchWiseItemStock(ItemFilterVM salesFilter);
        public Task<dynamic> SaleComparison(SaleComparisonVM salesFilter);
        public Task<List<dynamic>> ItemReOrderLevelReport_HO(ItemFilterVM salesFilter);
        public Task<List<dynamic>> ItemMinimumLevelReport_HO(ItemFilterVM salesFilter);
        public Task<List<dynamic>> SlowMovingItems(ItemFilterVM filter);
        public Task<List<NoActivityItemReportVM>> NoActivityItemReport_BranchWiseSummary(ItemFilterVM filter);
        public Task<List<NoActivityItemReportVM>> NoActivityItemReport_CompanyWiseSummary(ItemFilterVM filter);
        public Task<List<NoActivityItemReportVM>> NoActivityItemReport_CategoryWiseSummary(ItemFilterVM filter);
        public Task<List<StockVSPayableAverageVM>> StockVSPayableReport_DayWiseCalculation(ItemFilterVM filter);

        #region Financial Year Closing Stock
        public Task<int> FINANCIAL_YEAR_CLOSING(string FinancialYear, List<string> ExcludeBranchList);
        public Task<int> FINANCIAL_YEAR_CLOSING_FOR_SPECIFIC_BRANCH(string FinancialYear, List<string> BranchList, string RateType);
        #endregion

        #region SERIAL NUMBER OPENING ENTRIES
        public Task<int> ADD_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(ItemSerialNumberVM serialNumberVM);
        public Task<int> UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id, string SerialNumber);
        public Task<int> DELETE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id);
        public Task<List<ItemSerialNumberHistory>> GET_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(string ItemCode, string BranchCode, string? StoreCode);
        public Task<int> CLOSE_FINANCIAL_YEAR_SERIAL_NUMBER_OPENING(string FinancialYear, List<string> ExcludeBranchList);
        #endregion
    }
}
