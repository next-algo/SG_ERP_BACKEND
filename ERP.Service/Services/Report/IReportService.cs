using ERP.Common;
using ERP.Common.ViewModel;
using ERP.Common.ViewModel.FBR_POS;
using ERP.Common.ViewModel.Report;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IReportService
    {
        public Task<Dictionary<string, ItemAverageRate>> CalculateItemsAverageRates(DateTime ToDate, string FinancialYear, List<string> RequiredItems);
        public Task<List<Header>> CustomerReport(DateTime From, DateTime To, string SaleType, string Branch, string Search);
        public Task<List<RepeatedMobileNumberReportVM>> CustomerReportWithRepeatedMobileNumber(DateTime From, DateTime To, string SaleType, string Branch, string Search, char Status);
        public Task<List<SaleVM>> BranchWiseSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode);
        public Task<List<SaleVM>> CategoriesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? CapacityCode, string? SeriesCode);
        public Task<List<SaleVM>> CategoriesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode);
        public Task<List<YearlyItemSaleComparisonReportVM>> CategoriesSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM);
        public Task<List<SaleVM>> CompaniesSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? CapacityCode, string? SeriesCode);
        public Task<List<SaleVM>> CompaniesSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? SeriesCode);
        public Task<List<YearlyItemSaleComparisonReportVM>> CompaniesSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM);
        public Task<List<YearlyItemSaleComparisonReportVM>> BranchSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM);
        public Task<List<SaleVM>> ItemSale(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? CapacityCode, string? SeriesCode);
        public Task<List<SaleVM>> ItemSaleWithFixAndLockRate(DateTime From, DateTime To, string BranchCode, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? SeriesCode);
        public Task<List<YearlyItemSaleComparisonReportVM>> ItemSaleComparison(YearlyItemSaleComparisonQueryVM comparisonQueryVM);
        public Task<List<ItemSaleReportVM>> ItemSaleReport(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search);
        public Task<List<ItemSaleReportVM>> ItemSaleReportGroupByBranch(DateTime From, DateTime To, string SaleType, string ItemFilter, string Search);
        public Task<List<ItemSaleReportVM>> ItemSaleReportGroupBySaleMan(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search);
        public Task<dynamic> ItemSaleQuantityAmountGraph(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search);

        public Task<List<SaleVM>> BranchWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);
        public Task<List<SaleVM>> CompanyWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);
        public Task<List<SaleVM>> CategoryWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);
        public Task<List<dynamic>> SaleWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search);

        #region CashVoucher
        public Task<dynamic> PaymentAndCollectionGroupByCodeWithBalance(DateTime From, DateTime To, string BranchCode, string Type, string FinancialYear);
        public Task<dynamic> PaymentAndCollectionVoucherDetail(DateTime From, DateTime To, string BranchCode, string Type);

        public Task<dynamic> BranchExpense(DateTime From, DateTime To, string BranchCode, string Type, string SaleType);
        public Task<dynamic> BranchExpenseGroupByCode(DateTime From, DateTime To, string BranchCode, string Type, string SaleType);

        public Task<dynamic> BranchWiseExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType);
        public Task<dynamic> BranchWiseExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType);
        public Task<dynamic> BranchWiseExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType, string SecondLevelAccount);

        public Task<dynamic> HeadOfficeExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string? BranchCode);
        public Task<dynamic> HeadOfficeExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string FirstLevelAccount, string? BranchCode);
        public Task<dynamic> HeadOfficeExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string SecondLevelAccount, string? BranchCode);

        #endregion

        #region  Ledger
        public Task<List<LedgerVM>> ControlLedger(DateTime From, DateTime To, string BranchCode, string ControlCode, string FinancialYear, string TRNType);
        public Task<List<LedgerVM>> ControlLedgerDetail(DateTime From, DateTime To, string BranchCode, string ControlCode, string FinancialYear, string TRNType);
        public Task<List<LedgerVM>> ControlGroupLedger(DateTime From, DateTime To, string BranchCode, string ControlGroupCode, string FinancialYear, string TRNType);
        public Task<List<LedgerVM>> ControlGroupLedgerDetail(DateTime From, DateTime To, string BranchCode, string ControlGroupCode, string FinancialYear, string TRNType);
        public Task<List<LedgerVM>> GeneralLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TRNType);
        public Task<List<ItemHistoryBySerialNumberVM>> GetItemHistoryBySerialNumber(DateTime? From, DateTime? To, string BranchCode, string StoreCode, string SerialNumber, string SearchType);
        public Task<List<SalaryLedgerReportVM>> GetSalaryLedgers(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType);
        public Task<List<SalaryLedgerReportVM>> GetSalarySummary(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType, string EmployeeType);
        public Task<List<SalaryDetailLedgerSummaryVM>> GetSalarySummary_GroupByCNIC(DateTime From, DateTime To, string EmployeeName);
        public Task<List<SalaryDetailLedgerSummaryVM>> GetSalaryDetail_ByCNIC(DateTime From, DateTime To, string employeeCNIC);
        public Task<dynamic> GetSalarySummary_GroupByCNIC_ExcelData(DateTime From, DateTime To, string EmployeeName);
        public Task<List<LedgerVM>> SupplierLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TRNType);
        public Task<List<ItemLedgerVM>> ItemLedger(DateTime From, DateTime To, string BranchCode, string StoreCode, string ItemCode, string _TransactionType, string FinancialYear);
        public Task<dynamic> GetMobileLedger(string BranchCode, string Search);
        public Task<List<BankRegisterVM>> BankRegister(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TRNType);

        public Task<dynamic> SerialNumberLedger(DateTime From, DateTime To, string SerialNumber, string CompanyCode, string CategoryCode);
        #endregion

        #region Profit Report
        public Task<dynamic> GetSaleWithMargin(ItemFilterVM salesFilter);
        public Task<dynamic> BranchOtherIncome(DateTime From, DateTime To, string BranchCode, string Type);

        public Task<dynamic> GetMonthlyProfitReport(ItemFilterVM salesFilter);
        public Task<dynamic> GetProfitReportSummary(ItemFilterVM salesFilter);
        public Task<dynamic> GetBranchProfitReportSummary_Yearly(ItemFilterVM salesFilter);
        public Task<List<YearlyItemSaleComparisonReportVM>> YearlyPurchaseComparison(YearlyPurchaseComparisonQueryVM comparisonQueryVM);
        #endregion

        public Task<dynamic> SaleDetailReport_HO(ItemFilterVM salesFilter);
        public Task<dynamic> ItemMovementReport_HO(ItemFilterVM salesFilter);
        public Task<dynamic> CustomerSaleMarginDetailReport_HO(ItemFilterVM salesFilter);
        public Task<dynamic> CustomerSaleMarginSummaryReport_HO(ItemFilterVM salesFilter);
        public Task<dynamic> SaleReport(ItemFilterVM salesFilter);
        public Task<dynamic> SaleReturnReport(ItemFilterVM salesFilter);


        public Task<dynamic> ReceivableAgeing(DateTime TillDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap);
        public Task<dynamic> PayableAgeing(DateTime ToDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap);

        public Task<dynamic> TrialBalance(DateTime From, DateTime To, string BranchCode, string Level, string FinancialYear, string AccountCode);
        public Task<dynamic> BalanceReport(BalanceReportVM balanceReportVM);
        public Task<dynamic> ControlCodeBalanceReport(ControlCodeBalanceReportVM balanceReportVM);
        public Task<dynamic> ShopBalanceComparisonReport(BalanceReportVM balanceReportVM);
        public Task<dynamic> PurchaseReport(ItemFilterVM salesFilter);
        public Task<dynamic> PurchaseReportSummary(ItemFilterVM salesFilter);

        public Task<dynamic> PurchaseOrderReport(ItemFilterVM filter);
        public Task<dynamic> PurchaseOrderToGRNReport(ItemFilterVM filter);
        public Task<dynamic> GRNToPurchaseReport(ItemFilterVM filter);

        public Task<dynamic> PurchaseTaxRegister(ItemFilterVM filter);

        public Task<List<JournalVoucherVM>> JournalVoucher(DateTime From, DateTime To, string BranchCode);




        public Task<List<ItemEvaluationReportVM>> ItemEvaluationReport(ItemEvaluationQueryVM queryVM);

        #region SALE TAX REPORTS
        public Task<dynamic> SaleTaxRegister(ItemFilterVM filter);
        public Task<dynamic> TaxDeductionRegister(TaxDeductionRegisterQueryVM queryVM);
        #endregion


        #region FBR_SALES_REPORT
        public Task<FBR_SaleReportVM_Summary> FBRSaleReportHeader(DateTime From, DateTime To, string Type, string Status, string BranchCode);
        public Task<dynamic> FBRSaleReportDetail(int TransactionId);
        public Task<string> SendInvoiceAgainToFBR(int TransactionId, UserSessionVM userSession);
        public Task SendAllFailedInvoicesAgainToFBR();
        #endregion

        #region FINANCIAL REPORTS
        public Task<IncomeStatementVM> HeadOfficeIncomeStatement(string FinancialYear, DateTime From, DateTime To);
        public Task<IncomeStatementVM> BranchIncomeStatement(string FinancialYear, DateTime From, DateTime To, string BranchCode);
        #endregion

        public Task<dynamic> ItemIssueReceiveComparison(DateTime From, DateTime To, string Type, string BranchCode, string? SeriesCode);
        public Task<dynamic> ItemIssueReceiveComparisonByItemCode(DateTime From, DateTime To, string BranchCode, string ItemCode, string Type, double Rate);

        public Task<dynamic> GetInvoicePaymentReport(InvoicePaymentQueryVM queryParameters);
        public Task<dynamic> CashBookLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear);
    }
}
