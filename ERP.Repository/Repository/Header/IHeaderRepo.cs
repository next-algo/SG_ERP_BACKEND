using ERP.Common;
using ERP.Common.ViewModel.FBR_POS;
using ERP.Common.ViewModel.Header;

namespace ERP.Repository.Repository
{
    public interface IHeaderRepo
    {
        public Task<IQueryable<Header>> GetAll();
        public Task<bool> SerialNumberChecking(string TransactionType, string BranchCode, string? StoreCode, string SerialNumber, string ItemCode, string? FinancialYear = null);
        public Task<Header?> AddIncentivePolicyAccordingToDates(Header header);
        public Task<Header?> AddIncentivePolicyAccordingToPurchase(Header header);
        public Task<List<SaleVM>> GetCombineSale(DateTime From, DateTime To);
        public Task<long> SaleSum(DateTime From, DateTime To, string SaleType);
        public Task<long> SaleCount(DateTime From, DateTime To, string SaleType);
        public Task<List<SaleVM>> SaleMonthWise(DateTime From, DateTime To, string SaleType);
        public Task<List<SaleVM>> BranchWiseSale(DateTime From, DateTime To, string SaleType, int Count);
        public Task<List<SaleVM>> TopEmployees(DateTime From, DateTime To, string SaleType, int Count, int SortType);
        public Task<List<SaleVM>> BranchWiseSaleCount(DateTime From, DateTime To, string SaleType, int Count);
        public Task<List<Header>> CustomerReport(DateTime From, DateTime To, string SaleType, string Branch, string Search);
        public Task<List<RepeatedMobileNumberReportVM>> CustomerReportWithRepeatedMobileNumber(DateTime From, DateTime To, string SaleType, string Branch, string Search, char Status);
        public Task<dynamic> GetMobileLedger(string BranchCode, string Search);
        public Task<Header> Insert(Header header);
        public Task<Header> Update(Header Entity);
        public Task<List<Header>> Get(QueryParameters queryParameters);
        public Task<List<Header>> GetVouchers(QueryParameters queryParameters);
        public Task<Header> GetSaleOrderDetail(QueryParameters queryParameters);
        public Task<Header?> GetDetail(GetDetailParameters queryParameters);
        public Task<dynamic?> GetItemSaleDetailForCRV(GetSaleDetailParameters queryParameters);

        public Task<List<Header>> GetItemSale(QueryParameters queryParameters);
        public Task<List<Header>> GetVoucherByInvoiceId(VoucherQueryParameters queryParameters);
        public Task<Header> GetSaleReturnDetailsByINV(QueryParameters queryParameters);
        public Task<Header?> GetItemSaleDetail(GetSaleDetailParameters queryParameters);
        public Task<Header?> GetItemSaleDetailOptimized(GetSaleDetailParameters queryParameters);
        public Task<Header?> GetItemPurchaseDetailOptimized(GetSaleDetailParameters queryParameters);
        public Task<Header?> GetItemGRNDetailOptimized(GetSaleDetailParameters queryParameters);
        public Task<Header?> GetTransactionByHeaderId(int id);
        public Task<List<Header>> GetItemMovement(QueryParameters queryParameters);
        public Task<List<Transaction>> GetItemMovementReceive(QueryParameters queryParameters);
        public Task<int> ItemMovementReceiveAcknowledge(int receivingEntryId, UserSessionVM userSession);
        public Task<Header> GetItemMovementReceiveById(ItemMovementReceiveQueryParameters queryParameters);
        public Task<Header?> GetRequiredTransaction(string transactionNumber, string branchCode, string transactionYear, string type);
        public Task<int> UpdateHeaderFieldsForCashSale(int headerId, SaleTypeHeaderVM onlineSaleHeader);
        public Task CheckChartOfAccountExist(IEnumerable<string?>? ChartOfAccount, string BranchCode);
        public Task ValidateOnlinePaymentEntries(List<SaleTypeDetailsVM>? onlinePaymentEntries);
        public Task<List<TransactionPostingVM>> GetDocumentPostingData(DateTime From, DateTime To, string Type, string Search, string BranchCode, string Nature);
        public Task<int> UpdateDocumentPostingData(List<TransactionPostingVM> transactions);



