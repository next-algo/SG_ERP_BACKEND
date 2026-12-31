using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using ERP.Repository.Sql;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class ItemRepo : IItemRepo
    {
        private DbContext _dbContext;
        private MCDbContext _mcDbContext;
        private MMKDbContext _mmkDbContext;
        private KNSDbContext _knsDbContext;
        //private TestingDbContext _testingDbContext;

        public ItemRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/, MCDbContext mcDbContext, MMKDbContext mmkDbContext, KNSDbContext kNSDbContext)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
            _mcDbContext = mcDbContext;
            _mmkDbContext = mmkDbContext;
            _knsDbContext = kNSDbContext;
        }

        //MC / MMK / KNS databases are optional - when the connection string is blank in appsettings their stock is skipped
        private static bool IsConfigured(Microsoft.EntityFrameworkCore.DbContext externalDb)
            => !string.IsNullOrWhiteSpace(externalDb.Database.GetConnectionString());

        #region FINANCIAL YEAR CLOSING - HEAD OFFICE STOCK GD WISE
        public async Task<List<Transaction>> GetHeadOfficeStockItemAndGDWise(ItemFilterVM salesFilter)
        {
            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(salesFilter.FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            var _goDownStock_itemWise = await _dbContext.Transactions
                                .FromDate(salesFilter.FinancialYear)
                                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && x.TransactionStatus != TransactionStatus.PENDING)
                                .GroupBy(x => new { storeCode = x.Store.Code, itemCode = x.ItemCode, x.CompanyCode })
                                .Select(x => new Transaction
                                {
                                    CompanyCode = x.Key.CompanyCode,
                                    TransactionDate = lastDate_FinancialYear,
                                    CreationDate = DateTime.UtcNow,
                                    TransactionYear = newFinancialYear,
                                    Description = Constants.OPENING_STOCK,
                                    CreatedBy = Constants.SYSTEM_FY_CLOSING,
                                    Type = TransactionType.BIL,
                                    ItemCode = x.Key.itemCode,
                                    StoreCode = x.Key.storeCode,
                                    Quantity = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                                })
                                .Where(x => x.Quantity != 0)
                                .OrderBy(x => x.ItemCode)
                                .ThenBy(x => x.StoreCode)
                                .ToListAsync();

            return _goDownStock_itemWise;
        }
        #endregion

        #region CRUD OPERATIONS
        public async Task<IEnumerable<Item>> GetAllItemDetail(QueryParameters queryParameters)
        {
            var split = queryParameters.ReportType.Split(',');
            var statusFilter = split[0];
            var itemTypeFilter = split[1];

            //"D" = Dormant chip on the item list (see DormantItemCodes).
            var _dormantOnly = statusFilter?.ToUpper() == ItemUsage.DORMANT;

            IQueryable<Item> _query = _dbContext.Items
                                                .Include(x => x.Company)
                                                .Include(x => x.Category)
                                                .Include(x => x.Capacity)
                                                .Include(x => x.Series)
                                                .Include(x => x.Type)
                                                .WhereIf(string.IsNullOrEmpty(queryParameters.FilterDescription) || queryParameters.FilterDescription.ToUpper() == "NULL", x => x.Status == (int)Status.Active)
                                                .WhereIf(statusFilter?.ToUpper() != Constants.ALLDATA && statusFilter == "1", x => x.Status == (int)Status.Active)
                                                .WhereIf(statusFilter?.ToUpper() != Constants.ALLDATA && statusFilter == "2", x => x.Status == (int)Status.NotActive)
                                                .WhereIf(itemTypeFilter?.ToUpper() != Constants.ALLDATA && itemTypeFilter.ToUpper() == ItemType.LOCAL, x => x.ItemType == ItemType.LOCAL)
                                                .WhereIf(itemTypeFilter?.ToUpper() != Constants.ALLDATA && itemTypeFilter.ToUpper() == ItemType.REGULAR, x => x.ItemType == ItemType.REGULAR);

            if (_dormantOnly)
            {
                var _dormantCodes = DormantItemCodes();
                _query = _query.Where(x => _dormantCodes.Contains(x.ItemCode));
            }

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.ItemCode.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                x.ItemDescription.ToUpper().Contains(queryParameters.Search.ToUpper())
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return await _query
                        .Skip(queryParameters.Skip)
                        .Take(queryParameters.PageCount)
                        .AsNoTracking()
                        .ToListAsync();
        }
        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Items
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.ItemCode.ToUpper() == code.Trim().ToUpper())) == null ? true : false;
        }
        public async Task<bool> CheckItemDescriptionAvailability(string description)
        {
            return (await _dbContext.Items
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.ItemDescription.ToUpper() == description.Trim().ToUpper())) == null ? true : false;
        }
        public async Task<Item?> Insert(Item entity)
        {
            if (!await CheckCodeAvailability(entity.ItemCode))
            {
                throw new Exception("Code Already Exist!");
            }

            if (!await CheckItemDescriptionAvailability(entity.ItemDescription))
            {
                throw new Exception("Item Description Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(entity.CreatedBy))
                entity.CreatedBy = UserSession.CUser();

            entity.Status = (int)Status.Active;

            entity.Company = null;
            entity.Category = null;
            entity.Capacity = null;
            entity.Series = null;
            entity.Type = null;

            await _dbContext.Items.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Items
                                   .Include(x => x.Company)
                                   .Include(x => x.Category)
                                   .Include(x => x.Capacity)
                                   .Include(x => x.Series)
                                   .Include(x => x.Type)
                                   .FirstOrDefaultAsync(x => x.ItemCode == entity.ItemCode);
        }

        public async Task<Item?> Update(Item Entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.Items.FirstOrDefaultAsync(x => x.ItemCode == Entity.ItemCode);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.UserID;
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            if (_existingEntity.ItemDescription != Entity.ItemDescription && !await CheckItemDescriptionAvailability(Entity.ItemDescription))
            {
                throw new Exception("Item Description Already Exist!");
            }

            _existingEntity.ItemDescription = _ValueComparison.IsUpdatedValue(_existingEntity.ItemDescription, _existingEntity.ItemDescription, Entity.ItemDescription, Entity.ItemDescription, "ItemDescription", ref headerChangeLog, "", "HEADER");
            _existingEntity.CompanyCode = _ValueComparison.IsUpdatedValue(_existingEntity.CompanyCode, _existingEntity.CompanyCode, Entity.CompanyCode, Entity.CompanyCode, "CompanyCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.CategoryCode = _ValueComparison.IsUpdatedValue(_existingEntity.CategoryCode, _existingEntity.CategoryCode, Entity.CategoryCode, Entity.CategoryCode, "CategoryCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.CapacityCode = _ValueComparison.IsUpdatedValue(_existingEntity.CapacityCode, _existingEntity.CapacityCode, Entity.CapacityCode, Entity.CapacityCode, "CapacityCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.SeriesCode = _ValueComparison.IsUpdatedValue(_existingEntity.SeriesCode, _existingEntity.SeriesCode, Entity.SeriesCode, Entity.SeriesCode, "SeriesCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.PCTCode = _ValueComparison.IsUpdatedValue(_existingEntity.PCTCode, _existingEntity.PCTCode, Entity.PCTCode, Entity.PCTCode, "PCTCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.TypeCode = _ValueComparison.IsUpdatedValue(_existingEntity.TypeCode, _existingEntity.TypeCode, Entity.TypeCode, Entity.TypeCode, "TypeCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.TaxStatus = _ValueComparison.IsUpdatedValue(_existingEntity.TaxStatus, _existingEntity.TaxStatus, Entity.TaxStatus, Entity.TaxStatus, "TaxStatus", ref headerChangeLog, "", "HEADER");

            _existingEntity.InstallmentRate = _ValueComparison.IsUpdatedValue(_existingEntity.InstallmentRate, _existingEntity.InstallmentRate, Entity.InstallmentRate, Entity.InstallmentRate, "InstallmentRate", ref headerChangeLog, "", "HEADER");
            _existingEntity.InstallmentPercentage = _ValueComparison.IsUpdatedValue(_existingEntity.InstallmentPercentage, _existingEntity.InstallmentPercentage, Entity.InstallmentPercentage, Entity.InstallmentPercentage, "InstallmentPercentage", ref headerChangeLog, "", "HEADER");

            ////Not Need to Update these Fields
            //_existingEntity.ActualRate = _ValueComparison.IsUpdatedValue(_existingEntity.ActualRate, _existingEntity.ActualRate, Entity.ActualRate, Entity.ActualRate, "ActualRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.PurchaseRate = _ValueComparison.IsUpdatedValue(_existingEntity.PurchaseRate, _existingEntity.PurchaseRate, Entity.PurchaseRate, Entity.PurchaseRate, "PurchaseRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.SalemanRate = _ValueComparison.IsUpdatedValue(_existingEntity.SalemanRate, _existingEntity.SalemanRate, Entity.SalemanRate, Entity.SalemanRate, "SalemanRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.RetailRate = _ValueComparison.IsUpdatedValue(_existingEntity.RetailRate, _existingEntity.RetailRate, Entity.RetailRate, Entity.RetailRate, "RetailRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.SaleRate = _ValueComparison.IsUpdatedValue(_existingEntity.SaleRate, _existingEntity.SaleRate, Entity.SaleRate, Entity.SaleRate, "SaleRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.FixRate = _ValueComparison.IsUpdatedValue(_existingEntity.FixRate, _existingEntity.FixRate, Entity.FixRate, Entity.FixRate, "FixRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.HalafRate = _ValueComparison.IsUpdatedValue(_existingEntity.HalafRate, _existingEntity.HalafRate, Entity.HalafRate, Entity.HalafRate, "HalafRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.LockRate = _ValueComparison.IsUpdatedValue(_existingEntity.LockRate, _existingEntity.LockRate, Entity.LockRate, Entity.LockRate, "LockRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.GroupRate = _ValueComparison.IsUpdatedValue(_existingEntity.GroupRate, _existingEntity.GroupRate, Entity.GroupRate, Entity.GroupRate, "GroupRate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.CashCommision = _ValueComparison.IsUpdatedValue(_existingEntity.CashCommision, _existingEntity.CashCommision, Entity.CashCommision, Entity.CashCommision, "CashCommision", ref headerChangeLog, "", "HEADER");
            //_existingEntity.CashDate = _ValueComparison.IsUpdatedValue(_existingEntity.CashDate, _existingEntity.CashDate, Entity.CashDate, Entity.CashDate, "CashDate", ref headerChangeLog, "", "HEADER");
            //_existingEntity.FixCommision = _ValueComparison.IsUpdatedValue(_existingEntity.FixCommision, _existingEntity.FixCommision, Entity.FixCommision, Entity.FixCommision, "FixCommision", ref headerChangeLog, "", "HEADER");
            //_existingEntity.FixDate = _ValueComparison.IsUpdatedValue(_existingEntity.FixDate, _existingEntity.FixDate, Entity.FixDate, Entity.FixDate, "FixDate", ref headerChangeLog, "", "HEADER");

            _existingEntity.WebIndex = _ValueComparison.IsUpdatedValue(_existingEntity.WebIndex, _existingEntity.WebIndex, Entity.WebIndex, Entity.WebIndex, "WebIndex", ref headerChangeLog, "", "HEADER");
            _existingEntity.ItemWarranty = _ValueComparison.IsUpdatedValue(_existingEntity.ItemWarranty, _existingEntity.ItemWarranty, Entity.ItemWarranty, Entity.ItemWarranty, "ItemWarranty", ref headerChangeLog, "", "HEADER");
            _existingEntity.ItemType = _ValueComparison.IsUpdatedValue(_existingEntity.ItemType, _existingEntity.ItemType, Entity.ItemType, Entity.ItemType, "ItemType", ref headerChangeLog, "", "HEADER");
            _existingEntity.OrderQuantity = _ValueComparison.IsUpdatedValue(_existingEntity.OrderQuantity, _existingEntity.OrderQuantity, Entity.OrderQuantity, Entity.OrderQuantity, "OrderQuantity", ref headerChangeLog, "", "HEADER");
            _existingEntity.ReOrderLevel = _ValueComparison.IsUpdatedValue(_existingEntity.ReOrderLevel, _existingEntity.ReOrderLevel, Entity.ReOrderLevel, Entity.ReOrderLevel, "ReOrderLevel", ref headerChangeLog, "", "HEADER");
            _existingEntity.TaxRate = _ValueComparison.IsUpdatedValue(_existingEntity.TaxRate, _existingEntity.TaxRate, Entity.TaxRate, Entity.TaxRate, "TaxRate", ref headerChangeLog, "", "HEADER");

            _existingEntity.IsSerialNumberRequired = _ValueComparison.IsUpdatedValue(_existingEntity.IsSerialNumberRequired, _existingEntity.IsSerialNumberRequired, Entity.IsSerialNumberRequired, Entity.IsSerialNumberRequired, "IsSerialNumberRequired", ref headerChangeLog, "", "HEADER");

            _existingEntity.BranchVisibility = _ValueComparison.IsUpdatedValue(_existingEntity.BranchVisibility, _existingEntity.BranchVisibility, Entity.BranchVisibility, Entity.BranchVisibility, "BranchVisibility", ref headerChangeLog, "", "HEADER");

            _existingEntity.IsRequiredMRPInSaleInvoicePrint = _ValueComparison.IsUpdatedValue(_existingEntity.IsRequiredMRPInSaleInvoicePrint, _existingEntity.IsRequiredMRPInSaleInvoicePrint, Entity.IsRequiredMRPInSaleInvoicePrint, Entity.IsRequiredMRPInSaleInvoicePrint, "IsRequiredMRPInSaleInvoicePrint", ref headerChangeLog, "", "HEADER");


            if (_existingEntity.Status == (int)Status.Active && Entity.Status == (int)Status.NotActive)
            {
                //Find Stock Branch
                var _itemStockBranch = await _dbContext.Transactions
                    .FromDate(_FinancialYear.GetCurrentFinancialYear())
                    .Where(x => x.CompanyCode != Constants.HEADOFFICE && x.ItemCode == Entity.ItemCode && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.ItemCode })
                    .Select(x => new ItemVM
                    {
                        ItemCode = x.Key.ItemCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (_itemStockBranch != null && _itemStockBranch.Stock != 0)
                    throw new Exception("This item is currently in stock at the branch and cannot be marked as inactive.");

                //Find Stock HO
                var _itemStockHO = await _dbContext.Transactions
                    .FromDate(_FinancialYear.GetCurrentFinancialYear())
                    .Where(x => x.CompanyCode == Constants.HEADOFFICE && x.ItemCode == Entity.ItemCode && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.ItemCode })
                    .Select(x => new ItemVM
                    {
                        ItemCode = x.Key.ItemCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (_itemStockHO != null && _itemStockHO.Stock != 0)
                    throw new Exception("This item is currently in stock at the Head Office and cannot be marked as inactive.");
            }

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.Items.Update(_existingEntity);
            }

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Items
                                   .Include(x => x.Company)
                                   .Include(x => x.Category)
                                   .Include(x => x.Capacity)
                                   .Include(x => x.Series)
                                   .Include(x => x.Type)
                                   .FirstOrDefaultAsync(x => x.ItemCode == Entity.ItemCode);
        }

        #endregion

        public async Task<int> SetBulkBranchVisibility(ItemBranchVisibilityQueryVM? queryParameters)
        {
            if (queryParameters == null || queryParameters.CategoryList == null || !queryParameters.CategoryList.Any())
                return 0;

            var userName = string.IsNullOrEmpty(queryParameters.UserName)
                ? UserSession.UserID
                : queryParameters.UserName;

            var currentTime = DateTime.UtcNow;

            var items = await _dbContext.Items
                .Where(x => x.CompanyCode == queryParameters.CompanyCode &&
                            queryParameters.CategoryList.Contains(x.CategoryCode))
                .ToListAsync();

            foreach (var item in items)
            {
                var headerChangeLog = new ChangeLog(); // ✅ NEW object per item

                item.ModificationDate = currentTime;
                item.ModifiedBy = userName;

                item.BranchVisibility = _ValueComparison.IsUpdatedValue(
                    item.BranchVisibility,
                    item.BranchVisibility,
                    queryParameters.BranchVisibility,
                    queryParameters.BranchVisibility,
                    "BranchVisibility",
                    ref headerChangeLog,
                    "",
                    "HEADER"
                );

                if (headerChangeLog.Details.Count > 0)
                {
                    item.ChangeLogs ??= new List<ChangeLog>();

                    headerChangeLog.UpdatedBy = userName + " - " + Constants.ERP_SOFTWARE;
                    item.ChangeLogs.Add(headerChangeLog);
                    _dbContext.Items.Update(item);
                }
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<dynamic> GetItemsBySearch(string? Search)
        {
            return await _dbContext.Items
                .WhereIf(Search != null, x => x.ItemCode.Contains(Search) || x.ItemDescription.Contains(Search))
                .Select(x => new
                {
                    ItemCode = x.ItemCode,
                    ItemDescription = x.ItemDescription.Trim(),
                    CategoryCode = x.CategoryCode,
                    CategoryDescription = x.Category.Description,
                    CompanyCode = x.CompanyCode,
                    CompanyDescription = x.Company.Description,
                    CapacityCode = x.CapacityCode,
                    CapacityDescription = x.Capacity.Description,
                })
                .OrderBy(x => x.ItemCode)
                .ToListAsync();
        }
        public async Task StockChecking(Dictionary<string, ItemStockCheckingVM> itemList, string branchCode, DateTime transactionDate)
        {
            //Stock of the document's own financial year, a past year document must not be checked against the current year
            var _financialYear = _FinancialYear.GetCurrentFinancialYearFromDate(transactionDate);

            if (branchCode == Constants.HEADOFFICE)
            {
                //Find Stock
                var _itemStock = await _dbContext.Transactions
                    .FromDate(_financialYear)
                    .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && itemList.Values.Select(q => q.ItemCode).Contains(x.ItemCode) && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.ItemCode, x.StoreCode })
                    .Select(x => new
                    {
                        ItemCode = x.Key.ItemCode,
                        StoreCode = x.Key.StoreCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .ToDictionaryAsync(x => x.ItemCode.Trim() + x.StoreCode);

                foreach (var item in itemList.Values)
                {
                    if (!_itemStock.ContainsKey(item.ItemCode + item.StoreCode))
                    {
                        throw new Exception($"Not Enough Stock Available of Item {item.ItemCode} in Store {item.StoreCode}");
                    }

                    if (_itemStock.ContainsKey(item.ItemCode + item.StoreCode) && _itemStock[item.ItemCode + item.StoreCode].Stock < item.Quantity)
                    {
                        throw new Exception($"Not Enough Stock Available of Item {item.ItemCode} in Store {item.StoreCode}");
                    }
                }
            }
            else
            {
                //Find Stock Branch
                var _itemStockBranch = await _dbContext.Transactions
                    .FromDate(_financialYear)
                    .Where(x => x.CompanyCode == branchCode && itemList.Values.Select(q => q.ItemCode).Contains(x.ItemCode) && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.ItemCode })
                    .Select(x => new ItemVM
                    {
                        ItemCode = x.Key.ItemCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .ToDictionaryAsync(x => x.ItemCode.Trim());

                foreach (var item in itemList.Values)
                {
                    if (!_itemStockBranch.ContainsKey(item.ItemCode))
                    {
                        throw new Exception($"Not Enough Stock Available of Item {item.ItemCode}");
                    }

                    if (_itemStockBranch.ContainsKey(item.ItemCode) && _itemStockBranch[item.ItemCode].Stock < item.Quantity)
                    {
                        throw new Exception($"Not Enough Stock Available of Item {item.ItemCode}");
                    }
                }
            }
        }

        public async Task<Dictionary<string, Item>> GetItemsDictionary(List<string?> requiredItems)
        {
            return await _dbContext.Items
                .Where(x => requiredItems.Contains(x.ItemCode))
                .ToDictionaryAsync(x => x.ItemCode);
        }

        public async Task<Dictionary<string, Item>> GetItemsDictionaryWithStock(List<string> requiredItems)
        {
            //Find Head Office Stock
            var _headOfficeStock = await _dbContext.Transactions
                .FromDate(_FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.CompanyCode == Constants.HEADOFFICE && requiredItems.Select(q => q).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Branch Stock
            var _branchStock = await _dbContext.Transactions
                .FromDate(_FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.CompanyCode != Constants.HEADOFFICE && requiredItems.Select(q => q).Contains(x.ItemCode) && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            var _ItemList = await _dbContext.Items
                .Where(x => requiredItems.Contains(x.ItemCode))
                .ToDictionaryAsync(x => x.ItemCode);

            foreach (var item in _ItemList.Values)
            {
                if (_headOfficeStock.ContainsKey(item.ItemCode))
                    item.HeadOfficeStock = _headOfficeStock[item.ItemCode].Stock;

                if (_branchStock.ContainsKey(item.ItemCode))
                    item.BranchStock = _branchStock[item.ItemCode].Stock;
            }

            return _ItemList;
        }

        public async Task<Dictionary<string, Item>> GetItemsDictionary()
        {
            return await _dbContext.Items
                .Include(x => x.Category)
                .Include(x => x.Company)
                .ToDictionaryAsync(x => x.ItemCode);
        }

        public async Task<Dictionary<string, Item>> GetRegularItemsDictionary()
        {
            return await _dbContext.Items
                .Include(x => x.Category)
                .Include(x => x.Company)
                .Where(x => x.ItemType == ItemType.REGULAR)
                .ToDictionaryAsync(x => x.ItemCode);
        }

        public async Task<Dictionary<string, Item>> GetLocalItemsDictionary()
        {
            return await _dbContext.Items
                .Include(x => x.Category)
                .Include(x => x.Company)
                .Where(x => x.ItemType == ItemType.LOCAL)
                .ToDictionaryAsync(x => x.ItemCode);
        }

        public async Task<Dictionary<string, Item>> GetItemsDictionary(string companyCode, string categoryCode, bool isRequiredActive, string itemType)
        {
            return await _dbContext.Items
                .WhereIf(companyCode.ToUpper() != Constants.ALLDATA, x => x.CompanyCode == companyCode)
                .WhereIf(categoryCode.ToUpper() != Constants.ALLDATA, x => x.CategoryCode == categoryCode)
                .WhereIf(itemType.ToUpper() != Constants.ALLDATA, x => x.ItemType == itemType)
                .WhereIf(isRequiredActive, x => x.Status == (int)Status.Active)
                .Include(x => x.Category)
                .Include(x => x.Company)
                .ToDictionaryAsync(x => x.ItemCode);
        }


        public async Task<int> InsertOrUpdate(Item item)
        {
            var _duplicateCheck = await _dbContext.Items
                                             .Where(x => x.ItemCode.Trim() == item.ItemCode.Trim())
                                             .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.ItemDescription = item.ItemDescription;
                _duplicateCheck.CompanyCode = item.CompanyCode;
                _duplicateCheck.CategoryCode = item.CategoryCode;
                _duplicateCheck.CapacityCode = item.CapacityCode;
                _duplicateCheck.SeriesCode = item.SeriesCode;
                _duplicateCheck.PCTCode = item.PCTCode;
                _duplicateCheck.TypeCode = item.TypeCode;
                _duplicateCheck.TaxStatus = item.TaxStatus;
                _duplicateCheck.ActualRate = item.ActualRate;
                _duplicateCheck.PurchaseRate = item.PurchaseRate;
                _duplicateCheck.SalemanRate = item.SalemanRate;
                _duplicateCheck.RetailRate = item.RetailRate;
                _duplicateCheck.SaleRate = item.SaleRate;
                _duplicateCheck.FixRate = item.FixRate;
                _duplicateCheck.HalafRate = item.HalafRate;
                _duplicateCheck.LockRate = item.LockRate;
                _duplicateCheck.GroupRate = item.GroupRate;
                _duplicateCheck.InstallmentRate = item.InstallmentRate;
                _duplicateCheck.InstallmentPercentage = item.InstallmentPercentage;
                _duplicateCheck.WebIndex = item.WebIndex;
                _duplicateCheck.CashCommision = item.CashCommision;
                _duplicateCheck.CashDate = item.CashDate;
                _duplicateCheck.FixCommision = item.FixCommision;
                _duplicateCheck.FixDate = item.FixDate;
                _duplicateCheck.Status = item.Status;

                _duplicateCheck.ModificationDate = DateTime.UtcNow;
                _duplicateCheck.ModifiedBy = Common.UserSession.CUser();
            }
            else
            {
                item.CreationDate = DateTime.UtcNow;
                item.CreatedBy = Common.UserSession.CUser();
                _dbContext.Items.Add(item);
            }

            return await _dbContext.SaveChangesAsync();
        }
        public async Task<double> CalculateItemOpeningBalanceOfBranch(DateTime To, string BranchCode, string StoreCode, string ItemCode, string FinancialYear)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            return await _dbContext.Transactions
                .FromDate(FinancialYear)
                .Where(x => x.TransactionDate.Date < To.Date && x.CompanyCode == BranchCode && x.ItemCode == ItemCode && x.TransactionStatus != TransactionStatus.PENDING)
                .WhereIf(StoreCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(StoreCode), x => x.StoreCode == StoreCode)
                .SumAsync(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity);

        }

        public async Task<Transaction> GetOpeningBalanceEntryOfItem(string BranchCode, string ItemCode, string FinancialYear)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var _result = await _dbContext.Transactions
                                        .FromDate(FinancialYear)
                                        .Where(x => x.TransactionDate.Date == _FinancialYear.GetStartingDate(FinancialYear).Date &&
                                                    x.ItemCode == ItemCode &&
                                                    x.CompanyCode == BranchCode)
                                        .ToListAsync();

            return new Transaction
            {
                ItemCode = ItemCode,
                Quantity = (_result.Count == 0) ? 0 : _result.Sum(x => x.Quantity),
                ActualRate = (_result.Count == 0) ? 0 : _result.FirstOrDefault().ActualRate,
                PurchaseRate = (_result.Count == 0) ? 0 : _result.FirstOrDefault().PurchaseRate,
                //ActualRate = (_result.Count == 0) ? 0 : _result.Sum(x => x.Quantity * x.ActualRate) / _result.Sum(x => x.Quantity),
                //PurchaseRate = (_result.Count == 0) ? 0 : _result.Sum(x => x.Quantity * x.PurchaseRate) / _result.Sum(x => x.Quantity),
            };
        }

        public async Task<int> UpdateItems(List<ItemVM> items)
        {
            foreach (var item in items)
            {
                var requiredItem = _dbContext.Items.FirstOrDefault(i => i.ItemCode == item.ItemCode);
                if (requiredItem != null)
                {
                    //requiredItem.FixCommision = item.FixCommision;
                    //requiredItem.CashCommision = item.CashCommision;
                    requiredItem.SalemanRate = item.SalemanRate;
                    requiredItem.LockRate = item.LockRate;
                    requiredItem.FixRate = item.FixRate;
                    requiredItem.HalafRate = item.HalafRate;
                    //requiredItem.RetailRate = item.RetailRate;
                    //requiredItem.IsSGSM = item.IsSGSM;
                }
            }
            // Save the changes to the database
            return await _dbContext.SaveChangesAsync();
        }
        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items.Where(x => x.Status == (int)Common.Status.Active);

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";
            var _requiredAllCols = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                if (_query.Count() < 5 && _query.Count() > 6)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];

                //If all columns Required
                if (_query.Count() == 6)
                {
                    _requiredAllCols = _query[5];
                }
            }

            //Don't need of sort in count
            /*if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }*/


            return await _allItems
                .WhereIf(_type.ToUpper() != Common.Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                .WhereIf(_company.ToUpper() != Common.Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                .WhereIf(_category.ToUpper() != Common.Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                .WhereIf(_capacity.ToUpper() != Common.Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => x.CapacityCode == _capacity)
                .WhereIf(_search.ToUpper() != Common.Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()))
                .CountAsync();
        }
        public async Task<List<dynamic>> GetItemList(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items
                                                   .WhereIf(queryParameters.FilterDescription == "1" || string.IsNullOrEmpty(queryParameters.FilterDescription), x => x.Status == (int)Status.Active)
                                                   .WhereIf(queryParameters.FilterDescription == "2", x => x.Status == (int)Status.NotActive);

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";
            var _requiredAllCols = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                if (_query.Count() < 5 || _query.Count() > 6)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];

                //If all columns Required
                if (_query.Count() == 6)
                {
                    _requiredAllCols = _query[5];
                }
            }

            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            return await _allItems
                    .WhereIf(_type.ToUpper() != Constants.ALLDATA && _type.ToUpper() != "NULL", x => _type.Contains(x.TypeCode))
                    .WhereIf(_company.ToUpper() != Constants.ALLDATA && _company.ToUpper() != "NULL", x => _company.Contains(x.CompanyCode))
                    .WhereIf(_category.ToUpper() != Constants.ALLDATA && _category.ToUpper() != "NULL", x => _category.Contains(x.CategoryCode))
                    .WhereIf(_capacity.ToUpper() != Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => _capacity.Contains(x.CapacityCode))
                    .WhereIf(_search.ToUpper() != Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()))
                    .WhereIf(queryParameters.ControlCode != "undefined" && queryParameters.ControlCode != null && queryParameters.ControlCode.ToUpper() != Constants.ALLDATA, x => x.TaxStatus == queryParameters.ControlCode)
                    .WhereIfSelect(_requiredAllCols)
                    .AsNoTracking()
                    .ToDynamicListAsync();
        }

        public async Task<List<dynamic>> GetItemListWithBranchVisibility(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items
                                                   .Where(x => x.BranchVisibility == null || x.BranchVisibility.Contains(queryParameters.BranchCode))
                                                   .WhereIf(queryParameters.FilterDescription == "1" || string.IsNullOrEmpty(queryParameters.FilterDescription), x => x.Status == (int)Status.Active)
                                                   .WhereIf(queryParameters.FilterDescription == "2", x => x.Status == (int)Status.NotActive);

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";
            var _requiredAllCols = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                if (_query.Count() < 5 || _query.Count() > 6)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];

                //If all columns Required
                if (_query.Count() == 6)
                {
                    _requiredAllCols = _query[5];
                }
            }

            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            return await _allItems
                    .WhereIf(_type.ToUpper() != Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                    .WhereIf(_company.ToUpper() != Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                    .WhereIf(_category.ToUpper() != Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                    .WhereIf(_capacity.ToUpper() != Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => x.CapacityCode == _capacity)
                    .WhereIf(_search.ToUpper() != Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()) || x.CompanyCode.ToUpper().Contains(_search.ToUpper()))
                    .WhereIf(queryParameters.ControlCode != "undefined" && queryParameters.ControlCode != null && queryParameters.ControlCode.ToUpper() != Constants.ALLDATA, x => x.TaxStatus == queryParameters.ControlCode)
                    .WhereIfSelect(_requiredAllCols)
                    .AsNoTracking()
                    .ToDynamicListAsync();
        }

        public async Task<List<dynamic>> GetLocalItemList(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items
                                                   .WhereIf(queryParameters.FilterDescription == "1" || string.IsNullOrEmpty(queryParameters.FilterDescription), x => x.Status == (int)Status.Active)
                                                   .WhereIf(queryParameters.FilterDescription == "2", x => x.Status == (int)Status.NotActive);

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";
            var _requiredAllCols = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                if (_query.Count() < 5 || _query.Count() > 6)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];

                //If all columns Required
                if (_query.Count() == 6)
                {
                    _requiredAllCols = _query[5];
                }
            }

            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            return await _allItems
                    .WhereIf(_type.ToUpper() != Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                    .WhereIf(_company.ToUpper() != Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                    .WhereIf(_category.ToUpper() != Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                    .WhereIf(_capacity.ToUpper() != Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => x.CapacityCode == _capacity)
                    .WhereIf(_search.ToUpper() != Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()))
                    .WhereIf(queryParameters.ControlCode != "undefined" && queryParameters.ControlCode != null && queryParameters.ControlCode.ToUpper() != Constants.ALLDATA, x => x.ItemType == queryParameters.ControlCode)
                    .WhereIfSelect(_requiredAllCols)
                    .AsNoTracking()
                    .ToDynamicListAsync();
        }

        public async Task<List<dynamic>> GetItemList_ForCostingSheet(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items
                                                   .WhereIf(queryParameters.FilterDescription == "1", x => x.Status == (int)Status.Active)
                                                   .WhereIf(queryParameters.FilterDescription == "2", x => x.Status == (int)Status.NotActive);

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";
            var _requiredAllCols = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                if (_query.Count() < 5 || _query.Count() > 6)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];

                //If all columns Required
                if (_query.Count() == 6)
                {
                    _requiredAllCols = _query[5];
                }
            }

            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            return await _allItems
                    .WhereIf(_type.ToUpper() != Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                    .WhereIf(_company.ToUpper() != Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                    .WhereIf(_category.ToUpper() != Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                    .WhereIf(_capacity.ToUpper() != Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => x.CapacityCode == _capacity)
                    .WhereIf(_search.ToUpper() != Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()))
                    .Select(x => new
                    {
                        x.ItemCode,
                        x.ItemDescription,
                        MRPExlusiveOfSalesTax = x.MRPExlusiveOfSalesTax ?? 0,
                        SalesTax = x.SalesTax ?? 0,
                        RetailRate = x.RetailRate ?? 0,
                        SaleRate = x.SaleRate ?? 0,
                        DiscountOnInvoice = x.DiscountOnInvoice ?? 0,
                        AdvanceIncomeTax = x.AdvanceIncomeTax ?? 0,
                        PurchaseRate = x.PurchaseRate ?? 0,
                        SalesmanCommission = x.SalesmanCommission ?? 0,
                        EarlyPaymentDiscount = x.EarlyPaymentDiscount ?? 0,
                        RebateDiscount = x.RebateDiscount ?? 0,
                        SpecialDiscount = x.SpecialDiscount ?? 0,
                        SlabDiscount = x.SlabDiscount ?? 0,
                        SellInIncentive = x.SellInIncentive ?? 0,
                        SellOutIncentive = x.SellOutIncentive ?? 0,
                        QuarterDiscount = x.QuarterDiscount ?? 0,
                        TourDiscount = x.TourDiscount ?? 0,
                        Other1 = x.Other1 ?? 0,
                        Other2 = x.Other2 ?? 0,
                        Other3 = x.Other3 ?? 0,
                        Other4 = x.Other4 ?? 0,
                        Other5 = x.Other5 ?? 0,
                        Total = x.Total ?? 0,
                        AnnualIncentive = x.AnnualIncentive ?? 0,
                        TotalDiscount = x.TotalDiscount ?? 0,
                        NetCost = x.NetCost ?? 0,
                        HeadOfficeOverhead = x.HeadOfficeOverhead ?? 0,
                        ActualRate = x.ActualRate ?? 0,
                        SalemanRate = x.SalemanRate ?? 0,
                        FixRate = x.FixRate ?? 0,
                        LockRate = x.LockRate ?? 0,
                        HalafRate = x.HalafRate ?? 0,
                        GroupRate = x.GroupRate ?? 0,
                        SMTurnoverPercentage = x.SMTurnoverPercentage ?? 0,
                        BMTurnoverPercentage_Part1 = x.BMTurnoverPercentage_Part1 ?? 0,

                        WebRate = x.WebRate ?? 0,
                        WebDiscountRate = x.WebDiscountRate ?? 0,

                        Status = x.Status,
                    })
                    .AsNoTracking()
                    .ToDynamicListAsync();
        }

        public async Task<List<CostingItemVM>> GetAll_ForCostingSheet(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items
                .Include(x => x.Capacity)
                .Where(x => x.Status == (int)Common.Status.Active);

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                if (_query.Count() != 5)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];
            }

            if (queryParameters.OrderBy != "null" && queryParameters.OrderBy != "stock")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            var _requiredItems = await _allItems
                            .WhereIf(_type.ToUpper() != Common.Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                            .WhereIf(_company.ToUpper() != Common.Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                            .WhereIf(_category.ToUpper() != Common.Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                            .WhereIf(_capacity.ToUpper() != Common.Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => _capacity.Contains(x.CapacityCode))
                            .WhereIf(_search.ToUpper() != Common.Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()))
                            .Select(x => new CostingItemVM
                            {
                                ItemCode = x.ItemCode,
                                ItemDescription = x.ItemDescription,
                                MRPExlusiveOfSalesTax = x.MRPExlusiveOfSalesTax ?? 0,
                                SalesTax = x.SalesTax ?? 0,
                                RetailRate = x.RetailRate ?? 0,
                                SaleRate = x.SaleRate ?? 0,
                                DiscountOnInvoice = x.DiscountOnInvoice ?? 0,
                                AdvanceIncomeTax = x.AdvanceIncomeTax ?? 0,
                                PurchaseRate = x.PurchaseRate ?? 0,
                                SalesmanCommission = x.SalesmanCommission ?? 0,
                                EarlyPaymentDiscount = x.EarlyPaymentDiscount ?? 0,
                                RebateDiscount = x.RebateDiscount ?? 0,
                                SpecialDiscount = x.SpecialDiscount ?? 0,
                                SlabDiscount = x.SlabDiscount ?? 0,
                                SellInIncentive = x.SellInIncentive ?? 0,
                                SellOutIncentive = x.SellOutIncentive ?? 0,
                                QuarterDiscount = x.QuarterDiscount ?? 0,
                                TourDiscount = x.TourDiscount ?? 0,
                                Other1 = x.Other1 ?? 0,
                                Other2 = x.Other2 ?? 0,
                                Other3 = x.Other3 ?? 0,
                                Other4 = x.Other4 ?? 0,
                                Other5 = x.Other5 ?? 0,
                                Total = x.Total ?? 0,
                                AnnualIncentive = x.AnnualIncentive ?? 0,
                                TotalDiscount = x.TotalDiscount ?? 0,
                                NetCost = x.NetCost ?? 0,
                                HeadOfficeOverhead = x.HeadOfficeOverhead ?? 0,
                                ActualRate = x.ActualRate ?? 0,
                                AverageActualRate = x.ActualRate ?? 0,
                                SalemanRate = x.SalemanRate ?? 0,
                                FixRate = x.FixRate ?? 0,
                                LockRate = x.LockRate ?? 0,
                                HalafRate = x.HalafRate ?? 0,
                                GroupRate = x.GroupRate ?? 0,
                                CashCommission = x.CashCommision ?? 0,
                                FixCommission = x.FixCommision ?? 0
                            })
                            .AsNoTracking()
                            .ToListAsync();

            //Find Stock
            var _itemStock = await _dbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToListAsync();

            //Find Stock Branch
            var _itemStockBranch = await _dbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode != Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            for (int i = 0; i < _requiredItems.Count; i++)
            {
                var _reqItemStock = _itemStock.Find(x => x.ItemCode.Trim() == _requiredItems[i].ItemCode.Trim());

                if (_itemStockBranch.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].BranchStock = _itemStockBranch[_requiredItems[i].ItemCode.Trim()].Stock;

                _requiredItems[i].Stock = _reqItemStock == null ? 0 : _reqItemStock.Stock;
            }


            if (queryParameters.OrderBy == "stock")
            {
                if (queryParameters.Order == 1)
                {
                    _requiredItems = _requiredItems
                   .OrderBy(x => x.Stock)
                   .ToList();
                }
                else
                {
                    _requiredItems = _requiredItems
                   .OrderByDescending(x => x.Stock)
                   .ToList();
                }
            }

            return _requiredItems.Select(x => new CostingItemVM
            {
                ItemCode = x.ItemCode,
                ItemDescription = x.ItemDescription,
                MRPExlusiveOfSalesTax = x.MRPExlusiveOfSalesTax ?? 0,
                SalesTax = x.SalesTax ?? 0,
                RetailRate = x.RetailRate ?? 0,
                SaleRate = x.SaleRate ?? 0,
                DiscountOnInvoice = x.DiscountOnInvoice ?? 0,
                AdvanceIncomeTax = x.AdvanceIncomeTax ?? 0,
                PurchaseRate = x.PurchaseRate ?? 0,
                SalesmanCommission = x.SalesmanCommission ?? 0,
                EarlyPaymentDiscount = x.EarlyPaymentDiscount ?? 0,
                RebateDiscount = x.RebateDiscount ?? 0,
                SpecialDiscount = x.SpecialDiscount ?? 0,
                SlabDiscount = x.SlabDiscount ?? 0,
                SellInIncentive = x.SellInIncentive ?? 0,
                SellOutIncentive = x.SellOutIncentive ?? 0,
                QuarterDiscount = x.QuarterDiscount ?? 0,
                TourDiscount = x.TourDiscount ?? 0,
                Other1 = x.Other1 ?? 0,
                Other2 = x.Other2 ?? 0,
                Other3 = x.Other3 ?? 0,
                Other4 = x.Other4 ?? 0,
                Other5 = x.Other5 ?? 0,
                Total = x.Total ?? 0,
                AnnualIncentive = x.AnnualIncentive ?? 0,
                TotalDiscount = x.TotalDiscount ?? 0,
                NetCost = x.NetCost ?? 0,
                HeadOfficeOverhead = x.HeadOfficeOverhead ?? 0,
                ActualRate = x.ActualRate ?? 0,
                AverageActualRate = x.ActualRate ?? 0,
                Stock = x.Stock,
                BranchStock = x.BranchStock,
                SalemanRate = x.SalemanRate ?? 0,
                FixRate = x.FixRate ?? 0,
                LockRate = x.LockRate ?? 0,
                HalafRate = x.HalafRate ?? 0,
                GroupRate = x.GroupRate ?? 0,
                CashCommission = x.CashCommission ?? 0,
                FixCommission = x.FixCommission ?? 0
            })
            .Skip(queryParameters.Skip)
            .Take(queryParameters.PageCount)
            .ToList();
        }

        public async Task<dynamic?> GetItemByCode(string itemCode)
        {
            var _result = await _dbContext.Items
                                    .Where(x => x.Status == (int)Status.Active)
                                    .Select(m => new
                                    {
                                        ItemCode = m.ItemCode,
                                        ItemDescription = m.ItemDescription,
                                        m.ActualRate,
                                        m.PurchaseRate,
                                        m.SalemanRate,
                                        m.SaleRate,
                                        m.RetailRate,
                                        m.FixRate,
                                        m.LockRate,
                                        m.HalafRate,
                                        m.GroupRate,
                                        m.PCTCode,
                                        m.TaxRate,
                                        m.TaxStatus,
                                        m.CashCommision,
                                        m.FixCommision,

                                        m.SMTurnoverPercentage,
                                        m.BMTurnoverPercentage_Part1,
                                        //Discount Columns
                                        SalesmanCommission = m.SalesmanCommission ?? 0,
                                        EarlyPaymentDiscount = m.EarlyPaymentDiscount ?? 0,
                                        RebateDiscount = m.RebateDiscount ?? 0,
                                        SpecialDiscount = m.SpecialDiscount ?? 0,
                                        SlabDiscount = m.SlabDiscount ?? 0,
                                        SellInIncentive = m.SellInIncentive ?? 0,
                                        SellOutIncentive = m.SellOutIncentive ?? 0,
                                        QuarterDiscount = m.QuarterDiscount ?? 0,
                                        TourDiscount = m.TourDiscount ?? 0,
                                        Other1 = m.Other1 ?? 0,
                                        Other2 = m.Other2 ?? 0,
                                        Other3 = m.Other3 ?? 0,
                                        Other4 = m.Other4 ?? 0,
                                        Other5 = m.Other5 ?? 0,
                                        AnnualIncentive = m.AnnualIncentive ?? 0,
                                        HeadOfficeOverhead = m.HeadOfficeOverhead ?? 0,

                                        SalesTax = m.SalesTax ?? 0,
                                        DiscountOnInvoice = m.DiscountOnInvoice ?? 0,
                                        AdvanceIncomeTax = m.AdvanceIncomeTax ?? 0,

                                        IsSerialNumberRequired = m.IsSerialNumberRequired,
                                        IsRequiredMRPInSaleInvoicePrint = m.IsRequiredMRPInSaleInvoicePrint,

                                        m.Status
                                    })
                                   .FirstOrDefaultAsync(x => x.ItemCode == itemCode);
            if (_result == null)
                throw new Exception("Item Not Found!");
            return _result;
        }

        public async Task<dynamic?> GetItemByCodeWithBranchVisibility(string itemCode, string branchCode)
        {
            var _result = await _dbContext.Items
                                    .Where(x => x.Status == (int)Status.Active && (x.BranchVisibility == null || x.BranchVisibility.Contains(branchCode)))
                                    .Select(m => new
                                    {
                                        ItemCode = m.ItemCode,
                                        ItemDescription = m.ItemDescription,
                                        m.ActualRate,
                                        m.PurchaseRate,
                                        m.SalemanRate,
                                        m.SaleRate,
                                        m.RetailRate,
                                        m.FixRate,
                                        m.LockRate,
                                        m.HalafRate,
                                        m.GroupRate,
                                        m.PCTCode,
                                        m.TaxRate,
                                        m.TaxStatus,
                                        m.CashCommision,
                                        m.FixCommision,

                                        m.SMTurnoverPercentage,
                                        m.BMTurnoverPercentage_Part1,
                                        //Discount Columns
                                        SalesmanCommission = m.SalesmanCommission ?? 0,
                                        EarlyPaymentDiscount = m.EarlyPaymentDiscount ?? 0,
                                        RebateDiscount = m.RebateDiscount ?? 0,
                                        SpecialDiscount = m.SpecialDiscount ?? 0,
                                        SlabDiscount = m.SlabDiscount ?? 0,
                                        SellInIncentive = m.SellInIncentive ?? 0,
                                        SellOutIncentive = m.SellOutIncentive ?? 0,
                                        QuarterDiscount = m.QuarterDiscount ?? 0,
                                        TourDiscount = m.TourDiscount ?? 0,
                                        Other1 = m.Other1 ?? 0,
                                        Other2 = m.Other2 ?? 0,
                                        Other3 = m.Other3 ?? 0,
                                        Other4 = m.Other4 ?? 0,
                                        Other5 = m.Other5 ?? 0,
                                        AnnualIncentive = m.AnnualIncentive ?? 0,
                                        HeadOfficeOverhead = m.HeadOfficeOverhead ?? 0,

                                        SalesTax = m.SalesTax ?? 0,
                                        DiscountOnInvoice = m.DiscountOnInvoice ?? 0,
                                        AdvanceIncomeTax = m.AdvanceIncomeTax ?? 0,

                                        IsSerialNumberRequired = m.IsSerialNumberRequired,
                                        IsRequiredMRPInSaleInvoicePrint = m.IsRequiredMRPInSaleInvoicePrint,

                                        m.Status
                                    })
                                   .FirstOrDefaultAsync(x => x.ItemCode == itemCode);
            if (_result == null)
                throw new Exception("Item Not Found!");
            return _result;
        }

        public async Task<dynamic?> GetItemByCodeAndType(string itemCode, string itemType, int? itemStatus)
        {
            //Find Head Office Stock
            var _headOfficeStock = await _dbContext.Transactions
                .FromDate(_FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && x.ItemCode == itemCode && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Branch Stock
            var _branchStock = await _dbContext.Transactions
                .FromDate(_FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.CompanyCode != Common.Constants.HEADOFFICE && x.ItemCode == itemCode && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            var _result = await _dbContext.Items
                                    .WhereIf(itemType.ToUpper() != Constants.ALLDATA, x => x.Status == (int)Status.Active && x.ItemType == itemType)
                                    .WhereIf(itemStatus == (int)Status.Active, x => x.Status == (int)Status.Active)
                                    .WhereIf(itemStatus == (int)Status.NotActive, x => x.Status == (int)Status.NotActive)
                                    .Select(m => new
                                    {
                                        ItemCode = m.ItemCode,
                                        ItemDescription = m.ItemDescription,
                                        m.ActualRate,
                                        m.PurchaseRate,
                                        m.SalemanRate,
                                        m.SaleRate,
                                        m.RetailRate,
                                        m.FixRate,
                                        m.LockRate,
                                        m.HalafRate,
                                        m.GroupRate,
                                        m.PCTCode,
                                        m.TaxRate,
                                        m.TaxStatus,
                                        m.CashCommision,
                                        m.FixCommision,

                                        m.SMTurnoverPercentage,
                                        m.BMTurnoverPercentage_Part1,

                                        //Discount Columns
                                        SalesmanCommission = m.SalesmanCommission ?? 0,
                                        EarlyPaymentDiscount = m.EarlyPaymentDiscount ?? 0,
                                        RebateDiscount = m.RebateDiscount ?? 0,
                                        SpecialDiscount = m.SpecialDiscount ?? 0,
                                        SlabDiscount = m.SlabDiscount ?? 0,
                                        SellInIncentive = m.SellInIncentive ?? 0,
                                        SellOutIncentive = m.SellOutIncentive ?? 0,
                                        QuarterDiscount = m.QuarterDiscount ?? 0,
                                        TourDiscount = m.TourDiscount ?? 0,
                                        Other1 = m.Other1 ?? 0,
                                        Other2 = m.Other2 ?? 0,
                                        Other3 = m.Other3 ?? 0,
                                        Other4 = m.Other4 ?? 0,
                                        Other5 = m.Other5 ?? 0,
                                        AnnualIncentive = m.AnnualIncentive ?? 0,
                                        HeadOfficeOverhead = m.HeadOfficeOverhead ?? 0,

                                        SalesTax = m.SalesTax ?? 0,
                                        DiscountOnInvoice = m.DiscountOnInvoice ?? 0,
                                        AdvanceIncomeTax = m.AdvanceIncomeTax ?? 0,

                                        BranchStock = _branchStock.ContainsKey(itemCode) ? _branchStock[itemCode].Stock : 0,
                                        HeadOfficeStock = _headOfficeStock.ContainsKey(itemCode) ? _headOfficeStock[itemCode].Stock : 0,

                                        WebRate = m.WebRate ?? 0,
                                        WebDiscountRate = m.WebDiscountRate ?? 0,

                                        m.Status
                                    })
                                   .FirstOrDefaultAsync(x => x.ItemCode == itemCode);
            if (_result == null)
                throw new Exception("Item Not Found!");
            return _result;
        }

        public async Task<dynamic?> GetItemByCodeForCostSheet(string itemCode, string itemType)
        {
            //Find Head Office Stock
            var _headOfficeStock = await _dbContext.Transactions
                .FromDate(_FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && x.ItemCode == itemCode && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Branch Stock
            var _branchStock = await _dbContext.Transactions
                .FromDate(_FinancialYear.GetCurrentFinancialYear())
                .Where(x => x.CompanyCode != Common.Constants.HEADOFFICE && x.ItemCode == itemCode && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            var _result = await _dbContext.Items
                                    .WhereIf(itemType.ToUpper() != Constants.ALLDATA, x => x.ItemType == itemType.ToUpper())
                                    .Select(m => new
                                    {
                                        m.ItemCode,
                                        m.ItemDescription,
                                        MRPExlusiveOfSalesTax = m.MRPExlusiveOfSalesTax ?? 0,
                                        SalesTax = m.SalesTax ?? 0,
                                        RetailRate = m.RetailRate ?? 0,
                                        SaleRate = m.SaleRate ?? 0,
                                        DiscountOnInvoice = m.DiscountOnInvoice ?? 0,
                                        AdvanceIncomeTax = m.AdvanceIncomeTax ?? 0,
                                        PurchaseRate = m.PurchaseRate ?? 0,
                                        SalesmanCommission = m.SalesmanCommission ?? 0,
                                        EarlyPaymentDiscount = m.EarlyPaymentDiscount ?? 0,
                                        RebateDiscount = m.RebateDiscount ?? 0,
                                        SlabDiscount = m.SlabDiscount ?? 0,
                                        SpecialDiscount = m.SpecialDiscount ?? 0,
                                        SellInIncentive = m.SellInIncentive ?? 0,
                                        SellOutIncentive = m.SellOutIncentive ?? 0,
                                        QuarterDiscount = m.QuarterDiscount ?? 0,
                                        TourDiscount = m.TourDiscount ?? 0,
                                        Other1 = m.Other1 ?? 0,
                                        Other2 = m.Other2 ?? 0,
                                        Other3 = m.Other3 ?? 0,
                                        Other4 = m.Other4 ?? 0,
                                        Other5 = m.Other5 ?? 0,
                                        Total = m.Total ?? 0,
                                        AnnualIncentive = m.AnnualIncentive ?? 0,
                                        TotalDiscount = m.TotalDiscount ?? 0,
                                        NetCost = m.NetCost ?? 0,
                                        HeadOfficeOverhead = m.HeadOfficeOverhead ?? 0,
                                        ActualRate = m.ActualRate ?? 0,
                                        SalemanRate = m.SalemanRate ?? 0,
                                        FixRate = m.FixRate ?? 0,
                                        LockRate = m.LockRate ?? 0,
                                        HalafRate = m.HalafRate ?? 0,
                                        GroupRate = m.GroupRate ?? 0,
                                        CashCommision = m.CashCommision ?? 0,
                                        FixCommision = m.FixCommision ?? 0,
                                        BranchStock = _branchStock.ContainsKey(itemCode) ? _branchStock[itemCode].Stock : 0,
                                        HeadOfficeStock = _headOfficeStock.ContainsKey(itemCode) ? _headOfficeStock[itemCode].Stock : 0,
                                    })
                                   .FirstOrDefaultAsync(x => x.ItemCode == itemCode);
            if (_result == null)
                throw new Exception("Item Not Found!");
            return _result;
        }

        public async Task<List<dynamic>> GetAllWithBranchVisibility(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items
                .Include(x => x.Capacity)
                .Where(x => x.Status == (int)Common.Status.Active && (x.BranchVisibility == null || x.BranchVisibility.Contains(queryParameters.BranchCode)));

            var _selectedBranch = queryParameters.BranchCode == null ? null : (await _dbContext.Branches.FirstOrDefaultAsync(x => x.Code == queryParameters.BranchCode));
            var BMTurnoverPercentage_Part2 = _selectedBranch != null ? _selectedBranch.BMTurnoverPercentage_Part2 : 0;

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                if (_query.Count() != 5)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];
            }

            if (queryParameters.OrderBy != "null" && queryParameters.OrderBy != "stock")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            var _requiredItems = await _allItems
                            .WhereIf(_type.ToUpper() != Common.Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                            .WhereIf(_company.ToUpper() != Common.Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                            .WhereIf(_category.ToUpper() != Common.Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                            .WhereIf(_capacity.ToUpper() != Common.Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => _capacity.Contains(x.CapacityCode))
                            .WhereIf(_search.ToUpper() != Common.Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()))
                            .Select(x => new ItemVM
                            {
                                ItemCode = x.ItemCode,
                                ItemDescription = x.ItemDescription,
                                FixCommision = x.FixCommision,
                                CashCommision = x.CashCommision,
                                SaleRate = x.SaleRate,
                                SalemanRate = x.SalemanRate,
                                FixRate = x.FixRate,
                                HalafRate = x.HalafRate,
                                LockRate = x.LockRate,
                                GroupRate = x.GroupRate,
                                RetailRate = x.RetailRate,
                                ActualRate = x.ActualRate,
                                PurchaseRate = x.PurchaseRate,
                                CapacityName = x.Capacity.Description,
                                CategoryName = x.Category.Description.Trim(),
                                CompanyName = x.Company.Description.Trim(),
                                BMTurnoverPercentage_Part1 = x.BMTurnoverPercentage_Part1,
                                BMTurnoverPercentage_Part2 = BMTurnoverPercentage_Part2,
                                SMTurnoverPercentage = x.SMTurnoverPercentage,

                                WebRate = x.WebRate,
                                WebDiscountRate = x.WebDiscountRate,
                            })
                            .AsNoTracking()
                            .ToListAsync();

            //Find Stock
            var _itemStock = await _dbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToListAsync();

            //Find Stock Branch
            var _itemStockBranch = await _dbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode != Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Stock for Modern Center
            var _modernCenterStock = !IsConfigured(_mcDbContext) ? new Dictionary<string, ItemVM>() : await _mcDbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Stock for MMK
            var _mmkStock = !IsConfigured(_mmkDbContext) ? new Dictionary<string, ItemVM>() : await _mmkDbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Stock for KNS
            var _knsStock = !IsConfigured(_knsDbContext) ? new Dictionary<string, ItemVM>() : await _knsDbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());


            for (int i = 0; i < _requiredItems.Count; i++)
            {
                var _reqItemStock = _itemStock.Find(x => x.ItemCode.Trim() == _requiredItems[i].ItemCode.Trim());

                if (_itemStockBranch.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].BranchStock = _itemStockBranch[_requiredItems[i].ItemCode.Trim()].Stock;

                if (_modernCenterStock.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].ModernCenterStock = _modernCenterStock[_requiredItems[i].ItemCode.Trim()].Stock;

                if (_mmkStock.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].MMKStock = _mmkStock[_requiredItems[i].ItemCode.Trim()].Stock;

                if (_knsStock.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].KNSStock = _knsStock[_requiredItems[i].ItemCode.Trim()].Stock;

                _requiredItems[i].Stock = _reqItemStock == null ? 0 : _reqItemStock.Stock;
            }

            if (queryParameters.OrderBy == "stock")
            {
                if (queryParameters.Order == 1)
                {
                    _requiredItems = _requiredItems
                   .OrderBy(x => x.Stock)
                   .ToList();
                }
                else
                {
                    _requiredItems = _requiredItems
                   .OrderByDescending(x => x.Stock)
                   .ToList();
                }
            }


            return await _requiredItems.Select(x => new
            {
                ItemCode = x.ItemCode,
                ItemDescription = x.ItemDescription,
                FixCommision = x.FixCommision,
                CashCommision = x.CashCommision,
                SMTurnoverPercentage = x.SMTurnoverPercentage,
                BMTurnoverPercentage_Part1 = x.BMTurnoverPercentage_Part1,
                BMTurnoverPercentage_Part2 = BMTurnoverPercentage_Part2,
                SalemanRate = x.SalemanRate,
                SaleRate = x.SaleRate,
                FixRate = x.FixRate,
                LockRate = x.LockRate,
                HalafRate = x.HalafRate,
                GroupRate = x.GroupRate,
                RetailRate = x.RetailRate,
                ActualRate = x.ActualRate,
                PurchaseRate = x.PurchaseRate,
                Stock = x.Stock,
                BranchStock = x.BranchStock,
                x.ModernCenterStock,
                x.MMKStock,
                x.KNSStock,
                CapacityName = x.CapacityName,
                x.CategoryName,
                x.CompanyName,

                WebRate = x.WebRate,
                WebDiscountRate = x.WebDiscountRate,
            })
            .Skip(queryParameters.Skip)
            .Take(queryParameters.PageCount)
            .ToDynamicListAsync();
        }

        public async Task<List<dynamic>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Item> _allItems = _dbContext.Items
                .Include(x => x.Capacity)
                .Where(x => x.Status == (int)Common.Status.Active);

            var _selectedBranch = queryParameters.BranchCode == null ? null : (await _dbContext.Branches.FirstOrDefaultAsync(x => x.Code == queryParameters.BranchCode));
            var BMTurnoverPercentage_Part2 = _selectedBranch != null ? _selectedBranch.BMTurnoverPercentage_Part2 : 0;

            string _type = "ALL";
            var _company = "ALL";
            var _category = "ALL";
            var _capacity = "ALL";
            var _search = "ALL";
            var _series = "ALL";

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                // 5 parts = type,company,category,capacity,search (Price List screens today);
                // a 6th part, when sent, is the series filter.
                if (_query.Length < 5 || _query.Length > 6)
                    throw new Exception("Incorrect Format!");

                _type = _query[0];
                _company = _query[1];
                _category = _query[2];
                _capacity = _query[3];
                _search = _query[4];
                _series = _query.Length > 5 ? _query[5] : "ALL";
            }

            if (queryParameters.OrderBy != "null" && queryParameters.OrderBy != "stock")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            var _requiredItems = await _allItems
                            .WhereIf(_type.ToUpper() != Common.Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                            .WhereIf(_company.ToUpper() != Common.Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                            .WhereIf(_category.ToUpper() != Common.Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                            .WhereIf(_capacity.ToUpper() != Common.Constants.ALLDATA && _capacity.ToUpper() != "NULL", x => _capacity.Contains(x.CapacityCode))
                            .WhereIf(_series.ToUpper() != Common.Constants.ALLDATA && _series.ToUpper() != "NULL", x => _series.Contains(x.SeriesCode))
                            .WhereIf(_search.ToUpper() != Common.Constants.ALLDATA && _search.ToUpper() != "NULL", x => x.ItemCode.ToUpper().Contains(_search.ToUpper()) || x.ItemDescription.ToUpper().Contains(_search.ToUpper()))
                            .Select(x => new ItemVM
                            {
                                ItemCode = x.ItemCode,
                                ItemDescription = x.ItemDescription,
                                FixCommision = x.FixCommision,
                                CashCommision = x.CashCommision,
                                SaleRate = x.SaleRate,
                                SalemanRate = x.SalemanRate,
                                FixRate = x.FixRate,
                                HalafRate = x.HalafRate,
                                LockRate = x.LockRate,
                                GroupRate = x.GroupRate,
                                RetailRate = x.RetailRate,
                                ActualRate = x.ActualRate,
                                PurchaseRate = x.PurchaseRate,
                                CapacityName = x.Capacity.Description,
                                CategoryName = x.Category.Description.Trim(),
                                CompanyName = x.Company.Description.Trim(),
                                BMTurnoverPercentage_Part1 = x.BMTurnoverPercentage_Part1,
                                BMTurnoverPercentage_Part2 = BMTurnoverPercentage_Part2,
                                SMTurnoverPercentage = x.SMTurnoverPercentage,
                                WebRate = x.WebRate,
                                WebDiscountRate = x.WebDiscountRate,
                                NetCost = x.NetCost,
                            })
                            .AsNoTracking()
                            .ToListAsync();

            //Find Stock
            var _itemStock = await _dbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToListAsync();

            //Find Stock Branch
            var _itemStockBranch = await _dbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode != Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Stock for Modern Center
            var _modernCenterStock = !IsConfigured(_mcDbContext) ? new Dictionary<string, ItemVM>() : await _mcDbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Stock for MMK
            var _mmkStock = !IsConfigured(_mmkDbContext) ? new Dictionary<string, ItemVM>() : await _mmkDbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());

            //Find Stock for KNS
            var _knsStock = !IsConfigured(_knsDbContext) ? new Dictionary<string, ItemVM>() : await _knsDbContext.Transactions
                .FromDate(queryParameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode) && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new ItemVM
                {
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .AsNoTracking()
                .ToDictionaryAsync(x => x.ItemCode.Trim());


            for (int i = 0; i < _requiredItems.Count; i++)
            {
                var _reqItemStock = _itemStock.Find(x => x.ItemCode.Trim() == _requiredItems[i].ItemCode.Trim());

                if (_itemStockBranch.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].BranchStock = _itemStockBranch[_requiredItems[i].ItemCode.Trim()].Stock;

                if (_modernCenterStock.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].ModernCenterStock = _modernCenterStock[_requiredItems[i].ItemCode.Trim()].Stock;

                if (_mmkStock.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].MMKStock = _mmkStock[_requiredItems[i].ItemCode.Trim()].Stock;

                if (_knsStock.ContainsKey(_requiredItems[i].ItemCode.Trim()))
                    _requiredItems[i].KNSStock = _knsStock[_requiredItems[i].ItemCode.Trim()].Stock;

                _requiredItems[i].Stock = _reqItemStock == null ? 0 : _reqItemStock.Stock;
            }

            if (queryParameters.OrderBy == "stock")
            {
                if (queryParameters.Order == 1)
                {
                    _requiredItems = _requiredItems
                   .OrderBy(x => x.Stock)
                   .ToList();
                }
                else
                {
                    _requiredItems = _requiredItems
                   .OrderByDescending(x => x.Stock)
                   .ToList();
                }
            }


            return await _requiredItems.Select(x => new
            {
                ItemCode = x.ItemCode,
                ItemDescription = x.ItemDescription,
                FixCommision = x.FixCommision,
                CashCommision = x.CashCommision,
                SMTurnoverPercentage = x.SMTurnoverPercentage,
                BMTurnoverPercentage_Part1 = x.BMTurnoverPercentage_Part1,
                BMTurnoverPercentage_Part2 = BMTurnoverPercentage_Part2,
                SalemanRate = x.SalemanRate,
                SaleRate = x.SaleRate,
                FixRate = x.FixRate,
                LockRate = x.LockRate,
                HalafRate = x.HalafRate,
                GroupRate = x.GroupRate,
                RetailRate = x.RetailRate,
                ActualRate = x.ActualRate,
                PurchaseRate = x.PurchaseRate,
                Stock = x.Stock,
                BranchStock = x.BranchStock,
                x.ModernCenterStock,
                x.MMKStock,
                x.KNSStock,
                CapacityName = x.CapacityName,
                x.CategoryName,
                x.CompanyName,

                WebRate = x.WebRate,
                WebDiscountRate = x.WebDiscountRate,
                NetCost = x.NetCost,
            })
            .Skip(queryParameters.Skip)
            .Take(queryParameters.PageCount)
            .ToDynamicListAsync();
        }
        public async Task<List<dynamic>> GetStockOfGD(ItemFilterVM filter)
        {
            var offset = _DateTime.GetUTCOffset();

            var toDate = filter.To.Date.AddDays(1).AddHours(-offset);

            return await _dbContext.Transactions
                .FromDate(filter.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && x.ItemCode == filter.ItemCode && x.Store.Stock == true && x.TransactionDate < toDate && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.Store.Code, x.Store.Description, x.Store.Abbrivation })
                .Select(x => new
                {
                    Code = x.Key.Code,
                    Description = x.Key.Description.Trim(),
                    x.Key.Abbrivation,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .AsParallel()
                .ToDynamicListAsync();
        }
        public async Task<List<dynamic>> GetStockOfBranch_GD(QueryParameters parameters)
        {
            var _goDownStock = _dbContext.Transactions
                .FromDate(parameters.FinancialYear)
                .Where(x => x.CompanyCode == Common.Constants.HEADOFFICE && x.ItemCode == parameters.FilterDescription && x.Store.Stock == true && x.TransactionStatus != TransactionStatus.PENDING)
                .GroupBy(x => new { x.Store.Code, x.Store.Description, x.Store.Abbrivation })
                .Select(x => new
                {
                    Code = x.Key.Code,
                    Name = x.Key.Description.Trim(),
                    Abbrivation = x.Key.Abbrivation.Trim(),
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .OrderByDescending(x => x.Stock)
                .AsNoTracking()
                .AsParallel()
                .ToDynamicListAsync();

            var _branchStock = _dbContext.Transactions
                .FromDate(parameters.FinancialYear)
                .Where(x => x.CompanyCode != Common.Constants.HEADOFFICE && x.ItemCode == parameters.FilterDescription)
                .GroupBy(x => new { x.Company.Code, x.Company.Name })
                .Select(x => new
                {
                    Code = x.Key.Code,
                    Name = x.Key.Name.Trim(),
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .OrderByDescending(x => x.Stock)
                .AsNoTracking()
                .AsParallel()
                .ToDynamicListAsync();

            await Task.WhenAll(_goDownStock, _branchStock);

            return new List<dynamic>
            {
                _goDownStock.Result,
                _branchStock.Result,
            };
        }
        public async Task<dynamic> GetAllItemStockOnShops(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var _requiredItems = new List<ItemVM>();

            //Get Required Items
            _requiredItems = await _dbContext.Items
                                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.CompanyCode))
                                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.CategoryCode))
                                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.CapacityCode))
                                       .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.SeriesCode))
                                       .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.TypeCode))
                                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.CapacityCode))
                                       .WhereIf(salesFilter.ItemCode.ToUpper() != Constants.ALLDATA, x => x.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                                       .Select(x => new ItemVM
                                       {
                                           ItemCode = x.ItemCode,
                                           ItemDescription = x.ItemDescription,
                                           CategoryName = x.Category.Description,
                                           CompanyName = x.Company.Description,
                                       })
                                       .OrderBy(x => x.ItemDescription)
                                       .ToListAsync();
            //Get Required Item Code Array
            var itemCodeArray = _requiredItems.Select(x => x.ItemCode).ToArray();

            //Get Branch Wise Stock of All Required Items
            var _branchStock = _dbContext.Transactions
                .Where(x => x.Company.Status == (int)Status.Active)
                .FromDate(salesFilter.FinancialYear)
                .Where(x => x.CompanyCode != Constants.HEADOFFICE && x.TransactionDate < toDate)
                .WhereIf(salesFilter.ZoneCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.ZoneCode.Contains(x.Company.ZoneCode))
                .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.TypeCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA ||
                        (salesFilter.SeriesCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode)) ||
                        salesFilter.ItemCode.ToUpper() != Constants.ALLDATA
                , x => itemCodeArray.Contains(x.ItemCode))
                .GroupBy(x => new { x.Company.Code, x.Company.Name, x.Company.Abbreviation, x.ItemCode, x.Item.ItemDescription })
                .Select(x => new
                {
                    BranchCode = x.Key.Code,
                    BranchName = x.Key.Name.Trim(),
                    BranchAbbr = x.Key.Abbreviation,
                    ItemName = x.Key.ItemDescription,
                    ItemCode = x.Key.ItemCode,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .ToDictionary(x => x.ItemCode + x.BranchCode);

            //Get GD wise Stock of All Required Items
            var NOT_REQUIRED_STORES = new string[] { "16", "21" };

            var _GDStock = _dbContext.Transactions
                .Where(x => x.Company.Status == (int)Status.Active)
                .FromDate(salesFilter.FinancialYear)
                .Where(x => !NOT_REQUIRED_STORES.Contains(x.Store.Code) && x.TransactionStatus != TransactionStatus.PENDING)
                .Where(x => x.CompanyCode == Constants.HEADOFFICE && x.Store.Stock == true && x.TransactionDate < toDate)
                .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.TypeCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA ||
                        (salesFilter.SeriesCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode)) ||
                        salesFilter.ItemCode.ToUpper() != Constants.ALLDATA
                , x => itemCodeArray.Contains(x.ItemCode))
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new
                {
                    ItemCode = x.Key.ItemCode.Trim(),
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .ToDictionary(x => x.ItemCode != null ? x.ItemCode : "");

            //Creating Branch Key
            var _branchKey = _branchStock
                                        .OrderBy(x => x.Value.BranchAbbr)
                                        .Select(x => new { x.Value.BranchCode, x.Value.BranchAbbr, x.Value.BranchName })
                                        .Distinct()
                                        .ToArray();

            List<ShopStockVM> _result = new List<ShopStockVM> { };

            foreach (var item in _requiredItems)
            {
                int[] _branchStockArray = new int[_branchKey.Length];

                int _branchSelectedBranchIndex = 0;

                //Storing all company stocks againts item code
                for (int i = 0; i < _branchKey.Length; i++)
                {
                    if (_branchKey[i].BranchCode == salesFilter.BranchCode)
                        _branchSelectedBranchIndex = Array.IndexOf(_branchKey, _branchKey[i]);

                    _branchStockArray[Array.IndexOf(_branchKey, _branchKey[i])] = _branchStock.ContainsKey(item.ItemCode + _branchKey[i].BranchCode) ? _branchStock[item.ItemCode + _branchKey[i].BranchCode].Stock : 0;
                }

                var _stockInGD = _GDStock.ContainsKey(item.ItemCode) ? _GDStock[item.ItemCode].Stock : 0;
                var _stockInBranches = _branchStockArray.Sum();

                if (!_branchStockArray.All(x => x == 0) || (_stockInGD != 0))
                {
                    //Get only items which are NOT in SHOWROOM
                    if (salesFilter.RateType == Common.ShopStockComparison.NOT_IN_SELECTED_BRANCH)
                    {
                        int _branchIndex = _branchSelectedBranchIndex;
                        if (_branchStockArray[_branchIndex] != 0) continue;
                    }
                    else if (salesFilter.RateType == Common.ShopStockComparison.NOT_IN_GODOWN)
                    {
                        //Get only items which are NOT in GD
                        if (_stockInGD != 0) continue;
                    }
                    else if (salesFilter.RateType == Common.ShopStockComparison.TOTAL_LESS_THAN_3)
                    {
                        //Get only items whose TOTAL is less than 3 - the same Total the report
                        //shows in its last column (all shops + GD), not a per-branch quantity.
                        if (_stockInBranches + _stockInGD >= 3) continue;
                    }
                    else if (salesFilter.RateType == Common.ShopStockComparison.SHOP_MORE_THAN_1)
                    {
                        //Get only items holding more than 1 in the SELECTED shop (not any shop).
                        if (_branchStockArray[_branchSelectedBranchIndex] <= 1) continue;
                    }
                    else if (salesFilter.RateType == Common.ShopStockComparison.NEGATIVE_STOCK)
                    {
                        //Get only items that are negative ANYWHERE - any shop, or the GD.
                        if (!_branchStockArray.Any(x => x < 0) && _stockInGD >= 0) continue;
                    }

                    _result.Add(new ShopStockVM
                    {
                        ItemCode = item.ItemCode,
                        Description = item.ItemDescription,
                        CategoryName = item.CategoryName,
                        CompanyName = item.CompanyName,
                        Stock = _branchStockArray,
                        GDStock = _stockInGD,
                        Total = _stockInBranches + _stockInGD
                    });
                }
            }
            ;

            return new List<dynamic>
            {
                _result
                .WhereIf(salesFilter.Above != 0, x=>x.Total >= salesFilter.Above)
                .WhereIf(salesFilter.Below != 0, x=>x.Total <= salesFilter.Below),
                _branchKey,
            };
        }
        public async Task<dynamic> GetAllItemStockOnGD(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var _requiredItems = new List<ItemVM>();

            //Get all required items
            _requiredItems = await _dbContext.Items
                                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.CompanyCode))
                                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.CategoryCode))
                                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.CapacityCode))
                                       .WhereIf(salesFilter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode), x => salesFilter.SeriesCode.Contains(x.SeriesCode))
                                       .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.TypeCode))
                                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.CapacityCode))
                                       .WhereIf(salesFilter.ItemCode.ToUpper() != Constants.ALLDATA, x => x.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                                       .Select(x => new ItemVM
                                       {
                                           ItemCode = x.ItemCode,
                                           ItemDescription = x.ItemDescription,
                                       })
                                       .ToListAsync();

            //Get stock GD Wise


            //Cut Stock Stores
            var NOT_REQUIRED_STORES = new string[] { "16", "21" };

            var employeeCode = salesFilter.EmployeeCode?.ToUpper();

            var _GDStock = _dbContext.Transactions
                .FromDate(salesFilter.FinancialYear)
                .Where(x => x.TransactionStatus != TransactionStatus.PENDING)
                .Where(x => x.CompanyCode == Constants.HEADOFFICE && x.TransactionDate < toDate)
                .WhereIf(employeeCode == null || employeeCode == Constants.YES, x => x.Store.Stock == true && !NOT_REQUIRED_STORES.Contains(x.Store.Code))
                .WhereIf(employeeCode == Constants.NO, x => x.Store.Stock == false)

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.TypeCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA ||
                        (salesFilter.SeriesCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode)) ||
                        salesFilter.ItemCode.ToUpper() != Constants.ALLDATA
                , x => _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode))
                .GroupBy(x => new { x.ItemCode, x.Store.Code, x.Store.Abbrivation, x.Store.Description })
                .Select(x => new
                {
                    ItemCode = x.Key.ItemCode.Trim(),
                    StoreCode = x.Key.Code,
                    StoreAbbr = x.Key.Abbrivation,
                    StoreDescription = x.Key.Description,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .ToDictionary(x => x.ItemCode + x.StoreCode);

            var _branchStock = _dbContext.Transactions
                .FromDate(salesFilter.FinancialYear)
                .Where(x => x.CompanyCode == salesFilter.BranchCode && x.TransactionDate < toDate)
                .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.TypeCode.ToUpper() != Constants.ALLDATA ||
                        salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA ||
                        (salesFilter.SeriesCode?.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.SeriesCode)) ||
                        salesFilter.ItemCode.ToUpper() != Constants.ALLDATA
                , x => _requiredItems.Select(q => q.ItemCode).Contains(x.ItemCode))
                .GroupBy(x => new { x.ItemCode })
                .Select(x => new
                {
                    ItemCode = x.Key.ItemCode.Trim(),
                    Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .ToDictionary(x => x.ItemCode);

            //Get GD List
            var _GDKey = _GDStock
                                .OrderBy(x => x.Value.StoreAbbr)
                                .Select(x => new { x.Value.StoreCode, x.Value.StoreAbbr, x.Value.StoreDescription })
                                .Distinct()
                                .ToArray();

            List<dynamic> _result = new List<dynamic> { };

            foreach (var item in _requiredItems)
            {
                int[] _GDStockArray = new int[_GDKey.Length];

                for (int i = 0; i < _GDKey.Length; i++)
                {
                    _GDStockArray[Array.IndexOf(_GDKey, _GDKey[i])] = _GDStock.ContainsKey(item.ItemCode + _GDKey[i].StoreCode) ? _GDStock[item.ItemCode + _GDKey[i].StoreCode].Stock : 0;
                }

                var _stockInAllGD = _GDStockArray.Sum();

                if (salesFilter.BranchCode != Constants.HEADOFFICE)
                    item.BranchStock = _branchStock.ContainsKey(item.ItemCode) ? _branchStock[item.ItemCode].Stock : 0;

                if (!(_stockInAllGD == 0 && item.BranchStock == 0))
                {
                    _result.Add(new
                    {
                        item.ItemCode,
                        Description = item.ItemDescription,
                        ShowRoomStock = item.BranchStock,
                        Stock = _GDStockArray,
                        Total = _stockInAllGD
                    });
                }
            }
            ;

            return new List<dynamic>
            {
                _result,
                _GDKey,
            };
        }
        /*public async Task<List<PriceChangeDetail>> GetPriceChangeHistory123(PriceHistoryVM priceHistoryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.PriceChangeDetails
                .WhereIf(priceHistoryVM.CompanyCode != null && priceHistoryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CompanyCode.ToUpper() != "NULL", x => x.Item.CompanyCode == priceHistoryVM.CompanyCode)
                .WhereIf(priceHistoryVM.CategoryCode != null && priceHistoryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CategoryCode.ToUpper() != "NULL", x => x.Item.CategoryCode == priceHistoryVM.CategoryCode)
                .WhereIf(priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.COMMISSION_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                            x.PriceChangeHeader.SheetType == null)
                .Include(x => x.PriceChangeHeader)
                .AsNoTracking()
                .OrderByDescending(x => x.CreationDate)
                .ToListAsync();
        }*/

        public async Task<List<PriceChangeDetail>> GetPriceChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            if (priceHistoryVM.Date != null)
            {
                var _financialYear = _FinancialYear.GetCurrentFinancialYearFromDate(priceHistoryVM.Date ?? new DateTime());

                var _Stock = _dbContext.Transactions
                   .FromDate(_financialYear)
                   .Where(x => x.TransactionStatus != TransactionStatus.PENDING)
                   .WhereIf(priceHistoryVM.CompanyCode != null && priceHistoryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CompanyCode.ToUpper() != "NULL", x => x.Item.CompanyCode == priceHistoryVM.CompanyCode)
                   .WhereIf(priceHistoryVM.CategoryCode != null && priceHistoryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CategoryCode.ToUpper() != "NULL", x => x.Item.CategoryCode == priceHistoryVM.CategoryCode)
                   .Where(x => x.CompanyCode == priceHistoryVM.BranchCode && x.TransactionDate.AddHours(_utcTimeOffset).Date <= priceHistoryVM.Date.Value.Date)
                   .GroupBy(x => new { x.ItemCode, name = x.Item.ItemDescription })
                   .Select(x => new
                   {
                       ItemCode = x.Key.ItemCode.Trim(),
                       ItemDescription = x.Key.name.Trim(),
                       Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                   })
                   .Where(x => x.Stock != 0)
                   .ToDictionary(x => x.ItemCode);

                var _result = await _dbContext.PriceChangeDetails
                    .WhereIf(priceHistoryVM.CompanyCode != null && priceHistoryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CompanyCode.ToUpper() != "NULL", x => x.Item.CompanyCode == priceHistoryVM.CompanyCode)
                    .WhereIf(priceHistoryVM.CategoryCode != null && priceHistoryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CategoryCode.ToUpper() != "NULL", x => x.Item.CategoryCode == priceHistoryVM.CategoryCode)
                    .WhereIf(priceHistoryVM.ItemCode.ToUpper() != Constants.ALLDATA && priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                    .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                    .Where(x =>
                            x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.COMMISSION_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                            x.PriceChangeHeader.SheetType == null)
                    .Where(x => x.PriceChangeHeader.CostSheetType != CostSheetType.COMMAND)
                    .Include(x => x.PriceChangeHeader)
                    .AsNoTracking()
                    .OrderByDescending(x => x.CreationDate)
                    .ToListAsync();

                var productList = await _dbContext.Items.Where(x => _Stock.Keys.Contains(x.ItemCode)).ToDictionaryAsync(x => x.ItemCode);

                foreach (var item in _result)
                {
                    if (productList.ContainsKey(item.ItemCode))
                    {
                        item.CashCommission = productList[item.ItemCode].CashCommision;
                        item.FixCommission = productList[item.ItemCode].FixCommision;
                    }
                }

                return _result
                    .WhereIf(priceHistoryVM.Filter.ToUpper() != Constants.ALLDATA, x => _Stock.ContainsKey(x.ItemCode))
                    .ToList();
            }
            else
            {
                return await _dbContext.PriceChangeDetails
                            .WhereIf(priceHistoryVM.CompanyCode != null && priceHistoryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CompanyCode.ToUpper() != "NULL", x => x.Item.CompanyCode == priceHistoryVM.CompanyCode)
                            .WhereIf(priceHistoryVM.CategoryCode != null && priceHistoryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CategoryCode.ToUpper() != "NULL", x => x.Item.CategoryCode == priceHistoryVM.CategoryCode)
                            .WhereIf(priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                            .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                            .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.COMMISSION_SHEET ||
                            x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                            x.PriceChangeHeader.SheetType == null)
                            .Where(x => x.PriceChangeHeader.CostSheetType != CostSheetType.COMMAND)
                            .Include(x => x.PriceChangeHeader)
                            .AsNoTracking()
                            .OrderByDescending(x => x.CreationDate)
                            .ToListAsync();
            }
        }

        public async Task<List<PriceChangeDetail>> GetTurnoverChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.PriceChangeDetails
                .WhereIf(priceHistoryVM.CompanyCode != null && priceHistoryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CompanyCode.ToUpper() != "NULL", x => x.Item.CompanyCode == priceHistoryVM.CompanyCode)
                .WhereIf(priceHistoryVM.CategoryCode != null && priceHistoryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CategoryCode.ToUpper() != "NULL", x => x.Item.CategoryCode == priceHistoryVM.CategoryCode)
                .WhereIf(priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.TURNOVER_SHEET && x.PriceChangeHeader.CostSheetType != CostSheetType.COMMAND)
                .Include(x => x.PriceChangeHeader)
                .AsNoTracking()
                .OrderByDescending(x => x.CreationDate)
                .ToListAsync();
        }

        public async Task<List<PriceChangeDetail>> GetItemCommandHistory(PriceHistoryVM priceHistoryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.PriceChangeDetails
                .WhereIf(priceHistoryVM.CompanyCode != null && priceHistoryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CompanyCode.ToUpper() != "NULL", x => x.Item.CompanyCode == priceHistoryVM.CompanyCode)
                .WhereIf(priceHistoryVM.CategoryCode != null && priceHistoryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CategoryCode.ToUpper() != "NULL", x => x.Item.CategoryCode == priceHistoryVM.CategoryCode)
                .WhereIf(priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET && x.PriceChangeHeader.CostSheetType == CostSheetType.COMMAND)
                .Include(x => x.PriceChangeHeader)
                .AsNoTracking()
                .OrderByDescending(x => x.PriceChangeHeader.ApplicableFrom)
                .ToListAsync();
        }

        public async Task<List<PriceChangeDetail>> GetTurnoverCommandHistory(PriceHistoryVM priceHistoryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.PriceChangeDetails
                .WhereIf(priceHistoryVM.CompanyCode != null && priceHistoryVM.CompanyCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CompanyCode.ToUpper() != "NULL", x => x.Item.CompanyCode == priceHistoryVM.CompanyCode)
                .WhereIf(priceHistoryVM.CategoryCode != null && priceHistoryVM.CategoryCode.ToUpper() != Common.Constants.ALLDATA && priceHistoryVM.CategoryCode.ToUpper() != "NULL", x => x.Item.CategoryCode == priceHistoryVM.CategoryCode)
                .WhereIf(priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.TURNOVER_SHEET && x.PriceChangeHeader.CostSheetType == CostSheetType.COMMAND)
                .Include(x => x.PriceChangeHeader)
                .AsNoTracking()
                .OrderByDescending(x => x.PriceChangeHeader.ApplicableFrom)
                .ToListAsync();
        }

        public async Task<List<dynamic>> GetFixCommissionChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.CommissionDetails
                .Where(x => x.Type == CommissionType.FIX_COMMISSION)
                .WhereIf(priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                .AsNoTracking()
                .OrderByDescending(x => x.CreationDate)
                .ToDynamicListAsync();
        }
        public async Task<List<dynamic>> GetCashCommissionChangeHistory(PriceHistoryVM priceHistoryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.CommissionDetails
                .Where(x => x.Type == CommissionType.CASH_COMMISSION)
                .WhereIf(priceHistoryVM.ItemCode != null, x => x.ItemCode == priceHistoryVM.ItemCode)
                .WhereIf(priceHistoryVM.Date != null, x => x.CreationDate.AddHours(_utcTimeOffset).Date == priceHistoryVM.Date.Value.Date)
                .AsNoTracking()
                .OrderByDescending(x => x.CreationDate)
                .ToDynamicListAsync();
        }
        public async Task<List<dynamic>> ItemReOrderLevelReport_HO(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var _primarySaleResult = await _dbContext
                                    .Transactions
                                    .Where(x =>
                                    (
                                        x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC ||
                                        x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                                        x.TransactionDate >= fromDate &&
                                        x.TransactionDate < toDate &&
                                        x.CompanyCode == Constants.HEADOFFICE
                                    )
                                   .WhereSaleType(salesFilter.SaleType)
                                   .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                                   .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                                   .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                                   .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                                   .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                                   .GroupBy(x => new { x.Item.ItemCode, name = x.Item.ItemDescription, companyCode = x.Item.CompanyCode, companyName = x.Item.Company.Description, categoryCode = x.Item.CategoryCode, categoryName = x.Item.Category.Description })
                                   .Select(x => new ItemReorderVM
                                   {
                                       ItemCode = x.Key.ItemCode,
                                       ItemDescription = x.Key.name.Trim(),
                                       CompanyCode = x.Key.companyCode,
                                       CompanyName = x.Key.companyName,
                                       CategoryCode = x.Key.categoryCode,
                                       CategoryName = x.Key.categoryName,
                                       PrimarySaleQuantity = x.Sum(x => (x.Type == TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.Quantity : -x.Quantity),
                                       Stock = 0,
                                   })
                                   .OrderBy(x => x.ItemCode)
                                   .ToDictionaryAsync(x => x.ItemCode);

            var _secondarySaleResult = await _dbContext
                                   .Transactions
                                   .Where(x =>
                                   (
                                       x.Company.Status == (int)Status.Active &&
                                       x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                                       x.TransactionDate >= fromDate &&
                                       x.TransactionDate < toDate
                                   )
                                  .WhereSaleType(salesFilter.SaleType)
                                  .Where(x => _primarySaleResult.Keys.Contains(x.ItemCode))
                                  .GroupBy(x => new { x.Item.ItemCode, name = x.Item.ItemDescription })
                                  .Select(x => new ItemReorderVM
                                  {
                                      ItemCode = x.Key.ItemCode,
                                      ItemDescription = x.Key.name.Trim(),
                                      SecondarySaleQuantity = x.Sum(x => (x.Type == TransactionType.INV) ? x.Quantity : -x.Quantity),
                                  })
                                  .OrderBy(x => x.ItemCode)
                                  .ToDictionaryAsync(x => x.ItemCode);

            #region Finding All Items Stock  Greater Than 0
            //Get stock GD Wise
            var NOT_REQUIRED_STORES = new string[] { "16", "21" };

            //Query Initialization
            var _stockQuery = _dbContext.Transactions
                       .FromDate(salesFilter.FinancialYear)
                       .Where(x => x.TransactionDate < toDate && x.CompanyCode == Constants.HEADOFFICE);

            var _stockQueryResult = await _stockQuery
                       .Where(x => !NOT_REQUIRED_STORES.Contains(x.Store.Code) && x.TransactionStatus != TransactionStatus.PENDING)
                       .Where(x => _primarySaleResult.Keys.Contains(x.ItemCode) && x.Store.Stock == true)
                       .GroupBy(x => new { x.Item.ItemCode, name = x.Item.ItemDescription })
                       .Select(x => new ItemReorderVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.name.Trim(),
                           Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                       })
                       .Where(x => x.Stock != 0)
                       .ToDictionaryAsync(x => x.ItemCode);

            foreach (var item in _primarySaleResult.Values)
            {
                if (_stockQueryResult.ContainsKey(item.ItemCode))
                {
                    _primarySaleResult[item.ItemCode].Stock = _stockQueryResult[item.ItemCode].Stock;

                }

                if (_secondarySaleResult.ContainsKey(item.ItemCode))
                {
                    _primarySaleResult[item.ItemCode].SecondarySaleQuantity = _secondarySaleResult[item.ItemCode].SecondarySaleQuantity;
                }
            }
            #endregion

            return await _primarySaleResult.Values.Where(x => x.ReOrder > 0).ToDynamicListAsync();
        }

        public async Task<List<dynamic>> ItemMinimumLevelReport_HO(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            var _primarySaleResult = await _dbContext
                                    .Transactions
                                    .Where(x =>
                                    (
                                        x.Type == Common.TransactionType.ISS || x.Type == Common.TransactionType.REC ||
                                        x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                                        x.TransactionDate >= fromDate &&
                                        x.TransactionDate < toDate &&
                                        x.CompanyCode == Constants.HEADOFFICE
                                    )
                                   //.WhereSaleType(salesFilter.SaleType)
                                   .WhereIf(salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.StoreCode.Contains(x.StoreCode))

                                   .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                                   .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                                   .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                                   .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                                   .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                                   .GroupBy(x => new { x.Item.ItemCode, name = x.Item.ItemDescription, companyCode = x.Item.CompanyCode, companyName = x.Item.Company.Description })
                                   .Select(x => new ItemReorderVM
                                   {
                                       ItemCode = x.Key.ItemCode,
                                       ItemDescription = x.Key.name.Trim(),
                                       CompanyCode = x.Key.companyCode,
                                       CompanyName = x.Key.companyName,
                                       PrimarySaleQuantity = x.Sum(x => (x.Type == TransactionType.ISS || x.Type == Common.TransactionType.INV) ? x.Quantity : -x.Quantity),
                                       Stock = 0,
                                   })
                                   .OrderBy(x => x.ItemCode)
                                   .ToDictionaryAsync(x => x.ItemCode);

            //Get stock GD Wise
            var NOT_REQUIRED_STORES = new string[] { "16", "21" };

            var _GDStock = _dbContext.Transactions
                .FromDate(salesFilter.FinancialYear)
                .Where(x => !NOT_REQUIRED_STORES.Contains(x.Store.Code) && x.TransactionStatus != TransactionStatus.PENDING)
                .Where(x => x.CompanyCode == Constants.HEADOFFICE && x.Store.Stock == true && x.TransactionDate < toDate)

                .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))

                //.WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA ||
                //        salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA ||
                //        salesFilter.TypeCode.ToUpper() != Constants.ALLDATA ||
                //        salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA ||
                //        salesFilter.ItemCode.ToUpper() != Constants.ALLDATA
                //, x => _primarySaleResult.Values.Select(q => q.ItemCode).Contains(x.ItemCode))
                .GroupBy(x => new { x.ItemCode, name = x.Item.ItemDescription, companyCode = x.Item.CompanyCode, companyName = x.Item.Company.Description, x.Store.Code, x.Store.Abbrivation, x.Store.Description })
                .Select(x => new
                {
                    ItemCode = x.Key.ItemCode.Trim(),
                    ItemDescription = x.Key.name.Trim(),
                    CompanyCode = x.Key.companyCode,
                    CompanyName = x.Key.companyName,
                    StoreCode = x.Key.Code,
                    StoreAbbr = x.Key.Abbrivation,
                    StoreDescription = x.Key.Description,
                    Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                })
                .Where(x => x.Stock != 0)
                .ToDictionary(x => x.ItemCode + x.StoreCode);

            //Now Because If there is any product which is not sale (Present in _primarySaleResult) but the stock is negative in stock 
            //Then it will not shown in this report so, to show those type of items we need to find itemsList which have negative stock
            var _ItemHavingNegativeStock = _GDStock.Values.Where(x => x.Stock <= 0);

            //Get GD List
            var _GDKey = _GDStock
                                .OrderBy(x => x.Value.StoreAbbr)
                                .Select(x => new { x.Value.StoreCode, x.Value.StoreAbbr, x.Value.StoreDescription })
                                .Distinct()
                                .ToArray();

            int _specificGDIndex = -1;

            if (salesFilter.StoreCode.ToUpper() != Common.Constants.ALLDATA)
            {
                // Get the index of the storeCode in _GDKey array
                _specificGDIndex = Array.FindIndex(_GDKey, x => x.StoreCode == salesFilter.StoreCode);
            }

            List<dynamic> _result = new List<dynamic> { };

            foreach (var itemReorder in _primarySaleResult.Values)
            {
                int[] _GDStockArray = new int[_GDKey.Length];

                for (int i = 0; i < _GDKey.Length; i++)
                {
                    _GDStockArray[Array.IndexOf(_GDKey, _GDKey[i])] = _GDStock.ContainsKey(itemReorder.ItemCode + _GDKey[i].StoreCode) ? _GDStock[itemReorder.ItemCode + _GDKey[i].StoreCode].Stock : 0;
                }

                var _stockInAllGD = 0;

                if (_specificGDIndex != -1)
                {
                    _stockInAllGD = _GDStockArray[_specificGDIndex];
                }
                else
                    _stockInAllGD = _GDStockArray.Sum();

                if (_stockInAllGD != 0)
                {
                    itemReorder.Stock = _stockInAllGD;
                }

                itemReorder.GDStockArray = _GDStockArray;
            }
            ;

            foreach (var itemDetails in _ItemHavingNegativeStock)
            {
                if (_primarySaleResult.ContainsKey(itemDetails.ItemCode))
                    continue;

                ItemReorderVM itemReorderVM = new ItemReorderVM
                {
                    ItemCode = itemDetails.ItemCode,
                    ItemDescription = itemDetails.ItemDescription,
                    CompanyCode = itemDetails.CompanyCode,
                    CompanyName = itemDetails.CompanyName,
                    PrimarySaleQuantity = 0,
                };

                int[] _GDStockArray = new int[_GDKey.Length];

                for (int i = 0; i < _GDKey.Length; i++)
                {
                    _GDStockArray[Array.IndexOf(_GDKey, _GDKey[i])] = _GDStock.ContainsKey(itemDetails.ItemCode + _GDKey[i].StoreCode) ? _GDStock[itemDetails.ItemCode + _GDKey[i].StoreCode].Stock : 0;
                }

                var _stockInAllGD = 0;

                if (_specificGDIndex != -1)
                {
                    _stockInAllGD = _GDStockArray[_specificGDIndex];
                }
                else
                    _stockInAllGD = _GDStockArray.Sum();

                if (_stockInAllGD != 0)
                {
                    itemReorderVM.Stock = _stockInAllGD;
                }

                itemReorderVM.GDStockArray = _GDStockArray;

                _primarySaleResult.Add(itemDetails.ItemCode, itemReorderVM);
            }

            return new List<dynamic>
            {
                _primarySaleResult.Values.OrderBy(x=>x.ItemCode).Where(x => x.ReOrder > 0),
                _GDKey,
            };
        }
        public async Task<List<ItemStatusVM>> ItemStatus(ItemFilterVM salesFilter)
        {
            var offset = _DateTime.GetUTCOffset();

            var fromDate = salesFilter.From.Date.AddHours(-offset);
            var toDate = salesFilter.To.Date.AddDays(1).AddHours(-offset);

            #region Finding All Items Stock  Greater Than 0
            //Query Initialization
            var _stockQuery = _dbContext.Transactions
                       .FromDate(salesFilter.FinancialYear)
                       .Where(x => x.TransactionDate < fromDate && x.Company.Status != (int)Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING);

            var _stockQueryResult = await _stockQuery
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(salesFilter.StoreCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.StoreCode.Trim()), x => salesFilter.StoreCode.Contains(x.StoreCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()))
                       .GroupBy(x => new
                       {
                           x.Item.ItemCode,
                           name = x.Item.ItemDescription,
                           categoryName = x.Item.Category.Description,
                           x.Item.FixCommision,
                           x.Item.CashCommision,
                           x.Item.ActualRate,
                           x.Item.SalemanRate,
                           x.Item.RetailRate,
                           x.Item.FixRate,
                           x.Item.LockRate,
                           x.Item.HalafRate,
                           x.Item.GroupRate
                       })
                       .Select(x => new ItemVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           FixCommision = x.Key.FixCommision,
                           CashCommision = x.Key.CashCommision,
                           ActualRate = x.Key.ActualRate,
                           SalemanRate = x.Key.SalemanRate,
                           RetailRate = x.Key.RetailRate,
                           FixRate = x.Key.FixRate,
                           LockRate = x.Key.LockRate,
                           HalafRate = x.Key.HalafRate,
                           GroupRate = x.Key.GroupRate,
                           ItemDescription = x.Key.name.Trim(),
                           CategoryName = x.Key.categoryName.Trim(),
                           Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                       })
                       .Where(x => x.Stock != 0)
                       .ToListAsync();
            #endregion
            #region Finding All Items Having Movement In Between From or To Date
            var _transactionQuery = _dbContext.Transactions
                       .FromDate(salesFilter.FinancialYear)
                       .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.Company.Status != (int)Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                       .WhereIf(salesFilter.BranchCode.ToUpper() != Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                       .WhereIf(salesFilter.CompanyCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Item.CompanyCode))
                       .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                       .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                       .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                       .WhereIf(salesFilter.StoreCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(salesFilter.StoreCode.Trim()), x => salesFilter.StoreCode.Contains(x.StoreCode))
                       .WhereIf(salesFilter.ItemCode.ToUpper() != Constants.ALLDATA, x => x.Item.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()));

            var _transactionQueryResult = await _transactionQuery
                .GroupBy(x => new
                {
                    x.Item.ItemCode,
                    x.Item.ItemDescription,
                    categoryName = x.Item.Category.Description,
                    x.Item.FixCommision,
                    x.Item.CashCommision,
                    x.Item.ActualRate,
                    x.Item.SalemanRate,
                    x.Item.RetailRate,
                    x.Item.FixRate,
                    x.Item.LockRate,
                    x.Item.HalafRate,
                    x.Item.GroupRate
                })
                .Select(x => new ItemStatusVM
                {
                    Receive = x.Sum(x => x.Type == TransactionType.REC ? x.Quantity : 0),
                    Issue = x.Sum(x => x.Type == TransactionType.ISS ? x.Quantity : 0),
                    MovIssue = x.Sum(x => x.Type == TransactionType.MOV && x.Quantity < 0 ? x.Quantity : 0),
                    MovReceive = x.Sum(x => x.Type == TransactionType.MOV && x.Quantity > 0 ? x.Quantity : 0),
                    //Purchase = salesFilter.Status.Contains(ItemStatusFilter.Without_Purchase) ? 0 : x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : 0),
                    //PurchaseReturn = salesFilter.Status.Contains(ItemStatusFilter.Without_Purchase) ? 0 : x.Sum(x => x.Type == TransactionType.PRN ? x.Quantity : 0),
                    Purchase = x.Sum(x => x.Type == TransactionType.BIL ? x.Quantity : 0),
                    PurchaseReturn = x.Sum(x => x.Type == TransactionType.PRN ? x.Quantity : 0),
                    Sale = x.Sum(x => x.Type == TransactionType.INV ? x.Quantity : 0),
                    SaleReturn = x.Sum(x => x.Type == TransactionType.SRN ? x.Quantity : 0),
                    ItemCode = x.Key.ItemCode.Trim(),
                    ItemName = x.Key.ItemDescription,
                    CategoryName = x.Key.categoryName.Trim(),
                    FixCommission = x.Key.FixCommision,
                    CashCommission = x.Key.CashCommision,
                    ActualRate = x.Key.ActualRate,
                    SalemanRate = x.Key.SalemanRate,
                    RetailRate = x.Key.RetailRate,
                    FixRate = x.Key.FixRate,
                    LockRate = x.Key.LockRate,
                    HalafRate = x.Key.HalafRate,
                    GroupRate = x.Key.GroupRate,
                })
                .ToListAsync();
            #endregion

            #region Merge the Results
            // This loop will iterate over Stock Query Result
            // And because transaction Query item has no stock, so we will map items according

            var _itemStatusList = new List<ItemStatusVM>();
            for (int i = 0; i < _stockQueryResult.Count; i++)
            {
                var _itemStatus = new ItemStatusVM();
                _itemStatus.ItemCode = _stockQueryResult[i].ItemCode;
                _itemStatus.ItemName = _stockQueryResult[i].ItemDescription;
                _itemStatus.CategoryName = _stockQueryResult[i].CategoryName;
                _itemStatus.FixCommission = _stockQueryResult[i].FixCommision;
                _itemStatus.CashCommission = _stockQueryResult[i].CashCommision;
                _itemStatus.SalemanRate = _stockQueryResult[i].SalemanRate;
                _itemStatus.ActualRate = _stockQueryResult[i].ActualRate;

                _itemStatus.RetailRate = _stockQueryResult[i].RetailRate;
                _itemStatus.FixRate = _stockQueryResult[i].FixRate;
                _itemStatus.LockRate = _stockQueryResult[i].LockRate;
                _itemStatus.HalafRate = _stockQueryResult[i].HalafRate;
                _itemStatus.GroupRate = _stockQueryResult[i].GroupRate;

                _itemStatus.OpeningBalance = _stockQueryResult[i].Stock;

                var dataInTransactionList = _transactionQueryResult.Find(x => x.ItemCode == _stockQueryResult[i].ItemCode);
                _itemStatus.MovReceive = dataInTransactionList != null ? dataInTransactionList.MovReceive : 0;
                _itemStatus.MovIssue = dataInTransactionList != null ? dataInTransactionList.MovIssue : 0;
                _itemStatus.Receive = dataInTransactionList != null ? dataInTransactionList.Receive : 0;
                _itemStatus.Issue = dataInTransactionList != null ? dataInTransactionList.Issue : 0;
                _itemStatus.Purchase = dataInTransactionList != null ? dataInTransactionList.Purchase : 0;
                _itemStatus.PurchaseReturn = dataInTransactionList != null ? dataInTransactionList.PurchaseReturn : 0;
                _itemStatus.Sale = dataInTransactionList != null ? dataInTransactionList.Sale : 0;
                _itemStatus.SaleReturn = dataInTransactionList != null ? dataInTransactionList.SaleReturn : 0;

                _itemStatus.ClosingBalance = (_itemStatus.OpeningBalance + _itemStatus.Purchase + _itemStatus.Receive + _itemStatus.SaleReturn) - (_itemStatus.PurchaseReturn + _itemStatus.Issue + _itemStatus.Sale) + (_itemStatus.MovIssue + _itemStatus.MovReceive);

                if (salesFilter.BranchCode != Constants.HEADOFFICE)
                    _itemStatus.Percentage = (_itemStatus.OpeningBalance + _itemStatus.Receive - _itemStatus.Issue) == 0 ? 0 : ((double)(_itemStatus.Sale - _itemStatus.SaleReturn) / (_itemStatus.OpeningBalance + _itemStatus.Receive - _itemStatus.Issue)) * 100;
                else
                    _itemStatus.Percentage = (_itemStatus.OpeningBalance + _itemStatus.Purchase - _itemStatus.PurchaseReturn) == 0 ? 0 : ((double)((_itemStatus.Sale + _itemStatus.Issue) - (_itemStatus.SaleReturn + _itemStatus.Receive)) / (_itemStatus.OpeningBalance + _itemStatus.Purchase - _itemStatus.PurchaseReturn)) * 100;

                _itemStatusList.Add(_itemStatus);
            }

            for (int i = 0; i < _transactionQueryResult.Count; i++)
            {
                var _tempItem = _stockQueryResult.FirstOrDefault(x => x.ItemCode == _transactionQueryResult[i].ItemCode);

                _transactionQueryResult[i].OpeningBalance = _tempItem != null ? _tempItem.Stock : 0;
                _transactionQueryResult[i].ClosingBalance = (_transactionQueryResult[i].OpeningBalance + _transactionQueryResult[i].Purchase + _transactionQueryResult[i].Receive + _transactionQueryResult[i].SaleReturn) - (_transactionQueryResult[i].PurchaseReturn + _transactionQueryResult[i].Issue + _transactionQueryResult[i].Sale) + (_transactionQueryResult[i].MovIssue + _transactionQueryResult[i].MovReceive);

                if (salesFilter.BranchCode != Constants.HEADOFFICE)
                    _transactionQueryResult[i].Percentage = _transactionQueryResult[i].OpeningBalance + _transactionQueryResult[i].Receive - _transactionQueryResult[i].Issue == 0 ? 0 : ((double)(_transactionQueryResult[i].Sale - _transactionQueryResult[i].SaleReturn) / (_transactionQueryResult[i].OpeningBalance + _transactionQueryResult[i].Receive - _transactionQueryResult[i].Issue)) * 100;
                else
                    _transactionQueryResult[i].Percentage = _transactionQueryResult[i].OpeningBalance + _transactionQueryResult[i].Purchase - _transactionQueryResult[i].PurchaseReturn == 0 ? 0 : ((double)((_transactionQueryResult[i].Sale + _transactionQueryResult[i].Issue) - (_transactionQueryResult[i].SaleReturn + _transactionQueryResult[i].Receive)) / (_transactionQueryResult[i].OpeningBalance + _transactionQueryResult[i].Purchase - _transactionQueryResult[i].PurchaseReturn)) * 100;

                _itemStatusList.Add(_transactionQueryResult[i]);
            }
            #endregion


            // For Computing Secondary Sale
            if (salesFilter.BranchCode == Constants.HEADOFFICE)
            {
                #region Finding All Items Sale In Between From or To Date
                var _saleQuery = _dbContext.Transactions
                           .FromDate(salesFilter.FinancialYear)
                           //Not required Pending Transactions
                           .Where(x => x.TransactionStatus != TransactionStatus.PENDING)
                           .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.Company.Status != (int)Common.Status.NotActive && (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN))
                           .Where(x => x.CompanyCode != Constants.HEADOFFICE)
                           .Join(_dbContext.Items, Transactions => new { ec = Transactions.ItemCode }, Items => new { ec = Items.ItemCode }, (Transactions, Items) => new { Transactions, Items })
                           .WhereIf(salesFilter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CompanyCode.Contains(x.Items.CompanyCode))
                           .WhereIf(salesFilter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Items.CategoryCode))
                           .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Items.CapacityCode))
                           .WhereIf(salesFilter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Items.TypeCode))
                           .WhereIf(salesFilter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.Items.ItemCode.ToUpper().Contains(salesFilter.ItemCode.ToUpper()) || x.Items.ItemDescription.ToUpper().Contains(salesFilter.ItemCode.ToUpper()));

                var _saleQueryResult = await _saleQuery
                    .GroupBy(x => new { x.Items.ItemCode, x.Items.ItemDescription, CategoryName = x.Items.Category.Description })
                    .Select(x => new ItemStatusVM
                    {
                        ClosingBalance = 0,
                        OpeningBalance = 0,
                        SecondarySale = x.Sum(x => x.Transactions.Type == Common.TransactionType.INV ? x.Transactions.Quantity : 0),
                        SecondarySaleReturn = x.Sum(x => x.Transactions.Type == Common.TransactionType.SRN ? x.Transactions.Quantity : 0),
                        ItemCode = x.Key.ItemCode.Trim(),
                        ItemName = x.Key.ItemDescription,
                        CategoryName = x.Key.CategoryName
                    })
                    .ToListAsync();
                #endregion

                _itemStatusList = _itemStatusList
                                 .DistinctBy(x => x.ItemCode)
                                 .ToList();

                foreach (var item in _saleQueryResult)
                {
                    var _itemIndex = _itemStatusList.FindIndex(x => x.ItemCode == item.ItemCode);

                    if (_itemIndex >= 0)
                    {
                        _itemStatusList[_itemIndex].SecondarySale = item.SecondarySale;
                        _itemStatusList[_itemIndex].SecondarySaleReturn = item.SecondarySaleReturn;
                    }
                    else
                    {
                        _itemStatusList.Add(item);
                    }
                }
            }

            return _itemStatusList
                .DistinctBy(x => x.ItemCode)
                .WhereIf(salesFilter.ZoneCode == Common.ItemStatus.NO_SALE, x => x.Percentage <= 0 && x.ClosingBalance != 0)
                .WhereIf(salesFilter.ZoneCode == Common.ItemStatus.SLOW_MOVING, x => x.Percentage > 0 && x.Percentage < 21)
                .WhereIf(salesFilter.ZoneCode == Common.ItemStatus.AVERAGE, x => x.Percentage >= 21 && x.Percentage < 71)
                .WhereIf(salesFilter.ZoneCode == Common.ItemStatus.FAST, x => x.Percentage >= 71)
                .WhereIf(salesFilter.Status == ItemStatusFilter.Exclude_Items_Having_No_Movement, x => x.Receive != 0 || x.Issue != 0 || x.Sale != 0 || x.SaleReturn != 0 || x.Purchase != 0 || x.PurchaseReturn != 0)
                .WhereIf(salesFilter.Status == ItemStatusFilter.Show__Only_Items_Having_No_Movement, x => x.Receive == 0 && x.Issue == 0 && x.Sale == 0 && x.SaleReturn == 0 && x.Purchase == 0 && x.PurchaseReturn == 0)
                .WhereIf(salesFilter.Status == ItemStatusFilter.Without_Purchase, x => x.Purchase + x.PurchaseReturn == 0)
                .OrderBy(x => x.ItemCode)
                .ToList();
        }
        public async Task<List<ItemStockVM>> ItemStock(ItemFilterVM filter)
        {
            var offset = _DateTime.GetUTCOffset();

            var toDate = filter.To.Date.AddDays(1).AddHours(-offset);

            #region Finding All Items Stock  Greater Than 0

            var _transactionQuery = _dbContext.Transactions
                              .FromDate(filter.FinancialYear)
                              .Where(x => x.TransactionDate < toDate && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.EmployeeCode.Contains(x.EmployeeCode))
                              .WhereIf(filter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => filter.StoreCode.Contains(x.StoreCode));

            var _itemQuery = _dbContext.Items
                              .WhereStatus(filter.Status)
                              .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.CapacityCode))
                              .WhereIf(filter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(filter.SeriesCode), x => filter.SeriesCode.Contains(x.SeriesCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.TypeCode))
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _stockQueryResult = _itemQuery
                       .Join(_transactionQuery, Items => new { ec = Items.ItemCode }, Transactions => new { ec = Transactions.ItemCode }, (Items, Transactions) => new { Items, Transactions })
                       .GroupBy(x => new
                       {
                           x.Items.ItemCode,
                           name = x.Items.ItemDescription,
                           rate = (filter.RateType == RatesCode.ActualRate || filter.RateType == RatesCode.AverageActualRate) ? x.Items.ActualRate :
                                                                                                                                            (filter.RateType == RatesCode.PurchaseRate || filter.RateType == RatesCode.AveragePurchaseRate ? x.Items.PurchaseRate :
                                                                                                                                                                                       ((filter.RateType == RatesCode.SMRate || filter.RateType == RatesCode.AverageSMRate) ? x.Items.SalemanRate : x.Items.RetailRate))
                       })
                       .Select(x => new ItemStockVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.name.Trim(),
                           Rate = x.Key.rate,
                           Stock = x.Sum(x => (x.Transactions.Type == Common.TransactionType.INV || x.Transactions.Type == Common.TransactionType.PRN || x.Transactions.Type == Common.TransactionType.ISS) ? -x.Transactions.Quantity : x.Transactions.Quantity),
                       });
            #endregion

            var _result = await _stockQueryResult
                .WhereIf(filter.ZoneCode == Common.ItemStock.POSITIVE, x => x.Stock > 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NEGATIVE, x => x.Stock < 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.ZERO, x => x.Stock == 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NON_ZERO, x => x.Stock != 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.MORE_THAN_ONE, x => x.Stock > 1)
                .OrderBy(x => x.ItemCode)
                .ToListAsync();

            var _requiredItems = _result.Select(x => x.ItemCode);

            //If user selected previous date then we need to finds rates accordingly
            if (filter.To.Date != _DateTime.Now().Date
                && (filter.RateType != RatesCode.AverageActualRate && filter.RateType != RatesCode.AveragePurchaseRate && filter.RateType != RatesCode.AverageSMRate))
            {

                var _priceList = await _dbContext.PriceChangeDetails
                                           .Where(x => x.CreationDate < toDate && _requiredItems.Contains(x.ItemCode))

                                           .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                                                       x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                                                       x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                                                       x.PriceChangeHeader.SheetType == null)

                                           .Where(x => x.PriceChangeHeader.CostSheetType == CostSheetType.POLICY ||
                                                       x.PriceChangeHeader.CostSheetType == null)

                                           .GroupBy(x => x.ItemCode)
                                           .Select(x => x.OrderByDescending(x => x.CreationDate).FirstOrDefault())
                                           .ToDictionaryAsync(x => x.ItemCode + "");

                foreach (var item in _result)
                {
                    //If priceList not contain value that mean there is no change in price
                    if (!_priceList.ContainsKey(item.ItemCode))
                    {
                        continue;
                    }

                    if (filter.RateType == RatesCode.ActualRate || filter.RateType == RatesCode.AverageActualRate)
                    {
                        item.Rate = _priceList[item.ItemCode].ActualRate;
                    }
                    else if (filter.RateType == RatesCode.PurchaseRate || filter.RateType == RatesCode.AveragePurchaseRate)
                    {
                        item.Rate = _priceList[item.ItemCode].PurchaseRate;
                    }
                    else if (filter.RateType == RatesCode.SMRate)
                    {
                        item.Rate = _priceList[item.ItemCode].SalemanRate;
                    }
                    else
                    {
                        item.Rate = _priceList[item.ItemCode].RetailRate;
                    }
                }
            }

            var _itemList = await _dbContext.Items
              .Include(x => x.Category)
              .Include(x => x.Company)
              .Include(x => x.Capacity)
              .Include(x => x.Series)
              .Where(x => _requiredItems.Contains(x.ItemCode)).ToDictionaryAsync(x => x.ItemCode);

            foreach (var item in _result)
            {
                if (_itemList.ContainsKey(item.ItemCode))
                {
                    item.CategoryCode = _itemList[item.ItemCode].CategoryCode ?? "";
                    item.CategoryName = _itemList[item.ItemCode].Category?.Description ?? "";

                    item.CompanyCode = _itemList[item.ItemCode].CompanyCode ?? "";
                    item.CompanyName = _itemList[item.ItemCode].Company?.Description ?? "";

                    item.CapacityCode = _itemList[item.ItemCode].CapacityCode ?? "";
                    item.CapacityName = _itemList[item.ItemCode].Capacity?.Description ?? "";

                    item.SeriesCode = _itemList[item.ItemCode].SeriesCode ?? "";
                    item.SeriesName = _itemList[item.ItemCode].Series?.Description ?? "";
                }
            }

            return _result;
        }

        public async Task<List<ItemStockVM>> ItemStock_SerialNumberWise(ItemFilterVM filter)
        {
            var offset = _DateTime.GetUTCOffset();

            var toDate = filter.To.Date.AddDays(1).AddHours(-offset);

            #region Serial Number Stock Calculation

            var _serialNumberQuery = _dbContext.ItemSerialNumberHistories
                              .FromDate(filter.FinancialYear)
                              .Where(x => x.TransactionDate < toDate && x.Branch.Status != (int)Common.Status.NotActive && x.Transaction.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => filter.BranchCode.Contains(x.BranchCode))
                              .WhereIf(filter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => filter.StoreCode.Contains(x.StoreCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                              //For Serial Number Required or Not Required
                              .WhereIf(filter.EmployeeCode.ToUpper() == Constants.YES, x => x.Item.IsSerialNumberRequired)
                              .WhereIf(filter.EmployeeCode.ToUpper() == Constants.NO, x => !x.Item.IsSerialNumberRequired)
                              //Item Status
                              .WhereIf(filter.Status.ToUpper() == "1", x => x.Item.Status == (int)Status.Active)
                              .WhereIf(filter.Status.ToUpper() == "0", x => x.Item.Status == (int)Status.NotActive)
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA && filter.ViewType == SearchType.EQUAL, x => x.ItemCode.ToUpper() == filter.ItemCode.ToUpper())
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA && filter.ViewType == SearchType.CONTAIN, x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _serialNumberStockDictionary = await _serialNumberQuery
                       .GroupBy(x => new
                       {
                           ItemCode = x.ItemCode,
                           ItemName = x.Item.ItemDescription
                       })
                       .Select(x => new ItemStockVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.ItemName.Trim(),

                           SerialNumberStock = // COUNT stock of this item
                                   x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),

                           // SERIAL NUMBERS ARRAY
                           //SerialNumbers = x
                           //                 .GroupBy(s => s.SerialNumber)
                           //                 .Where(sg =>
                           //                     sg.Count(t => !(t.Type == Common.TransactionType.INV
                           //                                  || t.Type == Common.TransactionType.PRN
                           //                                  || t.Type == Common.TransactionType.ISS))
                           //                   -
                           //                     sg.Count(t => (t.Type == Common.TransactionType.INV
                           //                                  || t.Type == Common.TransactionType.PRN
                           //                                  || t.Type == Common.TransactionType.ISS))
                           //                   > 0
                           //                 )
                           //                 .Select(sg => sg.Key)
                           //                 .ToList()


                           // SERIAL NUMBER WISE STOCK (+ / -)
                           SerialNumbers = x
                                            .GroupBy(s => s.SerialNumber)
                                            .Select(sg => new SerialStockVM
                                            {
                                                SerialNumber = sg.Key,
                                                Stock = sg.Sum(t =>
                                                    (t.Type == Common.TransactionType.INV ||
                                                     t.Type == Common.TransactionType.PRN ||
                                                     t.Type == Common.TransactionType.ISS)
                                                        ? -t.Quantity
                                                        : t.Quantity
                                                )
                                            })
                                            .Where(sn => sn.Stock != 0) // optional: remove zero balance serials
                                            .ToList()
                       })
                       .ToDictionaryAsync(x => x.ItemCode);
            #endregion

            #region Transaction Stock Calculation

            var _transactionQuery = _dbContext.Transactions
                              .FromDate(filter.FinancialYear)
                              .Where(x => x.TransactionDate < toDate && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => filter.StoreCode.Contains(x.StoreCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                              //For Serial Number Required or Not Required
                              .WhereIf(filter.EmployeeCode.ToUpper() == Constants.YES, x => x.Item.IsSerialNumberRequired)
                              .WhereIf(filter.EmployeeCode.ToUpper() == Constants.NO, x => !x.Item.IsSerialNumberRequired)
                              //Item Status
                              .WhereIf(filter.Status.ToUpper() == "1", x => x.Item.Status == (int)Status.Active)
                              .WhereIf(filter.Status.ToUpper() == "0", x => x.Item.Status == (int)Status.NotActive)
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA && filter.ViewType == SearchType.EQUAL, x => x.ItemCode.ToUpper() == filter.ItemCode.ToUpper())
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA && filter.ViewType == SearchType.CONTAIN, x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _stockDictionary = await _transactionQuery
                        .GroupBy(x => new
                        {
                            ItemCode = x.ItemCode,
                            ItemName = x.Item.ItemDescription
                        })
                       .Select(x => new ItemStockVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.ItemName.Trim(),
                           Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                       })
                       .ToDictionaryAsync(x => x.ItemCode);
            #endregion

            // Get all item codes that appear in either dictionary
            var allItemCodes = _serialNumberStockDictionary.Keys
                                         .Union(_stockDictionary.Keys)
                                         .Distinct()
                                         .ToList();

            // Final merged list
            var finalResult = allItemCodes
                .Select(code =>
                {
                    _serialNumberStockDictionary.TryGetValue(code, out var serialStock);
                    _stockDictionary.TryGetValue(code, out var transactionStock);

                    return new ItemStockVM
                    {
                        ItemCode = code,
                        ItemDescription = serialStock?.ItemDescription
                                          ?? transactionStock?.ItemDescription
                                          ?? "",

                        Stock = transactionStock?.Stock ?? 0,  // If not found → 0
                        SerialNumberStock = serialStock?.SerialNumberStock ?? 0, // If not found → 0

                        SerialNumbers = serialStock?.SerialNumbers
                    };
                })
                .WhereIf(filter.ZoneCode == Common.ItemStock.POSITIVE, x => (x.Stock + x.SerialNumberStock) > 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NEGATIVE, x => (x.Stock + x.SerialNumberStock) < 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.ZERO, x => (x.Stock + x.SerialNumberStock) == 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NON_ZERO, x => (x.Stock + x.SerialNumberStock) != 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.MORE_THAN_ONE, x => (x.Stock + x.SerialNumberStock) > 1)
                .OrderBy(x => x.ItemCode)
                .ToList();

            return finalResult;
        }

        public async Task<List<ItemStockVM>> ItemStock_SerialNumberWise_OpeningStock(ItemFilterVM filter)
        {
            var offset = _DateTime.GetUTCOffset();

            var toDate = filter.To.Date.AddDays(1).AddHours(-offset);

            #region Serial Number Stock Calculation

            var _serialNumberQuery = _dbContext.ItemSerialNumberHistories
                              .FromDate(filter.FinancialYear)
                              .Where(x => x.TransactionDate < toDate && x.Branch.Status != (int)Common.Status.NotActive && x.Transaction.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => filter.BranchCode.Contains(x.BranchCode))
                              .WhereIf(filter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => filter.StoreCode.Contains(x.StoreCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                              .WhereIf(filter.ViewType.ToUpper() == Constants.YES, x => x.Item.IsSerialNumberRequired)
                              .WhereIf(filter.ViewType.ToUpper() == Constants.NO, x => !x.Item.IsSerialNumberRequired)
                              //Item Status
                              .WhereIf(filter.Status.ToUpper() == "1", x => x.Item.Status == (int)Status.Active)
                              .WhereIf(filter.Status.ToUpper() == "0", x => x.Item.Status == (int)Status.NotActive)
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _serialNumberStockDictionary = await _serialNumberQuery
                       //Required Only Opening Balance
                       .Where(x => x.TransactionId == null)
                       .GroupBy(x => new
                       {
                           ItemCode = x.ItemCode,
                           ItemName = x.Item.ItemDescription
                       })
                       .Select(x => new ItemStockVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.ItemName.Trim(),
                           SerialNumberStock = // COUNT stock of this item
                                    x.Count(t =>
                                        !(t.Type == Common.TransactionType.INV ||
                                          t.Type == Common.TransactionType.PRN ||
                                          t.Type == Common.TransactionType.ISS)
                                    )
                                    -
                                    x.Count(t =>
                                        t.Type == Common.TransactionType.INV ||
                                        t.Type == Common.TransactionType.PRN ||
                                        t.Type == Common.TransactionType.ISS
                                    ),
                       })
                       .ToDictionaryAsync(x => x.ItemCode);
            #endregion

            #region Transaction Stock Calculation

            var _transactionQuery = _dbContext.Transactions
                              .FromDate(filter.FinancialYear)
                              .Where(x => x.TransactionDate < toDate && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => filter.StoreCode.Contains(x.StoreCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.Item.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.Item.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.Item.CapacityCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.Item.TypeCode))
                              .WhereIf(filter.ViewType.ToUpper() == Constants.YES, x => x.Item.IsSerialNumberRequired)
                              .WhereIf(filter.ViewType.ToUpper() == Constants.NO, x => !x.Item.IsSerialNumberRequired)
                              //Item Status
                              .WhereIf(filter.Status.ToUpper() == "1", x => x.Item.Status == (int)Status.Active)
                              .WhereIf(filter.Status.ToUpper() == "0", x => x.Item.Status == (int)Status.NotActive)
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.Item.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _stockDictionary = await _transactionQuery
                        .GroupBy(x => new
                        {
                            ItemCode = x.ItemCode,
                            ItemName = x.Item.ItemDescription
                        })
                       .Select(x => new ItemStockVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.ItemName.Trim(),
                           Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                       })
                       .ToDictionaryAsync(x => x.ItemCode);
            #endregion

            // Get all item codes that appear in either dictionary
            var allItemCodes = _serialNumberStockDictionary.Keys
                                         .Union(_stockDictionary.Keys)
                                         .Distinct()
                                         .ToList();

            // Final merged list
            var finalResult = allItemCodes
                .Select(code =>
                {
                    _serialNumberStockDictionary.TryGetValue(code, out var serialStock);
                    _stockDictionary.TryGetValue(code, out var transactionStock);

                    return new ItemStockVM
                    {
                        ItemCode = code,
                        ItemDescription = serialStock?.ItemDescription
                                          ?? transactionStock?.ItemDescription
                                          ?? "",

                        Stock = transactionStock?.Stock ?? 0,  // If not found → 0
                        SerialNumberStock = serialStock?.SerialNumberStock ?? 0 // If not found → 0
                    };
                })
                .WhereIf(filter.ZoneCode == Common.ItemStock.POSITIVE, x => (x.Stock + x.SerialNumberStock) > 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NEGATIVE, x => (x.Stock + x.SerialNumberStock) < 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.ZERO, x => (x.Stock + x.SerialNumberStock) == 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NON_ZERO, x => (x.Stock + x.SerialNumberStock) != 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.MORE_THAN_ONE, x => (x.Stock + x.SerialNumberStock) > 1)
                .OrderBy(x => x.ItemCode)
                .ToList();

            return finalResult;
        }

        public async Task<List<BranchWiseStockVM>> BranchWiseItemStock(ItemFilterVM filter)
        {
            #region Finding All Items Stock  Greater Than 0

            var _transactionQuery = _dbContext.Transactions
                              .FromDate(filter.FinancialYear)
                              .Where(x => x.TransactionDate.Date <= filter.To.Date && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.EmployeeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.EmployeeCode.Contains(x.EmployeeCode))
                              .WhereIf(filter.StoreCode.ToUpper() != Common.Constants.ALLDATA, x => filter.StoreCode.Contains(x.StoreCode));

            var _itemQuery = _dbContext.Items
                              .WhereStatus(filter.Status)
                              .WhereIf(filter.CompanyCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CompanyCode.Contains(x.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.CategoryCode.Contains(x.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Common.Constants.ALLDATA, x => filter.SubCategoryCode.Contains(x.CapacityCode))
                              .WhereIf(filter.SeriesCode?.ToUpper() != Common.Constants.ALLDATA && !string.IsNullOrEmpty(filter.SeriesCode), x => filter.SeriesCode.Contains(x.SeriesCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Common.Constants.ALLDATA, x => filter.TypeCode.Contains(x.TypeCode))
                              .WhereIf(filter.ItemCode.ToUpper() != Common.Constants.ALLDATA, x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()) || x.ItemDescription.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _stockQueryResult = _itemQuery
                       .Join(_transactionQuery, Items => new { ec = Items.ItemCode }, Transactions => new { ec = Transactions.ItemCode }, (Items, Transactions) => new { Items, Transactions })
                       .GroupBy(x => new
                       {
                           x.Items.ItemCode,
                           branchCode = x.Transactions.CompanyCode,
                           name = x.Items.ItemDescription,
                           rate = (filter.RateType == RatesCode.ActualRate || filter.RateType == RatesCode.AverageActualRate) ? x.Items.ActualRate :
                                                                                                                                            (filter.RateType == RatesCode.PurchaseRate || filter.RateType == RatesCode.AveragePurchaseRate ? x.Items.PurchaseRate :
                                                                                                                                                                                       (filter.RateType == RatesCode.SMRate ? x.Items.SalemanRate : x.Items.RetailRate))
                       })
                       .Select(x => new ItemStockVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.name.Trim(),
                           BranchCode = x.Key.branchCode,
                           Rate = x.Key.rate,
                           Stock = x.Sum(x => (x.Transactions.Type == Common.TransactionType.INV || x.Transactions.Type == Common.TransactionType.PRN || x.Transactions.Type == Common.TransactionType.ISS) ? -x.Transactions.Quantity : x.Transactions.Quantity),
                       });
            #endregion

            var _result = await _stockQueryResult
                .WhereIf(filter.ZoneCode == Common.ItemStock.POSITIVE, x => x.Stock > 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NEGATIVE, x => x.Stock < 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.ZERO, x => x.Stock == 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.NON_ZERO, x => x.Stock != 0)
                .WhereIf(filter.ZoneCode == Common.ItemStock.MORE_THAN_ONE, x => x.Stock > 1)
                .OrderBy(x => x.ItemCode)
                .ToListAsync();

            //Creating Branch Key
            var _branchKey = await _dbContext.Branches
               .Where(x => x.Status != (int)Common.Status.NotActive)
               .WhereIf(filter.BranchCode.ToUpper() != Common.Constants.ALLDATA, x => filter.BranchCode.Contains(x.Code))
               .AsNoTracking()
               .Select(x => new
               {
                   x.Code,
                   Name = x.Name.Trim(),
               })
               .OrderBy(x => x.Code)
               .ToArrayAsync();

            //If user selected previous date then we need to finds rates accordingly
            if (filter.To.Date != _DateTime.Now().Date
                && (filter.RateType != RatesCode.AverageActualRate && filter.RateType != RatesCode.AveragePurchaseRate && filter.RateType != RatesCode.AverageSMRate))
            {
                var _requiredItems = _result.Select(x => x.ItemCode);
                var _priceList = await _dbContext.PriceChangeDetails
                                           .Where(x => x.CreationDate.Date <= filter.To.Date && _requiredItems.Contains(x.ItemCode) /*&& x.PriceChangeHeader.CostSheetType != CostSheetType.COMMAND*/)
                                           .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                                                      x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                                                      x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                                                      x.PriceChangeHeader.SheetType == null)

                                           .Where(x => x.PriceChangeHeader.CostSheetType == CostSheetType.POLICY ||
                                                      x.PriceChangeHeader.CostSheetType == null)
                                           .GroupBy(x => x.ItemCode)
                                           .Select(x => x.OrderByDescending(x => x.CreationDate).FirstOrDefault())
                                           .ToDictionaryAsync(x => x.ItemCode + "");

                foreach (var item in _result)
                {
                    //If priceList not contain value that mean there is no change in price
                    if (!_priceList.ContainsKey(item.ItemCode))
                    {
                        continue;
                    }

                    if (filter.RateType == RatesCode.ActualRate || filter.RateType == RatesCode.AverageActualRate)
                    {
                        item.Rate = _priceList[item.ItemCode].ActualRate;
                    }
                    else if (filter.RateType == RatesCode.PurchaseRate || filter.RateType == RatesCode.AveragePurchaseRate)
                    {
                        item.Rate = _priceList[item.ItemCode].PurchaseRate;
                    }
                    else if (filter.RateType == RatesCode.SMRate)
                    {
                        item.Rate = _priceList[item.ItemCode].SalemanRate;
                    }
                    else
                    {
                        item.Rate = _priceList[item.ItemCode].RetailRate;
                    }
                }
            }


            var _finalResult = _result
            .OrderBy(x => x.BranchCode)
            .GroupBy(x => x.BranchCode)
            .Select(x => new
            {
                BranchCode = x.Key,
                Stock = _result.Where(y => y.BranchCode == x.Key).Sum(z => z.Stock),
                Amount = _result.Where(y => y.BranchCode == x.Key).Sum(z => z.Amount)
            })
            .ToDictionary(x => x.BranchCode + "");

            List<BranchWiseStockVM> report = new();

            foreach (var branch in _branchKey)
            {
                if (_finalResult.ContainsKey(branch.Code))
                    report.Add(new BranchWiseStockVM { BranchCode = branch.Code, BranchName = branch.Name.Trim(), Stock = _finalResult[branch.Code].Stock, Amount = _finalResult[branch.Code].Amount });
                else
                    report.Add(new BranchWiseStockVM { BranchCode = branch.Code, BranchName = branch.Name.Trim(), Stock = 0, Amount = 0 });
            }

            return report;
        }
        public async Task<List<dynamic>> SlowMovingItems(ItemFilterVM filter)
        {
            var _transactionQuery = _dbContext.Transactions
                              .FromDateTwoYear(filter.FinancialYear)
                              .Where(x => x.TransactionDate.Date <= filter.To.Date && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.BranchCode), x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.StoreCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.StoreCode), x => filter.StoreCode.Contains(x.StoreCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CompanyCode), x => x.Item.CompanyCode.Contains(filter.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CategoryCode), x => x.Item.CategoryCode.Contains(filter.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.SubCategoryCode), x => x.Item.CapacityCode.Contains(filter.SubCategoryCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.TypeCode), x => x.Item.TypeCode.Contains(filter.TypeCode))
                              .WhereIf(filter.ItemCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.ItemCode), x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _stockQueryResult = _transactionQuery
                       .GroupBy(x => new
                       {
                           x.ItemCode,
                           name = x.Item.ItemDescription,
                           rate = (filter.RateType == RatesCode.ActualRate) ? x.Item.ActualRate :
                                                                                                (filter.RateType == RatesCode.PurchaseRate ? x.Item.PurchaseRate :
                                                                                                                                            (filter.RateType == RatesCode.SMRate ? x.Item.SalemanRate : x.Item.RetailRate))
                       })
                       .Select(x => new
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemDescription = x.Key.name.Trim(),
                           Rate = x.Key.rate ?? 0,
                           Amount = 0,
                           Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                           LastActivity = x.Max(x => x.TransactionDate),
                       })
                       .Where(x => x.LastActivity <= filter.From && x.Stock != 0);

            return await _stockQueryResult
                .OrderBy(x => x.ItemCode)
                .ToDynamicListAsync();
        }

        //public async Task<List<NoActivityItemReportVM>> NoActivityItemReport_BranchWiseSummary(ItemFilterVM filter)
        //{
        //    var _transactionQuery = _dbContext.Transactions
        //                      .FromDate(filter.FinancialYear)
        //                      .Where(x => x.TransactionDate.Date <= filter.To.Date && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
        //                      .WhereIf(filter.BranchCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.BranchCode), x => filter.BranchCode.Contains(x.CompanyCode))
        //                      .WhereIf(filter.CompanyCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CompanyCode), x => x.Item.CompanyCode.Contains(filter.CompanyCode))
        //                      .WhereIf(filter.CategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CategoryCode), x => x.Item.CategoryCode.Contains(filter.CategoryCode))
        //                      .WhereIf(filter.SubCategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.SubCategoryCode), x => x.Item.CapacityCode.Contains(filter.SubCategoryCode))
        //                      .WhereIf(filter.TypeCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.TypeCode), x => x.Item.TypeCode.Contains(filter.TypeCode))
        //                      .WhereIf(filter.ItemCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.ItemCode), x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()));

        //    var _branchWiseStock = await _transactionQuery
        //               .AsNoTracking()
        //               .GroupBy(x => new { x.CompanyCode, BranchName = x.Company.Name })
        //               .Select(x => new NoActivityItemReportVM
        //               {
        //                   BranchCode = x.Key.CompanyCode ?? "",
        //                   BranchName = x.Key.BranchName ?? "",
        //                   Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
        //               })
        //               .Where(x => x.Stock != 0)
        //               .ToDictionaryAsync(x => x.BranchCode);

        //    var _stockQueryResult = await _transactionQuery
        //               .AsNoTracking()
        //               .GroupBy(x => new { x.ItemCode, ItemName = x.Item.ItemDescription, x.CompanyCode, BranchName = x.Company.Name, x.Item.PurchaseRate })
        //               .Select(x => new NoActivityItemReportVM
        //               {
        //                   ItemCode = x.Key.ItemCode.Trim(),
        //                   ItemName = x.Key.ItemName.Trim(),
        //                   BranchCode = x.Key.CompanyCode ?? "",
        //                   BranchName = x.Key.BranchName ?? "",
        //                   Rate = x.Key.PurchaseRate ?? 0,
        //                   Quantity = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
        //                   LastActivityDate = x.Max(x => x.TransactionDate),
        //               })
        //               .Where(x => x.LastActivityDate <= filter.From && x.Quantity != 0)
        //               .ToListAsync();

        //    var _result = _stockQueryResult
        //        .GroupBy(x => new { x.BranchCode, x.BranchName })
        //        .Select(x => new NoActivityItemReportVM
        //        {
        //            BranchCode = x.Key.BranchCode,
        //            BranchName = x.Key.BranchName,
        //            Quantity = x.Sum(y => y.Quantity),
        //            TotalAmount = x.Sum(x => x.Amount),
        //        })
        //        .ToList();

        //    foreach (var branch in _result)
        //    {
        //        if (_branchWiseStock.ContainsKey(branch.BranchCode))
        //            branch.Stock = _branchWiseStock[branch.BranchCode].Stock;
        //    }

        //    return _result;
        //}

        public async Task<List<NoActivityItemReportVM>> NoActivityItemReport_BranchWiseSummary(ItemFilterVM filter)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var toDate = filter.To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _transactionQuery = _dbContext.Transactions
                              .FromDateTwoYear(filter.FinancialYear)
                              .Where(x => x.TransactionDate < toDate && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.BranchCode), x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CompanyCode), x => x.Item.CompanyCode.Contains(filter.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CategoryCode), x => x.Item.CategoryCode.Contains(filter.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.SubCategoryCode), x => x.Item.CapacityCode.Contains(filter.SubCategoryCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.TypeCode), x => x.Item.TypeCode.Contains(filter.TypeCode))
                              .WhereIf(filter.ItemCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.ItemCode), x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _branchWiseStockQueryResult = _transactionQuery
                                   .GroupBy(x => new
                                   {
                                       x.ItemCode,
                                       branchCode = x.CompanyCode,
                                       rate = (filter.RateType == RatesCode.ActualRate) ? x.Item.ActualRate :
                                                                                                            (filter.RateType == RatesCode.PurchaseRate ? x.Item.PurchaseRate :
                                                                                                                                                        (filter.RateType == RatesCode.SMRate ? x.Item.SalemanRate : x.Item.RetailRate))
                                   })
                                   .Select(x => new ItemStockVM
                                   {
                                       ItemCode = x.Key.ItemCode.Trim(),
                                       BranchCode = x.Key.branchCode,
                                       Rate = x.Key.rate,
                                       Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                                   });

            var _branchWiseStock = await _branchWiseStockQueryResult
                                .AsNoTracking()
                                .GroupBy(x => x.BranchCode)
                                .Select(x => new
                                {
                                    branchCode = x.Key,
                                    Stock = x.Sum(x => x.Stock),
                                    Amount = x.Sum(x => x.Stock * x.Rate)
                                })
                                .ToDictionaryAsync(x => x.branchCode + "");

            var _slowMovingStockQueryResult = await _transactionQuery
                       .AsNoTracking()
                       .GroupBy(x => new
                       {
                           x.ItemCode,
                           ItemName = x.Item.ItemDescription,
                           BranchCode = x.CompanyCode,
                           BranchName = x.Company.Name,
                           Rate = (filter.RateType == RatesCode.ActualRate) ? x.Item.ActualRate :
                                                                            (filter.RateType == RatesCode.PurchaseRate ? x.Item.PurchaseRate :
                                                                                                                        (filter.RateType == RatesCode.SMRate ? x.Item.SalemanRate : x.Item.RetailRate))
                       })
                       .Select(x => new NoActivityItemReportVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemName = x.Key.ItemName.Trim(),
                           Code = x.Key.BranchCode ?? "",
                           Name = x.Key.BranchName ?? "",
                           Rate = x.Key.Rate ?? 0,
                           SlowMovingStock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                           LastActivityDate = x.Max(x => x.TransactionDate),
                       })
                       .Where(x => x.LastActivityDate <= filter.From && x.SlowMovingStock != 0)
                       .ToListAsync();

            var _stockResult = _slowMovingStockQueryResult
              .GroupBy(x => new { x.Code, x.Name })
              .Select(x => new NoActivityItemReportVM
              {
                  Code = x.Key.Code,
                  Name = x.Key.Name,
                  SlowMovingStock = x.Sum(y => y.SlowMovingStock),
                  TotalSlowMovingStockAmount = x.Sum(x => x.SlowMovingStockAmount),
              })
              .ToList();

            foreach (var branch in _stockResult)
            {
                if (_branchWiseStock.ContainsKey(branch.Code))
                {
                    branch.TotalStock = _branchWiseStock[branch.Code].Stock ?? 0;
                    branch.StockAmount = _branchWiseStock[branch.Code].Amount ?? 0;
                }
            }

            return _stockResult;
        }
        public async Task<List<NoActivityItemReportVM>> NoActivityItemReport_CompanyWiseSummary(ItemFilterVM filter)
        {
            var _transactionQuery = _dbContext.Transactions
                              .FromDateTwoYear(filter.FinancialYear)
                              .Where(x => x.TransactionDate.Date <= filter.To.Date && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.BranchCode), x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CompanyCode), x => x.Item.CompanyCode.Contains(filter.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CategoryCode), x => x.Item.CategoryCode.Contains(filter.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.SubCategoryCode), x => x.Item.CapacityCode.Contains(filter.SubCategoryCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.TypeCode), x => x.Item.TypeCode.Contains(filter.TypeCode))
                              .WhereIf(filter.ItemCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.ItemCode), x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _companyWiseStockQueryResult = _transactionQuery
                                   .GroupBy(x => new
                                   {
                                       x.ItemCode,
                                       companyCode = x.Item.CompanyCode,
                                       rate = (filter.RateType == RatesCode.ActualRate) ? x.Item.ActualRate :
                                                                                                            (filter.RateType == RatesCode.PurchaseRate ? x.Item.PurchaseRate :
                                                                                                                                                        (filter.RateType == RatesCode.SMRate ? x.Item.SalemanRate : x.Item.RetailRate))
                                   })
                                   .Select(x => new ItemStockVM
                                   {
                                       ItemCode = x.Key.ItemCode.Trim(),
                                       CompanyCode = x.Key.companyCode,
                                       Rate = x.Key.rate,
                                       Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                                   });

            var _companyWiseStock = await _companyWiseStockQueryResult
                                .AsNoTracking()
                                .GroupBy(x => x.CompanyCode)
                                .Select(x => new
                                {
                                    CompanyCode = x.Key,
                                    Stock = x.Sum(x => x.Stock),
                                    Amount = x.Sum(x => x.Stock * x.Rate)
                                })
                                .ToDictionaryAsync(x => x.CompanyCode + "");

            var _slowMovingStockQueryResult = await _transactionQuery
                       .AsNoTracking()
                       .GroupBy(x => new
                       {
                           x.ItemCode,
                           ItemName = x.Item.ItemDescription,
                           CompanyCode = x.Item.CompanyCode,
                           CompanyName = x.Item.Company.Description,
                           Rate = (filter.RateType == RatesCode.ActualRate) ? x.Item.ActualRate :
                                                                            (filter.RateType == RatesCode.PurchaseRate ? x.Item.PurchaseRate :
                                                                                                                        (filter.RateType == RatesCode.SMRate ? x.Item.SalemanRate : x.Item.RetailRate))
                       })
                       .Select(x => new NoActivityItemReportVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemName = x.Key.ItemName.Trim(),
                           Code = x.Key.CompanyCode ?? "",
                           Name = x.Key.CompanyName ?? "",
                           Rate = x.Key.Rate ?? 0,
                           SlowMovingStock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                           LastActivityDate = x.Max(x => x.TransactionDate),
                       })
                       .Where(x => x.LastActivityDate <= filter.From && x.SlowMovingStock != 0)
                       .ToListAsync();

            var _stockResult = _slowMovingStockQueryResult
              .GroupBy(x => new { x.Code, x.Name })
              .Select(x => new NoActivityItemReportVM
              {
                  Code = x.Key.Code,
                  Name = x.Key.Name,
                  SlowMovingStock = x.Sum(y => y.SlowMovingStock),
                  TotalSlowMovingStockAmount = x.Sum(x => x.SlowMovingStockAmount),
              })
              .ToList();

            foreach (var branch in _stockResult)
            {
                if (_companyWiseStock.ContainsKey(branch.Code))
                {
                    branch.TotalStock = _companyWiseStock[branch.Code].Stock ?? 0;
                    branch.StockAmount = _companyWiseStock[branch.Code].Amount ?? 0;
                }
            }

            return _stockResult;
        }
        public async Task<List<NoActivityItemReportVM>> NoActivityItemReport_CategoryWiseSummary(ItemFilterVM filter)
        {
            var _transactionQuery = _dbContext.Transactions
                              .FromDateTwoYear(filter.FinancialYear)
                              .Where(x => x.TransactionDate.Date <= filter.To.Date && x.Company.Status != (int)Common.Status.NotActive && x.TransactionStatus != TransactionStatus.PENDING)
                              .WhereIf(filter.BranchCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.BranchCode), x => filter.BranchCode.Contains(x.CompanyCode))
                              .WhereIf(filter.CompanyCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CompanyCode), x => x.Item.CompanyCode.Contains(filter.CompanyCode))
                              .WhereIf(filter.CategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.CategoryCode), x => x.Item.CategoryCode.Contains(filter.CategoryCode))
                              .WhereIf(filter.SubCategoryCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.SubCategoryCode), x => x.Item.CapacityCode.Contains(filter.SubCategoryCode))
                              .WhereIf(filter.TypeCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.TypeCode), x => x.Item.TypeCode.Contains(filter.TypeCode))
                              .WhereIf(filter.ItemCode.ToUpper() != Constants.ALLDATA && !string.IsNullOrEmpty(filter.ItemCode), x => x.ItemCode.ToUpper().Contains(filter.ItemCode.ToUpper()));

            var _categoryWiseStockQueryResult = _transactionQuery
                                   .GroupBy(x => new
                                   {
                                       x.ItemCode,
                                       categoryCode = x.Item.CategoryCode,
                                       rate = (filter.RateType == RatesCode.ActualRate) ? x.Item.ActualRate :
                                                                                                            (filter.RateType == RatesCode.PurchaseRate ? x.Item.PurchaseRate :
                                                                                                                                                       (filter.RateType == RatesCode.SMRate ? x.Item.SalemanRate : x.Item.RetailRate))
                                   })
                                   .Select(x => new ItemStockVM
                                   {
                                       ItemCode = x.Key.ItemCode.Trim(),
                                       CategoryCode = x.Key.categoryCode,
                                       Rate = x.Key.rate,
                                       Stock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                                   });

            var _categoryWiseStock = await _categoryWiseStockQueryResult
                                .AsNoTracking()
                                .GroupBy(x => x.CategoryCode)
                                .Select(x => new
                                {
                                    CategoryCode = x.Key,
                                    Stock = x.Sum(x => x.Stock),
                                    Amount = x.Sum(x => x.Stock * x.Rate)
                                })
                                .ToDictionaryAsync(x => x.CategoryCode + "");

            var _slowMovingStockQueryResult = await _transactionQuery
                       .AsNoTracking()
                       .GroupBy(x => new
                       {
                           x.ItemCode,
                           ItemName = x.Item.ItemDescription,
                           CategoryCode = x.Item.CategoryCode,
                           CategoryName = x.Item.Category.Description,
                           Rate = (filter.RateType == RatesCode.ActualRate) ? x.Item.ActualRate :
                                                                            (filter.RateType == RatesCode.PurchaseRate ? x.Item.PurchaseRate :
                                                                                                                        (filter.RateType == RatesCode.SMRate ? x.Item.SalemanRate : x.Item.RetailRate))
                       })
                       .Select(x => new NoActivityItemReportVM
                       {
                           ItemCode = x.Key.ItemCode.Trim(),
                           ItemName = x.Key.ItemName.Trim(),
                           Code = x.Key.CategoryCode ?? "",
                           Name = x.Key.CategoryName ?? "",
                           Rate = x.Key.Rate ?? 0,
                           SlowMovingStock = x.Sum(x => (x.Type == TransactionType.INV || x.Type == TransactionType.PRN || x.Type == TransactionType.ISS) ? -x.Quantity : x.Quantity),
                           LastActivityDate = x.Max(x => x.TransactionDate),
                       })
                       .Where(x => x.LastActivityDate <= filter.From && x.SlowMovingStock != 0)
                       .ToListAsync();

            var _stockResult = _slowMovingStockQueryResult
              .GroupBy(x => new { x.Code, x.Name })
              .Select(x => new NoActivityItemReportVM
              {
                  Code = x.Key.Code,
                  Name = x.Key.Name,
                  SlowMovingStock = x.Sum(y => y.SlowMovingStock),
                  TotalSlowMovingStockAmount = x.Sum(x => x.SlowMovingStockAmount),
              })
              .ToList();

            foreach (var branch in _stockResult)
            {
                if (_categoryWiseStock.ContainsKey(branch.Code))
                {
                    branch.TotalStock = _categoryWiseStock[branch.Code].Stock ?? 0;
                    branch.StockAmount = _categoryWiseStock[branch.Code].Amount ?? 0;
                }
            }

            return _stockResult;
        }

        public async Task<dynamic> SaleComparison(SaleComparisonVM salesFilter)
        {
            //Common Query
            #region CommonQuery
            var _query = _dbContext.Transactions
                    .Where(x =>
                    (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.SRN) &&
                    x.TransactionDate.Date >= salesFilter.From.Date &&
                    x.TransactionDate.Date <= salesFilter.To.Date &&
                    x.Company.Status != (int)Common.Status.NotActive)
                    .WhereSaleType(salesFilter.SaleType);
            #endregion

            //FS stands for First Side (->FS STM vs -> SS IZONE/I-Max)
            //SS stands for Second Side (->FS STM vs -> SS IZONE/I-Max)
            #region Categories Sale
            var _categoriesSale_FS = await _query
                    .WhereIf(salesFilter.BranchCode.ToUpper() != Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                    .WhereIf(salesFilter.CompanyCodeFS.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCodeFS.Contains(x.Item.CompanyCode))
                    .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                    .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                    .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                    .GroupBy(x => new { x.Item.CategoryCode, comName = x.Item.Category.Description, branchCode = x.CompanyCode, branchName = x.Company.Name })
                    .Select(x => new
                    {
                        //Total = x.Sum(x => x.Type == TransactionType.INV ? x.Quantity : -x.Quantity),

                        Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT ?
                        x.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount) :
                        x.Sum(x => x.Type == TransactionType.INV ? x.Quantity : -x.Quantity)),

                        CategoryCode = x.Key.CategoryCode,
                        CategoryName = x.Key.comName.Trim(),
                        BranchCode = x.Key.branchCode,
                        BranchName = x.Key.branchName.Trim(),
                    })
                    .ToDictionaryAsync(x => x.BranchCode + x.CategoryCode);

            var _categoriesSale_SS = await _query
                    .WhereIf(salesFilter.BranchCode.ToUpper() != Constants.ALLDATA, x => salesFilter.BranchCode.Contains(x.CompanyCode))
                    .WhereIf(salesFilter.CompanyCodeSS.ToUpper() != Constants.ALLDATA, x => salesFilter.CompanyCodeSS.Contains(x.Item.CompanyCode))
                    .WhereIf(salesFilter.CategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.CategoryCode.Contains(x.Item.CategoryCode))
                    .WhereIf(salesFilter.SubCategoryCode.ToUpper() != Constants.ALLDATA, x => salesFilter.SubCategoryCode.Contains(x.Item.CapacityCode))
                    .WhereIf(salesFilter.TypeCode.ToUpper() != Constants.ALLDATA, x => salesFilter.TypeCode.Contains(x.Item.TypeCode))
                    .GroupBy(x => new { x.Item.CategoryCode, comName = x.Item.Category.Description, branchCode = x.CompanyCode, branchName = x.Company.Name })
                    .Select(x => new
                    {
                        Total = (long)(salesFilter.ViewType == Common.Constants.AMOUNT ?
                        x.Sum(x => x.Type == Common.TransactionType.INV ? x.DebitAmount : -x.CreditAmount) :
                        x.Sum(x => x.Type == TransactionType.INV ? x.Quantity : -x.Quantity)),

                        CategoryCode = x.Key.CategoryCode,
                        CategoryName = x.Key.comName.Trim(),
                        BranchCode = x.Key.branchCode,
                        BranchName = x.Key.branchName.Trim(),
                    })
                    .ToDictionaryAsync(x => x.BranchCode + x.CategoryCode);
            #endregion

            //Creating Branch Key
            var _branchKey = await _dbContext.Branches
               .Where(x => x.Status != (int)Common.Status.NotActive)
               .Where(x => salesFilter.BranchCode.Contains(x.Code))
               .AsNoTracking()
               .Select(x => new
               {
                   x.Code,
                   Name = x.Name.Trim(),
               })
               .OrderBy(x => x.Code)
               .ToArrayAsync();

            //Creating Category Key (Sort Category Key on the basis of sale quantity)
            var _categoryKey = _categoriesSale_FS
                                                .GroupBy(x => new { x.Value.CategoryCode, x.Value.CategoryName })
                                                .OrderByDescending(o => o.Sum(i => i.Value.Total))
                                                .Select(x => x.Key)
                                                .Distinct()
                                                .ToArray();

            List<dynamic> _result = new List<dynamic> { };

            foreach (var branch in _branchKey)
            {
                //Array to store Sale of Category of Each Branch
                double[] _categoriesSaleArr_SS = new double[_categoryKey.Length];
                double[] _categoriesSaleArr_FS = new double[_categoryKey.Length];

                //Storing all company stocks againts item code
                for (int i = 0; i < _categoryKey.Length; i++)
                {
                    _categoriesSaleArr_FS[Array.IndexOf(_categoryKey, _categoryKey[i])] = _categoriesSale_FS.ContainsKey(branch.Code + _categoryKey[i].CategoryCode) ? _categoriesSale_FS[branch.Code + _categoryKey[i].CategoryCode].Total : 0;
                    _categoriesSaleArr_SS[Array.IndexOf(_categoryKey, _categoryKey[i])] = _categoriesSale_SS.ContainsKey(branch.Code + _categoryKey[i].CategoryCode) ? _categoriesSale_SS[branch.Code + _categoryKey[i].CategoryCode].Total : 0;
                }

                //Calculate the sum of each company
                var _totalSaleOfBranch_SS = _categoriesSaleArr_SS.Sum();

                /****************************
                 * The lines is commented by the request of Izone Team
                 */
                //var _totalSaleOfBranch_FS = _categoriesSale_FS.Where(x => x.Value.BranchCode == company.Code).Sum(x => x.Value.Total);

                var _totalSaleOfBranch_FS = _categoriesSaleArr_FS.Sum();

                _result.Add(new
                {
                    branch.Code,
                    Description = branch.Name,
                    Total_FS = _totalSaleOfBranch_FS,
                    Total_SS = _totalSaleOfBranch_SS,
                    CategoriesSale_FS = _categoriesSaleArr_FS,
                    CategoriesSale_SS = _categoriesSaleArr_SS,
                });

                //Check to remove branches which didnt any sale
                /*
                if (!_categoriesSaleArr_SS.All(x => x == 0) || (_totalSaleOfBranch_SS != 0))
                {
                    _result.Add(new
                    {
                        company.Code,
                        Description = company.Name,
                        Total_FS = _totalSaleOfBranch_FS,
                        Total_SS = _totalSaleOfBranch_SS,
                        CategoriesSale_FS = _categoriesSaleArr_FS,
                        CategoriesSale_SS = _categoriesSaleArr_SS,
                    });
                }*/
            }
            ;

            ////Version 2

            ////Creating Category Key (Sort Category Key on the basis of sale quantity)
            //var _categoryKey = salesFilter.CategoryCode.Split(",");

            //List<dynamic> _result = new List<dynamic> { };

            //foreach (var company in _companyKey)
            //{
            //    //Array to store Sale of Category of Each Branch
            //    double[] _categoriesSaleArr_SS = new double[_categoryKey.Length];
            //    double[] _categoriesSaleArr_FS = new double[_categoryKey.Length];

            //    //Storing all company stocks againts item code
            //    for (int i = 0; i < _categoryKey.Length; i++)
            //    {
            //        _categoriesSaleArr_FS[Array.IndexOf(_categoryKey, _categoryKey[i])] = _categoriesSale_FS.ContainsKey(company.Code + _categoryKey[i]) ? _categoriesSale_FS[company.Code + _categoryKey[i]].Total : 0;
            //        _categoriesSaleArr_SS[Array.IndexOf(_categoryKey, _categoryKey[i])] = _categoriesSale_SS.ContainsKey(company.Code + _categoryKey[i]) ? _categoriesSale_SS[company.Code + _categoryKey[i]].Total : 0;
            //    }

            //    //Calculate the sum of each company
            //    var _totalSaleOfBranch_SS = _categoriesSaleArr_SS.Sum();
            //    var _totalSaleOfBranch_FS = _categoriesSaleArr_FS.Sum();

            //    _result.Add(new
            //    {
            //        company.Code,
            //        Description = company.Name,
            //        Total_FS = _totalSaleOfBranch_FS,
            //        Total_SS = _totalSaleOfBranch_SS,
            //        CategoriesSale_FS = _categoriesSaleArr_FS,
            //        CategoriesSale_SS = _categoriesSaleArr_SS,
            //    });
            //};

            return new List<dynamic>
            {
                _result,
                _categoryKey,
            };
        }
        /// <summary>
        /// Company codes the Stock VS Payable report leaves out (GlobalVariables
        /// STOCK_VS_PAYABLE_HIDDEN_COMPANIES, saved by the report's "Hidden Companies" popup as
        /// [{code, name}]). A missing or unreadable value hides nothing.
        /// </summary>
        private async Task<string[]> GetStockVsPayableHiddenCompanies()
        {
            var _json = await _dbContext.GlobalVariables
                .Where(x => x.Key == Constants.STOCK_VS_PAYABLE_HIDDEN_COMPANIES)
                .Select(x => x.Value)
                .FirstOrDefaultAsync();

            if (string.IsNullOrWhiteSpace(_json))
                return Array.Empty<string>();

            try
            {
                using var _doc = System.Text.Json.JsonDocument.Parse(_json);
                var _codes = new List<string>();

                if (_doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array)
                    return Array.Empty<string>();

                foreach (var _row in _doc.RootElement.EnumerateArray())
                {
                    if (_row.TryGetProperty("code", out var _code) && _code.ValueKind == System.Text.Json.JsonValueKind.String)
                    {
                        var _value = _code.GetString()?.Trim();
                        if (!string.IsNullOrEmpty(_value))
                            _codes.Add(_value);
                    }
                }

                return _codes.ToArray();
            }
            catch (System.Text.Json.JsonException)
            {
                return Array.Empty<string>();
            }
        }

        /// <summary>
        /// Stock and payable balances are step functions: they only move on a day that actually
        /// carries a transaction, a ledger entry or a price change. Instead of replaying the window
        /// one day at a time, the opening balance and the movements are read once, then the change
        /// points are walked and each segment is weighted by the number of days it covers. The
        /// averages come out the same, but the query count stops growing with the date range.
        /// </summary>
        public async Task<List<StockVSPayableAverageVM>> StockVSPayableReport_DayWiseCalculation(ItemFilterVM filter)
        {
            var _fromDay = filter.From.Date;
            var _toDay = filter.To.Date;

            if (_toDay < _fromDay)
                return new List<StockVSPayableAverageVM>();

            var _today = _DateTime.Now().Date;

            //The same financial year window the FromDate() query extension applies.
            var _financialYearStart = Constants.IS_TAX_YEAR_REQUIRED
                ? new DateTime(int.Parse(filter.FinancialYear.Split('-')[0]), 7, 1).AddDays(-1)
                : new DateTime(int.Parse(filter.FinancialYear), 1, 1).AddDays(-1);

            //Which rate column the report is priced on: 1 actual, 2 purchase, 3 salesman,
            //4 net cost, 5 retail.
            var _rateKind =
                  filter.RateType == RatesCode.ActualRate
               || filter.RateType == RatesCode.AverageActualRate
               || filter.RateType == RatesCode.CalculatedActualRate ? 1
                : filter.RateType == RatesCode.PurchaseRate
               || filter.RateType == RatesCode.AveragePurchaseRate ? 2
                : filter.RateType == RatesCode.SMRate ? 3
                : filter.RateType == RatesCode.NetCostRate ? 4
                : 5;

            //Today is always priced off the item rate, so a window covering nothing but today never
            //needs the price sheets at all - and the average rate types ignore them outright.
            var _rateFollowsPriceSheets = !(_fromDay == _toDay && _fromDay == _today)
                                       && filter.RateType != RatesCode.AverageActualRate
                                       && filter.RateType != RatesCode.AveragePurchaseRate
                                       && filter.RateType != RatesCode.AverageSMRate;

            var _zoneMode =
                  filter.ZoneCode == Common.ItemStock.POSITIVE ? 1
                : filter.ZoneCode == Common.ItemStock.NEGATIVE ? 2
                : filter.ZoneCode == Common.ItemStock.ZERO ? 3
                : filter.ZoneCode == Common.ItemStock.NON_ZERO ? 4
                : filter.ZoneCode == Common.ItemStock.MORE_THAN_ONE ? 5
                : 0;

            var _hiddenCompanies = await GetStockVsPayableHiddenCompanies();

            var _connection = (NpgsqlConnection)_dbContext.Database.GetDbConnection();
            var _wasClosed = _connection.State != System.Data.ConnectionState.Open;

            if (_wasClosed)
                await _connection.OpenAsync();

            try
            {
                using var _command = new NpgsqlCommand(SqlScripts.StockVsPayable, _connection)
                {
                    CommandTimeout = _dbContext.Database.GetCommandTimeout() ?? 300,
                };

                _command.Parameters.AddWithValue("d_from", NpgsqlTypes.NpgsqlDbType.Date, _fromDay);
                _command.Parameters.AddWithValue("d_to", NpgsqlTypes.NpgsqlDbType.Date, _toDay);
                _command.Parameters.AddWithValue("today", NpgsqlTypes.NpgsqlDbType.Date, _today);
                _command.Parameters.AddWithValue("fy_start", NpgsqlTypes.NpgsqlDbType.Date, _financialYearStart);
                _command.Parameters.AddWithValue("financial_year", filter.FinancialYear);
                _command.Parameters.AddWithValue("utc_offset", _DateTime.GetUTCOffset());

                _command.Parameters.AddWithValue("rate_kind", _rateKind);
                _command.Parameters.AddWithValue("rate_follows_sheets", _rateFollowsPriceSheets);
                _command.Parameters.AddWithValue("zone_mode", _zoneMode);

                _command.Parameters.AddWithValue("all_data", Constants.ALLDATA);
                _command.Parameters.AddWithValue("branches", filter.BranchCode.ToUpper());
                _command.Parameters.AddWithValue("companies", filter.CompanyCode.ToUpper());
                _command.Parameters.AddWithValue("categories", filter.CategoryCode.ToUpper());
                _command.Parameters.AddWithValue("subcategories", filter.SubCategoryCode.ToUpper());
                _command.Parameters.AddWithValue("item_types", filter.TypeCode.ToUpper());
                _command.Parameters.AddWithValue("hidden_companies", _hiddenCompanies);

                _command.Parameters.AddWithValue("head_office", Constants.HEADOFFICE);
                _command.Parameters.AddWithValue("txn_pending", TransactionStatus.PENDING);
                _command.Parameters.AddWithValue("cost_sheet_policy", CostSheetType.POLICY);
                _command.Parameters.AddWithValue("status_active", (int)Common.Status.Active);
                _command.Parameters.AddWithValue("status_not_active", (int)Common.Status.NotActive);
                _command.Parameters.AddWithValue("status_deleted", (int)Common.Status.Deleted);

                _command.Parameters.AddWithValue("stock_out_types", new[]
                {
                    TransactionType.INV, TransactionType.PRN, TransactionType.ISS,
                });
                _command.Parameters.AddWithValue("sale_types", new[]
                {
                    TransactionType.INV, TransactionType.SRN, TransactionType.ISS, TransactionType.REC,
                });
                _command.Parameters.AddWithValue("sale_debit_types", new[]
                {
                    TransactionType.INV, TransactionType.ISS,
                });
                _command.Parameters.AddWithValue("sheet_types", new[]
                {
                    PriceListSheetType.COST_SHEET, PriceListSheetType.PRICE_SHEET, PriceListSheetType.LOCAL_COST_PRICE_SHEET,
                });

                var _report = new List<StockVSPayableAverageVM>();

                using var _reader = await _command.ExecuteReaderAsync();

                while (await _reader.ReadAsync())
                {
                    var stockAmount = _reader.GetDouble(2);
                    var payableAmount = _reader.GetDouble(3);

                    //Wholesale receivable stays switched off, exactly as the day wise version left it.
                    var receivableAmount = 0d;

                    var _company = new StockVSPayableAverageVM
                    {
                        CompanyCode = _reader.GetString(0),
                        CompanyName = _reader.GetString(1),
                        TotalStock = _reader.GetDouble(4),
                        TotalSaleAmount = _reader.GetDouble(5),
                    };

                    //The view model averages each list by its own Count, so a single pre-averaged
                    //entry leaves every calculated property reading the value the report expects.
                    _company.StockAmount.Add(stockAmount);
                    _company.StockStandInReceivableAmount.Add(receivableAmount);
                    _company.PayableAmount.Add(payableAmount);
                    _company.DifferenceAmount.Add(stockAmount + receivableAmount + payableAmount);

                    _report.Add(_company);
                }

                return _report;
            }
            finally
            {
                if (_wasClosed)
                    await _connection.CloseAsync();
            }
        }

        public async Task<List<Dictionary<string, int>>> GetItemCounts(string? filter)
        {
            var split = filter?.Split(',');

            var statusFilter = split?.Length > 0 ? split[0] : Constants.ALLDATA;
            var itemTypeFilter = split?.Length > 1 ? split[1] : Constants.ALLDATA;

            var activeStatus = (int)Status.Active;
            var notActiveStatus = (int)Status.NotActive;

            // Single DB round-trip: every count is computed in one aggregate query
            // (translates to a single SELECT with SUM(CASE WHEN ...) per column).
            var counts = await _dbContext.Items
                .AsNoTracking()
                .GroupBy(x => 1)
                .Select(g => new
                {
                    // All / Active / InActive are independent totals — not affected by the filter params.
                    All = g.Count(),
                    Active = g.Count(x => x.Status == activeStatus),
                    NotActive = g.Count(x => x.Status == notActiveStatus),

                    // Local / Regular pre-computed per status so we can pick based on param 1.
                    LocalAll = g.Count(x => x.ItemType == ItemType.LOCAL),
                    LocalActive = g.Count(x => x.ItemType == ItemType.LOCAL && x.Status == activeStatus),
                    LocalNotActive = g.Count(x => x.ItemType == ItemType.LOCAL && x.Status == notActiveStatus),

                    RegularAll = g.Count(x => x.ItemType == ItemType.REGULAR),
                    RegularActive = g.Count(x => x.ItemType == ItemType.REGULAR && x.Status == activeStatus),
                    RegularNotActive = g.Count(x => x.ItemType == ItemType.REGULAR && x.Status == notActiveStatus),
                })
                .FirstOrDefaultAsync();

            // Local / Regular counts respect the status filter (param 1):
            //   "1" -> only Active records, "2" -> only InActive records, ALLDATA -> all records.
            int local, regular;
            if (statusFilter == "1")
            {
                local = counts?.LocalActive ?? 0;
                regular = counts?.RegularActive ?? 0;
            }
            else if (statusFilter == "2")
            {
                local = counts?.LocalNotActive ?? 0;
                regular = counts?.RegularNotActive ?? 0;
            }
            else
            {
                local = counts?.LocalAll ?? 0;
                regular = counts?.RegularAll ?? 0;
            }

            // Item-type filter (param 2): when a specific type is requested, only that
            // type's count is surfaced (the other is zeroed); ALLDATA keeps both.
            if (!string.Equals(itemTypeFilter, Constants.ALLDATA, StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(itemTypeFilter, ItemType.LOCAL, StringComparison.OrdinalIgnoreCase))
                {
                    regular = 0;
                }
                else if (string.Equals(itemTypeFilter, ItemType.REGULAR, StringComparison.OrdinalIgnoreCase))
                {
                    local = 0;
                }
            }

            return new List<Dictionary<string, int>>
            {
                new Dictionary<string, int> { { "All", counts?.All ?? 0 } },
                new Dictionary<string, int> { { "Active", counts?.Active ?? 0 } },
                new Dictionary<string, int> { { "NotActive", counts?.NotActive ?? 0 } },
                new Dictionary<string, int> { { "Local", local } },
                new Dictionary<string, int> { { "Regular", regular } }
            };
        }

        #region ITEM USAGE (Edit Item insight + Dormant chip)

        /// <summary>
        /// Codes of active items that look abandoned: created more than ItemUsage.DORMANT_MONTHS ago,
        /// no transaction since then (year-end opening entries ignored), nothing in transit, and a zero
        /// current-year stock in every branch - checked per branch, so +2 here and -2 there is not
        /// "zero". Stock follows the stock reports: INV/PRN/ISS out, everything else in, pending left out.
        /// Rate changes are not counted as use.
        /// Set-based (one pass over Transactions) - the per-item form took 86s over all items, this ~5s.
        /// Raw SQL because the per-branch HAVING does not map cleanly to LINQ; it composes into other
        /// queries as a sub-select.
        /// </summary>
        private IQueryable<string> DormantItemCodes()
        {
            var _cutoff = DateTime.UtcNow.AddMonths(-ItemUsage.DORMANT_MONTHS);
            var _financialYear = _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now());

            return _dbContext.Database.SqlQuery<string>($@"
                SELECT i.""ItemCode"" AS ""Value""
                FROM ""Items"" i
                WHERE i.""Status"" = {(int)Status.Active}
                  AND i.""CreationDate"" < {_cutoff}
                  AND i.""ItemCode"" NOT IN (
                        SELECT t.""ItemCode"" FROM ""Transactions"" t
                        WHERE t.""Status"" <> {(int)Status.Deleted} AND t.""ItemCode"" IS NOT NULL
                          AND ((t.""TransactionDate"" >= {_cutoff} AND COALESCE(t.""CreatedBy"", '') NOT LIKE 'SYSTEM%')
                               OR t.""TransactionStatus"" = {TransactionStatus.PENDING})
                        UNION
                        SELECT s.""ItemCode"" FROM (
                            SELECT t.""ItemCode"" FROM ""Transactions"" t
                            WHERE t.""Status"" <> {(int)Status.Deleted} AND t.""ItemCode"" IS NOT NULL
                              AND t.""TransactionYear"" = {_financialYear}
                              AND COALESCE(t.""TransactionStatus"", '') <> {TransactionStatus.PENDING}
                            GROUP BY t.""ItemCode"", t.""CompanyCode""
                            HAVING SUM(CASE WHEN t.""Type"" IN ('INV', 'PRN', 'ISS') THEN -t.""Quantity"" ELSE t.""Quantity"" END) <> 0) s)");
        }

        /// <summary>Same rule as DormantItemCodes for a single item - per-item lookups, fast for one code.</summary>
        private async Task<bool> IsDormant(string itemCode)
        {
            var _cutoff = DateTime.UtcNow.AddMonths(-ItemUsage.DORMANT_MONTHS);
            var _financialYear = _FinancialYear.GetCurrentFinancialYearFromDate(_DateTime.Now());

            return await _dbContext.Database.SqlQuery<string>($@"
                SELECT i.""ItemCode"" AS ""Value""
                FROM ""Items"" i
                WHERE i.""ItemCode"" = {itemCode}
                  AND i.""Status"" = {(int)Status.Active}
                  AND i.""CreationDate"" < {_cutoff}
                  AND NOT EXISTS (SELECT 1 FROM ""Transactions"" t
                                  WHERE t.""ItemCode"" = i.""ItemCode"" AND t.""Status"" <> {(int)Status.Deleted}
                                    AND t.""TransactionDate"" >= {_cutoff}
                                    AND COALESCE(t.""CreatedBy"", '') NOT LIKE 'SYSTEM%')
                  AND NOT EXISTS (SELECT 1 FROM ""Transactions"" t
                                  WHERE t.""ItemCode"" = i.""ItemCode"" AND t.""Status"" <> {(int)Status.Deleted}
                                    AND t.""TransactionStatus"" = {TransactionStatus.PENDING})
                  AND NOT EXISTS (SELECT 1 FROM ""Transactions"" t
                                  WHERE t.""ItemCode"" = i.""ItemCode"" AND t.""Status"" <> {(int)Status.Deleted}
                                    AND t.""TransactionYear"" = {_financialYear}
                                    AND COALESCE(t.""TransactionStatus"", '') <> {TransactionStatus.PENDING}
                                  GROUP BY t.""CompanyCode""
                                  HAVING SUM(CASE WHEN t.""Type"" IN ('INV', 'PRN', 'ISS') THEN -t.""Quantity"" ELSE t.""Quantity"" END) <> 0)")
                .AnyAsync();
        }

        /// <summary>Count for the item list's Dormant chip - kept out of GetItemCounts, which runs on every chip click.</summary>
        public async Task<int> GetDormantItemCount()
        {
            return await DormantItemCodes().CountAsync();
        }

        public async Task<ItemInsightVM> GetItemInsight(string itemCode)
        {
            if (!await _dbContext.Items.AnyAsync(x => x.ItemCode == itemCode))
                throw new Exception($"Item {itemCode} does not exist.");

            var _insight = new ItemInsightVM { ItemCode = itemCode };

            //Year-end opening entries are the system carrying stock forward, not use.
            var _activity = await _dbContext.Transactions
                                    .AsNoTracking()
                                    .Where(x => x.ItemCode == itemCode && (x.CreatedBy == null || !x.CreatedBy.StartsWith("SYSTEM")))
                                    .GroupBy(x => new { x.TransactionYear, x.Type })
                                    .Select(g => new { g.Key.TransactionYear, g.Key.Type, Lines = g.Count(), Last = g.Max(x => x.TransactionDate) })
                                    .ToListAsync();

            _insight.YearWise = _activity
                                    .GroupBy(x => x.TransactionYear ?? "")
                                    .Select(g => new ItemYearActivityVM
                                    {
                                        FinancialYear = g.Key,
                                        Sales = g.Where(x => x.Type == TransactionType.INV).Sum(x => x.Lines),
                                        Purchases = g.Where(x => x.Type == TransactionType.BIL).Sum(x => x.Lines),
                                        Returns = g.Where(x => x.Type == TransactionType.SRN || x.Type == TransactionType.PRN).Sum(x => x.Lines),
                                        Movements = g.Where(x => x.Type == TransactionType.ISS || x.Type == TransactionType.REC || x.Type == TransactionType.MOV).Sum(x => x.Lines),
                                        Total = g.Sum(x => x.Lines),
                                    })
                                    .OrderByDescending(x => x.FinancialYear)
                                    .ToList();

            _insight.LastSaleDate = _activity.Where(x => x.Type == TransactionType.INV).Select(x => (DateTime?)x.Last).Max();
            _insight.LastPurchaseDate = _activity.Where(x => x.Type == TransactionType.BIL).Select(x => (DateTime?)x.Last).Max();
            _insight.LastTransactionDate = _activity.Select(x => (DateTime?)x.Last).Max();

            _insight.InTransitLines = await _dbContext.Transactions
                                    .CountAsync(x => x.ItemCode == itemCode && x.TransactionStatus == TransactionStatus.PENDING);

            _insight.IsDormant = await IsDormant(itemCode);

            await AddRateChanges(_insight, itemCode);

            return _insight;
        }

        /// <summary>
        /// The latest price/cost sheets for the item and, for each, the rates it actually moved.
        /// A sheet may carry only some rates (the rest null), so "before" is the last earlier sheet
        /// that had a value for that rate.
        /// </summary>
        private async Task AddRateChanges(ItemInsightVM insight, string itemCode)
        {
            var _cutoff = DateTime.UtcNow.AddMonths(-ItemUsage.DORMANT_MONTHS);

            //Commission and turnover sheets carry no rates - only sheets that set a rate count here.
            var _rateSheets = _dbContext.PriceChangeDetails
                                    .AsNoTracking()
                                    .Where(x => x.ItemCode == itemCode &&
                                                (x.PurchaseRate != null || x.SalemanRate != null || x.SaleRate != null ||
                                                 x.RetailRate != null || x.FixRate != null || x.LockRate != null ||
                                                 x.HalafRate != null || x.ActualRate != null || x.GroupRate != null));

            insight.RateChangesLast12Months = await _rateSheets.CountAsync(x => x.CreationDate >= _cutoff);

            var _rows = await _rateSheets
                                    .OrderByDescending(x => x.CreationDate)
                                    .ThenByDescending(x => x.Id)
                                    .Take(40)
                                    .Select(x => new
                                    {
                                        x.CreationDate,
                                        x.TransactionNumber,
                                        SheetType = x.PriceChangeHeader != null ? x.PriceChangeHeader.SheetType : null,
                                        x.PurchaseRate, x.SalemanRate, x.SaleRate, x.RetailRate, x.FixRate,
                                        x.LockRate, x.HalafRate, x.ActualRate, x.GroupRate,
                                    })
                                    .ToListAsync();

            //Labels match the rate fields on the Edit Item screen.
            var _sheets = _rows.Select(x => new
            {
                x.CreationDate,
                x.TransactionNumber,
                x.SheetType,
                Rates = new Dictionary<string, double?>
                {
                    { "Purchase Rate", x.PurchaseRate },
                    { "Sale Man Rate", x.SalemanRate },
                    { "Sale Rate", x.SaleRate },
                    { "MRP", x.RetailRate },
                    { "Fix Rate", x.FixRate },
                    { "Lock Rate", x.LockRate },
                    { "Halaf Rate", x.HalafRate },
                    { "Actual Rate", x.ActualRate },
                    { "Star Rate", x.GroupRate },
                },
            }).ToList();

            for (int i = 0; i < _sheets.Count && insight.RateChanges.Count < 10; i++)
            {
                var _sheet = _sheets[i];
                var _change = new ItemRateChangeVM
                {
                    Date = _sheet.CreationDate,
                    SheetNumber = _sheet.TransactionNumber,
                    SheetType = _sheet.SheetType switch
                    {
                        PriceListSheetType.COST_SHEET => "Cost Sheet",
                        PriceListSheetType.PRICE_SHEET => "Price Sheet",
                        PriceListSheetType.LOCAL_COST_PRICE_SHEET => "Local Cost Sheet",
                        PriceListSheetType.COMMISSION_SHEET => "Commission Sheet",
                        PriceListSheetType.TURNOVER_SHEET => "Turnover Sheet",
                        PriceListSheetType.WEB_SHEET => "Web Sheet",
                        _ => "Price Sheet",
                    },
                };

                foreach (var (_rate, _now) in _sheet.Rates)
                {
                    if (_now == null)
                        continue;

                    var _before = _sheets.Skip(i + 1).Select(x => x.Rates[_rate]).FirstOrDefault(x => x != null);

                    if (_before != _now)
                        _change.Changes.Add(new ItemRateDifferenceVM { Rate = _rate, Before = _before, Now = _now.Value });
                }

                insight.RateChanges.Add(_change);
            }
        }

        #endregion

    }
}
