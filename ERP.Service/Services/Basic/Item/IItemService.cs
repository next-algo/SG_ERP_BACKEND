using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IItemService
    {
        #region CRUD OPERATIONS
        public Task<IEnumerable<ItemFullVM>> GetAllItemDetail(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<ItemFullVM?> Insert(ItemFullVM entity);
        public Task<ItemFullVM?> Update(ItemFullVM entity);
        #endregion

        public Task<int> SetBulkBranchVisibility(ItemBranchVisibilityQueryVM? QueryParameters);
        public Task<dynamic> GetItemsBySearch(string? Search);
        public Task<Dictionary<string, Item>> GetLocalItemsDictionary();
        public Task<Dictionary<string, Item>> GetRegularItemsDictionary();
        public Task<Dictionary<string, Item>> GetItemsDictionary();
        public Task<Dictionary<string, Item>> GetItemsDictionary(string companyCode, string categoryCode, bool isRequiredActive, string itemType);
        public Task<Dictionary<string, Item>> GetItemsDictionaryWithStock(List<string> requiredItems);
        public Task<int> InsertOrUpdate(ItemDVM item);
        public Task<List<dynamic>> GetList(QueryParameters parameters);
        public Task<List<dynamic>> GetListWithStockWithBranchVisibility(QueryParameters queryParameters);
        public Task<dynamic?> GetItemByCode(string itemCode);
        public Task<dynamic?> GetItemByCodeWithBranchVisibility(string itemCode, string branchCode);
        public Task<dynamic?> GetItemByCodeAndType(string itemCode, string itemType, int? itemStatus);
        public Task<dynamic?> GetItemByCodeForCostSheet(string itemCode, string itemType);
        public Task<List<dynamic>> GetItemList(QueryParameters queryParameters);
        public Task<List<dynamic>> GetItemListWithBranchVisibility(QueryParameters queryParameters);
        public Task<List<dynamic>> GetLocalItemList(QueryParameters queryParameters);
        public Task<List<dynamic>> GetItemList_ForCostingSheet(QueryParameters queryParameters);
        public Task<List<CostingItemVM>> GetAll_ForCostingSheet(QueryParameters queryParameters);
        public Task<int> Count(QueryParameters parameters);
        public Task<int> UpdateItems(List<ItemVM> items);
        public Task<List<PriceChangeHistoryVM>> GetTurnoverChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<PriceChangeHistoryVM>> GetPriceChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<PriceChangeHistoryVM>> GetItemCommandHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<PriceChangeDetail>> GetTurnoverCommandHistory(PriceHistoryVM priceHistoryVM);
        public Task<dynamic> GetFixCommissionChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<dynamic> GetCashCommissionChangeHistory(PriceHistoryVM priceHistoryVM);
        public Task<List<dynamic>> GetStockOfBranch_GD(QueryParameters parameters);
        public Task<List<dynamic>> GetStockOfGD(ItemFilterVM filter);
        public Task<dynamic> GetAllItemStockOnShops(ItemFilterVM salesFilter);
        public Task<dynamic> GetAllItemStockOnGD(ItemFilterVM salesFilter);
        public Task<List<Dictionary<string, int>>> GetItemCounts(string? filter);
        public Task<ItemInsightVM> GetItemInsight(string itemCode);
        public Task<int> GetDormantItemCount();
    }
}
