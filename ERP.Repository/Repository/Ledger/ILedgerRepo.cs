using ERP.Common;
using ERP.Common.ViewModel.Report;

namespace ERP.Repository.Repository.CashVoucher
{
    public interface ILedgerRepo
    {
        public Task<int> UPDATE_OPENING_ACCOUNTS_ENTRIES(string FinancialYear, List<AccountVM> StockValueBranchWise, List<string> ExcludeBranchList);
        public Task<int> UPDATE_OPENING_ACCOUNTS_ENTRIES_FOR_SPECIFIC_BRANCH(string FinancialYear, List<AccountVM> StockValueBranchWise, List<string> BranchList);

        public Task<double> CalculateOpeningBalance(DateTime To, string BranchCode, string AccountCode, string FinancialYear);
        public Task<double> GetAccountBalance(string BranchCode, string AccountCode, string FinancialYear);
        public Task<double> CalculateOpeningBalanceUsingControlCode(DateTime To, string BranchCode, string[] ControlCodes, string FinancialYear);
        public Task<List<LedgerVM>> GetLedgers(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear);
        public Task<List<ItemHistoryBySerialNumberVM>> GetItemHistoryBySerialNumber(DateTime? From, DateTime? To, string BranchCode, string StoreCode, string SerialNumber, string SearchType);
        public Task<List<LedgerVM>> GetLedgersUsingControlCode(DateTime From, DateTime To, string BranchCode, string[] ControlCodes, string FinancialYear);
        public Task<List<LedgerVM>> GetItemLinesUsingControlCode(DateTime From, DateTime To, string BranchCode, string[] ControlCodes);
        public Task<List<BankRegisterVM>> GetBankLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear);

        public Task<List<dynamic>> ReceivableAgeing(DateTime TillDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap);
        public Task<List<dynamic>> PayableAgeing(DateTime ToDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap);

        public Task<dynamic> TrialBalance(DateTime From, DateTime To, string BranchCode, string Level, string FinancialYear, string AccountCode);
        public Task<dynamic> BalanceReport(BalanceReportVM balanceReportVM);

        public Task<dynamic> ShopBalanceComparisonReport(BalanceReportVM balanceReportVM);
        public Task<dynamic> ControlCodeBalanceReport(ControlCodeBalanceReportVM balanceReportVM);

        //This query will return all required accounts with their balances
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

        public Task<dynamic> BranchOtherIncome(DateTime From, DateTime To, string BranchCode, string Type);

        public Task<List<JournalVoucherVM>> JournalVoucher(DateTime From, DateTime To, string BranchCode);

        public Task<double> GetTotalAmountOfAccount(DateTime From, DateTime To, string BranchCode, string AccountCode);

        public Task<List<SalaryLedgerReportVM>> GetSalaryLedgers(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType);
        public Task<List<SalaryLedgerReportVM>> GetSalarySummary(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType, string EmployeeType);
        public Task<List<SalaryDetailLedgerSummaryVM>> GetSalarySummary_GroupByCNIC(DateTime From, DateTime To, string EmployeeName);
        public Task<dynamic> GetSalarySummary_GroupByCNIC_ExcelData(DateTime From, DateTime To, string EmployeeName);
        public Task<List<SalaryDetailLedgerSummaryVM>> GetSalaryDetail_ByCNIC(DateTime From, DateTime To, string employeeCNIC);

        public Task<dynamic> TaxDeductionRegister(TaxDeductionRegisterQueryVM queryVM);
        public Task<List<LedgerVM>> GetLedgersForCashBook(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear);



        #region Financial Reports
        public Task<IncomeStatementVM> HeadOfficeIncomeStatement(string FinancialYear, DateTime From, DateTime To);
        public Task<IncomeStatementVM> BranchIncomeStatement(string FinancialYear, DateTime From, DateTime To, string BranchCode);
        #endregion

        #region FINANCIAL YEAR CLOSING
        public Task<int> CloseFinancialYear(string FinancialYear);
        #endregion
    }
}
