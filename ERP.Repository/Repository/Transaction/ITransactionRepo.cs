using ERP.Common;
using ERP.Common.ViewModel;

namespace ERP.Repository.Repository
{
    public interface ITransactionRepo
    {
        #region FINANCIAL YEAR CLOSING
        public Task<int> UPDATE_OPENING_STOCK_ENTRIES(string FinancialYear, List<Transaction> OpeningBalances, List<string> ExcludeBranchList);
        public Task<int> UPDATE_OPENING_STOCK_ENTRIES_FOR_SPECIFIC_BRANCH(string FinancialYear, List<Transaction> OpeningBalances, List<string> BranchList);
        #endregion

        #region SERIAL NUMBER OPENING ENTRIES
        public Task<int> ADD_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(List<ItemSerialNumberHistory> OpeningBalances);
        public Task<int> UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id, string SerialNumber);
        public Task<int> DELETE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id);
        public Task<List<ItemSerialNumberHistory>> GET_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(string ItemCode, string BranchCode, string? StoreCode);
        public Task<int> UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER_FOR_CLOSING(string FinancialYear, List<string> ExcludeBranchList);
        #endregion

        #region AVERAGE RATE CALCULATOR
        public Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates(DateTime ToDate, string FinancialYear, List<string> RequiredItems);
        public Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates_ForBranch(DateTime ToDate, string FinancialYear, List<string> RequiredItems, string BranchCode);
        public Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates_ForBranch_WithSimpleAverage(DateTime ToDate, string FinancialYear, List<string> RequiredItems, string BranchCode);
        #endregion
        public Task<IQueryable<Transaction>> GetAll();
        public Task<List<SaleVM>> GetCCISaleWithAQ(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTotalSaleMonthWise(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetZoneWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTypeWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCompanyWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCategoryWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCapacityWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetSeriesWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetEmployeeWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetItemWiseSale(ItemFilterVM salesFilter);


        public Task<List<SaleVM>> TopCompanies(DateTime From, DateTime To, string SaleType, int Count, int SortType);
        public Task<List<SaleVM>> CategoriesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string RateType, string CompanyCode, string CustomerCode, string? Search, string? CategoryCode, string? CapacityCode, string? SeriesCode);
        public Task<List<SaleVM>> CompaniesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? CapacityCode, string? SeriesCode);
        public Task<List<SaleVM>> ItemSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? CapacityCode, string? SeriesCode);

        public Task<List<SaleVM>> BranchWiseSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? SeriesCode);
        public Task<List<SaleVM>> CategoriesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string RateType, string CompanyCode, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode);
        public Task<List<SaleVM>> CompaniesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? SeriesCode);
        public Task<List<SaleVM>> ItemSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? SeriesCode);

        public Task<List<SaleVM>> BranchWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);
        public Task<List<SaleVM>> CompanyWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);
        public Task<List<SaleVM>> CategoryWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);
        public Task<List<dynamic>> SaleWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);

        public Task<List<SaleVM>> TopCategory(DateTime From, DateTime To, string SaleType, int Count, int SortType);
        public Task<List<SaleVM>> TopEmployeeByCount(DateTime From, DateTime To, string SaleType, int Count, int SortType);

        public Task<List<ItemSaleReportVM>> ItemSaleReport(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search);
        public Task<List<ItemSaleReportVM>> ItemSaleReportGroupByBranch(DateTime From, DateTime To, string SaleType, string ItemFilter, string Search);
        public Task<List<ItemSaleReportVM>> ItemSaleReportGroupBySaleMan(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search);

        public Task<List<ItemSaleReportGraphVM>> ItemSaleQuantityAmountGraph(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search);


        #region Margin Dashboard Methods
        public Task<List<SaleVM>> GetCCISaleWithAQWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTotalSaleMonthWiseWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSaleAndStockWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetZoneWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTypeWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCategoryWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCompanyWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCapacityWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetSeriesWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetItemWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetEmployeeWiseSaleWithMargin(ItemFilterVM salesFilter);
        #endregion

        #region Sales Vs Complaint Dashboard
        public Task<SaleVM> GetSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetMonthWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTypeWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCategoryWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCompanyWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCapacityWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetSeriesWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetItemWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetComplaintTypeWiseData(ItemFilterVM salesFilter);
        #endregion

        #region Profit Report
        public Task<dynamic> GetSaleWithMargin(ItemFilterVM salesFilter);
        public Task<dynamic> GetMonthlyProfitReport(ItemFilterVM salesFilter);
        public Task<dynamic> GetBranchProfitReportSummary(ItemFilterVM salesFilter);
        public Task<dynamic> GetBranchProfitReportSummary_Yearly(ItemFilterVM salesFilter);
        public Task<List<YearlyItemSaleComparisonReportVM>> YearlyPurchaseComparison(YearlyPurchaseComparisonQueryVM comparisonQueryVM);
        #endregion

        #region Employee Commission Reports
        public Task<dynamic> GetEmployeeWiseSaleWithMarginNCommission(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeWisePerformance(ItemFilterVM salesFilter);
        public Task<dynamic> GetShopWiseEmployeePerformanceComparison(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeCommissionSummary(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV_BranchWise(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeWiseTurnOverComission(ItemFilterVM salesFilter);
        public Task<List<EmployeeCommissionVM>> GetBranchWiseEmployeeTurnoverRows(ItemFilterVM salesFilter);
        public Task<dynamic> GetBranchWiseEmployeeRows(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeWiseFixCommissionSummary(ItemFilterVM salesFilter);
        public Task<dynamic> GetItemWiseFixCommission(ItemFilterVM salesFilter);
        public Task<dynamic> GetShopCommissionComparison(ItemFilterVM salesFilter);
        #endregion

        #region SALE TAX REGISTER
        public Task<dynamic> SaleTaxRegister(ItemFilterVM filter);
        #endregion

        #region HEADOFFICE INCENTIVE REPORTS
        public Task<dynamic> GetIncentiveOfCompany_CategoryWise(IncentiveQueryParameters queryParameters);
        public Task<dynamic> GetIncentiveOfCompany_ItemWise(IncentiveQueryParameters queryParameters);
        public Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_PurchaseWise(IncentiveQueryParameters queryParameters);
        public Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_SaleWise(IncentiveQueryParameters queryParameters);
        #endregion

        public Task<MonthlySaleComparisonResult> MonthlySaleComparisonReport(ItemFilterVM salesFilter);

        public Task<dynamic> SaleDetailReport_HO(ItemFilterVM salesFilter);
        public Task<dynamic> ItemMovementReport_HO(ItemFilterVM salesFilter);
        public Task<dynamic> CustomerSaleMarginDetailReport_HO(ItemFilterVM salesFilter);
        public Task<dynamic> CustomerSaleMarginSummaryReport_HO(ItemFilterVM salesFilter);

        public Task<dynamic> SaleReport(ItemFilterVM salesFilter);
        public Task<dynamic> SaleReturnReport(ItemFilterVM salesFilter);

        public Task<dynamic> PurchaseReport(ItemFilterVM salesFilter);
        public Task<dynamic> PurchaseReportSummary(ItemFilterVM salesFilter);
        public Task<dynamic> PurchaseOrderReport(ItemFilterVM filter);
        public Task<dynamic> PurchaseOrderToGRNReport(ItemFilterVM filter);
        public Task<dynamic> GRNToPurchaseReport(ItemFilterVM filter);
        public Task<dynamic> PurchaseTaxRegister(ItemFilterVM salesFilter);

        public Task<dynamic> SerialNumberLedger(DateTime From, DateTime To, string SerialNumber, string CompanyCode, string CategoryCode);

        public Task<dynamic> ItemIssueReceiveComparison(DateTime From, DateTime To, string Type, string BranchCode, string? SeriesCode);
        public Task<dynamic> ItemIssueReceiveComparisonByItemCode(DateTime From, DateTime To, string BranchCode, string ItemCode, string Type, double Rate);
        public Task<List<SaleVM>> BranchesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? CapacityCode, string? SeriesCode);
    }
}
