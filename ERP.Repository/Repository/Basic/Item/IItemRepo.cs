using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IItemRepo
    {
        #region CRUD
        public Task<IEnumerable<Item>> GetAllItemDetail(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<Item?> Insert(Item entity);
        public Task<Item?> Update(Item entity);
        #endregion

        public Task<int> SetBulkBranchVisibility(ItemBranchVisibilityQueryVM? QueryParameters);
        public Task<dynamic> GetItemsBySearch(string? Search);
        public Task<Dictionary<string, Item>> GetRegularItemsDictionary();
        public Task<Dictionary<string, Item>> GetLocalItemsDictionary();
        public Task<Dictionary<string, Item>> GetItemsDictionary();
        public Task<Dictionary<string, Item>> GetItemsDictionary(string companyCode, string categoryCode, bool isRequiredActive, string itemType);
        public Task<Dictionary<string, Item>> GetItemsDictionary(List<string?> requiredItems);
        public Task<Dictionary<string, Item>> GetItemsDictionaryWithStock(List<string> requiredItems);
        public Task StockChecking(Dictionary<string, ItemStockCheckingVM> itemList, string branchCode, DateTime transactionDate);
        public Task<int> InsertOrUpdate(Item item);
        public Task<double> CalculateItemOpeningBalanceOfBranch(DateTime To, string BranchCode, string StoreCode, string ItemCode, string FinancialYear);
        public Task<List<dynamic>> GetAllWithBranchVisibility(QueryParameters queryParameters);
        public Task<List<dynamic>> GetAll(QueryParameters queryParameters);
        public Task<List<dynamic>> GetItemList(QueryParameters queryParameters);
        public Task<List<dynamic>> GetItemListWithBranchVisibility(QueryParameters queryParameters);
        public Task<List<dynamic>> GetLocalItemList(QueryParameters queryParameters);
        public Task<List<dynamic>> GetItemList_ForCostingSheet(QueryParameters queryParameters);
        public Task<List<CostingItemVM>> GetAll_ForCostingSheet(QueryParameters queryParameters);
        public Task<dynamic?> GetItemByCode(string itemCode);
        public Task<dynamic?> GetItemByCodeWithBranchVisibility(string itemCode, string branchCode);
        public Task<dynamic?> GetItemByCodeAndType(string itemCode, string itemType, int? itemStatus);
        public Task<dynamic?> GetItemByCodeForCostSheet(string itemCode, string itemType);
        public Task<int> UpdateItems(List<ItemVM> items);
        public Task<int> Count(QueryParameters queryParameters);

        public Task<List<PriceChangeDetail>> GetTurnoverChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<PriceChangeDetail>> GetPriceChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<PriceChangeDetail>> GetItemCommandHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<PriceChangeDetail>> GetTurnoverCommandHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<dynamic>> GetFixCommissionChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<dynamic>> GetCashCommissionChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<dynamic>> GetStockOfGD(ItemFilterVM filter);
        public Task<List<dynamic>> GetStockOfBranch_GD(QueryParameters parameters);
        public Task<List<ItemStatusVM>> ItemStatus(ItemFilterVM salesFilter);
        public Task<List<dynamic>> SlowMovingItems(ItemFilterVM filter);
        public Task<List<NoActivityItemReportVM>> NoActivityItemReport_BranchWiseSummary(ItemFilterVM filter);
        public Task<List<NoActivityItemReportVM>> NoActivityItemReport_CategoryWiseSummary(ItemFilterVM filter);
        public Task<List<NoActivityItemReportVM>> NoActivityItemReport_CompanyWiseSummary(ItemFilterVM filter);
        public Task<List<ItemStockVM>> ItemStock(ItemFilterVM salesFilter);
        public Task<List<ItemStockVM>> ItemStock_SerialNumberWise(ItemFilterVM filter);
        public Task<List<ItemStockVM>> ItemStock_SerialNumberWise_OpeningStock(ItemFilterVM filter);
        public Task<List<BranchWiseStockVM>> BranchWiseItemStock(ItemFilterVM filter);
        public Task<dynamic> GetAllItemStockOnShops(ItemFilterVM salesFilter);
        public Task<dynamic> GetAllItemStockOnGD(ItemFilterVM salesFilter);
        public Task<dynamic> SaleComparison(SaleComparisonVM salesFilter);

        public Task<List<dynamic>> ItemReOrderLevelReport_HO(ItemFilterVM salesFilter);
        public Task<List<dynamic>> ItemMinimumLevelReport_HO(ItemFilterVM salesFilter);

        public Task<Transaction> GetOpeningBalanceEntryOfItem(string BranchCode, string ItemCode, string FinancialYear);


        public Task<List<Transaction>> GetHeadOfficeStockItemAndGDWise(ItemFilterVM salesFilter);

        public Task<List<StockVSPayableAverageVM>> StockVSPayableReport_DayWiseCalculation(ItemFilterVM filter);
        public Task<List<Dictionary<string, int>>> GetItemCounts(string? filter);
        public Task<ItemInsightVM> GetItemInsight(string itemCode);
        public Task<int> GetDormantItemCount();
    }
}
