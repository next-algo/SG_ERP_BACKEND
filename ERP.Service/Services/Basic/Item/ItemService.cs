using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepo _itemRepository;
        private readonly ITransactionRepo _transactionRepo;
        private readonly IMapper _mapper;

        public ItemService(IItemRepo itemRepository, IMapper mapper, ITransactionRepo transactionRepo)
        {
            _itemRepository = itemRepository;
            _mapper = mapper;
            _transactionRepo = transactionRepo;
        }

        #region CRUD OPERATIONS
        public async Task<IEnumerable<ItemFullVM>> GetAllItemDetail(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<ItemFullVM>>(await _itemRepository.GetAllItemDetail(queryParameters));
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _itemRepository.CheckCodeAvailability(code);
        }

        public async Task<ItemFullVM?> Insert(ItemFullVM entity)
        {
            var _Entity = _mapper.Map<Item>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<ItemFullVM>(await _itemRepository.Insert(_Entity));
        }

        public async Task<ItemFullVM?> Update(ItemFullVM entity)
        {
            var _Entity = _mapper.Map<Item>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<ItemFullVM>(await _itemRepository.Update(_Entity));
        }
        #endregion

        public async Task<int> SetBulkBranchVisibility(ItemBranchVisibilityQueryVM? QueryParameters)
        {
            return await _itemRepository.SetBulkBranchVisibility(QueryParameters);
        }
        public async Task<dynamic> GetItemsBySearch(string? Search)
        {
            return await _itemRepository.GetItemsBySearch(Search);
        }
        public async Task<Dictionary<string, Item>> GetItemsDictionary()
        {
            return await _itemRepository.GetItemsDictionary();
        }

        public async Task<Dictionary<string, Item>> GetRegularItemsDictionary()
        {
            return await _itemRepository.GetRegularItemsDictionary();
        }

        public async Task<Dictionary<string, Item>> GetLocalItemsDictionary()
        {
            return await _itemRepository.GetLocalItemsDictionary();
        }

        public async Task<Dictionary<string, Item>> GetItemsDictionary(string companyCode, string categoryCode, bool isRequiredActive, string itemType)
        {
            return await _itemRepository.GetItemsDictionary(companyCode, categoryCode, isRequiredActive, itemType);
        }

        public async Task<Dictionary<string, Item>> GetItemsDictionaryWithStock(List<string> requiredItems)
        {
            return await _itemRepository.GetItemsDictionaryWithStock(requiredItems);
        }

        public async Task<int> InsertOrUpdate(ItemDVM item)
        {
            var entity = _mapper.Map<Item>(item);

            if (item.ItemStatus == "A")
                entity.Status = (int)Status.Active;
            else
                entity.Status = (int)Status.NotActive;

            return await _itemRepository.InsertOrUpdate(entity);
        }
        public async Task<int> Count(QueryParameters parameters)
        {
            return await _itemRepository.Count(parameters);
        }
        public async Task<List<dynamic>> GetStockOfBranch_GD(QueryParameters parameters)
        {
            /*var _godownStock = _itemRepository.GetItemStockByGoDown(itemCode);
            var _branchStock = _itemRepository.GetItemStockByBranch(itemCode);
            await Task.WhenAll(_godownStock, _branchStock);
            var _result = new List<dynamic>
            {
                _godownStock,
                _branchStock,
            };
            return _result;*/
            return await _itemRepository.GetStockOfBranch_GD(parameters);
        }
        public async Task<List<dynamic>> GetStockOfGD(ItemFilterVM filter)
        {
            return await _itemRepository.GetStockOfGD(filter);
        }
        public async Task<List<dynamic>> GetList(QueryParameters parameters)
        {
            return await _itemRepository.GetAll(parameters);
        }

        public async Task<List<dynamic>> GetListWithStockWithBranchVisibility(QueryParameters queryParameters)
        {
            return await _itemRepository.GetAllWithBranchVisibility(queryParameters);
        }
        public async Task<List<dynamic>> GetItemList(QueryParameters queryParameters)
        {
            return await _itemRepository.GetItemList(queryParameters);
        }

        public async Task<List<dynamic>> GetItemListWithBranchVisibility(QueryParameters queryParameters)
        {
            return await _itemRepository.GetItemListWithBranchVisibility(queryParameters);
        }
        public async Task<List<dynamic>> GetLocalItemList(QueryParameters queryParameters)
        {
            return await _itemRepository.GetLocalItemList(queryParameters);
        }

        public async Task<dynamic?> GetItemByCodeAndType(string itemCode, string itemType, int? itemStatus)
        {
            return await _itemRepository.GetItemByCodeAndType(itemCode, itemType, itemStatus);
        }


        public async Task<List<dynamic>> GetItemList_ForCostingSheet(QueryParameters queryParameters)
        {
            return await _itemRepository.GetItemList_ForCostingSheet(queryParameters);
        }

        public async Task<List<CostingItemVM>> GetAll_ForCostingSheet(QueryParameters queryParameters)
        {
            var _result = await _itemRepository.GetAll_ForCostingSheet(queryParameters);

            var _averageRatesForHeadOfficeStock = await _transactionRepo.CalculateItemsAverageRates(_DateTime.Now(), _FinancialYear.GetCurrentFinancialYear(), _result.Select(x => x.ItemCode).ToList());

            foreach (var item in _result)
            {
                if (_averageRatesForHeadOfficeStock.ContainsKey(item.ItemCode))
                    item.AverageActualRate = _averageRatesForHeadOfficeStock[item.ItemCode].AverageActualRate;
            }

            return _result;
        }

        public async Task<dynamic?> GetItemByCode(string itemCode)
        {
            return await _itemRepository.GetItemByCode(itemCode);
        }

        public async Task<dynamic?> GetItemByCodeWithBranchVisibility(string itemCode, string branchCode)
        {
            return await _itemRepository.GetItemByCodeWithBranchVisibility(itemCode, branchCode);
        }

        public async Task<dynamic?> GetItemByCodeForCostSheet(string itemCode, string itemType)
        {
            return await _itemRepository.GetItemByCodeForCostSheet(itemCode, itemType);
        }
        public async Task<List<PriceChangeHistoryVM>> GetPriceChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            return _mapper.Map<List<PriceChangeHistoryVM>>(await _itemRepository.GetPriceChangeHistory(priceHistoryVM));
        }

        public async Task<List<PriceChangeHistoryVM>> GetTurnoverChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            return _mapper.Map<List<PriceChangeHistoryVM>>(await _itemRepository.GetTurnoverChangeHistory(priceHistoryVM));
        }

        public async Task<List<PriceChangeHistoryVM>> GetItemCommandHistory(PriceHistoryVM priceHistoryVM)
        {
            return _mapper.Map<List<PriceChangeHistoryVM>>(await _itemRepository.GetItemCommandHistory(priceHistoryVM));
        }

        public async Task<List<PriceChangeDetail>> GetTurnoverCommandHistory(PriceHistoryVM priceHistoryVM)
        {
            return await _itemRepository.GetTurnoverCommandHistory(priceHistoryVM);
        }

        public async Task<dynamic> GetFixCommissionChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            return await _itemRepository.GetFixCommissionChangeHistory(priceHistoryVM);
        }
        public async Task<dynamic> GetCashCommissionChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            return await _itemRepository.GetCashCommissionChangeHistory(priceHistoryVM);
        }
        public async Task<int> UpdateItems(List<ItemVM> items)
        {
            var _duplicates = items.GroupBy(x => x.ItemCode)
                .Select(x => new
                {
                    code = x.Key,
                    count = x.Count()
                })
                .Where(x => x.count > 1)
                .ToList();

            if (_duplicates.Count > 0)
            {
                throw new Exception($"This item exists more than onces in sheet: {string.Join(",", _duplicates.Select(x => x.code))}");
            }

            return await _itemRepository.UpdateItems(items);
        }
        public async Task<dynamic> GetAllItemStockOnShops(ItemFilterVM salesFilter)
        {
            return await _itemRepository.GetAllItemStockOnShops(salesFilter);
        }
        public async Task<dynamic> GetAllItemStockOnGD(ItemFilterVM salesFilter)
        {
            return await _itemRepository.GetAllItemStockOnGD(salesFilter);
        }
        public async Task<List<Dictionary<string, int>>> GetItemCounts(string? filter)
        {
            return await _itemRepository.GetItemCounts(filter);
        }

        public async Task<ItemInsightVM> GetItemInsight(string itemCode)
        {
            return await _itemRepository.GetItemInsight(itemCode);
        }

        public async Task<int> GetDormantItemCount()
        {
            return await _itemRepository.GetDormantItemCount();
        }

    }
}
