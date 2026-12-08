using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using System.Text.Json;
using System.Transactions;

namespace ERP.Repository.Repository
{
    public class PriceChangeRepo : IPriceChangeRepo
    {
        private DbContext _dbContext;
        private readonly IMapper _mapper;

        public PriceChangeRepo(DbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }


        #region GET PRICE LIST ACCORDING TO RATE & DATE
        public async Task<PriceChangeDetail?> GetItemPriceListByItemCode(string ItemCode, double? SMRate, DateTime TransactionDate)
        {
            var _result = await _dbContext.PriceChangeDetails
                                   .Where(x => x.ItemCode == ItemCode &&
                                               x.SalemanRate == SMRate &&
                                               x.CreationDate <= TransactionDate)

                                   .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                                               x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                                               x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                                               x.PriceChangeHeader.SheetType == null)

                                   .Where(x => x.PriceChangeHeader.CostSheetType == CostSheetType.POLICY ||
                                               x.PriceChangeHeader.CostSheetType == null)

                                   .OrderByDescending(x => x.CreationDate)
                                   .FirstOrDefaultAsync();
            if (_result == null)
                throw new Exception($"Price Change History Not Found of Item {ItemCode} where SM is {SMRate}!");

            return _result;
        }
        public async Task<PriceChangeDetail?> GetItemPriceListByItemCode_ForMRP(string ItemCode, double? MRPRate, DateTime TransactionDate)
        {
            var _result = await _dbContext.PriceChangeDetails
                                   .Where(x => x.ItemCode == ItemCode &&
                                               x.RetailRate == MRPRate &&
                                               x.CreationDate <= TransactionDate)

                                   .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                                               x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                                               x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                                               x.PriceChangeHeader.SheetType == null)

                                   .Where(x => x.PriceChangeHeader.CostSheetType == CostSheetType.POLICY ||
                                               x.PriceChangeHeader.CostSheetType == null)

                                   .OrderByDescending(x => x.CreationDate)
                                   .FirstOrDefaultAsync();
            if (_result == null)
                throw new Exception($"Price Change History Not Found of Item {ItemCode} where MRP is {MRPRate}!");