        public Task<int> InsertOrUpdate(Header header);




        public Task<dynamic> GetPaymentReceiveStatus(DateTime From, DateTime To, string PaymentNature, string Type, string Search, string BranchCode);
        public Task<bool> HeadOffice_PaymentReceiveDuplicateChecker(string FromTransactionNumber, string BranchCode1, string? FinancialYear);

        public Task<Header> GetGRNDetailsByPO(string PurchaseOrderNumber, string FinancialYear);
        public Task<Header> GetPurchaseDetailsByPO(string PurchaseOrderNumber, string FinancialYear);
        public Task<Header> GetPurchaseDetailsByGRN(string GRNNumber, string FinancialYear);
        public Task<Header> GetPurchaseReturnDetailsByPUR(QueryParameters queryParameters);

        public Task<dynamic> GetPurchaseOrderStatus(GetDetailParameters queryParameters);
        public Task<dynamic> GetPurchaseOrderToGRNStatus(GetDetailParameters queryParameters);
        public Task<dynamic> GetGRNToPurchaseStatus(GetDetailParameters queryParameters);


        public Task<dynamic> GetItemReceiveAuto_Branch(string Type, string Search, string BranchCode1, string? FinancialYear);
        public Task<bool> Branch_ItemReceiveDuplicateChecker(string IssueNumber, string BranchCode1);

        public Task<dynamic> GetItemReceiveAuto_HeadOffice(string Type, string Search, string StoreCode, string? FinancialYear);
        public Task<bool> HeadOffice_ItemReceiveDuplicateChecker(string IssueNumber, string BranchCode1);
        public Task<bool> HeadOffice_SaleReturnStatus_ItemReceiveDuplicateChecker(string FromTransactionNumber, string BranchCode1, string StoreCode);

        public Task<dynamic> GetItemSaleStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear);
        public Task<bool> HeadOffice_ItemIssueDuplicateChecker(string IssueNumber, string OrderNumber, string BranchCode1, string StoreCode);
        public Task<List<IssuedLineVM>> GetIssuedQuantitiesAgainstSale(string TransactionNumber, string BranchCode, string TransactionYear);
        public Task<dynamic> GetItemSaleReturnStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear);

        public Task<List<FBR_SaleReportVM>> FBRSaleReportHeader(DateTime From, DateTime To, string Type, string Status, string BranchCode);
        public Task<dynamic> FBRSaleReportDetail(int TransactionId);
        public Task<string> SendInvoiceAgainToFBR(int TransactionId, UserSessionVM userSession);

        public Task SendAllFailedInvoicesAgainToFBR();

        public Task<dynamic> GetInvoicePaymentReport(InvoicePaymentQueryVM queryParameters);

        public Task<(bool Exists, string? HeaderStoreCode, List<GodownSourceLine> Lines)> GetGodownSourceLines(string SourceType, string Number, string BranchCode, string FinancialYear);
        /// <summary>Makes saves against the same source document take turns (dispose to release). Empty key = no lock.</summary>
        public Task<IAsyncDisposable> LockGodownDocument(string? Key);

        public Task<bool> IsIncentiveJVAlreadyAdded(int month, int year, string companyCode);
        public Task<List<ReceivedIncentiveLineVM>> GetReceivedIncentiveLinesOfJV(int HeaderId);
        public Task<Header?> GetIncentiveJV(int month, int year, string companyCode);
        public Task<Header?> GetIncentiveJVById(int headerId);
        public Task<List<IncentiveReceivingHeaderJVVM>> GetIncentiveJVs(string companyCode, string status);
        public Task<dynamic> GetIncentiveReceivingJVDetails(int JVEntryId);
        public Task<List<BlockingIncentiveReceivingJVVM>> GetIncentiveReceivingJVsAgainstBookingJV(int HeaderId);
        public Task<int> SaveAsDraftIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header);

        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CompanyWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode);
        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveCategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode);
        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveTypeWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired);
        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired);
    }
}
