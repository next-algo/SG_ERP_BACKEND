using ERP.Common;
using ERP.Common.ViewModel.Header;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IHeaderService
    {
        public Task<double> GetAccountBalance(string BranchCode, string AccountCode, string FinancialYear);
        public Task<bool?> UpdateSerialNumberInTransactions(List<Transaction> Transactions, string TransactionNumber, string BranchCode, string TransactionYear, string Type, string UserName);

        public Task<HeaderVM> Insert(HeaderVM Entity);
        public Task<List<HeaderVM>> Get(QueryParameters queryParameters);
        public Task<HeaderVM> Update(HeaderVM Entity);

        public Task<List<VoucherHeaderVM>> GetVoucher(QueryParameters queryParameters);
        public Task<VoucherHeaderVM?> InsertVoucher(VoucherHeaderVM Entity);
        public Task<VoucherHeaderVM?> UpdateVoucher(VoucherHeaderVM Entity);
        public Task<List<VoucherHeaderVM>> InsertAutomatedJVForEmployeeAllCommission(CommissionAutoJVVM header);
        public Task<List<VoucherHeaderVM>> InsertAutomatedJVForEmployeeAllCommission_BranchWise(CommissionAutoJVVM header);
        public Task<HeaderVM?> HOPaymentInsert(HOPaymentVM Entity, UserSessionVM UserSession);
        public Task<dynamic> GetPaymentReceiveStatus(DateTime From, DateTime To, string PaymentNature, string Type, string Search, string BranchCode);
        public Task<dynamic?> GetItemSaleDetailForCRV(GetSaleDetailParameters queryParameters);
        public Task<List<VoucherHeaderVM>?> InsertAutomatedReceiveVoucher(CRVWithPaymentModeVM Entity);


        public Task<List<ItemMovementHeaderVM>> GetItemMovement(QueryParameters queryParameters);
        public Task<List<ItemMovementItemWiseVM>> GetItemMovementReceive(QueryParameters queryParameters);
        public Task<ItemMovementHeaderVM> GetItemMovementReceiveById(ItemMovementReceiveQueryParameters queryParameters);
        public Task<int> ItemMovementReceiveAcknowledge(int receivingEntryId, UserSessionVM userSession);
        public Task<ItemMovementHeaderVM?> InsertItemMovement(ItemMovementHeaderVM Entity);
        public Task<ItemMovementHeaderVM?> UpdateItemMovement(ItemMovementHeaderVM Entity);

        #region Purchase Order Section
        public Task<PurchaseOrderHeaderVM?> InsertPurchaseOrder(PurchaseOrderHeaderVM Entity);
        public Task<PurchaseOrderHeaderVM?> UpdatePurchaseOrder(PurchaseOrderHeaderVM Entity);
        public Task<List<PurchaseOrderHeaderVM>> GetPurchaseOrder(QueryParameters queryParameters);
        public Task<dynamic> GetPurchaseOrderStatus(GetDetailParameters queryParameters);
        public Task<dynamic> GetPurchaseOrderToGRNStatus(GetDetailParameters queryParameters);
        #endregion

        #region Sale Order Section
        public Task<SaleOrderHeaderVM?> InsertSaleOrder(SaleOrderHeaderVM Entity);
        public Task<SaleOrderHeaderVM?> UpdateSaleOrder(SaleOrderHeaderVM Entity);
        public Task<List<SaleOrderHeaderVM>> GetSaleOrder(QueryParameters queryParameters);
        public Task<SaleOrderHeaderVM> GetSaleOrderDetail(QueryParameters queryParameters);
        #endregion

        #region Sale Order - MULTI PAYMENT METHODS
        public Task<SaleOrderMPMVM?> InsertSaleOrder_MPM(SaleOrderHeaderMPMVM Entity);
        public Task<SaleOrderMPMVM?> UpdateSaleOrder_MPM(SaleOrderHeaderMPMVM Entity);
        public Task<List<SaleOrderHeaderMPMVM>> GetSaleOrder_MPM(QueryParameters queryParameters);
        public Task<SaleOrderHeaderMPMVM> GetSaleOrderHeaderDetail_MPM(GetDetailParameters queryParameters);
        #endregion

        #region Branch Purchase Section
        public Task<BranchPurchaseHeaderVM?> InsertBranchPurchase(BranchPurchaseHeaderVM Entity);
        public Task<BranchPurchaseHeaderVM?> UpdateBranchPurchase(BranchPurchaseHeaderVM Entity);
        public Task<List<BranchPurchaseHeaderVM>> GetBranchPurchase(QueryParameters queryParameters);
        #endregion

        #region HeadOffice Good Receive Note Section
        public Task<HeadOfficeGoodsReceiveNoteHeaderVM?> InsertHeadOfficeGRN(HeadOfficeGoodsReceiveNoteHeaderVM Entity);
        public Task<HeadOfficeGoodsReceiveNoteHeaderVM?> UpdateHeadOfficeGRN(HeadOfficeGoodsReceiveNoteHeaderVM Entity);
        public Task<List<HeadOfficeGoodsReceiveNoteHeaderVM>> GetHeadOfficeGRN(QueryParameters queryParameters);
        public Task<HeadOfficeGoodsReceiveNoteHeaderVM> GetGRNDetailsByPO(string PurchaseOrderNumber, string FinancialYear);
        public Task<HeadOfficeGoodsReceiveNoteHeaderVM> GetItemGRNDetail(GetSaleDetailParameters queryParameters);
        public Task<dynamic> GetGRNToPurchaseStatus(GetDetailParameters queryParameters);
        #endregion

        #region HeadOffice Purchase Section
        public Task<HeadOfficePurchaseHeaderVM?> InsertHeadOfficePurchase(HeadOfficePurchaseHeaderVM Entity);
        public Task<HeadOfficePurchaseHeaderVM?> UpdateHeadOfficePurchase(HeadOfficePurchaseHeaderVM Entity);
        public Task<List<HeadOfficePurchaseHeaderVM>> GetHeadOfficePurchase(QueryParameters queryParameters);
        public Task<HeadOfficePurchaseHeaderVM> GetPurchaseDetailsByGRN(string GRNNumber, string FinancialYear);
        public Task<HeadOfficePurchaseHeaderVM> GetPurchaseDetailsByPO(string PurchaseOrderNumber, string FinancialYear);
        public Task<HeadOfficePurchaseHeaderVM> GetItemPurchaseDetail(GetSaleDetailParameters queryParameters);
        #endregion

        #region HeadOffice Purchase Return Section
        public Task<HeadOfficePurchaseReturnHeaderVM?> InsertHeadOfficePurchaseReturn(HeadOfficePurchaseReturnHeaderVM Entity);
        public Task<HeadOfficePurchaseReturnHeaderVM?> UpdateHeadOfficePurchaseReturn(HeadOfficePurchaseReturnHeaderVM Entity);
        public Task<List<HeadOfficePurchaseReturnHeaderVM>> GetHeadOfficePurchaseReturn(QueryParameters queryParameters);
        public Task<HeadOfficePurchaseReturnHeaderVM?> GetHeadOfficePurchaseReturnDetail(GetDetailParameters queryParameters);
        public Task<HeadOfficePurchaseReturnHeaderVM> GetPurchaseReturnDetailsByPUR(QueryParameters queryParameters);
        #endregion

        #region BRANCH ITEM ISSUE METHODS
        public Task<BranchItemIssueHeaderVM?> InsertBranchItemIssue(BranchItemIssueHeaderVM Entity);
        public Task<BranchItemIssueHeaderVM?> UpdateBranchItemIssue(BranchItemIssueHeaderVM Entity);
        public Task<List<BranchItemIssueHeaderVM>> GetBranchItemIssue(QueryParameters queryParameters);
        #endregion

        #region HEADOFFICE ITEM ISSUE METHODS
        public Task<HeadOfficeItemIssueHeaderVM?> InsertHeadOfficeItemIssue(HeadOfficeItemIssueHeaderVM Entity);
        public Task<HeadOfficeItemIssueHeaderVM?> UpdateHeadOfficeItemIssue(HeadOfficeItemIssueHeaderVM Entity);
        public Task<List<HeadOfficeItemIssueHeaderVM>> GetHeadOfficeItemIssue(QueryParameters queryParameters);
        public Task<dynamic> GetItemSaleStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear);
        #endregion

        #region HEADOFFICE ITEM RECEIVE METHODS
        public Task<HeadOfficeItemReceiveHeaderVM?> InsertHeadOfficeItemReceive(HeadOfficeItemReceiveHeaderVM Entity);
        public Task EnsureHeadOfficeReceiveSourceUnchanged(HeadOfficeItemReceiveHeaderVM Entity);
        public Task EnsureHeadOfficeReceiveNotDuplicate(HeadOfficeItemReceiveHeaderVM Entity);
        public Task<IAsyncDisposable> LockHeadOfficeReceive(HeadOfficeItemReceiveHeaderVM Entity);
        public Task<HeadOfficeItemReceiveHeaderVM?> UpdateHeadOfficeItemReceive(HeadOfficeItemReceiveHeaderVM Entity);
        public Task<List<HeadOfficeItemReceiveHeaderVM>> GetHeadOfficeItemReceive(QueryParameters queryParameters);
        public Task<dynamic> GetItemReceiveAuto_HeadOffice(string Type, string Search, string StoreCode, string? FinancialYear);
        public Task<dynamic> GetItemSaleReturnStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear);
        #endregion

        #region HEADOFFICE ITEM SALE METHODS
        public Task<HeadOfficeItemSaleHeaderVM?> InsertHeadOfficeItemSale(HeadOfficeItemSaleHeaderVM Entity);
        public Task<HeadOfficeItemSaleHeaderVM?> UpdateHeadOfficeItemSale(HeadOfficeItemSaleHeaderVM Entity);
        public Task<List<HeadOfficeItemSaleHeaderVM>> GetHeadOfficeItemSale(QueryParameters queryParameters);
        #endregion

        #region HEADOFFICE ITEM SALE RETURN METHODS
        public Task<HeadOfficeItemSaleReturnHeaderVM?> InsertHeadOfficeItemSaleReturn(HeadOfficeItemSaleReturnHeaderVM Entity);
        public Task<HeadOfficeItemSaleReturnHeaderVM?> UpdateHeadOfficeItemSaleReturn(HeadOfficeItemSaleReturnHeaderVM Entity);
        public Task<List<HeadOfficeItemSaleReturnHeaderVM>> GetHeadOfficeItemSaleReturn(QueryParameters queryParameters);
        #endregion

        #region BRANCH ITEM RECEIVE METHODS
        public Task<BranchItemReceiveHeaderVM?> InsertBranchItemReceive(BranchItemReceiveHeaderVM Entity);
        public Task<BranchItemReceiveHeaderVM?> UpdateBranchItemReceive(BranchItemReceiveHeaderVM Entity);
        public Task<List<BranchItemReceiveHeaderVM>> GetBranchItemReceive(QueryParameters queryParameters);
        public Task<dynamic> GetItemReceiveAuto_Branch(string Type, string Search, string BranchCode1, string? FinancialYear);
        #endregion

        #region BRANCH ITEM DEMAND METHODS
        public Task<BranchItemDemandHeaderVM?> InsertBranchItemDemand(BranchItemDemandHeaderVM Entity);
        public Task<BranchItemDemandHeaderVM?> UpdateBranchItemDemand(BranchItemDemandHeaderVM Entity);
        public Task<List<BranchItemDemandHeaderVM>> GetBranchItemDemand(QueryParameters queryParameters);
        #endregion

        #region BRANCH ITEM SALE METHODS
        public Task<BranchItemSaleHeaderVM?> InsertBranchItemSale(BranchItemSaleHeaderVM Entity);
        public Task<BranchItemSaleHeaderVM?> UpdateBranchItemSale(BranchItemSaleHeaderVM Entity);
        public Task<List<BranchItemSaleHeaderVM>> GetBranchItemSale(QueryParameters queryParameters);
        public Task<BranchItemSaleHeaderVM> GetItemSaleDetail(GetSaleDetailParameters queryParameters);

        #endregion

        #region BRANCH ITEM CASH SALE METHODS
        public Task<BranchItemCashSaleVM?> InsertBranchItemCashSale(BranchItemCashSaleHeaderVM Entity);
        public Task<BranchItemCashSaleVM?> UpdateBranchItemCashSale(BranchItemCashSaleHeaderVM Entity);
        public Task<List<BranchItemCashSaleHeaderVM>> GetBranchItemCashSale(QueryParameters queryParameters);
        public Task<BranchItemCashSaleHeaderVM> GetItemCashSaleDetail(GetSaleDetailParameters queryParameters);
        #endregion

        #region BRANCH ITEM SALE RETURN METHODS
        public Task<BranchItemSaleReturnHeaderVM?> InsertBranchItemSaleReturn(BranchItemSaleReturnHeaderVM Entity);
        public Task<BranchItemSaleReturnHeaderVM?> UpdateBranchItemSaleReturn(BranchItemSaleReturnHeaderVM Entity);
        public Task<List<BranchItemSaleReturnHeaderVM>> GetBranchItemSaleReturn(QueryParameters queryParameters);
        public Task<BranchItemSaleReturnHeaderVM?> GetBranchItemSaleReturnDetail(GetDetailParameters queryParameters);
        public Task<BranchItemSaleReturnHeaderVM> GetSaleReturnDetailsByINV(QueryParameters queryParameters);
        #endregion

        #region Salary Section
        public Task<SalaryVM?> InsertSalary(SalaryVM Entity);
        public Task<SalaryVM?> UpdateSalary(SalaryVM Entity);
        public Task<List<SalaryVM>> GetSalaries(QueryParameters queryParameters);
        #endregion

        #region Salary Welfare Section
        public Task<double?> GetHeadOfficeSale(string MonthName);
        public Task<SalaryWelfareVM?> InsertSalaryWelfare(SalaryWelfareVM Entity);
        public Task<SalaryWelfareVM?> UpdateSalaryWelfare(SalaryWelfareVM Entity);
        public Task<List<SalaryWelfareVM>> GetSalariesWelfare(QueryParameters queryParameters);

        #endregion

        #region Salary Extra Welfare Section
        public Task<SalaryExtraWelfareVM?> InsertSalaryExtraWelfare(SalaryExtraWelfareVM Entity);
        public Task<SalaryExtraWelfareVM?> UpdateSalaryExtraWelfare(SalaryExtraWelfareVM Entity);

        #endregion

        public Task<List<TransactionPostingVM>> GetDocumentPostingData(DateTime From, DateTime To, string Type, string Search, string BranchCode, string Nature);
        public Task<int> UpdateDocumentPostingData(List<TransactionPostingVM> transactions);

        public Task<int> InsertOrUpdate(HeaderDVM Entity);

        #region FINANCIAL YEAR CLOSING
        public Task<int> CloseFinancialYear(string FinancialYear);
        #endregion


    }
}