            return _result;
        }
        #endregion

        public async Task<List<PriceChangeHeader>> GetLocalPrice_CostSheet(QueryParameters queryParameters)
        {

            IQueryable<PriceChangeHeader> _allData = _dbContext.PriceChangeHeaders
                                             .Where(x => x.Status != (int)Status.Deleted)
                                             .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                             .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted).OrderBy(x => x.Id))
                                             .WhereIf(string.IsNullOrEmpty(queryParameters.ReportType), x => x.Type == null)
                                             .WhereIf(!string.IsNullOrEmpty(queryParameters.ReportType), x => x.Type == queryParameters.ReportType && x.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET)
                                             .IgnoreQueryFilters();

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allData = _allData.Where(x =>
               x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
               x.Description.ToUpper().Contains(queryParameters.Search.ToUpper()));
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            return await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<PriceChangeHeader>> GetTurnoverSheet_CostSheet(QueryParameters queryParameters)
        {

            IQueryable<PriceChangeHeader> _allData = _dbContext.PriceChangeHeaders
                                             .Where(x => x.Status != (int)Status.Deleted)
                                             .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                             .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted).OrderBy(x => x.Id))
                                             .WhereIf(string.IsNullOrEmpty(queryParameters.ReportType), x => x.Type == null)
                                             .WhereIf(!string.IsNullOrEmpty(queryParameters.ReportType), x => x.Type == queryParameters.ReportType && x.SheetType == PriceListSheetType.TURNOVER_SHEET)
                                             .IgnoreQueryFilters();

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allData = _allData.Where(x =>
               x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
               x.Description.ToUpper().Contains(queryParameters.Search.ToUpper()));
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            return await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<PriceChangeHeader>> Get(QueryParameters queryParameters)
        {

            IQueryable<PriceChangeHeader> _allData = _dbContext.PriceChangeHeaders
                                             .Where(x => x.Status != (int)Status.Deleted)
                                             .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                             .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted).OrderBy(x => x.Id))
                                             .WhereIf(string.IsNullOrEmpty(queryParameters.ReportType), x => x.Type == null)
                                             //.WhereIf(!string.IsNullOrEmpty(queryParameters.ReportType), x => x.Type == queryParameters.ReportType && x.SheetType != PriceListSheetType.LOCAL_COST_PRICE_SHEET)
                                             .WhereIf(!string.IsNullOrEmpty(queryParameters.ReportType), x => x.Type == queryParameters.ReportType && queryParameters.TypeCode.ToUpper().Contains(x.SheetType.ToUpper()))
                                             .IgnoreQueryFilters();

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allData = _allData.Where(x =>
               x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
               x.Description.ToUpper().Contains(queryParameters.Search.ToUpper()));
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            return await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }

        /// <summary>
        /// Applies every queued sheet whose "Updated On" time has passed, exactly as the Apply button would
        /// (same per-sheet-type logic via ApplySheet). Each sheet runs in its own transaction so one failing
        /// sheet does not stop the others; failures are reported together so the Hangfire run shows Failed.
        /// </summary>
        public async Task<int> UpdatePriceJob()
        {
            // Pakistan wall-clock, not UtcNow: these screens save "Updated On" with the +05:00 offset, and with
            // Npgsql legacy timestamps a UtcNow parameter is read as local time, so UtcNow made sheets apply 5 hours late.
            var _now = _DateTime.Now();
            var _queuedIds = await _dbContext.PriceChangeHeaders
                                             .IgnoreQueryFilters()
                                             .Where(x => x.Status == (int)Status.InQueue && x.UpdatePricesOn <= _now)
                                             // Turnover policy sheets have their own job (UpdateTurnOverPendingSheetJob)
                                             .Where(x => !(x.SheetType == PriceListSheetType.TURNOVER_SHEET && x.CostSheetType == CostSheetType.POLICY))
                                             .OrderBy(x => x.UpdatePricesOn)
                                             .ThenBy(x => x.Id)
                                             .Select(x => x.Id)
                                             .ToListAsync();

            var _appliedCount = 0;
            var _failedSheets = new List<string>();

            foreach (var _headerId in _queuedIds)
            {
                using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
                PriceChangeHeader? header = null;
                try
                {
                    header = await _dbContext.PriceChangeHeaders
                                             .IgnoreQueryFilters()
                                             .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted))
                                             .FirstAsync(x => x.Id == _headerId);

                    // Stamp before applying: from now on this is the newest sheet (commission sheets compare
                    // this date with the item's last commission date). Active even when no item value changes,
                    // otherwise the sheet would stay in the queue and run again every hour.
                    var _appliedOn = DateTime.UtcNow;
                    header.Status = (int)Status.Active;
                    header.UpdatePricesOn = null;
                    header.CreationDate = _appliedOn;
                    foreach (var item in header.PriceChangeDetails)
                    {
                        item.CreationDate = _appliedOn;
                        item.Status = (int)Status.Active;
                    }
                    await _dbContext.SaveChangesAsync();

                    await ApplySheet(header, header.PriceChangeDetails.ToList(), header.ModifiedBy ?? header.CreatedBy);

                    scope.Complete();
                    _appliedCount++;
                }
                catch (Exception ex)
                {
                    // Rolled back by the scope; drop the half-applied entities so they are not saved with the next sheet
                    _dbContext.ChangeTracker.Clear();
                    _failedSheets.Add($"{header?.SheetType}-{header?.TransactionNumber ?? _headerId.ToString()}: {ex.Message}");
                }
            }

            if (_failedSheets.Count > 0)
                throw new Exception($"{_failedSheets.Count} queued sheet(s) could not be applied ({_appliedCount} applied). " + string.Join(" | ", _failedSheets));

            return _appliedCount;
        }

        /// <summary>
        /// Writes an active sheet onto the item master (and, for command sheets, onto the transactions in its
        /// date range). Shared by Apply on save (InsertCostSheet) and the queue job so both always do the same.
        /// </summary>
        private async Task ApplySheet(PriceChangeHeader Entity, List<PriceChangeDetail> newPrices, string? modifiedBy)
        {
            if (Entity.SheetType == PriceListSheetType.COST_SHEET && Entity.CostSheetType == CostSheetType.POLICY)
            {
                //Update All Prices According to PriceChangeDetails
                await UpdateCostColumnsInItems(Entity.PriceChangeDetails);
            }

            if (Entity.SheetType == PriceListSheetType.COST_SHEET && Entity.CostSheetType == CostSheetType.COMMAND)
            {
                await UpdateAllPreviousCostSheetAccordingToUpdatedCostSheet(newPrices, newPrices, Entity.ApplicableFrom, Entity.ApplicableTo, modifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);

                await UpdateAllTransactionsAccordingToApplicableDate_ForCostSheet(newPrices, newPrices, Entity.ApplicableFrom.Value.ToDateTime(TimeOnly.MinValue), Entity.ApplicableTo?.ToDateTime(TimeOnly.MaxValue), modifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);

                await UpdateAllPurchaseTransactionsAccordingToUpdatedCostSheet(newPrices, newPrices, Entity.ApplicableFrom.Value.ToDateTime(TimeOnly.MinValue), Entity.ApplicableTo.Value.ToDateTime(TimeOnly.MaxValue), Entity.ApplicableDateField, modifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
            }

            if (Entity.SheetType == PriceListSheetType.PRICE_SHEET)
            {
                //Update According to PriceChangeDetails
                await UpdatePricesInItems(Entity.PriceChangeDetails);
            }

            if (Entity.SheetType == PriceListSheetType.COMMISSION_SHEET)
            {
                //Update According to PriceChangeDetails
                await UpdateCommissionInItems(Entity.PriceChangeDetails);
            }

            if (Entity.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET)
            {
                //Update According to PriceChangeDetails
                await UpdateLocalCost_PriceList(Entity.PriceChangeDetails);
            }

            if (Entity.SheetType == PriceListSheetType.TURNOVER_SHEET && Entity.CostSheetType == CostSheetType.POLICY)
            {
                //Update According to PriceChangeDetails
                await UpdateTurnover_PriceList(Entity.PriceChangeDetails);
            }

            if (Entity.SheetType == PriceListSheetType.TURNOVER_SHEET && Entity.CostSheetType == CostSheetType.COMMAND)
            {
                await UpdateAllPreviousTurnoverSheetAccordingToUpdatedTurnoverSheet(newPrices, newPrices, Entity.ApplicableFrom, Entity.ApplicableTo, modifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
                await UpdateAllSalesTransactionsAccordingToUpdatedTurnoverSheet(newPrices, newPrices, Entity.ApplicableFrom.Value.ToDateTime(TimeOnly.MinValue), Entity.ApplicableTo.Value.ToDateTime(TimeOnly.MaxValue), modifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
            }

            if (Entity.SheetType == PriceListSheetType.WEB_SHEET)
            {
                await UpdateWebRateList(Entity.PriceChangeDetails);
            }

            // Old "Price List Updation" screen (no sheet type)
            if (string.IsNullOrEmpty(Entity.SheetType))
            {
                await UpdatePriceList(Entity.PriceChangeDetails);
            }
        }
        public async Task<int> UpdateTurnOverPendingSheetJob()
        {
            var _allData = await _dbContext.PriceChangeHeaders
                                                     .IgnoreQueryFilters()
                                                     .Where(x => x.SheetType == PriceListSheetType.TURNOVER_SHEET && x.CostSheetType == CostSheetType.POLICY)
                                                     .Where(x => x.Status == (int)Status.InQueue && x.UpdatePricesOn <= DateTime.UtcNow)
                                                     .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted))
                                                     .ToListAsync();

            foreach (var header in _allData)
            {
                //Update All Prices According to PriceChangeDetails
                var _result = await UpdateTurnover_PriceList(header.PriceChangeDetails);

                if (_result > 0)
                {
                    header.Status = (int)Status.Active;
                    header.UpdatePricesOn = null;
                    header.CreationDate = DateTime.UtcNow;
                    foreach (var item in header.PriceChangeDetails)
                    {
                        item.CreationDate = DateTime.UtcNow;
                        item.Status = (int)Status.Active;
                    }
                }
            }

            return await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// Resolves the active Shopify stores and an Admin API access token for each of them.
        /// Shopify only issues short lived tokens, so a token is fetched per run rather than stored.
        /// </summary>
        private async Task<List<(ShopifyStoreDetail Store, string Token)>> GetActiveShopifyStores()
        {
            var _connectedStores = new List<(ShopifyStoreDetail, string)>();

            var globalVariable = await _dbContext.GlobalVariables
                                                 .AsNoTracking()
                                                 .FirstOrDefaultAsync(x => x.Key == SHOPIFY_STORE.SHOPIFY_STORE_DETAILS);

            if (string.IsNullOrWhiteSpace(globalVariable?.Value))
                return _connectedStores;

            var storeList = JsonSerializer.Deserialize<List<ShopifyStoreDetail>>(globalVariable.Value) ?? new();

            var activeStores = storeList
                                .Where(x =>
                                    !string.IsNullOrWhiteSpace(x.storeName) &&
                                    x.storeIntegrationStatus == Constants.YES)
                                .ToList();

            foreach (var store in activeStores)
            {
                var token = await _Extension.GetShopifyAccessToken(store.storeName!, store.storeClientId!, store.storeClientSecret!);

                //An older store entry may still be holding a permanent token instead of app credentials
                if (string.IsNullOrWhiteSpace(token))
                    token = store.storeAccessToken;

                if (string.IsNullOrWhiteSpace(token))
                    continue;

                _connectedStores.Add((store, token));
            }

            return _connectedStores;
        }

        /// <summary>
        /// Diagnostic: says, per configured store, whether the settings loaded and whether
        /// this server can actually reach Shopify. Never writes anything to the website.
        /// </summary>
        public async Task<List<string>> TestShopifyConnections()
        {
            var _report = new List<string>();

            var globalVariable = await _dbContext.GlobalVariables
                                                 .AsNoTracking()
                                                 .FirstOrDefaultAsync(x => x.Key == SHOPIFY_STORE.SHOPIFY_STORE_DETAILS);

            if (string.IsNullOrWhiteSpace(globalVariable?.Value))
            {
                _report.Add($"FAIL: global variable {SHOPIFY_STORE.SHOPIFY_STORE_DETAILS} is missing or empty");
                return _report;
            }

            List<ShopifyStoreDetail>? storeList;

            try
            {
                storeList = JsonSerializer.Deserialize<List<ShopifyStoreDetail>>(globalVariable.Value);
            }
            catch (Exception ex)
            {
                _report.Add($"FAIL: settings are not valid JSON - {ex.Message}");
                return _report;
            }

            if (storeList == null || !storeList.Any())
            {
                _report.Add("FAIL: settings hold no stores");
                return _report;
            }

            foreach (var store in storeList)
            {
                var prefix = $"[{store.storeName}] status={store.storeIntegrationStatus} clientId={(string.IsNullOrWhiteSpace(store.storeClientId) ? "MISSING" : "loaded")} secret={(string.IsNullOrWhiteSpace(store.storeClientSecret) ? "MISSING" : "loaded")}";

                if (store.storeIntegrationStatus != Constants.YES)
                {
                    _report.Add($"{prefix} -> SKIPPED, integration is not enabled");
                    continue;
                }

                var result = await _Extension.TestShopifyConnection(store.storeName!, store.storeClientId!, store.storeClientSecret!);

                _report.Add($"{prefix} -> {result}");
            }

            return _report;
        }

        public async Task<int> UpdatePriceListOnShopifyJob()
        {
            var _connectedStores = await GetActiveShopifyStores();

            if (!_connectedStores.Any())
                return 0;

            var _priceLists = await _dbContext.PriceChangeHeaders
                                        .Include(x => x.PriceChangeDetails)
                                        .Where(x => x.IsSyncOnShopifyStore == false && x.Type == PRICE_LIST_TYPE.WEBSITE_SHEET)
                                        .ToListAsync();

            foreach (var priceList in _priceLists)
            {
                var priceChangeDetails = priceList.PriceChangeDetails;

                //Skip this sheet only, the remaining sheets still have to be pushed
                if (priceChangeDetails == null || !priceChangeDetails.Any())
                    continue;

                // Convert to Dictionary for Fast Lookup
                var priceChangeDictionary = priceChangeDetails
                                            .Where(x => !string.IsNullOrWhiteSpace(x.ItemCode))
                                            .GroupBy(x => x.ItemCode)
                                            .ToDictionary(x => x.Key!, x => x.First());

                var itemCodes = priceChangeDictionary.Keys.ToList();

                // Load Required Items
                var itemList = await _dbContext.Items
                                               .Where(x => itemCodes.Contains(x.ItemCode))
                                               .ToListAsync();

                //The sheet is only marked as synced when every price it carries reached every store
                var isSheetFullySynced = true;

                foreach (var item in itemList)
                {
                    if (string.IsNullOrWhiteSpace(item.ItemCode))
                        continue;

                    if (!priceChangeDictionary.TryGetValue(item.ItemCode, out var requiredItem))
                        continue;

                    if ((requiredItem.WebRate ?? 0) <= 0)
                        continue;

                    item.ShopifyIds ??= new List<ShopifyProductIds>();

                    foreach (var (store, token) in _connectedStores)
                    {
                        // Find Existing Shopify ID
                        var requiredShopifyItemId = item.ShopifyIds
                                                        .FirstOrDefault(x =>
                                                            x.StoreName != null &&
                                                            x.StoreName.Equals(store.storeName, StringComparison.OrdinalIgnoreCase));

                        // Fetch From Shopify If Not Exists
                        if (requiredShopifyItemId == null)
                        {
                            requiredShopifyItemId = await _Extension.GetProductIdBySkuFromWebsite(
                                store.storeName!,
                                token,
                                item.ItemCode);

                            if (requiredShopifyItemId != null)
                            {
                                item.ShopifyIds.Add(requiredShopifyItemId);
                                _dbContext.Items.Update(item);
                            }
                        }

                        //The item code does not exist on this store, nothing can be pushed for it
                        if (requiredShopifyItemId == null)
                            continue;

                        // Update Price
                        var isPriceUpdated = await _Extension.UpdateProductPriceOnShopifyWebsite(
                            store.storeName!,
                            token,
                            requiredShopifyItemId,
                            requiredItem.WebRate ?? 0,
                            requiredItem.WebDiscountRate ?? 0);

                        //Shopify rejected it, the sheet has to stay pending so the next run retries
                        if (!isPriceUpdated)
                            isSheetFullySynced = false;
                    }
                }

                priceList.IsSyncOnShopifyStore = isSheetFullySynced;

                await _dbContext.SaveChangesAsync();
            }

            return 1;
        }

        /// <summary>
        /// Combined GoDown and Branch quantity for the given item codes, using the same
        /// rules every other stock screen applies: stock bearing stores only on the head office
        /// side, and pending transactions excluded on both sides.
        /// </summary>
        private async Task<Dictionary<string, double>> GetCombinedStock(List<string> ItemCodes)
        {
            var _financialYear = _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now());

            var _goDownStock = await _dbContext.Transactions
                .FromDate(_financialYear)
                .Where(x => x.CompanyCode == Constants.HEADOFFICE
                         && x.Store.Stock == true
                         && x.TransactionStatus != Common.TransactionStatus.PENDING
                         && ItemCodes.Contains(x.ItemCode))
                .GroupBy(x => x.ItemCode)
                .Select(x => new
                {
                    ItemCode = x.Key,
                    Stock = x.Sum(q => (q.Type == TransactionType.INV || q.Type == TransactionType.PRN || q.Type == TransactionType.ISS) ? -q.Quantity : q.Quantity),
                })
                .AsNoTracking()
                .ToListAsync();

            var _branchStock = await _dbContext.Transactions
                .FromDate(_financialYear)
                .Where(x => x.CompanyCode != Constants.HEADOFFICE
                         && x.TransactionStatus != Common.TransactionStatus.PENDING
                         && ItemCodes.Contains(x.ItemCode))
                .GroupBy(x => x.ItemCode)
                .Select(x => new
                {
                    ItemCode = x.Key,
                    Stock = x.Sum(q => (q.Type == TransactionType.INV || q.Type == TransactionType.PRN || q.Type == TransactionType.ISS) ? -q.Quantity : q.Quantity),
                })
                .AsNoTracking()
                .ToListAsync();

            var _combinedStock = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            foreach (var row in _goDownStock.Concat(_branchStock))
            {
                if (string.IsNullOrWhiteSpace(row.ItemCode))
                    continue;

                _combinedStock.TryGetValue(row.ItemCode, out var running);

                _combinedStock[row.ItemCode] = running + row.Stock;
            }

            return _combinedStock;
        }

        private async Task<int> GetShopifyStockThreshold()
        {
            var globalVariable = await _dbContext.GlobalVariables
                                                 .AsNoTracking()
                                                 .FirstOrDefaultAsync(x => x.Key == SHOPIFY_STORE.SHOPIFY_STOCK_THRESHOLD);

            if (int.TryParse(globalVariable?.Value, out var threshold) && threshold > 0)
                return threshold;

            return SHOPIFY_STORE.DEFAULT_STOCK_THRESHOLD;
        }

        /// <summary>
        /// Shows an item In Stock or Out Of Stock on the website from the combined GoDown and
        /// Branch quantity. The real quantity is never published: an available item is left
        /// untracked so Shopify always sells it, an unavailable one is tracked at zero.
        /// </summary>
        public async Task<int> UpdateStockOnShopifyJob()
        {
            var _connectedStores = await GetActiveShopifyStores();

            if (!_connectedStores.Any())
                return 0;

            var _threshold = await GetShopifyStockThreshold();

            //Only items already mapped to a Shopify product can be pushed.
            //The column is a serialized list, so an item that was never mapped can come back
            //as SQL NULL or as the literal text "null", both of which deserialize to a null list.
            var _items = await _dbContext.Items
                                         .Where(x => x.ShopifyIds != null)
                                         .AsNoTracking()
                                         .ToListAsync();

            _items = _items.Where(x => !string.IsNullOrWhiteSpace(x.ItemCode)
                                    && x.ShopifyIds != null
                                    && x.ShopifyIds.Any())
                           .ToList();

            if (!_items.Any())
                return 0;

            var _combinedStock = await GetCombinedStock(_items.Select(x => x.ItemCode!).ToList());

            var _updatedCount = 0;

            foreach (var (store, token) in _connectedStores)
            {
                //Map every item of this store to the ids Shopify knows it by
                var _storeItems = new List<(Item Item, ShopifyProductIds Ids, bool ShouldBeInStock)>();

                foreach (var item in _items)
                {
                    var ids = item.ShopifyIds!
                                  .FirstOrDefault(x =>
                                      x.StoreName != null &&
                                      x.StoreName.Equals(store.storeName, StringComparison.OrdinalIgnoreCase));

                    if (ids == null || string.IsNullOrWhiteSpace(ids.VariantId) || string.IsNullOrWhiteSpace(ids.InventoryId))
                        continue;

                    _combinedStock.TryGetValue(item.ItemCode!, out var stock);

                    _storeItems.Add((item, ids, stock >= _threshold));
                }

                if (!_storeItems.Any())
                    continue;

                //Read what Shopify currently holds so only the changed items are written
                var _trackedStates = await _Extension.GetShopifyTrackedStates(
                    store.storeName!,
                    token,
                    _storeItems.Select(x => x.Ids.VariantId!).ToList());

                foreach (var (item, ids, shouldBeInStock) in _storeItems)
                {
                    if (!_trackedStates.TryGetValue(ids.VariantId!, out var isTracked))
                        continue;

                    //An untracked variant is In Stock, a tracked one is driven by its quantity
                    var isInStock = !isTracked;

                    if (isInStock == shouldBeInStock)
                        continue;

                    if (shouldBeInStock)
                    {
                        if (await _Extension.SetShopifyInventoryTracked(store.storeName!, token, ids.InventoryId!, false))
                            _updatedCount++;

                        continue;
                    }

                    //Tracking has to be on before a zero quantity can hold the item Out Of Stock
                    if (!await _Extension.SetShopifyInventoryTracked(store.storeName!, token, ids.InventoryId!, true))
                        continue;

                    if (string.IsNullOrWhiteSpace(ids.LocationId))
                        continue;

                    await _Extension.UpdateShopifyStock(store.storeName!, token, ids.InventoryId!, ids.LocationId!, 0);

                    _updatedCount++;
                }
            }

            return _updatedCount;
        }

        public async Task<string> GetTransactionNumber(PriceChangeHeader header)
        {
            var code = await _dbContext.PriceChangeHeaders
                                       .Where(x => x.TransactionYear == header.TransactionYear)
                                       .IgnoreQueryFilters()
                                       .MaxAsync(x => x.TransactionNumber);
            if (code != null)
            {
                var maxId = int.Parse(code);
                return (maxId + 1).ToString().PadLeft(Constants.DEFAULT_TRANSACTION_LENGTH, '0');
            }

            // In Case if there is not record available
            return Common.Constants.DEFAULT_TRANSACTION_NUMBER;
        }

        public async Task<int> UpdatePriceList(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));
            foreach (var item in itemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == item.ItemCode);
                item.ActualRate = requiredItem.ActualRate;
                item.PurchaseRate = requiredItem.PurchaseRate;
                item.SalemanRate = requiredItem.SalemanRate;
                item.SaleRate = requiredItem.SaleRate;
                item.RetailRate = requiredItem.RetailRate;
                item.FixRate = requiredItem.FixRate;
                item.LockRate = requiredItem.LockRate;
                item.HalafRate = requiredItem.HalafRate;
                item.GroupRate = requiredItem.GroupRate;
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateWebRateList(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));

            foreach (var item in itemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == item.ItemCode);
                item.WebRate = requiredItem.WebRate;
                item.WebDiscountRate = requiredItem.WebDiscountRate;
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateLocalCost_PriceList(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));
            foreach (var item in itemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == item.ItemCode);

                item.PurchaseRate = requiredItem.PurchaseRate;
                item.Other5 = requiredItem.Other5; //Discount
                item.Total = requiredItem.Total;
                item.TotalDiscount = requiredItem.TotalDiscount;
                item.NetCost = requiredItem.NetCost;
                item.HeadOfficeOverhead = requiredItem.HeadOfficeOverhead;
                item.ActualRate = requiredItem.ActualRate;

                item.SalemanRate = requiredItem.SalemanRate;
                item.FixRate = requiredItem.FixRate;
                item.LockRate = requiredItem.LockRate;
                item.HalafRate = requiredItem.HalafRate;
                item.GroupRate = requiredItem.GroupRate;
                item.RetailRate = requiredItem.RetailRate;
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateTurnover_PriceList(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));
            foreach (var item in itemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == item.ItemCode);

                item.SMTurnoverPercentage = requiredItem.SMTurnoverPercentage;
                item.BMTurnoverPercentage_Part1 = requiredItem.BMTurnoverPercentage_Part1;
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateCostColumnsInItems(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var existingItemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));
            foreach (var existingItem in existingItemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == existingItem.ItemCode);

                existingItem.MRPExlusiveOfSalesTax = requiredItem.MRPExlusiveOfSalesTax == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.MRPExlusiveOfSalesTax : requiredItem.MRPExlusiveOfSalesTax;
                existingItem.SalesTax = requiredItem.SalesTax == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.SalesTax : requiredItem.SalesTax;
                existingItem.RetailRate = requiredItem.RetailRate == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.RetailRate : requiredItem.RetailRate;
                existingItem.SaleRate = requiredItem.SaleRate == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.SaleRate : requiredItem.SaleRate;
                existingItem.DiscountOnInvoice = requiredItem.DiscountOnInvoice == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.DiscountOnInvoice : requiredItem.DiscountOnInvoice;
                existingItem.AdvanceIncomeTax = requiredItem.AdvanceIncomeTax == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.AdvanceIncomeTax : requiredItem.AdvanceIncomeTax;
                existingItem.PurchaseRate = requiredItem.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.PurchaseRate : requiredItem.PurchaseRate;
                existingItem.SalesmanCommission = requiredItem.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.SalesmanCommission : requiredItem.SalesmanCommission;
                existingItem.EarlyPaymentDiscount = requiredItem.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.EarlyPaymentDiscount : requiredItem.EarlyPaymentDiscount;
                existingItem.RebateDiscount = requiredItem.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.RebateDiscount : requiredItem.RebateDiscount;
                existingItem.SpecialDiscount = requiredItem.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.SpecialDiscount : requiredItem.SpecialDiscount;
                existingItem.SlabDiscount = requiredItem.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.SlabDiscount : requiredItem.SlabDiscount;
                existingItem.SellInIncentive = requiredItem.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.SellInIncentive : requiredItem.SellInIncentive;
                existingItem.SellOutIncentive = requiredItem.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.SellOutIncentive : requiredItem.SellOutIncentive;
                existingItem.QuarterDiscount = requiredItem.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.QuarterDiscount : requiredItem.QuarterDiscount;
                existingItem.TourDiscount = requiredItem.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.TourDiscount : requiredItem.TourDiscount;
                existingItem.Other1 = requiredItem.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.Other1 : requiredItem.Other1;
                existingItem.Other2 = requiredItem.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.Other2 : requiredItem.Other2;
                existingItem.Other3 = requiredItem.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.Other3 : requiredItem.Other3;
                existingItem.Other4 = requiredItem.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.Other4 : requiredItem.Other4;
                existingItem.Other5 = requiredItem.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.Other5 : requiredItem.Other5;
                existingItem.Total = requiredItem.Total == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.Total : requiredItem.Total;
                existingItem.AnnualIncentive = requiredItem.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.AnnualIncentive : requiredItem.AnnualIncentive;
                existingItem.TotalDiscount = requiredItem.TotalDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.TotalDiscount : requiredItem.TotalDiscount;
                existingItem.NetCost = requiredItem.NetCost == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.NetCost : requiredItem.NetCost;
                existingItem.HeadOfficeOverhead = requiredItem.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.HeadOfficeOverhead : requiredItem.HeadOfficeOverhead;
                existingItem.ActualRate = requiredItem.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ? existingItem.ActualRate : requiredItem.ActualRate;

                //item.SalemanRate = requiredItem.SalemanRate;
                //item.FixRate = requiredItem.FixRate;
                //item.LockRate = requiredItem.LockRate;
                //item.HalafRate = requiredItem.HalafRate;
                //item.GroupRate = requiredItem.GroupRate;

                //if (item.CashDate == null || PriceChangeDetails.FirstOrDefault().TransactionDate.Date >= item.CashDate.Value.Date)
                //{
                //    item.CashCommision = requiredItem.CashCommission;
                //    item.CashDate = PriceChangeDetails.FirstOrDefault().TransactionDate.Date;
                //}

                //if ((item.FixDate == null || PriceChangeDetails.FirstOrDefault().TransactionDate.Date >= item.FixDate.Value.Date))
                //{
                //    item.FixCommision = requiredItem.FixCommission;
                //    item.FixDate = PriceChangeDetails.FirstOrDefault().TransactionDate.Date;
                //}
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateCommissionInItems(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));
            foreach (var item in itemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == item.ItemCode);

                if ((item.CashDate == null || PriceChangeDetails.FirstOrDefault().CreationDate.Date >= item.CashDate.Value.Date) && item.CashCommision != requiredItem.CashCommission)
                {
                    item.CashCommision = requiredItem.CashCommission;
                    item.CashDate = PriceChangeDetails.FirstOrDefault().CreationDate.Date;
                }

                if ((item.FixDate == null || PriceChangeDetails.FirstOrDefault().CreationDate.Date >= item.FixDate.Value.Date) && item.FixCommision != requiredItem.FixCommission)
                {
                    item.FixCommision = requiredItem.FixCommission;
                    item.FixDate = PriceChangeDetails.FirstOrDefault().CreationDate.Date;
                }
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdatePricesInItems(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));
            foreach (var item in itemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == item.ItemCode);

                item.SalemanRate = requiredItem.SalemanRate;
                item.FixRate = requiredItem.FixRate;
                item.LockRate = requiredItem.LockRate;
                item.HalafRate = requiredItem.HalafRate;
                item.GroupRate = requiredItem.GroupRate;
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateAllTransactionsAccordingToUpdatedPriceList(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateTime creationDate)
        {
            var _requiredTransactions = new string[] {
                TransactionType.INV,
                TransactionType.SRN,
                TransactionType.ISS,
                TransactionType.REC,
                TransactionType.BIL,
                TransactionType.PRN,
                TransactionType.SOR,
            };

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.Headers
                                      //Not Include Head Office Purchase and Return
                                      .Where(x => !((x.Type == TransactionType.BIL || x.Type == TransactionType.PRN) && x.BranchCode == Constants.HEADOFFICE))
                                      .Where(x => _requiredTransactions.Contains(x.Type))
                                      .Include(x => x.Details)
                                      .Include(x => x.Transactions)
                                      .Include(x => x.Ledgers)
                                      .Where(x => x.TransactionDate >= creationDate && x.Transactions.Any(x => itemCodes.Contains(x.ItemCode)))
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                var isSMChanged = false;

                #region For Branch
                //For Branch Sale Order
                if ((header.Type == TransactionType.SOR) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Details.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = newRate.ActualRate;
                            transaction.PurchaseRate = newRate.PurchaseRate ?? 0;
                            transaction.SalemanRate = newRate.SalemanRate;
                            transaction.RetailRate = newRate.RetailRate;

                            transaction.FixRate = newRate.FixRate;
                            transaction.LockRate = newRate.LockRate;
                            transaction.HalafRate = newRate.HalafRate;

                            //For Tracking
                            transaction.ModifiedBy = "ERP-PRICE-UPDATION";
                            transaction.ModificationDate = DateTime.UtcNow;
                        }
                    }
                }
                //For Branch Sale / Sale Return
                if ((header.Type == TransactionType.INV || header.Type == TransactionType.SRN) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = newRate.ActualRate;
                            //transaction.PurchaseRate = newRate.SalemanRate ?? 0;
                            transaction.PurchaseRate = newRate.PurchaseRate ?? 0;
                            transaction.SalemanRate = newRate.SalemanRate;

                            //Retail Rate is changed when SaleAmount is greater than MRP
                            //That's why we don't need to change it.
                            //transaction.RetailRate = newRate.RetailRate;

                            transaction.FixRate = newRate.FixRate;
                            transaction.LockRate = newRate.LockRate;
                            transaction.HalafRate = newRate.HalafRate;

                            //For Tracking
                            transaction.ModifiedBy = "ERP-PRICE-UPDATION";
                            transaction.ModificationDate = DateTime.UtcNow;
                        }
                    }
                }
                //For Branch Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = newRate.ActualRate;
                            transaction.PurchaseRate = newRate.PurchaseRate ?? 0;

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                //transaction.PurchaseRate = newRate.SalemanRate ?? 0;
                                transaction.SalemanRate = newRate.SalemanRate;
                            }

                            transaction.FixRate = newRate.FixRate;
                            transaction.HalafRate = newRate.HalafRate;


                            if (header.Type == TransactionType.ISS && isSMChanged)
                            {
                                transaction.DebitAmount = transaction.Quantity * transaction.SalemanRate ?? 0;
                            }

                            //For Tracking
                            transaction.ModifiedBy = "ERP-PRICE-UPDATION";
                            transaction.ModificationDate = DateTime.UtcNow;
                        }
                    }

                }
                //For Branch Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = newRate.ActualRate;
                            transaction.PurchaseRate = newRate.PurchaseRate ?? 0;
                            transaction.SaleRate = newRate.RetailRate;

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                transaction.SalemanRate = newRate.SalemanRate;
                            }

                            transaction.FixRate = newRate.FixRate;

                            if (header.Type == TransactionType.REC && isSMChanged)
                            {
                                transaction.CreditAmount = transaction.Quantity * transaction.SalemanRate ?? 0;
                            }

                            //For Tracking
                            transaction.ModifiedBy = "ERP-PRICE-UPDATION";
                            transaction.ModificationDate = DateTime.UtcNow;
                        }
                    }

                }
                //For Branch Purchase / Purchase Return
                if ((header.Type == TransactionType.BIL || header.Type == TransactionType.PRN) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);
                            var oldRate = OldList.FirstOrDefault(x => x.ItemCode == item);

                            //If Purchase is added on Rate Added in PriceList
                            //Then we need to change it only.
                            if (transaction.PurchaseRate == oldRate.SalemanRate)
                            {
                                if (transaction.PurchaseRate != newRate.SalemanRate)
                                {
                                    isSMChanged = true;
                                    transaction.PurchaseRate = newRate.SalemanRate ?? 0;
                                }

                                if (header.Type == TransactionType.BIL && isSMChanged)
                                {
                                    transaction.CreditAmount = transaction.Quantity * transaction.PurchaseRate;
                                }

                                if (header.Type == TransactionType.PRN && isSMChanged)
                                {
                                    transaction.DebitAmount = transaction.Quantity * transaction.PurchaseRate;
                                }

                                //For Tracking
                                transaction.ModifiedBy = "ERP-PRICE-UPDATION";
                                transaction.ModificationDate = DateTime.UtcNow;
                            }
                        }
                    }
                }
                #endregion

                #region For HeadOffice
                //For HeadOffice Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = newRate.ActualRate;
                            transaction.PurchaseRate = newRate.PurchaseRate ?? 0;
                            transaction.SaleRate = newRate.RetailRate;

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                transaction.SalemanRate = newRate.SalemanRate;
                            }

                            transaction.FixRate = newRate.FixRate;
                            transaction.HalafRate = newRate.HalafRate;

                            if (header.Type == TransactionType.ISS && isSMChanged)
                            {
                                transaction.DebitAmount = transaction.Quantity * transaction.SalemanRate ?? 0;
                            }

                            //For Tracking
                            transaction.ModifiedBy = "ERP-PRICE-UPDATION";
                            transaction.ModificationDate = DateTime.UtcNow;
                        }
                    }
                }
                //For HeadOffice Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = newRate.ActualRate;
                            transaction.PurchaseRate = newRate.PurchaseRate ?? 0;

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                //transaction.PurchaseRate = newRate.SalemanRate ?? 0;
                                transaction.SalemanRate = newRate.SalemanRate;
                            }

                            transaction.FixRate = newRate.FixRate;
                            transaction.HalafRate = newRate.HalafRate;

                            if (header.Type == TransactionType.REC && isSMChanged)
                            {
                                transaction.CreditAmount = transaction.Quantity * transaction.SalemanRate ?? 0;
                            }

                            //For Tracking
                            transaction.ModifiedBy = "ERP-PRICE-UPDATION";
                            transaction.ModificationDate = DateTime.UtcNow;
                        }
                    }
                }
                #endregion

                //Update Ledger Entries
                if (isSMChanged)
                {
                    double TotalAmount = 0;
                    if ((header.Type == TransactionType.REC || header.Type == TransactionType.BIL) && isSMChanged)
                    {
                        TotalAmount = header.Transactions.Sum(x => x.CreditAmount);
                    }

                    if ((header.Type == TransactionType.ISS || header.Type == TransactionType.PRN) && isSMChanged)
                    {
                        TotalAmount = header.Transactions.Sum(x => x.DebitAmount);
                    }

                    foreach (var ledger in header.Ledgers)
                    {
                        if (ledger.DebitAmount != 0)
                            ledger.DebitAmount = TotalAmount;

                        if (ledger.CreditAmount != 0)
                            ledger.CreditAmount = TotalAmount;

                        //For Tracking
                        ledger.ModifiedBy = "ERP-PRICE-UPDATION";
                        ledger.ModificationDate = DateTime.UtcNow;
                    }

                    if (!(header.Type == TransactionType.ISS && header.BranchCode == Constants.HEADOFFICE))
                        header.Total = TotalAmount;

                    //For Tracking
                    header.ModifiedBy = "ERP-PRICE-UPDATION";
                    header.ModificationDate = DateTime.UtcNow;
                }
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdateAllTransactionsAccordingToUpdatedLocalItemPricing(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateTime transactionDateFrom, DateTime? transactionDateTo, string UserName, string TransactionNumber)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _requiredTransactions = new string[] {
                TransactionType.INV,
                TransactionType.SRN,
                TransactionType.ISS,
                TransactionType.REC,
                TransactionType.BIL,
                TransactionType.PRN,
                TransactionType.SOR,
            };

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.Headers
                                      //Not Include Head Office Purchase and Return
                                      .Where(x => !((x.Type == TransactionType.BIL || x.Type == TransactionType.PRN) && x.BranchCode == Constants.HEADOFFICE))
                                      .Where(x => _requiredTransactions.Contains(x.Type))
                                      .Include(x => x.Details)
                                      .Include(x => x.Transactions)
                                      .Include(x => x.Ledgers)
                                      .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= transactionDateFrom.Date && (x.Transactions.Any(x => itemCodes.Contains(x.ItemCode)) || x.Details.Any(x => itemCodes.Contains(x.ItemCode))))
                                      .WhereIf(transactionDateTo != null, x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= transactionDateTo.Value.Date)
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                var isSMChanged = false;

                #region For Branch
                //For Branch Sale Order
                if ((header.Type == TransactionType.SOR) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Details.Where(x => x.ItemCode == item);

                        foreach (var detail in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            detail.PurchaseRate = _ValueComparison.IsUpdatedValue(detail.PurchaseRate, detail.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            detail.ActualRate = _ValueComparison.IsUpdatedValue(detail.ActualRate, detail.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            detail.SalemanRate = _ValueComparison.IsUpdatedValue(detail.SalemanRate, detail.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            detail.RetailRate = _ValueComparison.IsUpdatedValue(detail.RetailRate, detail.RetailRate, newRate.RetailRate, newRate.RetailRate, "RetailRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            detail.FixRate = _ValueComparison.IsUpdatedValue(detail.FixRate, detail.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            detail.LockRate = _ValueComparison.IsUpdatedValue(detail.LockRate, detail.LockRate, newRate.LockRate, newRate.LockRate, "LockRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            detail.HalafRate = _ValueComparison.IsUpdatedValue(detail.HalafRate, detail.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                detail.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                detail.ModificationDate = DateTime.UtcNow;

                                if (detail.ChangeLogs == null)
                                    detail.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = detail.ModifiedBy;
                                detail.ChangeLogs.Add(ChangeLog);

                                _dbContext.Details.Update(detail);
                            }
                        }
                    }
                }
                //For Branch Sale / Sale Return
                if ((header.Type == TransactionType.INV || header.Type == TransactionType.SRN) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.Other5 = _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            //Retail Rate is changed when SaleAmount is greater than MRP
                            //That's why we don't need to change it.
                            //transaction.RetailRate = newRate.RetailRate;

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.LockRate = _ValueComparison.IsUpdatedValue(transaction.LockRate, transaction.LockRate, newRate.LockRate, newRate.LockRate, "LockRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                //For Branch Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.Other5 = _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");


                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                //transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");


                            if (header.Type == TransactionType.ISS && isSMChanged)
                            {
                                var newDebitAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.DebitAmount = _ValueComparison.IsUpdatedValue(transaction.DebitAmount, transaction.DebitAmount, newDebitAmount, newDebitAmount, "DebitAmount", ref ChangeLog, newRate.ItemCode, "DETAIL"); ;
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }

                }
                //For Branch Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);


                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.Other5 = _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (header.Type == TransactionType.REC && isSMChanged)
                            {
                                var newCreditAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }

                }
                //For Branch Purchase / Purchase Return
                if ((header.Type == TransactionType.BIL || header.Type == TransactionType.PRN) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);
                            var oldRate = OldList.FirstOrDefault(x => x.ItemCode == item);

                            //If Purchase is added on Rate Added in PriceList
                            //Then we need to change it only.
                            if (transaction.PurchaseRate == oldRate.SalemanRate)
                            {
                                if (transaction.PurchaseRate != newRate.SalemanRate)
                                {
                                    isSMChanged = true;
                                    transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                                }

                                if (header.Type == TransactionType.BIL && isSMChanged)
                                {
                                    var newCreditAmount = transaction.Quantity * transaction.PurchaseRate;

                                    transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                                }

                                if (header.Type == TransactionType.PRN && isSMChanged)
                                {
                                    var newDebitAmount = transaction.Quantity * transaction.PurchaseRate;

                                    transaction.DebitAmount = _ValueComparison.IsUpdatedValue(transaction.DebitAmount, transaction.DebitAmount, newDebitAmount, newDebitAmount, "DebitAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                                }

                                if (ChangeLog.Details.Count > 0)
                                {
                                    //For Tracking
                                    transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                    transaction.ModificationDate = DateTime.UtcNow;

                                    if (transaction.ChangeLogs == null)
                                        transaction.ChangeLogs = new List<ChangeLog>();

                                    ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                    transaction.ChangeLogs.Add(ChangeLog);

                                    _dbContext.Transactions.Update(transaction);
                                }
                            }
                        }
                    }
                }
                #endregion

                #region For HeadOffice
                //For HeadOffice Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.Other5 = _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (header.Type == TransactionType.ISS && isSMChanged)
                            {
                                var newDebitAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.DebitAmount = _ValueComparison.IsUpdatedValue(transaction.DebitAmount, transaction.DebitAmount, newDebitAmount, newDebitAmount, "DebitAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                //For HeadOffice Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.Other5 = _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;

                                //transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (header.Type == TransactionType.REC && isSMChanged)
                            {
                                var newCreditAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                #endregion

                //Update Ledger Entries
                if (isSMChanged)
                {
                    double TotalAmount = 0;
                    if ((header.Type == TransactionType.REC || header.Type == TransactionType.BIL) && isSMChanged)
                    {
                        TotalAmount = header.Transactions.Sum(x => x.CreditAmount);
                    }

                    if ((header.Type == TransactionType.ISS || header.Type == TransactionType.PRN) && isSMChanged)
                    {
                        TotalAmount = header.Transactions.Sum(x => x.DebitAmount);
                    }

                    foreach (var ledger in header.Ledgers)
                    {
                        if (ledger.DebitAmount != 0)
                            ledger.DebitAmount = TotalAmount;

                        if (ledger.CreditAmount != 0)
                            ledger.CreditAmount = TotalAmount;

                        //For Tracking
                        ledger.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                        ledger.ModificationDate = DateTime.UtcNow;
                    }

                    #region Header Entry
                    if (!(header.Type == TransactionType.ISS && header.BranchCode == Constants.HEADOFFICE))
                    {
                        //Header  ChangeLog Object
                        ChangeLog headerChangeLog = new ChangeLog();

                        header.Total = _ValueComparison.IsUpdatedValue(header.Total, header.Total, TotalAmount, TotalAmount, "Total", ref headerChangeLog, "", "HEADER");

                        // Append headerChangeLog to ChangeLogs
                        if (headerChangeLog.Details.Count > 0)
                        {
                            if (header.ChangeLogs == null)
                                header.ChangeLogs = new List<ChangeLog>();

                            //For Tracking
                            header.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                            header.ModificationDate = DateTime.UtcNow;

                            headerChangeLog.UpdatedBy = header.ModifiedBy;
                            header.ChangeLogs.Add(headerChangeLog);
                        }
                    }
                    #endregion
                }

                _dbContext.Headers.Update(header);
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdateAllTransactionsAccordingToUpdatedItemPricing(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateTime transactionDateFrom, DateTime? transactionDateTo, string UserName, string TransactionNumber)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _requiredTransactions = new string[] {
                TransactionType.INV,
                TransactionType.SRN,
                TransactionType.ISS,
                TransactionType.REC,
                TransactionType.BIL,
                TransactionType.PRN,
                TransactionType.SOR,
            };

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.Headers
                                      //Not Include Head Office Purchase and Return
                                      .Where(x => !((x.Type == TransactionType.BIL || x.Type == TransactionType.PRN) && x.BranchCode == Constants.HEADOFFICE))
                                      .Where(x => _requiredTransactions.Contains(x.Type))
                                      .Include(x => x.Details)
                                      .Include(x => x.Transactions)
                                      .Include(x => x.Ledgers)
                                      .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= transactionDateFrom.Date && (x.Transactions.Any(x => itemCodes.Contains(x.ItemCode)) || x.Details.Any(x => itemCodes.Contains(x.ItemCode))))
                                      .WhereIf(transactionDateTo != null, x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= transactionDateTo.Value.Date)
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                var isSMChanged = false;

                #region For Branch
                //For Branch Sale / Sale Return
                if ((header.Type == TransactionType.SOR) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Details.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.RetailRate = _ValueComparison.IsUpdatedValue(transaction.RetailRate, transaction.RetailRate, newRate.RetailRate, newRate.RetailRate, "RetailRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.LockRate = _ValueComparison.IsUpdatedValue(transaction.LockRate, transaction.LockRate, newRate.LockRate, newRate.LockRate, "LockRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            transaction.CashCommission = _ValueComparison.IsUpdatedValue(transaction.CashCommission, transaction.CashCommission, newRate.CashCommission, newRate.CashCommission, "CashCommission", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.FixCommission = _ValueComparison.IsUpdatedValue(transaction.FixCommission, transaction.FixCommission, newRate.FixCommission, newRate.FixCommission, "FixCommission", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Details.Update(transaction);
                            }
                        }
                    }
                }
                //For Branch Sale / Sale Return
                if ((header.Type == TransactionType.INV || header.Type == TransactionType.SRN) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            //transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            //Retail Rate is changed when SaleAmount is greater than MRP
                            //That's why we don't need to change it.
                            //transaction.RetailRate = newRate.RetailRate;

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.LockRate = _ValueComparison.IsUpdatedValue(transaction.LockRate, transaction.LockRate, newRate.LockRate, newRate.LockRate, "LockRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            transaction.CashCommission = _ValueComparison.IsUpdatedValue(transaction.CashCommission, transaction.CashCommission, newRate.CashCommission, newRate.CashCommission, "CashCommission", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.FixCommission = _ValueComparison.IsUpdatedValue(transaction.FixCommission, transaction.FixCommission, newRate.FixCommission, newRate.FixCommission, "FixCommission", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                //For Branch Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                //transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");


                            if (header.Type == TransactionType.ISS && isSMChanged)
                            {
                                var newDebitAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.DebitAmount = _ValueComparison.IsUpdatedValue(transaction.DebitAmount, transaction.DebitAmount, newDebitAmount, newDebitAmount, "DebitAmount", ref ChangeLog, newRate.ItemCode, "DETAIL"); ;
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }

                }
                //For Branch Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.SaleRate = _ValueComparison.IsUpdatedValue(transaction.SaleRate, transaction.SaleRate, newRate.RetailRate, newRate.RetailRate, "SaleRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (header.Type == TransactionType.REC && isSMChanged)
                            {
                                var newCreditAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }

                }
                //For Branch Purchase / Purchase Return
                if ((header.Type == TransactionType.BIL || header.Type == TransactionType.PRN) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);
                            var oldRate = OldList.FirstOrDefault(x => x.ItemCode == item);

                            //If Purchase is added on Rate Added in PriceList
                            //Then we need to change it only.
                            if (transaction.PurchaseRate == oldRate.SalemanRate)
                            {
                                if (transaction.PurchaseRate != newRate.SalemanRate)
                                {
                                    isSMChanged = true;
                                    transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                                }

                                if (header.Type == TransactionType.BIL && isSMChanged)
                                {
                                    var newCreditAmount = transaction.Quantity * transaction.PurchaseRate;

                                    transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                                }

                                if (header.Type == TransactionType.PRN && isSMChanged)
                                {
                                    var newDebitAmount = transaction.Quantity * transaction.PurchaseRate;

                                    transaction.DebitAmount = _ValueComparison.IsUpdatedValue(transaction.DebitAmount, transaction.DebitAmount, newDebitAmount, newDebitAmount, "DebitAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                                }

                                if (ChangeLog.Details.Count > 0)
                                {
                                    //For Tracking
                                    transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                    transaction.ModificationDate = DateTime.UtcNow;

                                    if (transaction.ChangeLogs == null)
                                        transaction.ChangeLogs = new List<ChangeLog>();

                                    ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                    transaction.ChangeLogs.Add(ChangeLog);

                                    _dbContext.Transactions.Update(transaction);
                                }
                            }
                        }
                    }
                }
                #endregion

                #region For HeadOffice
                //For HeadOffice Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            transaction.SaleRate = _ValueComparison.IsUpdatedValue(transaction.SaleRate, transaction.SaleRate, newRate.RetailRate, newRate.RetailRate, "SaleRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (header.Type == TransactionType.ISS && isSMChanged)
                            {
                                var newDebitAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.DebitAmount = _ValueComparison.IsUpdatedValue(transaction.DebitAmount, transaction.DebitAmount, newDebitAmount, newDebitAmount, "DebitAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                //For HeadOffice Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            if (transaction.SalemanRate != newRate.SalemanRate)
                            {
                                isSMChanged = true;

                                //transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                                transaction.SalemanRate = _ValueComparison.IsUpdatedValue(transaction.SalemanRate, transaction.SalemanRate, newRate.SalemanRate, newRate.SalemanRate, "SalemanRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            transaction.FixRate = _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            transaction.HalafRate = _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (header.Type == TransactionType.REC && isSMChanged)
                            {
                                var newCreditAmount = transaction.Quantity * transaction.SalemanRate ?? 0;

                                transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                #endregion

                //Update Ledger Entries
                if (isSMChanged)
                {
                    double TotalAmount = 0;
                    if ((header.Type == TransactionType.REC || header.Type == TransactionType.BIL) && isSMChanged)
                    {
                        TotalAmount = header.Transactions.Sum(x => x.CreditAmount);
                    }

                    if ((header.Type == TransactionType.ISS || header.Type == TransactionType.PRN) && isSMChanged)
                    {
                        TotalAmount = header.Transactions.Sum(x => x.DebitAmount);
                    }

                    foreach (var ledger in header.Ledgers)
                    {
                        if (ledger.DebitAmount != 0)
                            ledger.DebitAmount = TotalAmount;

                        if (ledger.CreditAmount != 0)
                            ledger.CreditAmount = TotalAmount;

                        //For Tracking
                        ledger.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                        ledger.ModificationDate = DateTime.UtcNow;
                    }

                    #region Header Entry
                    if (!(header.Type == TransactionType.ISS && header.BranchCode == Constants.HEADOFFICE))
                    {
                        //Header  ChangeLog Object
                        ChangeLog headerChangeLog = new ChangeLog();

                        header.Total = _ValueComparison.IsUpdatedValue(header.Total, header.Total, TotalAmount, TotalAmount, "Total", ref headerChangeLog, "", "HEADER");

                        // Append headerChangeLog to ChangeLogs
                        if (headerChangeLog.Details.Count > 0)
                        {
                            if (header.ChangeLogs == null)
                                header.ChangeLogs = new List<ChangeLog>();

                            //For Tracking
                            header.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                            header.ModificationDate = DateTime.UtcNow;

                            headerChangeLog.UpdatedBy = header.ModifiedBy;
                            header.ChangeLogs.Add(headerChangeLog);
                        }
                    }
                    #endregion
                }

                _dbContext.Headers.Update(header);
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdateAllTransactionsAccordingToApplicableDate_ForCostSheet(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateTime transactionDateFrom, DateTime? transactionDateTo, string UserName, string TransactionNumber)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _requiredTransactions = new string[] {
                TransactionType.INV,
                TransactionType.SRN,
                TransactionType.ISS,
                TransactionType.REC,
                TransactionType.BIL,
                TransactionType.PRN,
            };

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.Headers
                                      //Not Include Head Office Purchase and Return
                                      .Where(x => !((x.Type == TransactionType.BIL || x.Type == TransactionType.PRN) && x.BranchCode == Constants.HEADOFFICE))
                                      .Where(x => _requiredTransactions.Contains(x.Type))
                                      .Include(x => x.Details)
                                      .Include(x => x.Transactions)
                                      .Include(x => x.Ledgers)
                                      .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= transactionDateFrom.Date && (x.Transactions.Any(x => itemCodes.Contains(x.ItemCode)) || x.Details.Any(x => itemCodes.Contains(x.ItemCode))))
                                      .WhereIf(transactionDateTo != null, x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= transactionDateTo.Value.Date)
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                var isSMChanged = false;

                #region For Branch
                //For Branch Sale Order
                if ((header.Type == TransactionType.SOR) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Details.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.ActualRate :
                                _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.PurchaseRate :
                               _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RetailRate = newRate.RetailRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                             transaction.RetailRate :
                             _ValueComparison.IsUpdatedValue(transaction.RetailRate, transaction.RetailRate, newRate.RetailRate, newRate.RetailRate, "RetailRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;


                            transaction.FixRate = newRate.FixRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                             transaction.FixRate :
                             _ValueComparison.IsUpdatedValue(transaction.FixRate, transaction.FixRate, newRate.FixRate, newRate.FixRate, "FixRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.LockRate = newRate.LockRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.LockRate :
                            _ValueComparison.IsUpdatedValue(transaction.LockRate, transaction.LockRate, newRate.LockRate, newRate.LockRate, "LockRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.HalafRate = newRate.HalafRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.HalafRate :
                            _ValueComparison.IsUpdatedValue(transaction.HalafRate, transaction.HalafRate, newRate.HalafRate, newRate.HalafRate, "HalafRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.CashCommission = newRate.CashCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.CashCommission :
                            _ValueComparison.IsUpdatedValue(transaction.CashCommission, transaction.CashCommission, newRate.CashCommission, newRate.CashCommission, "CashCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.FixCommission = newRate.FixCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.FixCommission :
                            _ValueComparison.IsUpdatedValue(transaction.FixCommission, transaction.FixCommission, newRate.FixCommission, newRate.FixCommission, "FixCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Details.Update(transaction);
                            }
                        }
                    }
                }
                //For Branch Sale / Sale Return
                if ((header.Type == TransactionType.INV || header.Type == TransactionType.SRN) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.SalesmanCommission = newRate.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SalesmanCommission :
                                _ValueComparison.IsUpdatedValue(transaction.SalesmanCommission, transaction.SalesmanCommission, newRate.SalesmanCommission, newRate.SalesmanCommission, "SalesmanCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //Discount Fields
                            transaction.EarlyPaymentDiscount = newRate.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.EarlyPaymentDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RebateDiscount = newRate.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.RebateDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.RebateDiscount, transaction.RebateDiscount, newRate.RebateDiscount, newRate.RebateDiscount, "RebateDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SpecialDiscount = newRate.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SpecialDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SpecialDiscount, transaction.SpecialDiscount, newRate.SpecialDiscount, newRate.SpecialDiscount, "SpecialDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SlabDiscount = newRate.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SlabDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SlabDiscount, transaction.SlabDiscount, newRate.SlabDiscount, newRate.SlabDiscount, "SlabDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellInIncentive = newRate.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellInIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellInIncentive, transaction.SellInIncentive, newRate.SellInIncentive, newRate.SellInIncentive, "SellInIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellOutIncentive = newRate.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellOutIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellOutIncentive, transaction.SellOutIncentive, newRate.SellOutIncentive, newRate.SellOutIncentive, "SellOutIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.QuarterDiscount = newRate.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.QuarterDiscount :
                               _ValueComparison.IsUpdatedValue(transaction.QuarterDiscount, transaction.QuarterDiscount, newRate.QuarterDiscount, newRate.QuarterDiscount, "QuarterDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.TourDiscount = newRate.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.TourDiscount :
                              _ValueComparison.IsUpdatedValue(transaction.TourDiscount, transaction.TourDiscount, newRate.TourDiscount, newRate.TourDiscount, "TourDiscount                                       ", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other1 = newRate.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other1 :
                                _ValueComparison.IsUpdatedValue(transaction.Other1, transaction.Other1, newRate.Other1, newRate.Other1, "Other1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other2 = newRate.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other2 :
                                _ValueComparison.IsUpdatedValue(transaction.Other2, transaction.Other2, newRate.Other2, newRate.Other2, "Other2", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other3 = newRate.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other3 :
                                _ValueComparison.IsUpdatedValue(transaction.Other3, transaction.Other3, newRate.Other3, newRate.Other3, "Other3", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other4 = newRate.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other4 :
                                _ValueComparison.IsUpdatedValue(transaction.Other4, transaction.Other4, newRate.Other4, newRate.Other4, "Other4", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other5 = newRate.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other5 :
                                _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.AnnualIncentive = newRate.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.AnnualIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.AnnualIncentive, transaction.AnnualIncentive, newRate.AnnualIncentive, newRate.AnnualIncentive, "AnnualIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.HeadOfficeOverhead = newRate.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.HeadOfficeOverhead :
                                _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.ActualRate :
                                _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.PurchaseRate :
                               _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                //For Branch Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.SalesmanCommission = newRate.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SalesmanCommission :
                                _ValueComparison.IsUpdatedValue(transaction.SalesmanCommission, transaction.SalesmanCommission, newRate.SalesmanCommission, newRate.SalesmanCommission, "SalesmanCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //Discount Fields
                            transaction.EarlyPaymentDiscount = newRate.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.EarlyPaymentDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RebateDiscount = newRate.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.RebateDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.RebateDiscount, transaction.RebateDiscount, newRate.RebateDiscount, newRate.RebateDiscount, "RebateDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SpecialDiscount = newRate.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SpecialDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SpecialDiscount, transaction.SpecialDiscount, newRate.SpecialDiscount, newRate.SpecialDiscount, "SpecialDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SlabDiscount = newRate.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SlabDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SlabDiscount, transaction.SlabDiscount, newRate.SlabDiscount, newRate.SlabDiscount, "SlabDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellInIncentive = newRate.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellInIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellInIncentive, transaction.SellInIncentive, newRate.SellInIncentive, newRate.SellInIncentive, "SellInIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellOutIncentive = newRate.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellOutIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellOutIncentive, transaction.SellOutIncentive, newRate.SellOutIncentive, newRate.SellOutIncentive, "SellOutIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.QuarterDiscount = newRate.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.QuarterDiscount :
                               _ValueComparison.IsUpdatedValue(transaction.QuarterDiscount, transaction.QuarterDiscount, newRate.QuarterDiscount, newRate.QuarterDiscount, "QuarterDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.TourDiscount = newRate.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.TourDiscount :
                              _ValueComparison.IsUpdatedValue(transaction.TourDiscount, transaction.TourDiscount, newRate.TourDiscount, newRate.TourDiscount, "TourDiscount                                       ", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other1 = newRate.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other1 :
                                _ValueComparison.IsUpdatedValue(transaction.Other1, transaction.Other1, newRate.Other1, newRate.Other1, "Other1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other2 = newRate.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other2 :
                                _ValueComparison.IsUpdatedValue(transaction.Other2, transaction.Other2, newRate.Other2, newRate.Other2, "Other2", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other3 = newRate.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other3 :
                                _ValueComparison.IsUpdatedValue(transaction.Other3, transaction.Other3, newRate.Other3, newRate.Other3, "Other3", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other4 = newRate.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other4 :
                                _ValueComparison.IsUpdatedValue(transaction.Other4, transaction.Other4, newRate.Other4, newRate.Other4, "Other4", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other5 = newRate.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other5 :
                                _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.AnnualIncentive = newRate.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.AnnualIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.AnnualIncentive, transaction.AnnualIncentive, newRate.AnnualIncentive, newRate.AnnualIncentive, "AnnualIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.HeadOfficeOverhead = newRate.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.HeadOfficeOverhead :
                                _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.ActualRate :
                                _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.PurchaseRate :
                               _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }

                }
                //For Branch Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode != Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.SalesmanCommission = newRate.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SalesmanCommission :
                                _ValueComparison.IsUpdatedValue(transaction.SalesmanCommission, transaction.SalesmanCommission, newRate.SalesmanCommission, newRate.SalesmanCommission, "SalesmanCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //Discount Fields
                            transaction.EarlyPaymentDiscount = newRate.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.EarlyPaymentDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RebateDiscount = newRate.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.RebateDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.RebateDiscount, transaction.RebateDiscount, newRate.RebateDiscount, newRate.RebateDiscount, "RebateDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SpecialDiscount = newRate.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SpecialDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SpecialDiscount, transaction.SpecialDiscount, newRate.SpecialDiscount, newRate.SpecialDiscount, "SpecialDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SlabDiscount = newRate.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SlabDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SlabDiscount, transaction.SlabDiscount, newRate.SlabDiscount, newRate.SlabDiscount, "SlabDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellInIncentive = newRate.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellInIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellInIncentive, transaction.SellInIncentive, newRate.SellInIncentive, newRate.SellInIncentive, "SellInIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellOutIncentive = newRate.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellOutIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellOutIncentive, transaction.SellOutIncentive, newRate.SellOutIncentive, newRate.SellOutIncentive, "SellOutIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.QuarterDiscount = newRate.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.QuarterDiscount :
                               _ValueComparison.IsUpdatedValue(transaction.QuarterDiscount, transaction.QuarterDiscount, newRate.QuarterDiscount, newRate.QuarterDiscount, "QuarterDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.TourDiscount = newRate.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.TourDiscount :
                              _ValueComparison.IsUpdatedValue(transaction.TourDiscount, transaction.TourDiscount, newRate.TourDiscount, newRate.TourDiscount, "TourDiscount                                       ", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other1 = newRate.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other1 :
                                _ValueComparison.IsUpdatedValue(transaction.Other1, transaction.Other1, newRate.Other1, newRate.Other1, "Other1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other2 = newRate.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other2 :
                                _ValueComparison.IsUpdatedValue(transaction.Other2, transaction.Other2, newRate.Other2, newRate.Other2, "Other2", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other3 = newRate.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other3 :
                                _ValueComparison.IsUpdatedValue(transaction.Other3, transaction.Other3, newRate.Other3, newRate.Other3, "Other3", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other4 = newRate.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other4 :
                                _ValueComparison.IsUpdatedValue(transaction.Other4, transaction.Other4, newRate.Other4, newRate.Other4, "Other4", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other5 = newRate.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other5 :
                                _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.AnnualIncentive = newRate.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.AnnualIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.AnnualIncentive, transaction.AnnualIncentive, newRate.AnnualIncentive, newRate.AnnualIncentive, "AnnualIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.HeadOfficeOverhead = newRate.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.HeadOfficeOverhead :
                                _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.ActualRate :
                                _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.PurchaseRate :
                                _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SaleRate = newRate.SaleRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SaleRate :
                                _ValueComparison.IsUpdatedValue(transaction.SaleRate, transaction.SaleRate, newRate.SaleRate, newRate.SaleRate, "SaleRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }

                }

                //Not Need to Update Because Only Saleman Rate is updated here
                //For Branch Purchase / Purchase Return
                //if ((header.Type == TransactionType.BIL || header.Type == TransactionType.PRN) && header.BranchCode != Constants.HEADOFFICE)
                //{
                //    foreach (var item in itemCodes)
                //    {
                //        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                //        foreach (var transaction in _requiredItems)
                //        {
                //            //Change Log Object
                //            ChangeLog ChangeLog = new ChangeLog();

                //            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);
                //            var oldRate = OldList.FirstOrDefault(x => x.ItemCode == item);

                //            //If Purchase is added on Rate Added in PriceList
                //            //Then we need to change it only.
                //            if (transaction.PurchaseRate == oldRate.SalemanRate)
                //            {
                //                if (transaction.PurchaseRate != newRate.SalemanRate)
                //                {
                //                    isSMChanged = true;
                //                    transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.SalemanRate, newRate.SalemanRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL");
                //                }

                //                if (header.Type == TransactionType.BIL && isSMChanged)
                //                {
                //                    var newCreditAmount = transaction.Quantity * transaction.PurchaseRate ?? 0;

                //                    transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                //                }

                //                if (header.Type == TransactionType.PRN && isSMChanged)
                //                {
                //                    var newDebitAmount = transaction.Quantity * transaction.PurchaseRate ?? 0;

                //                    transaction.DebitAmount = _ValueComparison.IsUpdatedValue(transaction.DebitAmount, transaction.DebitAmount, newDebitAmount, newDebitAmount, "DebitAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                //                }

                //                if (ChangeLog.Details.Count > 0)
                //                {
                //                    //For Tracking
                //                    transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                //                    transaction.ModificationDate = DateTime.UtcNow;

                //                    if (transaction.ChangeLogs == null)
                //                        transaction.ChangeLogs = new List<ChangeLog>();

                //                    ChangeLog.UpdatedBy = transaction.ModifiedBy;
                //                    transaction.ChangeLogs.Add(ChangeLog);

                //                    _dbContext.Transactions.Update(transaction);
                //                }
                //            }
                //        }
                //    }
                //}
                #endregion

                #region For HeadOffice
                //For HeadOffice Iss
                if ((header.Type == TransactionType.ISS) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.SalesmanCommission = newRate.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SalesmanCommission :
                                _ValueComparison.IsUpdatedValue(transaction.SalesmanCommission, transaction.SalesmanCommission, newRate.SalesmanCommission, newRate.SalesmanCommission, "SalesmanCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //Discount Fields
                            transaction.EarlyPaymentDiscount = newRate.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.EarlyPaymentDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RebateDiscount = newRate.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.RebateDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.RebateDiscount, transaction.RebateDiscount, newRate.RebateDiscount, newRate.RebateDiscount, "RebateDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SpecialDiscount = newRate.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SpecialDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SpecialDiscount, transaction.SpecialDiscount, newRate.SpecialDiscount, newRate.SpecialDiscount, "SpecialDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SlabDiscount = newRate.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SlabDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SlabDiscount, transaction.SlabDiscount, newRate.SlabDiscount, newRate.SlabDiscount, "SlabDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellInIncentive = newRate.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellInIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellInIncentive, transaction.SellInIncentive, newRate.SellInIncentive, newRate.SellInIncentive, "SellInIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellOutIncentive = newRate.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellOutIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellOutIncentive, transaction.SellOutIncentive, newRate.SellOutIncentive, newRate.SellOutIncentive, "SellOutIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.QuarterDiscount = newRate.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.QuarterDiscount :
                               _ValueComparison.IsUpdatedValue(transaction.QuarterDiscount, transaction.QuarterDiscount, newRate.QuarterDiscount, newRate.QuarterDiscount, "QuarterDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.TourDiscount = newRate.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.TourDiscount :
                              _ValueComparison.IsUpdatedValue(transaction.TourDiscount, transaction.TourDiscount, newRate.TourDiscount, newRate.TourDiscount, "TourDiscount                                       ", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other1 = newRate.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other1 :
                                _ValueComparison.IsUpdatedValue(transaction.Other1, transaction.Other1, newRate.Other1, newRate.Other1, "Other1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other2 = newRate.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other2 :
                                _ValueComparison.IsUpdatedValue(transaction.Other2, transaction.Other2, newRate.Other2, newRate.Other2, "Other2", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other3 = newRate.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other3 :
                                _ValueComparison.IsUpdatedValue(transaction.Other3, transaction.Other3, newRate.Other3, newRate.Other3, "Other3", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other4 = newRate.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other4 :
                                _ValueComparison.IsUpdatedValue(transaction.Other4, transaction.Other4, newRate.Other4, newRate.Other4, "Other4", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other5 = newRate.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other5 :
                                _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.AnnualIncentive = newRate.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.AnnualIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.AnnualIncentive, transaction.AnnualIncentive, newRate.AnnualIncentive, newRate.AnnualIncentive, "AnnualIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.HeadOfficeOverhead = newRate.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.HeadOfficeOverhead :
                                _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.ActualRate :
                                _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.PurchaseRate :
                              _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SaleRate = newRate.SaleRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SaleRate :
                                _ValueComparison.IsUpdatedValue(transaction.SaleRate, transaction.SaleRate, newRate.SaleRate, newRate.SaleRate, "SaleRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            //transaction.SaleRate = _ValueComparison.IsUpdatedValue(transaction.SaleRate, transaction.SaleRate, newRate.RetailRate, newRate.RetailRate, "SaleRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                //For HeadOffice Rec
                if ((header.Type == TransactionType.REC) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.SalesmanCommission = newRate.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SalesmanCommission :
                                _ValueComparison.IsUpdatedValue(transaction.SalesmanCommission, transaction.SalesmanCommission, newRate.SalesmanCommission, newRate.SalesmanCommission, "SalesmanCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //Discount Fields
                            transaction.EarlyPaymentDiscount = newRate.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.EarlyPaymentDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RebateDiscount = newRate.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.RebateDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.RebateDiscount, transaction.RebateDiscount, newRate.RebateDiscount, newRate.RebateDiscount, "RebateDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SpecialDiscount = newRate.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SpecialDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SpecialDiscount, transaction.SpecialDiscount, newRate.SpecialDiscount, newRate.SpecialDiscount, "SpecialDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SlabDiscount = newRate.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SlabDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SlabDiscount, transaction.SlabDiscount, newRate.SlabDiscount, newRate.SlabDiscount, "SlabDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellInIncentive = newRate.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellInIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellInIncentive, transaction.SellInIncentive, newRate.SellInIncentive, newRate.SellInIncentive, "SellInIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellOutIncentive = newRate.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellOutIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellOutIncentive, transaction.SellOutIncentive, newRate.SellOutIncentive, newRate.SellOutIncentive, "SellOutIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.QuarterDiscount = newRate.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.QuarterDiscount :
                               _ValueComparison.IsUpdatedValue(transaction.QuarterDiscount, transaction.QuarterDiscount, newRate.QuarterDiscount, newRate.QuarterDiscount, "QuarterDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.TourDiscount = newRate.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.TourDiscount :
                              _ValueComparison.IsUpdatedValue(transaction.TourDiscount, transaction.TourDiscount, newRate.TourDiscount, newRate.TourDiscount, "TourDiscount                                       ", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other1 = newRate.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other1 :
                                _ValueComparison.IsUpdatedValue(transaction.Other1, transaction.Other1, newRate.Other1, newRate.Other1, "Other1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other2 = newRate.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other2 :
                                _ValueComparison.IsUpdatedValue(transaction.Other2, transaction.Other2, newRate.Other2, newRate.Other2, "Other2", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other3 = newRate.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other3 :
                                _ValueComparison.IsUpdatedValue(transaction.Other3, transaction.Other3, newRate.Other3, newRate.Other3, "Other3", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other4 = newRate.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other4 :
                                _ValueComparison.IsUpdatedValue(transaction.Other4, transaction.Other4, newRate.Other4, newRate.Other4, "Other4", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other5 = newRate.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other5 :
                                _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.AnnualIncentive = newRate.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.AnnualIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.AnnualIncentive, transaction.AnnualIncentive, newRate.AnnualIncentive, newRate.AnnualIncentive, "AnnualIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.HeadOfficeOverhead = newRate.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.HeadOfficeOverhead :
                                _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.ActualRate :
                                _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.PurchaseRate :
                              _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SaleRate = newRate.SaleRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SaleRate :
                                _ValueComparison.IsUpdatedValue(transaction.SaleRate, transaction.SaleRate, newRate.SaleRate, newRate.SaleRate, "SaleRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //transaction.ActualRate = _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL");

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                #endregion

                _dbContext.Headers.Update(header);
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdateAllPurchaseTransactionsAccordingToUpdatedCostSheet(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateTime? From, DateTime? To, string? ApplicableField, string UserName, string TransactionNumber)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _requiredTransactions = new string[] {
                TransactionType.BIL,
            };

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.Headers
                                      //Not Include Head Office Purchase and Return                                                                                   //IsIncentiveApplicable
                                      //Both supplier ranges, same as the incentive reports - most purchases are
                                      //booked under 22-12 (STM ASSOCIATES) now, and those were never picked up
                                      //here, so a posted command could not reach them at all.
                                      .Where(x => x.BranchCode == Constants.HEADOFFICE &&
                                                  (x.ReferenceCode.StartsWith(Constants.REGISTERED_SUPPLIERS_ACCOUNT_RANGE) ||
                                                   x.ReferenceCode.StartsWith(Constants.ASSOCIATES_SUPPLIERS_ACCOUNT_RANGE)) &&
                                                  x.SalaryCode != Constants.NO)
                                      .Where(x => _requiredTransactions.Contains(x.Type))
                                      .Include(x => x.Transactions)
                                      .Include(x => x.Ledgers)
                                      .Where(x => x.Transactions.Any(x => itemCodes.Contains(x.ItemCode)))
                                      .WhereIf(From != null && (ApplicableField == null || ApplicableField == ApplicableDateField.TRANSACTION_DATE), x => x.TransactionDate.AddHours(_utcTimeOffset) >= From)
                                      .WhereIf(From != null && ApplicableField == ApplicableDateField.INVOICE_DATE, x => x.InvDate.Value.AddHours(_utcTimeOffset) >= From)
                                      .WhereIf(To != null && (ApplicableField == null || ApplicableField == ApplicableDateField.TRANSACTION_DATE), x => x.TransactionDate.AddHours(_utcTimeOffset) <= To)
                                      .WhereIf(To != null && ApplicableField == ApplicableDateField.INVOICE_DATE, x => x.InvDate.Value.AddHours(_utcTimeOffset) <= To)
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                var isPURChanged = false;

                #region For Transaction Entry
                //For HeadOffice Purchase
                if ((header.Type == TransactionType.BIL) && header.BranchCode == Constants.HEADOFFICE)
                {
                    foreach (var item in itemCodes)
                    {
                        var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                        foreach (var transaction in _requiredItems)
                        {
                            //Change Log Object
                            ChangeLog ChangeLog = new ChangeLog();

                            var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                            transaction.SalesmanCommission = newRate.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SalesmanCommission :
                                _ValueComparison.IsUpdatedValue(transaction.SalesmanCommission, transaction.SalesmanCommission, newRate.SalesmanCommission, newRate.SalesmanCommission, "SalesmanCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            //Discount Fields
                            transaction.EarlyPaymentDiscount = newRate.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.EarlyPaymentDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RebateDiscount = newRate.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.RebateDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.RebateDiscount, transaction.RebateDiscount, newRate.RebateDiscount, newRate.RebateDiscount, "RebateDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SpecialDiscount = newRate.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SpecialDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SpecialDiscount, transaction.SpecialDiscount, newRate.SpecialDiscount, newRate.SpecialDiscount, "SpecialDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SlabDiscount = newRate.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SlabDiscount :
                                _ValueComparison.IsUpdatedValue(transaction.SlabDiscount, transaction.SlabDiscount, newRate.SlabDiscount, newRate.SlabDiscount, "SlabDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellInIncentive = newRate.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellInIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellInIncentive, transaction.SellInIncentive, newRate.SellInIncentive, newRate.SellInIncentive, "SellInIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.SellOutIncentive = newRate.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.SellOutIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.SellOutIncentive, transaction.SellOutIncentive, newRate.SellOutIncentive, newRate.SellOutIncentive, "SellOutIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.QuarterDiscount = newRate.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                               transaction.QuarterDiscount :
                               _ValueComparison.IsUpdatedValue(transaction.QuarterDiscount, transaction.QuarterDiscount, newRate.QuarterDiscount, newRate.QuarterDiscount, "QuarterDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.TourDiscount = newRate.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                              transaction.TourDiscount :
                              _ValueComparison.IsUpdatedValue(transaction.TourDiscount, transaction.TourDiscount, newRate.TourDiscount, newRate.TourDiscount, "TourDiscount                                       ", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other1 = newRate.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other1 :
                                _ValueComparison.IsUpdatedValue(transaction.Other1, transaction.Other1, newRate.Other1, newRate.Other1, "Other1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other2 = newRate.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other2 :
                                _ValueComparison.IsUpdatedValue(transaction.Other2, transaction.Other2, newRate.Other2, newRate.Other2, "Other2", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other3 = newRate.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other3 :
                                _ValueComparison.IsUpdatedValue(transaction.Other3, transaction.Other3, newRate.Other3, newRate.Other3, "Other3", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other4 = newRate.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other4 :
                                _ValueComparison.IsUpdatedValue(transaction.Other4, transaction.Other4, newRate.Other4, newRate.Other4, "Other4", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.Other5 = newRate.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.Other5 :
                                _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.AnnualIncentive = newRate.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.AnnualIncentive :
                                _ValueComparison.IsUpdatedValue(transaction.AnnualIncentive, transaction.AnnualIncentive, newRate.AnnualIncentive, newRate.AnnualIncentive, "AnnualIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.HeadOfficeOverhead = newRate.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.HeadOfficeOverhead :
                                _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.ActualRate :
                                _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            transaction.RetailRate = newRate.RetailRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                transaction.RetailRate :
                                _ValueComparison.IsUpdatedValue(transaction.RetailRate, transaction.RetailRate, newRate.RetailRate, newRate.RetailRate, "RetailRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                            var _purchaseRateUpdateStatus = await _dbContext.GlobalVariables.FirstOrDefaultAsync(x => x.Key == Constants.IS_ENABLE_TO_UPDATE_PURCHASE_RATE_BY_COST_SHEET_KEY);

                            if (_purchaseRateUpdateStatus == null || _purchaseRateUpdateStatus.Value == Constants.YES)
                            {
                                if (transaction.PurchaseRate != newRate.PurchaseRate)
                                {
                                    if (newRate.PurchaseRate != Constants.VALUE_FOR_UNCHANGED_PRICE)
                                        isPURChanged = true;

                                    //transaction.PurchaseRate = _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                                    transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                    transaction.PurchaseRate :
                                    _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                                }

                                //Because in Purchase the Tax Amount is Added According to Total TaxAmount (TaxAmount * Quantity)
                                transaction.TaxAmount = newRate.SalesTax == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                    transaction.TaxAmount :
                                    _ValueComparison.IsUpdatedValue(transaction.TaxAmount, transaction.TaxAmount, (newRate.SalesTax * transaction.Quantity), (newRate.SalesTax * transaction.Quantity), "TaxAmount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                                transaction.TaxAmountPerUnit = newRate.SalesTax == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                    transaction.TaxAmountPerUnit :
                                    _ValueComparison.IsUpdatedValue(transaction.TaxAmountPerUnit, transaction.TaxAmountPerUnit, newRate.SalesTax, newRate.SalesTax, "TaxAmountPerUnit", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                                //Because in Purchase the IncomeTax Amount is Added According to Total IncomeTaxAmount (IncomeTax * Quantity)
                                transaction.IncomeTax = newRate.AdvanceIncomeTax == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                    transaction.IncomeTax :
                                    _ValueComparison.IsUpdatedValue(transaction.IncomeTax, transaction.IncomeTax, (newRate.AdvanceIncomeTax * transaction.Quantity), (newRate.AdvanceIncomeTax * transaction.Quantity), "IncomeTax", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                                transaction.IncomeTaxPerUnit = newRate.AdvanceIncomeTax == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                   transaction.IncomeTaxPerUnit :
                                   _ValueComparison.IsUpdatedValue(transaction.IncomeTaxPerUnit, transaction.IncomeTaxPerUnit, newRate.AdvanceIncomeTax, newRate.AdvanceIncomeTax, "IncomeTaxPerUnit", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                                //Because in Purchase the Discount Amount is Added According to Total DiscountAmount (Discount * Quantity)
                                transaction.DiscountAmount = newRate.DiscountOnInvoice == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                   transaction.DiscountAmount :
                                   _ValueComparison.IsUpdatedValue(transaction.DiscountAmount, transaction.DiscountAmount, (newRate.DiscountOnInvoice * transaction.Quantity), (newRate.DiscountOnInvoice * transaction.Quantity), "DiscountAmount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                                transaction.DiscountAmountPerUnit = newRate.DiscountOnInvoice == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                                  transaction.DiscountAmountPerUnit :
                                  _ValueComparison.IsUpdatedValue(transaction.DiscountAmountPerUnit, transaction.DiscountAmountPerUnit, newRate.DiscountOnInvoice, newRate.DiscountOnInvoice, "DiscountAmountPerUnit", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;
                            }

                            if (header.Type == TransactionType.BIL && isPURChanged)
                            {
                                var newCreditAmount = transaction.Quantity * transaction.PurchaseRate;

                                transaction.CreditAmount = _ValueComparison.IsUpdatedValue(transaction.CreditAmount, transaction.CreditAmount, newCreditAmount, newCreditAmount, "CreditAmount", ref ChangeLog, newRate.ItemCode, "DETAIL");
                            }

                            if (ChangeLog.Details.Count > 0)
                            {
                                //For Tracking
                                transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                                transaction.ModificationDate = DateTime.UtcNow;

                                if (transaction.ChangeLogs == null)
                                    transaction.ChangeLogs = new List<ChangeLog>();

                                ChangeLog.UpdatedBy = transaction.ModifiedBy;
                                transaction.ChangeLogs.Add(ChangeLog);

                                _dbContext.Transactions.Update(transaction);
                            }
                        }
                    }
                }
                #endregion

                //Update Ledger Entries
                if (isPURChanged)
                {
                    double TotalAmount = 0;
                    if ((header.Type == TransactionType.BIL) && isPURChanged)
                    {
                        TotalAmount = header.Transactions.Sum(x => x.CreditAmount);
                    }

                    #region Ledger Entry
                    foreach (var ledger in header.Ledgers)
                    {
                        if (ledger.DebitAmount != 0)
                            ledger.DebitAmount = TotalAmount;

                        if (ledger.CreditAmount != 0)
                            ledger.CreditAmount = TotalAmount;

                        //For Tracking
                        ledger.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                        ledger.ModificationDate = DateTime.UtcNow;
                    }
                    #endregion

                    #region Header Entry
                    if (header.Type == TransactionType.BIL && header.BranchCode == Constants.HEADOFFICE)
                    {
                        //Header  ChangeLog Object
                        ChangeLog headerChangeLog = new ChangeLog();

                        header.Total = _ValueComparison.IsUpdatedValue(header.Total, header.Total, TotalAmount, TotalAmount, "Total", ref headerChangeLog, "", "HEADER");

                        // Append headerChangeLog to ChangeLogs
                        if (headerChangeLog.Details.Count > 0)
                        {
                            if (header.ChangeLogs == null)
                                header.ChangeLogs = new List<ChangeLog>();

                            //For Tracking
                            header.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                            header.ModificationDate = DateTime.UtcNow;

                            headerChangeLog.UpdatedBy = header.ModifiedBy;
                            header.ChangeLogs.Add(headerChangeLog);
                        }
                    }
                    #endregion
                }

                _dbContext.Headers.Update(header);
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdateAllPreviousCostSheetAccordingToUpdatedCostSheet(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateOnly? From, DateOnly? To, string UserName, string TransactionNumber)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.PriceChangeHeaders
                                      //Here we need to update also Price Sheet because we are also saving all costing columns as it is in Price Sheet.
                                      .Where(x => (x.SheetType == PriceListSheetType.COST_SHEET || x.SheetType == PriceListSheetType.PRICE_SHEET) && x.CostSheetType == CostSheetType.POLICY)
                                      .Include(x => x.PriceChangeDetails)
                                      .Where(x => x.PriceChangeDetails.Any(x => itemCodes.Contains(x.ItemCode)))
                                      .WhereIf(From != null, x => DateOnly.FromDateTime(x.TransactionDate.AddHours(_utcTimeOffset)) >= From)
                                      .WhereIf(To != null, x => DateOnly.FromDateTime(x.TransactionDate.AddHours(_utcTimeOffset)) <= To)
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                #region For Transaction Entry
                foreach (var item in itemCodes)
                {
                    var _requiredItems = header.PriceChangeDetails.Where(x => x.ItemCode == item);

                    foreach (var transaction in _requiredItems)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                        transaction.MRPExlusiveOfSalesTax = newRate.MRPExlusiveOfSalesTax == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.MRPExlusiveOfSalesTax :
                            _ValueComparison.IsUpdatedValue(transaction.MRPExlusiveOfSalesTax, transaction.MRPExlusiveOfSalesTax, newRate.MRPExlusiveOfSalesTax, newRate.MRPExlusiveOfSalesTax, "MRPExlusiveOfSalesTax", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.SalesTax = newRate.SalesTax == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.SalesTax :
                            _ValueComparison.IsUpdatedValue(transaction.SalesTax, transaction.SalesTax, newRate.SalesTax, newRate.SalesTax, "SalesTax", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.RetailRate = newRate.RetailRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                           transaction.RetailRate :
                           _ValueComparison.IsUpdatedValue(transaction.RetailRate, transaction.RetailRate, newRate.RetailRate, newRate.RetailRate, "RetailRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.SaleRate = newRate.SaleRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                           transaction.SaleRate :
                           _ValueComparison.IsUpdatedValue(transaction.SaleRate, transaction.SaleRate, newRate.SaleRate, newRate.SaleRate, "SaleRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.DiscountOnInvoice = newRate.DiscountOnInvoice == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                           transaction.DiscountOnInvoice :
                           _ValueComparison.IsUpdatedValue(transaction.DiscountOnInvoice, transaction.DiscountOnInvoice, newRate.DiscountOnInvoice, newRate.DiscountOnInvoice, "DiscountOnInvoice", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.AdvanceIncomeTax = newRate.AdvanceIncomeTax == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.AdvanceIncomeTax :
                            _ValueComparison.IsUpdatedValue(transaction.AdvanceIncomeTax, transaction.AdvanceIncomeTax, newRate.AdvanceIncomeTax, newRate.AdvanceIncomeTax, "AdvanceIncomeTax", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.PurchaseRate = newRate.PurchaseRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                           transaction.PurchaseRate :
                           _ValueComparison.IsUpdatedValue(transaction.PurchaseRate, transaction.PurchaseRate, newRate.PurchaseRate, newRate.PurchaseRate, "PurchaseRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.SalesmanCommission = newRate.SalesmanCommission == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                           transaction.SalesmanCommission :
                           _ValueComparison.IsUpdatedValue(transaction.SalesmanCommission, transaction.SalesmanCommission, newRate.SalesmanCommission, newRate.SalesmanCommission, "SalesmanCommission", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        //Discount Fields
                        transaction.EarlyPaymentDiscount = newRate.EarlyPaymentDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.EarlyPaymentDiscount :
                            _ValueComparison.IsUpdatedValue(transaction.EarlyPaymentDiscount, transaction.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, newRate.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.RebateDiscount = newRate.RebateDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.RebateDiscount :
                            _ValueComparison.IsUpdatedValue(transaction.RebateDiscount, transaction.RebateDiscount, newRate.RebateDiscount, newRate.RebateDiscount, "RebateDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.SpecialDiscount = newRate.SpecialDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.SpecialDiscount :
                            _ValueComparison.IsUpdatedValue(transaction.SpecialDiscount, transaction.SpecialDiscount, newRate.SpecialDiscount, newRate.SpecialDiscount, "SpecialDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.SlabDiscount = newRate.SlabDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.SlabDiscount :
                            _ValueComparison.IsUpdatedValue(transaction.SlabDiscount, transaction.SlabDiscount, newRate.SlabDiscount, newRate.SlabDiscount, "SlabDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.SellInIncentive = newRate.SellInIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.SellInIncentive :
                            _ValueComparison.IsUpdatedValue(transaction.SellInIncentive, transaction.SellInIncentive, newRate.SellInIncentive, newRate.SellInIncentive, "SellInIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.SellOutIncentive = newRate.SellOutIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.SellOutIncentive :
                            _ValueComparison.IsUpdatedValue(transaction.SellOutIncentive, transaction.SellOutIncentive, newRate.SellOutIncentive, newRate.SellOutIncentive, "SellOutIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.QuarterDiscount = newRate.QuarterDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                           transaction.QuarterDiscount :
                           _ValueComparison.IsUpdatedValue(transaction.QuarterDiscount, transaction.QuarterDiscount, newRate.QuarterDiscount, newRate.QuarterDiscount, "QuarterDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.TourDiscount = newRate.TourDiscount == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                           transaction.TourDiscount :
                           _ValueComparison.IsUpdatedValue(transaction.TourDiscount, transaction.TourDiscount, newRate.TourDiscount, newRate.TourDiscount, "TourDiscount", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.Other1 = newRate.Other1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.Other1 :
                            _ValueComparison.IsUpdatedValue(transaction.Other1, transaction.Other1, newRate.Other1, newRate.Other1, "Other1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.Other2 = newRate.Other2 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.Other2 :
                            _ValueComparison.IsUpdatedValue(transaction.Other2, transaction.Other2, newRate.Other2, newRate.Other2, "Other2", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.Other3 = newRate.Other3 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.Other3 :
                            _ValueComparison.IsUpdatedValue(transaction.Other3, transaction.Other3, newRate.Other3, newRate.Other3, "Other3", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.Other4 = newRate.Other4 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.Other4 :
                            _ValueComparison.IsUpdatedValue(transaction.Other4, transaction.Other4, newRate.Other4, newRate.Other4, "Other4", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.Other5 = newRate.Other5 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.Other5 :
                            _ValueComparison.IsUpdatedValue(transaction.Other5, transaction.Other5, newRate.Other5, newRate.Other5, "Other5", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.AnnualIncentive = newRate.AnnualIncentive == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.AnnualIncentive :
                            _ValueComparison.IsUpdatedValue(transaction.AnnualIncentive, transaction.AnnualIncentive, newRate.AnnualIncentive, newRate.AnnualIncentive, "AnnualIncentive", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.HeadOfficeOverhead = newRate.HeadOfficeOverhead == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.HeadOfficeOverhead :
                            _ValueComparison.IsUpdatedValue(transaction.HeadOfficeOverhead, transaction.HeadOfficeOverhead, newRate.HeadOfficeOverhead, newRate.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.ActualRate = newRate.ActualRate == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.ActualRate :
                            _ValueComparison.IsUpdatedValue(transaction.ActualRate, transaction.ActualRate, newRate.ActualRate, newRate.ActualRate, "ActualRate", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        if (ChangeLog.Details.Count > 0)
                        {
                            //For Tracking
                            transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                            transaction.ModificationDate = DateTime.UtcNow;

                            if (transaction.ChangeLogs == null)
                                transaction.ChangeLogs = new List<ChangeLog>();

                            ChangeLog.UpdatedBy = transaction.ModifiedBy;
                            transaction.ChangeLogs.Add(ChangeLog);

                            _dbContext.PriceChangeDetails.Update(transaction);
                        }
                    }
                }
                #endregion

                _dbContext.PriceChangeHeaders.Update(header);
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdateAllSalesTransactionsAccordingToUpdatedTurnoverSheet(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateTime? From, DateTime? To, string UserName, string TransactionNumber)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _requiredTransactions = new string[] {
                TransactionType.INV,
                TransactionType.SRN,
            };

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.Headers
                                      .Where(x => _requiredTransactions.Contains(x.Type))
                                      .Include(x => x.Transactions)
                                      .Where(x => x.Transactions.Any(x => itemCodes.Contains(x.ItemCode)))
                                      .WhereIf(From != null, x => x.TransactionDate.AddHours(_utcTimeOffset) >= From)
                                      .WhereIf(To != null, x => x.TransactionDate.AddHours(_utcTimeOffset) <= To)
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                #region For Transaction Entry
                foreach (var item in itemCodes)
                {
                    var _requiredItems = header.Transactions.Where(x => x.ItemCode == item);

                    foreach (var transaction in _requiredItems)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                        transaction.SMTurnoverPercentage = newRate.SMTurnoverPercentage == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.SMTurnoverPercentage :
                            _ValueComparison.IsUpdatedValue(transaction.SMTurnoverPercentage, transaction.SMTurnoverPercentage, newRate.SMTurnoverPercentage, newRate.SMTurnoverPercentage, "SMTurnoverPercentage", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.BMTurnoverPercentage_Part1 = newRate.BMTurnoverPercentage_Part1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                          transaction.BMTurnoverPercentage_Part1 :
                          _ValueComparison.IsUpdatedValue(transaction.BMTurnoverPercentage_Part1, transaction.BMTurnoverPercentage_Part1, newRate.BMTurnoverPercentage_Part1, newRate.BMTurnoverPercentage_Part1, "BMTurnoverPercentage_Part1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        if (ChangeLog.Details.Count > 0)
                        {
                            //For Tracking
                            transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                            transaction.ModificationDate = DateTime.UtcNow;

                            if (transaction.ChangeLogs == null)
                                transaction.ChangeLogs = new List<ChangeLog>();

                            ChangeLog.UpdatedBy = transaction.ModifiedBy;
                            transaction.ChangeLogs.Add(ChangeLog);

                            _dbContext.Transactions.Update(transaction);
                        }
                    }
                }
                #endregion

                _dbContext.Headers.Update(header);
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdateAllPreviousTurnoverSheetAccordingToUpdatedTurnoverSheet(List<PriceChangeDetail> OldList, List<PriceChangeDetail> NewList, DateOnly? From, DateOnly? To, string UserName, string TransactionNumber)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var itemCodes = OldList.Select(y => y.ItemCode).ToList();

            var _existingEntity = await _dbContext.PriceChangeHeaders
                                      .Where(x => x.SheetType == PriceListSheetType.TURNOVER_SHEET && x.CostSheetType == CostSheetType.POLICY)
                                      .Include(x => x.PriceChangeDetails)
                                      .Where(x => x.PriceChangeDetails.Any(x => itemCodes.Contains(x.ItemCode)))
                                      .WhereIf(From != null, x => DateOnly.FromDateTime(x.TransactionDate.AddHours(_utcTimeOffset)) >= From)
                                      .WhereIf(To != null, x => DateOnly.FromDateTime(x.TransactionDate.AddHours(_utcTimeOffset)) <= To)
                                      .ToListAsync();

            foreach (var header in _existingEntity)
            {
                #region For Transaction Entry
                foreach (var item in itemCodes)
                {
                    var _requiredItems = header.PriceChangeDetails.Where(x => x.ItemCode == item);

                    foreach (var transaction in _requiredItems)
                    {
                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        var newRate = NewList.FirstOrDefault(x => x.ItemCode == item);

                        transaction.SMTurnoverPercentage = newRate.SMTurnoverPercentage == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.SMTurnoverPercentage :
                            _ValueComparison.IsUpdatedValue(transaction.SMTurnoverPercentage, transaction.SMTurnoverPercentage, newRate.SMTurnoverPercentage, newRate.SMTurnoverPercentage, "SMTurnoverPercentage", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        transaction.BMTurnoverPercentage_Part1 = newRate.BMTurnoverPercentage_Part1 == Constants.VALUE_FOR_UNCHANGED_PRICE ?
                            transaction.BMTurnoverPercentage_Part1 :
                            _ValueComparison.IsUpdatedValue(transaction.BMTurnoverPercentage_Part1, transaction.BMTurnoverPercentage_Part1, newRate.BMTurnoverPercentage_Part1, newRate.BMTurnoverPercentage_Part1, "BMTurnoverPercentage_Part1", ref ChangeLog, newRate.ItemCode, "DETAIL") ?? 0;

                        if (ChangeLog.Details.Count > 0)
                        {
                            //For Tracking
                            transaction.ModifiedBy = UserName + $" PRU-{TransactionNumber}";
                            transaction.ModificationDate = DateTime.UtcNow;

                            if (transaction.ChangeLogs == null)
                                transaction.ChangeLogs = new List<ChangeLog>();

                            ChangeLog.UpdatedBy = transaction.ModifiedBy;
                            transaction.ChangeLogs.Add(ChangeLog);

                            _dbContext.PriceChangeDetails.Update(transaction);
                        }
                    }
                }
                #endregion

                _dbContext.PriceChangeHeaders.Update(header);
            }

            var _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UpdatePriceListForLiveDataTransfer(ICollection<PriceChangeDetail> PriceChangeDetails)
        {
            var itemCodes = PriceChangeDetails.Select(y => y.ItemCode).ToList();
            var itemList = _dbContext.Items.Where(x => itemCodes.Contains(x.ItemCode));
            foreach (var item in itemList)
            {
                var requiredItem = PriceChangeDetails.FirstOrDefault(x => x.ItemCode == item.ItemCode);

                item.ActualRate = requiredItem.ActualRate;
                item.PurchaseRate = requiredItem.PurchaseRate;
                item.SalemanRate = requiredItem.SalemanRate;
                item.SaleRate = requiredItem.SaleRate;
                item.RetailRate = requiredItem.RetailRate;
                item.FixRate = requiredItem.FixRate;
                item.LockRate = requiredItem.LockRate;
                item.HalafRate = requiredItem.HalafRate;
                item.GroupRate = requiredItem.GroupRate;

                item.ModificationDate = DateTime.UtcNow;
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<PriceChangeHeader> Insert(PriceChangeHeader Entity)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    Entity.TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.CreationDate);
                    Entity.TransactionNumber = await GetTransactionNumber(Entity);

                    #region Handling Financial Year Updation
                    if (Entity.TransactionYear != _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now()))
                    {
                        if (UserSession.UserRole != Roles.SuperAdmin)
                            throw new Exception("Invalid Date! Only Current Financial Year date will be accepted.");
                    }
                    #endregion

                    //For Audit Log
                    Entity.TransactionDate = DateTime.UtcNow;

                    if (string.IsNullOrEmpty(Entity.CreatedBy))
                        Entity.CreatedBy = Common.UserSession.UserName;

                    foreach (var item in Entity.PriceChangeDetails)
                    {
                        item.TransactionYear = Entity.TransactionYear;
                        item.TransactionNumber = Entity.TransactionNumber;
                        item.CreationDate = Entity.CreationDate;
                        item.TransactionDate = Entity.TransactionDate;
                        item.CreatedBy = Entity.CreatedBy;
                        item.Status = Entity.Status;
                    }

                    await _dbContext.PriceChangeHeaders.AddAsync(Entity);
                    await _dbContext.SaveChangesAsync();

                    if (Entity.Status == (int)Status.Active)
                    {
                        //Update All Prices According to PriceChangeDetails
                        await UpdatePriceList(Entity.PriceChangeDetails);
                    }

                    await _dbContext.SingleInsertAsync(new UserActivityLog
                    {
                        BranchCode = Constants.HEADOFFICE,
                        Type = "ARC",
                        TransactionNumber = Entity.TransactionNumber,
                        TransactionYear = Entity.TransactionYear,
                        Username = Entity.CreatedBy,
                        Priority = Priority.Medium,
                        Description = $"ADDED NEW TRANSACTION OF ARC",
                    });

                    scope.Complete(); // Commit the transaction

                    return Entity;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }
        public async Task<PriceChangeHeader> Update(PriceChangeHeader Entity)
        {
            List<PriceChangeDetail> oldPrices = [];
            List<PriceChangeDetail> newPrices = [];
            bool isNewItemAdded = false;

            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();

            var _existingEntity = await _dbContext.PriceChangeHeaders
                                                  .IgnoreQueryFilters()
                                                  .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted))
                                                  .FirstOrDefaultAsync(x => x.Id == Entity.Id);

            if (_existingEntity == null)
                throw new Exception("Price List Not Found!");

            if (_existingEntity.IsPosted == true)
                throw new Exception("This transaction is posted, you can't edit!");

            #region User Edit Days Check
            var _userEditDays = (await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == UserSession.UserID)).EditDays;
            var _daysDifference = DateTime.UtcNow - _existingEntity.CreationDate;

            if (_daysDifference.Days > _userEditDays && _userEditDays > 0)
                throw new Exception($"You can only edit this transaction within {_userEditDays} days of its creation!");
            else if (_daysDifference.Days > _userEditDays && _userEditDays <= 0)
                throw new Exception($"You have no access to edit this transaction!");
            #endregion

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            #region Header Updation
            _existingEntity.CreationDate = _ValueComparison.IsUpdatedValue(_existingEntity.CreationDate, _existingEntity.CreationDate, Entity.CreationDate, Entity.CreationDate, "TransactionDate", ref headerChangeLog, "", "HEADER");

            _existingEntity.Description = _ValueComparison.IsUpdatedValue(_existingEntity.Description, _existingEntity.Description, Entity.Description, Entity.Description, "Description", ref headerChangeLog, "", "HEADER");
            _existingEntity.UpdatePricesOn = _ValueComparison.IsUpdatedValue(_existingEntity.UpdatePricesOn, _existingEntity.UpdatePricesOn, Entity.UpdatePricesOn, Entity.UpdatePricesOn, "UpdatePricesOn", ref headerChangeLog, "", "HEADER");
            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");
            #endregion

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = Common.UserSession.UserID;
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            foreach (var item in Entity.PriceChangeDetails)
            {
                item.TransactionNumber = Entity.TransactionNumber;
                item.TransactionYear = Entity.TransactionYear;
                item.CreationDate = Entity.CreationDate;
                item.Status = Entity.Status;
            }

            // Check if the collection has been changed
            if (!_existingEntity.PriceChangeDetails.SequenceEqual(Entity.PriceChangeDetails, new PriceChangeDetailComparer()))
            {
                //////                                    //////
                ///      Get all new or updated ledgers        ///
                //////                                    //////
                var newOrUpdatedDetail = Entity.PriceChangeDetails.Except(_existingEntity.PriceChangeDetails, new PriceChangeDetailComparer());

                List<PriceChangeDetail> _alreadyAddedDetails = new();
                _alreadyAddedDetails.AddRange(_existingEntity.PriceChangeDetails);

                // Add any new entities that were added to the collection
                // Update any entity that is updated in collection
                foreach (var detail in newOrUpdatedDetail)
                {
                    //Maintain Logs
                    var _existingDetail = _existingEntity.PriceChangeDetails.Where(x => x.Id == detail.Id).FirstOrDefault();

                    //Update Existing Entity
                    if (_existingDetail != null)
                    {
                        oldPrices.Add(new PriceChangeDetail
                        {
                            ItemCode = _existingDetail.ItemCode,
                            ActualRate = _existingDetail.ActualRate,
                            PurchaseRate = _existingDetail.PurchaseRate,
                            SalemanRate = _existingDetail.SalemanRate,
                            SaleRate = _existingDetail.SaleRate,
                            RetailRate = _existingDetail.RetailRate,
                            FixRate = _existingDetail.FixRate,
                            LockRate = _existingDetail.LockRate,
                            HalafRate = _existingDetail.HalafRate,
                            GroupRate = _existingDetail.GroupRate,
                        });

                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingDetail.CreationDate = _ValueComparison.IsUpdatedValue(_existingDetail.CreationDate, _existingDetail.CreationDate, detail.CreationDate, detail.CreationDate, "TransactionDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        if (_existingDetail.ItemCode != detail.ItemCode && _existingDetail.Status == (int)Status.Active)
                            throw new Exception("Item Code Change Not Allowed!");

                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Description = _ValueComparison.IsUpdatedValue(_existingDetail.Description, _existingDetail.Description, detail.Description, detail.Description, "Description", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.ActualRate = _ValueComparison.IsUpdatedValue(_existingDetail.ActualRate, _existingDetail.ActualRate, detail.ActualRate, detail.ActualRate, "ActualRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.PurchaseRate = _ValueComparison.IsUpdatedValue(_existingDetail.PurchaseRate, _existingDetail.PurchaseRate, detail.PurchaseRate, detail.PurchaseRate, "PurchaseRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        if (_existingDetail.SalemanRate != detail.SalemanRate)
                        {
                            //throw new Exception("Sorry! You cannot change SM Rate.");

                            var timeDifference = DateTime.UtcNow - _existingDetail.CreationDate;
                            if (timeDifference.TotalHours > 72 && Entity.ModifiedBy.ToUpper() != Roles.SAdmin)
                            {
                                throw new Exception("Sorry! You cannot change SM Rate after 3 Days.");
                            }
                        }

                        _existingDetail.SalemanRate = _ValueComparison.IsUpdatedValue(_existingDetail.SalemanRate, _existingDetail.SalemanRate, detail.SalemanRate, detail.SalemanRate, "SalemanRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SaleRate = _ValueComparison.IsUpdatedValue(_existingDetail.SaleRate, _existingDetail.SaleRate, detail.SaleRate, detail.SaleRate, "SaleRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.RetailRate = _ValueComparison.IsUpdatedValue(_existingDetail.RetailRate, _existingDetail.RetailRate, detail.RetailRate, detail.RetailRate, "RetailRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.FixRate = _ValueComparison.IsUpdatedValue(_existingDetail.FixRate, _existingDetail.FixRate, detail.FixRate, detail.FixRate, "FixRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.LockRate = _ValueComparison.IsUpdatedValue(_existingDetail.LockRate, _existingDetail.LockRate, detail.LockRate, detail.LockRate, "LockRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.HalafRate = _ValueComparison.IsUpdatedValue(_existingDetail.HalafRate, _existingDetail.HalafRate, detail.HalafRate, detail.HalafRate, "HalafRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.GroupRate = _ValueComparison.IsUpdatedValue(_existingDetail.GroupRate, _existingDetail.GroupRate, detail.GroupRate, detail.GroupRate, "GroupRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.PriceChangeDetails.Update(_existingDetail);

                        newPrices.Add(new PriceChangeDetail
                        {
                            ItemCode = _existingDetail.ItemCode,
                            ActualRate = _existingDetail.ActualRate,
                            PurchaseRate = _existingDetail.PurchaseRate,
                            SalemanRate = _existingDetail.SalemanRate,
                            SaleRate = _existingDetail.SaleRate,
                            RetailRate = _existingDetail.RetailRate,
                            FixRate = _existingDetail.FixRate,
                            LockRate = _existingDetail.LockRate,
                            HalafRate = _existingDetail.HalafRate,
                            GroupRate = _existingDetail.GroupRate,
                        });
                    }
                    else //Add new Entity
                    {
                        detail.TransactionDate = DateTime.UtcNow;
                        detail.CreatedBy = UserSession.UserID;

                        detail.ModificationDate = DateTime.UtcNow;
                        detail.ModifiedBy = _existingEntity.ModifiedBy;

                        detail.Status = Entity.Status;
                        //New Id will automatically assign to it.
                        detail.Id = 0;

                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Item - {detail.ItemCode} is Added.",
                            Type = ChangeLogType.ADD,
                            EntryType = "DETAIL"
                        });

                        _existingEntity.PriceChangeDetails.Add(detail);

                        isNewItemAdded = true;
                    }
                }

                // Remove any entities that were removed from the collection
                foreach (var item in _existingEntity.PriceChangeDetails.Except(Entity.PriceChangeDetails, new PriceChangeDetailComparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.PriceChangeDetails.Where(x => x.Id == item.Id).FirstOrDefault();

                    if (_detail.Status == (int)Status.Active)
                        throw new Exception($"Item - {item.ItemCode} Cannot be Removed!");

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Item - {item.ItemCode} is Removed.",
                        Type = ChangeLogType.DELETE,
                        EntryType = "DETAIL"
                    });

                    _dbContext.PriceChangeDetails.Update(_detail);
                }

                // Existing entities that have been edited will be updated with their new values when SaveChanges() is called
            }

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.PriceChangeHeaders.Update(_existingEntity);
            }

            var _result = await _dbContext.SaveChangesAsync();

            if (_result > 0)
            {
                ChangeLogInHeader.AddRange(ChangeLogInDetail);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = Constants.HEADOFFICE,
                    Type = "ARC",
                    TransactionNumber = _existingEntity.TransactionNumber,
                    TransactionYear = _existingEntity.TransactionYear,
                    Username = Entity.ModifiedBy,
                    Description = $"EDIT TRANSACTION OF ARC",
                    Priority = Priority.Medium,
                    ChangeLogs = ChangeLogInHeader
                });
            }

            if (Entity.Status == (int)Status.Active)
            {
                if (oldPrices.Count > 0)
                {
                    //Update All Prices According to PriceChangeDetails
                    await UpdatePriceList(Entity.PriceChangeDetails);
                    await UpdateAllTransactionsAccordingToUpdatedPriceList(oldPrices, newPrices, _existingEntity.CreationDate);
                }
                else if (isNewItemAdded)
                {
                    //Update All Prices According to PriceChangeDetails
                    await UpdatePriceList(Entity.PriceChangeDetails);
                }
            }

            return Entity;

        }

        #region COST SHEET
        public async Task<PriceChangeHeader> InsertCostSheet(PriceChangeHeader Entity)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    Entity.TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.CreationDate);
                    Entity.TransactionNumber = await GetTransactionNumber(Entity);

                    #region Handling Financial Year Updation
                    if (Entity.TransactionYear != _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now()))
                    {
                        if (UserSession.UserRole != Roles.SuperAdmin)
                            throw new Exception("Invalid Date! Only Current Financial Year date will be accepted.");
                    }
                    #endregion

                    //For Audit Log
                    Entity.TransactionDate = DateTime.UtcNow;

                    if (string.IsNullOrEmpty(Entity.CreatedBy))
                        Entity.CreatedBy = Common.UserSession.UserName;

                    List<PriceChangeDetail> newPrices = [];

                    foreach (var item in Entity.PriceChangeDetails)
                    {
                        item.TransactionYear = Entity.TransactionYear;
                        item.TransactionNumber = Entity.TransactionNumber;
                        item.CreationDate = Entity.CreationDate;
                        item.TransactionDate = Entity.TransactionDate;
                        item.CreatedBy = Entity.CreatedBy;
                        item.Status = Entity.Status;

                        newPrices.Add(new PriceChangeDetail
                        {
                            ItemCode = item.ItemCode,
                            MRPExlusiveOfSalesTax = item.MRPExlusiveOfSalesTax,
                            SalesTax = item.SalesTax,
                            RetailRate = item.RetailRate,
                            SaleRate = item.SaleRate,
                            DiscountOnInvoice = item.DiscountOnInvoice,
                            AdvanceIncomeTax = item.AdvanceIncomeTax,
                            PurchaseRate = item.PurchaseRate,
                            SalesmanCommission = item.SalesmanCommission,
                            EarlyPaymentDiscount = item.EarlyPaymentDiscount,
                            RebateDiscount = item.RebateDiscount,
                            SpecialDiscount = item.SpecialDiscount,
                            SlabDiscount = item.SlabDiscount,
                            SellInIncentive = item.SellInIncentive,
                            SellOutIncentive = item.SellOutIncentive,
                            QuarterDiscount = item.QuarterDiscount,
                            TourDiscount = item.TourDiscount,
                            Other1 = item.Other1,
                            Other2 = item.Other2,
                            Other3 = item.Other3,
                            Other4 = item.Other4,
                            Other5 = item.Other5,
                            Total = item.Total,
                            AnnualIncentive = item.AnnualIncentive,
                            TotalDiscount = item.TotalDiscount,
                            NetCost = item.NetCost,
                            HeadOfficeOverhead = item.HeadOfficeOverhead,
                            ActualRate = item.ActualRate,
                            SalemanRate = item.SalemanRate,
                            FixRate = item.FixRate,
                            LockRate = item.LockRate,
                            HalafRate = item.HalafRate,
                            GroupRate = item.GroupRate,

                            CashCommission = item.CashCommission,
                            FixCommission = item.FixCommission,

                            SMTurnoverPercentage = item.SMTurnoverPercentage,
                            BMTurnoverPercentage_Part1 = item.BMTurnoverPercentage_Part1,
                        });
                    }

                    await _dbContext.PriceChangeHeaders.AddAsync(Entity);
                    await _dbContext.SaveChangesAsync();

                    if (Entity.Status == (int)Status.Active)
                    {
                        await ApplySheet(Entity, newPrices, Entity.ModifiedBy);
                    }

                    await _dbContext.SingleInsertAsync(new UserActivityLog
                    {
                        BranchCode = Constants.HEADOFFICE,
                        Type = "ARC",
                        TransactionNumber = Entity.TransactionNumber,
                        TransactionYear = Entity.TransactionYear,
                        Username = Entity.CreatedBy,
                        Priority = Priority.Medium,
                        Description = $"ADDED NEW TRANSACTION OF ARC",
                    });

                    scope.Complete(); // Commit the transaction

                    return Entity;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }
        public async Task<PriceChangeHeader> UpdateCostSheet(PriceChangeHeader Entity)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            List<PriceChangeDetail> oldPrices = [];
            List<PriceChangeDetail> newPrices = [];
            bool isNewItemAdded = false;

            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();

            var _existingEntity = await _dbContext.PriceChangeHeaders
                                                  .IgnoreQueryFilters()
                                                  .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted))
                                                  .FirstOrDefaultAsync(x => x.Id == Entity.Id);

            if (_existingEntity == null)
                throw new Exception("Price List Not Found!");

            if (_existingEntity.IsPosted == true)
                throw new Exception("This transaction is posted, you can't edit!");

            #region User Edit Days Check
            var _userEditDays = (await _dbContext.Users.FirstOrDefaultAsync(x => x.Id == UserSession.UserID)).EditDays;
            var _daysDifference = DateTime.UtcNow - _existingEntity.CreationDate;

            if (_daysDifference.Days > _userEditDays && _userEditDays > 0)
                throw new Exception($"You can only edit this transaction within {_userEditDays} days of its creation!");
            else if (_daysDifference.Days > _userEditDays && _userEditDays <= 0)
                throw new Exception($"You have no access to edit this transaction!");
            #endregion

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            #region Header Updation
            _existingEntity.CreationDate = _ValueComparison.IsUpdatedValue(_existingEntity.CreationDate, _existingEntity.CreationDate, Entity.CreationDate, Entity.CreationDate, "TransactionDate", ref headerChangeLog, "", "HEADER");

            _existingEntity.Description = _ValueComparison.IsUpdatedValue(_existingEntity.Description, _existingEntity.Description, Entity.Description, Entity.Description, "Description", ref headerChangeLog, "", "HEADER");

            var _entityUpdatePricesOn = Entity.UpdatePricesOn?.AddHours(_utcTimeOffset);
            var _existingUpdatePricesOn = _existingEntity.UpdatePricesOn?.AddHours(_utcTimeOffset);

            _ValueComparison.IsUpdatedValue(_existingUpdatePricesOn, _existingUpdatePricesOn, _entityUpdatePricesOn, _entityUpdatePricesOn, "UpdatePricesOn", ref headerChangeLog, "", "HEADER");

            _existingEntity.UpdatePricesOn = Entity.UpdatePricesOn;

            _existingEntity.ApplicableFrom = _ValueComparison.IsUpdatedValue(_existingEntity.ApplicableFrom, _existingEntity.ApplicableFrom, Entity.ApplicableFrom, Entity.ApplicableFrom, "ApplicableFrom", ref headerChangeLog, "", "HEADER");
            _existingEntity.ApplicableTo = _ValueComparison.IsUpdatedValue(_existingEntity.ApplicableTo, _existingEntity.ApplicableTo, Entity.ApplicableTo, Entity.ApplicableTo, "ApplicableTo", ref headerChangeLog, "", "HEADER");
            _existingEntity.ApplicableDateField = _ValueComparison.IsUpdatedValue(_existingEntity.ApplicableDateField, _existingEntity.ApplicableDateField, Entity.ApplicableDateField, Entity.ApplicableDateField, "ApplicableDateField", ref headerChangeLog, "", "HEADER");
            _existingEntity.SheetType = _ValueComparison.IsUpdatedValue(_existingEntity.SheetType, _existingEntity.SheetType, Entity.SheetType, Entity.SheetType, "SheetType", ref headerChangeLog, "", "HEADER");

            _existingEntity.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(_existingEntity.HeadOfficeOverhead, _existingEntity.HeadOfficeOverhead, Entity.HeadOfficeOverhead, Entity.HeadOfficeOverhead, "HeadOfficeOverhead", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");
            #endregion

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = Common.UserSession.UserID;
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            foreach (var item in Entity.PriceChangeDetails)
            {
                item.TransactionNumber = Entity.TransactionNumber;
                item.TransactionYear = Entity.TransactionYear;
                item.CreationDate = Entity.CreationDate;
                item.Status = Entity.Status;
            }

            // Check if the collection has been changed
            if (!_existingEntity.PriceChangeDetails.SequenceEqual(Entity.PriceChangeDetails, new PriceChangeDetailComparer()))
            {
                //////                                    //////
                ///      Get all new or updated ledgers        ///
                //////                                    //////
                var newOrUpdatedDetail = Entity.PriceChangeDetails.Except(_existingEntity.PriceChangeDetails, new PriceChangeDetailComparer());

                List<PriceChangeDetail> _alreadyAddedDetails = new();
                _alreadyAddedDetails.AddRange(_existingEntity.PriceChangeDetails);

                // Add any new entities that were added to the collection
                // Update any entity that is updated in collection
                foreach (var detail in newOrUpdatedDetail)
                {
                    //Maintain Logs
                    var _existingDetail = _existingEntity.PriceChangeDetails.Where(x => x.Id == detail.Id).FirstOrDefault();

                    //Update Existing Entity
                    if (_existingDetail != null)
                    {
                        oldPrices.Add(new PriceChangeDetail
                        {
                            ItemCode = _existingDetail.ItemCode,
                            MRPExlusiveOfSalesTax = _existingDetail.MRPExlusiveOfSalesTax,
                            SalesTax = _existingDetail.SalesTax,
                            RetailRate = _existingDetail.RetailRate,
                            SaleRate = _existingDetail.SaleRate,
                            DiscountOnInvoice = _existingDetail.DiscountOnInvoice,
                            AdvanceIncomeTax = _existingDetail.AdvanceIncomeTax,
                            PurchaseRate = _existingDetail.PurchaseRate,
                            SalesmanCommission = _existingDetail.SalesmanCommission,
                            EarlyPaymentDiscount = _existingDetail.EarlyPaymentDiscount,
                            RebateDiscount = _existingDetail.RebateDiscount,
                            SpecialDiscount = _existingDetail.SpecialDiscount,
                            SlabDiscount = _existingDetail.SlabDiscount,
                            SellInIncentive = _existingDetail.SellInIncentive,
                            SellOutIncentive = _existingDetail.SellOutIncentive,
                            QuarterDiscount = _existingDetail.QuarterDiscount,
                            TourDiscount = _existingDetail.TourDiscount,
                            Other1 = _existingDetail.Other1,
                            Other2 = _existingDetail.Other2,
                            Other3 = _existingDetail.Other3,
                            Other4 = _existingDetail.Other4,
                            Other5 = _existingDetail.Other5,
                            Total = _existingDetail.Total,
                            AnnualIncentive = _existingDetail.AnnualIncentive,
                            TotalDiscount = _existingDetail.TotalDiscount,
                            NetCost = _existingDetail.NetCost,
                            HeadOfficeOverhead = _existingDetail.HeadOfficeOverhead,
                            ActualRate = _existingDetail.ActualRate,
                            SalemanRate = _existingDetail.SalemanRate,
                            FixRate = _existingDetail.FixRate,
                            LockRate = _existingDetail.LockRate,
                            HalafRate = _existingDetail.HalafRate,
                            GroupRate = _existingDetail.GroupRate,

                            CashCommission = _existingDetail.CashCommission,
                            FixCommission = _existingDetail.FixCommission,

                            BMTurnoverPercentage_Part1 = _existingDetail.BMTurnoverPercentage_Part1,
                            SMTurnoverPercentage = _existingDetail.SMTurnoverPercentage,
                        });

                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingDetail.CreationDate = _ValueComparison.IsUpdatedValue(_existingDetail.CreationDate, _existingDetail.CreationDate, detail.CreationDate, detail.CreationDate, "TransactionDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        if (_existingDetail.ItemCode != detail.ItemCode && _existingDetail.Status == (int)Status.Active)
                            throw new Exception("Item Code Change Not Allowed!");

                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Description = _ValueComparison.IsUpdatedValue(_existingDetail.Description, _existingDetail.Description, detail.Description, detail.Description, "Description", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.MRPExlusiveOfSalesTax = _ValueComparison.IsUpdatedValue(_existingDetail.MRPExlusiveOfSalesTax, _existingDetail.MRPExlusiveOfSalesTax, detail.MRPExlusiveOfSalesTax, detail.MRPExlusiveOfSalesTax, "MRPExlusiveOfSalesTax", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SalesTax = _ValueComparison.IsUpdatedValue(_existingDetail.SalesTax, _existingDetail.SalesTax, detail.SalesTax, detail.SalesTax, "SalesTax", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.RetailRate = _ValueComparison.IsUpdatedValue(_existingDetail.RetailRate, _existingDetail.RetailRate, detail.RetailRate, detail.RetailRate, "RetailRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SaleRate = _ValueComparison.IsUpdatedValue(_existingDetail.SaleRate, _existingDetail.SaleRate, detail.SaleRate, detail.SaleRate, "SaleRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.DiscountOnInvoice = _ValueComparison.IsUpdatedValue(_existingDetail.DiscountOnInvoice, _existingDetail.DiscountOnInvoice, detail.DiscountOnInvoice, detail.DiscountOnInvoice, "DiscountOnInvoice", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.AdvanceIncomeTax = _ValueComparison.IsUpdatedValue(_existingDetail.AdvanceIncomeTax, _existingDetail.AdvanceIncomeTax, detail.AdvanceIncomeTax, detail.AdvanceIncomeTax, "AdvanceIncomeTax", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.PurchaseRate = _ValueComparison.IsUpdatedValue(_existingDetail.PurchaseRate, _existingDetail.PurchaseRate, detail.PurchaseRate, detail.PurchaseRate, "PurchaseRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SalesmanCommission = _ValueComparison.IsUpdatedValue(_existingDetail.SalesmanCommission, _existingDetail.SalesmanCommission, detail.SalesmanCommission, detail.SalesmanCommission, "SalesmanCommission", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.EarlyPaymentDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.EarlyPaymentDiscount, _existingDetail.EarlyPaymentDiscount, detail.EarlyPaymentDiscount, detail.EarlyPaymentDiscount, "EarlyPaymentDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.RebateDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.RebateDiscount, _existingDetail.RebateDiscount, detail.RebateDiscount, detail.RebateDiscount, "RebateDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SpecialDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.SpecialDiscount, _existingDetail.SpecialDiscount, detail.SpecialDiscount, detail.SpecialDiscount, "SpecialDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SlabDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.SlabDiscount, _existingDetail.SlabDiscount, detail.SlabDiscount, detail.SlabDiscount, "SlabDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SellInIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.SellInIncentive, _existingDetail.SellInIncentive, detail.SellInIncentive, detail.SellInIncentive, "SellInIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.SellOutIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.SellOutIncentive, _existingDetail.SellOutIncentive, detail.SellOutIncentive, detail.SellOutIncentive, "SellOutIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.QuarterDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.QuarterDiscount, _existingDetail.QuarterDiscount, detail.QuarterDiscount, detail.QuarterDiscount, "QuarterDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.TourDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.TourDiscount, _existingDetail.TourDiscount, detail.TourDiscount, detail.TourDiscount, "TourDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other1 = _ValueComparison.IsUpdatedValue(_existingDetail.Other1, _existingDetail.Other1, detail.Other1, detail.Other1, "Other1", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other2 = _ValueComparison.IsUpdatedValue(_existingDetail.Other2, _existingDetail.Other2, detail.Other2, detail.Other2, "Other2", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other3 = _ValueComparison.IsUpdatedValue(_existingDetail.Other3, _existingDetail.Other3, detail.Other3, detail.Other3, "Other3", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other4 = _ValueComparison.IsUpdatedValue(_existingDetail.Other4, _existingDetail.Other4, detail.Other4, detail.Other4, "Other4", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Other5 = _ValueComparison.IsUpdatedValue(_existingDetail.Other5, _existingDetail.Other5, detail.Other5, detail.Other5, "Other5", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Total = _ValueComparison.IsUpdatedValue(_existingDetail.Total, _existingDetail.Total, detail.Total, detail.Total, "Total", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.AnnualIncentive = _ValueComparison.IsUpdatedValue(_existingDetail.AnnualIncentive, _existingDetail.AnnualIncentive, detail.AnnualIncentive, detail.AnnualIncentive, "AnnualIncentive", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.TotalDiscount = _ValueComparison.IsUpdatedValue(_existingDetail.TotalDiscount, _existingDetail.TotalDiscount, detail.TotalDiscount, detail.TotalDiscount, "TotalDiscount", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.NetCost = _ValueComparison.IsUpdatedValue(_existingDetail.NetCost, _existingDetail.NetCost, detail.NetCost, detail.NetCost, "NetCost", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.HeadOfficeOverhead = _ValueComparison.IsUpdatedValue(_existingDetail.HeadOfficeOverhead, _existingDetail.HeadOfficeOverhead, detail.HeadOfficeOverhead, detail.HeadOfficeOverhead, "HeadOfficeOverhead", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.ActualRate = _ValueComparison.IsUpdatedValue(_existingDetail.ActualRate, _existingDetail.ActualRate, detail.ActualRate, detail.ActualRate, "ActualRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        if (_existingDetail.SalemanRate != detail.SalemanRate)
                        {
                            //throw new Exception("Sorry! You cannot change SM Rate.");

                            var timeDifference = DateTime.UtcNow - _existingDetail.CreationDate;
                            if (timeDifference.TotalHours > 72 && Entity.ModifiedBy.ToUpper() != Roles.SAdmin)
                            {
                                throw new Exception("Sorry! You cannot change SM Rate after 3 Days.");
                            }
                        }

                        _existingDetail.SalemanRate = _ValueComparison.IsUpdatedValue(_existingDetail.SalemanRate, _existingDetail.SalemanRate, detail.SalemanRate, detail.SalemanRate, "SalemanRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.FixRate = _ValueComparison.IsUpdatedValue(_existingDetail.FixRate, _existingDetail.FixRate, detail.FixRate, detail.FixRate, "FixRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.HalafRate = _ValueComparison.IsUpdatedValue(_existingDetail.HalafRate, _existingDetail.HalafRate, detail.HalafRate, detail.HalafRate, "HalafRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.LockRate = _ValueComparison.IsUpdatedValue(_existingDetail.LockRate, _existingDetail.LockRate, detail.LockRate, detail.LockRate, "LockRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.GroupRate = _ValueComparison.IsUpdatedValue(_existingDetail.GroupRate, _existingDetail.GroupRate, detail.GroupRate, detail.GroupRate, "GroupRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        if (_existingDetail.CashCommission != detail.CashCommission)
                        {
                            var timeDifference = DateTime.UtcNow - _existingDetail.CreationDate;
                            if (timeDifference.TotalHours > 72 && Entity.ModifiedBy.ToUpper() != Roles.SAdmin)
                            {
                                throw new Exception("Sorry! You cannot change Cash Commission after 3 Days.");
                            }
                        }
                        if (_existingDetail.FixCommission != detail.FixCommission)
                        {
                            var timeDifference = DateTime.UtcNow - _existingDetail.CreationDate;
                            if (timeDifference.TotalHours > 72 && Entity.ModifiedBy.ToUpper() != Roles.SAdmin)
                            {
                                throw new Exception("Sorry! You cannot change Fix Commission after 3 Days.");
                            }
                        }
                        _existingDetail.CashCommission = _ValueComparison.IsUpdatedValue(_existingDetail.CashCommission, _existingDetail.CashCommission, detail.CashCommission, detail.CashCommission, "CashCommission", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.FixCommission = _ValueComparison.IsUpdatedValue(_existingDetail.FixCommission, _existingDetail.FixCommission, detail.FixCommission, detail.FixCommission, "FixCommission", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.SMTurnoverPercentage = _ValueComparison.IsUpdatedValue(_existingDetail.SMTurnoverPercentage, _existingDetail.SMTurnoverPercentage, detail.SMTurnoverPercentage, detail.SMTurnoverPercentage, "SMTurnoverPercentage", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.BMTurnoverPercentage_Part1 = _ValueComparison.IsUpdatedValue(_existingDetail.BMTurnoverPercentage_Part1, _existingDetail.BMTurnoverPercentage_Part1, detail.BMTurnoverPercentage_Part1, detail.BMTurnoverPercentage_Part1, "BMTurnoverPercentage_Part1", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.PriceChangeDetails.Update(_existingDetail);

                        newPrices.Add(new PriceChangeDetail
                        {
                            ItemCode = _existingDetail.ItemCode,
                            MRPExlusiveOfSalesTax = _existingDetail.MRPExlusiveOfSalesTax,
                            SalesTax = _existingDetail.SalesTax,
                            RetailRate = _existingDetail.RetailRate,
                            SaleRate = _existingDetail.SaleRate,
                            DiscountOnInvoice = _existingDetail.DiscountOnInvoice,
                            AdvanceIncomeTax = _existingDetail.AdvanceIncomeTax,
                            PurchaseRate = _existingDetail.PurchaseRate,
                            SalesmanCommission = _existingDetail.PurchaseRate,
                            EarlyPaymentDiscount = _existingDetail.EarlyPaymentDiscount,
                            RebateDiscount = _existingDetail.RebateDiscount,
                            SpecialDiscount = _existingDetail.SpecialDiscount,
                            SlabDiscount = _existingDetail.SlabDiscount,
                            SellInIncentive = _existingDetail.SellInIncentive,
                            SellOutIncentive = _existingDetail.SellOutIncentive,
                            QuarterDiscount = _existingDetail.QuarterDiscount,
                            TourDiscount = _existingDetail.TourDiscount,
                            Other1 = _existingDetail.Other1,
                            Other2 = _existingDetail.Other2,
                            Other3 = _existingDetail.Other3,
                            Other4 = _existingDetail.Other4,
                            Other5 = _existingDetail.Other5,
                            Total = _existingDetail.Total,
                            AnnualIncentive = _existingDetail.AnnualIncentive,
                            TotalDiscount = _existingDetail.TotalDiscount,
                            NetCost = _existingDetail.NetCost,
                            HeadOfficeOverhead = _existingDetail.HeadOfficeOverhead,
                            ActualRate = _existingDetail.ActualRate,
                            SalemanRate = _existingDetail.SalemanRate,
                            FixRate = _existingDetail.FixRate,
                            LockRate = _existingDetail.LockRate,
                            HalafRate = _existingDetail.HalafRate,
                            GroupRate = _existingDetail.GroupRate,

                            CashCommission = _existingDetail.CashCommission,
                            FixCommission = _existingDetail.FixCommission,

                            BMTurnoverPercentage_Part1 = _existingDetail.BMTurnoverPercentage_Part1,
                            SMTurnoverPercentage = _existingDetail.SMTurnoverPercentage,
                        });
                    }
                    else //Add new Entity
                    {
                        detail.TransactionDate = DateTime.UtcNow;
                        detail.CreatedBy = UserSession.UserID;

                        detail.ModificationDate = DateTime.UtcNow;
                        detail.ModifiedBy = _existingEntity.ModifiedBy;

                        detail.Status = Entity.Status;
                        //New Id will automatically assign to it.
                        detail.Id = 0;

                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Item - {detail.ItemCode} is Added.",
                            Type = ChangeLogType.ADD,
                            EntryType = "DETAIL"
                        });

                        _existingEntity.PriceChangeDetails.Add(detail);

                        isNewItemAdded = true;
                    }
                }

                // Remove any entities that were removed from the collection
                foreach (var item in _existingEntity.PriceChangeDetails.Except(Entity.PriceChangeDetails, new PriceChangeDetailComparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.PriceChangeDetails.Where(x => x.Id == item.Id).FirstOrDefault();

                    if (_detail.Status == (int)Status.Active)
                        throw new Exception($"Item - {item.ItemCode} Cannot be Removed!");

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Item - {item.ItemCode} is Removed.",
                        Type = ChangeLogType.DELETE,
                        EntryType = "DETAIL"
                    });

                    _dbContext.PriceChangeDetails.Update(_detail);
                }

                // Existing entities that have been edited will be updated with their new values when SaveChanges() is called
            }

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.PriceChangeHeaders.Update(_existingEntity);
            }

            var _result = await _dbContext.SaveChangesAsync();

            if (_result > 0)
            {
                ChangeLogInHeader.AddRange(ChangeLogInDetail);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = Constants.HEADOFFICE,
                    Type = "ARC",
                    TransactionNumber = _existingEntity.TransactionNumber,
                    TransactionYear = _existingEntity.TransactionYear,
                    Username = Entity.ModifiedBy,
                    Description = $"EDIT TRANSACTION OF ARC",
                    Priority = Priority.Medium,
                    ChangeLogs = ChangeLogInHeader
                });
            }

            if (Entity.Status == (int)Status.Active)
            {
                if (Entity.SheetType == PriceListSheetType.COST_SHEET && Entity.CostSheetType == CostSheetType.POLICY)
                {
                    //Update All Prices According to PriceChangeDetails
                    await UpdateCostColumnsInItems(Entity.PriceChangeDetails);
                }

                if (Entity.SheetType == PriceListSheetType.PRICE_SHEET)
                {
                    //Update According to PriceChangeDetails
                    await UpdatePricesInItems(Entity.PriceChangeDetails);
                }

                if (Entity.SheetType == PriceListSheetType.COMMISSION_SHEET)
                {
                    //Update According to PriceChangeDetails
                    await UpdateCommissionInItems(Entity.PriceChangeDetails);
                }

                if (Entity.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET)
                {
                    //Update According to PriceChangeDetails
                    await UpdateLocalCost_PriceList(Entity.PriceChangeDetails);
                }

                if (Entity.SheetType == PriceListSheetType.TURNOVER_SHEET)
                {
                    //Update According to PriceChangeDetails
                    await UpdateTurnover_PriceList(Entity.PriceChangeDetails);
                }


                if (oldPrices.Count > 0)
                {
                    if (Entity.SheetType == PriceListSheetType.COST_SHEET && Entity.CostSheetType == CostSheetType.POLICY)
                    {
                        await UpdateAllTransactionsAccordingToApplicableDate_ForCostSheet(oldPrices, newPrices, _existingEntity.CreationDate.AddHours(_utcTimeOffset), null, Entity.ModifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
                        await UpdateAllPurchaseTransactionsAccordingToUpdatedCostSheet(oldPrices, newPrices, _existingEntity.CreationDate.AddHours(_utcTimeOffset), null, ApplicableDateField.TRANSACTION_DATE, Entity.ModifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
                    }
                    else if (Entity.SheetType == PriceListSheetType.PRICE_SHEET || Entity.SheetType == PriceListSheetType.COMMISSION_SHEET)
                    {
                        await UpdateAllTransactionsAccordingToUpdatedItemPricing(oldPrices, newPrices, _existingEntity.CreationDate.AddHours(_utcTimeOffset), null, Entity.ModifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
                    }
                    else if (Entity.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET)
                    {
                        await UpdateAllTransactionsAccordingToUpdatedLocalItemPricing(oldPrices, newPrices, _existingEntity.CreationDate.AddHours(_utcTimeOffset), null, Entity.ModifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
                    }
                    if (Entity.SheetType == PriceListSheetType.TURNOVER_SHEET && Entity.CostSheetType == CostSheetType.POLICY)
                    {
                        await UpdateAllSalesTransactionsAccordingToUpdatedTurnoverSheet(newPrices, newPrices, _existingEntity.CreationDate.AddHours(_utcTimeOffset), null, Entity.ModifiedBy, Entity.SheetType + "-" + Entity.TransactionNumber);
                    }
                }
            }

            return Entity;
        }
        #endregion

        #region WEB SHEET
        public async Task<PriceChangeHeader> InsertWebSheet(PriceChangeHeader Entity)
        {
            using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    Entity.TransactionYear = _FinancialYear.GetCurrentFinancialYearFromDate(Entity.CreationDate);
                    Entity.TransactionNumber = await GetTransactionNumber(Entity);

                    #region Handling Financial Year Updation
                    if (Entity.TransactionYear != _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now()))
                    {
                        if (UserSession.UserRole != Roles.SuperAdmin)
                            throw new Exception("Invalid Date! Only Current Financial Year date will be accepted.");
                    }
                    #endregion

                    //For Audit Log
                    Entity.TransactionDate = DateTime.UtcNow;

                    if (string.IsNullOrEmpty(Entity.CreatedBy))
                        Entity.CreatedBy = Common.UserSession.UserName;

                    List<PriceChangeDetail> newPrices = [];

                    foreach (var item in Entity.PriceChangeDetails)
                    {
                        item.TransactionYear = Entity.TransactionYear;
                        item.TransactionNumber = Entity.TransactionNumber;
                        item.CreationDate = Entity.CreationDate;
                        item.TransactionDate = Entity.TransactionDate;
                        item.CreatedBy = Entity.CreatedBy;
                        item.Status = Entity.Status;
                    }

                    await _dbContext.PriceChangeHeaders.AddAsync(Entity);
                    await _dbContext.SaveChangesAsync();

                    if (Entity.Status == (int)Status.Active)
                    {
                        //Update All Prices According to PriceChangeDetails
                        await UpdateWebRateList(Entity.PriceChangeDetails);
                    }

                    await _dbContext.SingleInsertAsync(new UserActivityLog
                    {
                        BranchCode = Constants.HEADOFFICE,
                        Type = "ARC",
                        TransactionNumber = Entity.TransactionNumber,
                        TransactionYear = Entity.TransactionYear,
                        Username = Entity.CreatedBy,
                        Priority = Priority.Medium,
                        Description = $"ADDED NEW TRANSACTION OF ARC",
                    });

                    scope.Complete(); // Commit the transaction

                    return Entity;
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }
            }
        }
        public async Task<PriceChangeHeader> UpdateWebSheet(PriceChangeHeader Entity)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            List<PriceChangeDetail> oldPrices = [];
            List<PriceChangeDetail> newPrices = [];
            bool isNewItemAdded = false;

            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();
            List<ChangeLogDetail> ChangeLogInDetail = new();

            var _existingEntity = await _dbContext.PriceChangeHeaders
                                                  .IgnoreQueryFilters()
                                                  .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted))
                                                  .FirstOrDefaultAsync(x => x.Id == Entity.Id);

            if (_existingEntity == null)
                throw new Exception("Price List Not Found!");

            if (_existingEntity.IsPosted == true)
                throw new Exception("This transaction is posted, you can't edit!");

            #region User Edit Days Check
            var _userEditDays = (await _dbContext.Users.FirstOrDefaultAsync(x => x.NormalizedUserName == Entity.ModifiedBy.ToUpper())).EditDays;
            var _daysDifference = DateTime.UtcNow - _existingEntity.CreationDate;

            if (_daysDifference.Days > _userEditDays && _userEditDays > 0)
                throw new Exception($"You can only edit this transaction within {_userEditDays} days of its creation!");
            else if (_daysDifference.Days > _userEditDays && _userEditDays <= 0)
                throw new Exception($"You have no access to edit this transaction!");
            #endregion

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            #region Header Updation
            _existingEntity.CreationDate = _ValueComparison.IsUpdatedValue(_existingEntity.CreationDate, _existingEntity.CreationDate, Entity.CreationDate, Entity.CreationDate, "TransactionDate", ref headerChangeLog, "", "HEADER");

            _existingEntity.Description = _ValueComparison.IsUpdatedValue(_existingEntity.Description, _existingEntity.Description, Entity.Description, Entity.Description, "Description", ref headerChangeLog, "", "HEADER");
            _existingEntity.UpdatePricesOn = _ValueComparison.IsUpdatedValue(_existingEntity.UpdatePricesOn, _existingEntity.UpdatePricesOn, Entity.UpdatePricesOn, Entity.UpdatePricesOn, "UpdatePricesOn", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");
            #endregion

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = Common.UserSession.UserID;
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            foreach (var item in Entity.PriceChangeDetails)
            {
                item.TransactionNumber = Entity.TransactionNumber;
                item.TransactionYear = Entity.TransactionYear;
                item.CreationDate = Entity.CreationDate;
                item.Status = Entity.Status;
            }

            // Check if the collection has been changed
            if (!_existingEntity.PriceChangeDetails.SequenceEqual(Entity.PriceChangeDetails, new PriceChangeDetailComparer()))
            {
                //////                                    //////
                ///      Get all new or updated ledgers        ///
                //////                                    //////
                var newOrUpdatedDetail = Entity.PriceChangeDetails.Except(_existingEntity.PriceChangeDetails, new PriceChangeDetailComparer());

                List<PriceChangeDetail> _alreadyAddedDetails = new();
                _alreadyAddedDetails.AddRange(_existingEntity.PriceChangeDetails);

                // Add any new entities that were added to the collection
                // Update any entity that is updated in collection
                foreach (var detail in newOrUpdatedDetail)
                {
                    //Maintain Logs
                    var _existingDetail = _existingEntity.PriceChangeDetails.Where(x => x.Id == detail.Id).FirstOrDefault();

                    //Update Existing Entity
                    if (_existingDetail != null)
                    {
                        oldPrices.Add(new PriceChangeDetail
                        {
                            ItemCode = _existingDetail.ItemCode,
                            WebRate = _existingDetail.WebRate,
                            WebDiscountRate = _existingDetail.WebDiscountRate,
                        });

                        //Change Log Object
                        ChangeLog ChangeLog = new ChangeLog();

                        _existingDetail.CreationDate = _ValueComparison.IsUpdatedValue(_existingDetail.CreationDate, _existingDetail.CreationDate, detail.CreationDate, detail.CreationDate, "TransactionDate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        if (_existingDetail.ItemCode != detail.ItemCode && _existingDetail.Status == (int)Status.Active)
                            throw new Exception("Item Code Change Not Allowed!");

                        _existingDetail.ItemCode = _ValueComparison.IsUpdatedValue(_existingDetail.ItemCode, _existingDetail.ItemCode, detail.ItemCode, detail.ItemCode, "ItemCode", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.Description = _ValueComparison.IsUpdatedValue(_existingDetail.Description, _existingDetail.Description, detail.Description, detail.Description, "Description", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.WebRate = _ValueComparison.IsUpdatedValue(_existingDetail.WebRate, _existingDetail.WebRate, detail.WebRate, detail.WebRate, "WebRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");
                        _existingDetail.WebDiscountRate = _ValueComparison.IsUpdatedValue(_existingDetail.WebDiscountRate, _existingDetail.WebDiscountRate, detail.WebDiscountRate, detail.WebDiscountRate, "WebDiscountRate", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.Status = _ValueComparison.IsUpdatedValue(_existingDetail.Status, _existingDetail.Status, detail.Status, detail.Status, "Status", ref ChangeLog, _existingDetail.ItemCode, "DETAIL");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        if (_existingDetail.ChangeLogs == null)
                            _existingDetail.ChangeLogs = new List<ChangeLog>();

                        ChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                        _existingDetail.ChangeLogs.Add(ChangeLog);

                        ChangeLogInDetail.AddRange(ChangeLog.Details);

                        _dbContext.PriceChangeDetails.Update(_existingDetail);

                        newPrices.Add(new PriceChangeDetail
                        {
                            ItemCode = _existingDetail.ItemCode,
                            WebRate = _existingDetail.WebRate,
                            WebDiscountRate = _existingDetail.WebDiscountRate,
                        });
                    }
                    else //Add new Entity
                    {
                        detail.TransactionDate = DateTime.UtcNow;
                        detail.CreatedBy = UserSession.UserID;

                        detail.ModificationDate = DateTime.UtcNow;
                        detail.ModifiedBy = _existingEntity.ModifiedBy;

                        detail.Status = Entity.Status;
                        //New Id will automatically assign to it.
                        detail.Id = 0;

                        headerChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Item - {detail.ItemCode} is Added.",
                            Type = ChangeLogType.ADD,
                            EntryType = "DETAIL"
                        });

                        _existingEntity.PriceChangeDetails.Add(detail);

                        isNewItemAdded = true;
                    }
                }

                // Remove any entities that were removed from the collection
                foreach (var item in _existingEntity.PriceChangeDetails.Except(Entity.PriceChangeDetails, new PriceChangeDetailComparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.PriceChangeDetails.Where(x => x.Id == item.Id).FirstOrDefault();

                    if (_detail.Status == (int)Status.Active)
                        throw new Exception($"Item - {item.ItemCode} Cannot be Removed!");

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    headerChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Item - {item.ItemCode} is Removed.",
                        Type = ChangeLogType.DELETE,
                        EntryType = "DETAIL"
                    });

                    _dbContext.PriceChangeDetails.Update(_detail);
                }

                // Existing entities that have been edited will be updated with their new values when SaveChanges() is called
            }

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.PriceChangeHeaders.Update(_existingEntity);
            }

            var _result = await _dbContext.SaveChangesAsync();

            if (_result > 0)
            {
                ChangeLogInHeader.AddRange(ChangeLogInDetail);

                await _dbContext.SingleInsertAsync(new UserActivityLog
                {
                    BranchCode = Constants.HEADOFFICE,
                    Type = "ARC",
                    TransactionNumber = _existingEntity.TransactionNumber,
                    TransactionYear = _existingEntity.TransactionYear,
                    Username = Entity.ModifiedBy,
                    Description = $"EDIT TRANSACTION OF ARC",
                    Priority = Priority.Medium,
                    ChangeLogs = ChangeLogInHeader
                });
            }

            if (Entity.Status == (int)Status.Active)
            {
                if (oldPrices.Count > 0 || isNewItemAdded)
                {
                    //Update All Prices According to PriceChangeDetails
                    await UpdateWebRateList(Entity.PriceChangeDetails);
                }

                //Make it false to update rates again on website
                _existingEntity.IsSyncOnShopifyStore = false;
                await _dbContext.SaveChangesAsync();
            }

            return Entity;
        }
        public async Task<List<PriceChangeHeader>> GetWebSheet(QueryParameters queryParameters)
        {
            IQueryable<PriceChangeHeader> _allData = _dbContext.PriceChangeHeaders
                                             .Where(x => x.Status != (int)Status.Deleted)
                                             .Where(x => x.TransactionYear == queryParameters.FinancialYear)
                                             .Include(x => x.PriceChangeDetails.Where(x => x.Status != (int)Status.Deleted).OrderBy(x => x.Id))
                                             .Where(x => x.Type == PRICE_LIST_TYPE.WEBSITE_SHEET && x.SheetType == PriceListSheetType.WEB_SHEET)
                                             .IgnoreQueryFilters();

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allData = _allData.Where(x =>
               x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
               x.Description.ToUpper().Contains(queryParameters.Search.ToUpper()));
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            return await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }
        #endregion

        public async Task<int> InsertOrUpdate(PriceChangeHeader Entity)
        {
            var _result = 0;

            var _existingEntity = await _dbContext.PriceChangeHeaders
               .Include(x => x.PriceChangeDetails)
               .IgnoreQueryFilters()
               .FirstOrDefaultAsync(x => x.TransactionNumber == Entity.TransactionNumber &&
                                         x.TransactionYear == Entity.TransactionYear);

            //Insert Case
            if (_existingEntity == null)
            {
                Entity.CreationDate = DateTime.UtcNow;

                foreach (var item in Entity.PriceChangeDetails)
                {
                    item.TransactionNumber = Entity.TransactionNumber;
                    item.TransactionYear = Entity.TransactionYear;
                    item.CreationDate = DateTime.UtcNow;
                    item.Status = (int)Status.Active;
                }
                _dbContext.PriceChangeHeaders.Add(Entity);
                _result = await _dbContext.SaveChangesAsync();
            }
            else // Update Case
            {
                #region Header Updation
                _existingEntity.Description = Entity.Description;
                _existingEntity.Status = Entity.Status;
                #endregion

                _existingEntity.ModificationDate = DateTime.UtcNow;

                foreach (var item in Entity.PriceChangeDetails)
                {
                    item.TransactionNumber = Entity.TransactionNumber;
                    item.TransactionYear = Entity.TransactionYear;
                }

                // Check if the collection has been changed
                if (!_existingEntity.PriceChangeDetails.SequenceEqual(Entity.PriceChangeDetails, new PriceChangeDetailComparer()))
                {
                    // Add any new entities that were added to the collection
                    // Update any entity that is updated in collection
                    foreach (var item in Entity.PriceChangeDetails.Except(_existingEntity.PriceChangeDetails, new PriceChangeDetailComparer()))
                    {
                        //Maintain Logs
                        var _detail = _existingEntity.PriceChangeDetails.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault();

                        //Update Existing Entity
                        if (_detail != null)
                        {
                            _detail.Description = item.Description;
                            _detail.ActualRate = item.ActualRate;
                            _detail.PurchaseRate = item.PurchaseRate;
                            _detail.SalemanRate = item.SalemanRate;
                            _detail.SaleRate = item.SaleRate;
                            _detail.RetailRate = item.RetailRate;
                            _detail.FixRate = item.FixRate;
                            _detail.LockRate = item.LockRate;
                            _detail.HalafRate = item.HalafRate;
                            _detail.Status = (int)Status.Active;

                            _detail.ModificationDate = DateTime.UtcNow;

                            _dbContext.PriceChangeDetails.Update(_detail);
                        }
                        else //Add new Entity
                        {
                            item.CreationDate = DateTime.UtcNow;
                            item.ModificationDate = DateTime.UtcNow;
                            item.Status = (int)Status.Active;
                            //New Id will automatically assign to it.
                            item.Id = 0;
                            _existingEntity.PriceChangeDetails.Add(item);
                        }
                    }

                    // Remove any entities that were removed from the collection
                    foreach (var item in _existingEntity.PriceChangeDetails.Except(Entity.PriceChangeDetails, new PriceChangeDetailComparer()).ToList())
                    {
                        //Update Row Status
                        var _detail = _existingEntity.PriceChangeDetails.Where(x => x.ItemCode == item.ItemCode).FirstOrDefault();
                        _detail.Status = (int)Status.Deleted;
                        _dbContext.PriceChangeDetails.Update(_detail);
                    }

                    // Existing entities that have been edited will be updated with their new values when SaveChanges() is called
                }

                _result = await _dbContext.SaveChangesAsync();
            }

            if (Entity.Status == (int)Status.Active)
            {
                //Update All Prices According to PriceChangeDetails
                await UpdatePriceListForLiveDataTransfer(Entity.PriceChangeDetails);
            }

            return _result;
        }
    }
}
