using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class CategoryRepo : ICategoryRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public CategoryRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<IEnumerable<Category>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Category> _query = _dbContext.Categories
                                                       .Include(x => x.Type);
            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.OrderBy == "null")
            {
                _query = _query
                .OrderBy(x => x.Description);
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Abbreviation.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search)
                );
            }

            #region For Filters
            if (!string.IsNullOrEmpty(queryParameters.Search))
            {
                var _filters = queryParameters.ReportType.Split(",");
                if (_filters.Count() == 2)
                {
                    _query = _query
                    .WhereIf(_filters[0].ToUpper() != Constants.ALLDATA, x => x.TypeCode == _filters[0])
                    .WhereIf(_filters[1].ToUpper() == "1", x => x.Status == (int)Status.Active)
                    .WhereIf(_filters[1].ToUpper() == "2", x => x.Status == (int)Status.NotActive);
                }
            }
            #endregion

            GlobalVariables.TotalCount = await _query.CountAsync();

            IEnumerable<Category> _result = await _query
                 .Skip(queryParameters.Skip)
                 .Take(queryParameters.PageCount)
                 .AsNoTracking()
                 .Select(x => new Category
                 {
                     Code = x.Code,
                     Abbreviation = x.Abbreviation,
                     IncentiveAbbreviation = x.IncentiveAbbreviation,
                     Description = x.Description,
                     TypeCode = x.TypeCode,
                     Type = x.Type,
                     PCTCode = x.PCTCode,
                     Status = x.Status,
                 })
                .ToListAsync();

            if (queryParameters.OrderBy == "Code")
            {
                _result = _result.OrderBy(x => int.Parse(x.Code));
            }

            return _result;
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Categories
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.CATEGORY_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Categories
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<Category?> Insert(Category entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = UserSession.CUser();

            entity.Status = (int)Status.Active;

            entity.Type = null;

            await _dbContext.Categories.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Categories
                .Include(x => x.Type)
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Category?> Update(Category entity)
        {
            var _existingEntity = await _dbContext.Categories.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = UserSession.UserID;

            _existingEntity.Abbreviation = entity.Abbreviation;
            _existingEntity.IncentiveAbbreviation = entity.IncentiveAbbreviation;
            _existingEntity.Description = entity.Description;

            // Compare before the new values are copied in, otherwise the item updates below never run
            var _typeChanged = _existingEntity.TypeCode != entity.TypeCode;
            var _pctChanged = _existingEntity.PCTCode != entity.PCTCode;

            _existingEntity.TypeCode = entity.TypeCode;
            _existingEntity.PCTCode = entity.PCTCode;

            if (_existingEntity.Status == (int)Status.Active && entity.Status == (int)Status.NotActive)
            {
                //Find Stock Branch
                var _itemStockBranch = await _dbContext.Transactions
                    .FromDate(_FinancialYear.GetCurrentFinancialYear())
                    .Where(x => x.CompanyCode != Constants.HEADOFFICE && x.Item.CategoryCode == entity.Code && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.Item.CategoryCode })
                    .Select(x => new ItemVM
                    {
                        ItemCode = x.Key.CategoryCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (_itemStockBranch != null && _itemStockBranch.Stock != 0)
                    throw new Exception("This item is currently in stock at the branch and cannot be marked as inactive.");

                //Find Stock HO
                var _itemStockHO = await _dbContext.Transactions
                    .FromDate(_FinancialYear.GetCurrentFinancialYear())
                    .Where(x => x.CompanyCode == Constants.HEADOFFICE && x.Item.CategoryCode == entity.Code && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.Item.CategoryCode })
                    .Select(x => new ItemVM
                    {
                        ItemCode = x.Key.CategoryCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (_itemStockHO != null && _itemStockHO.Stock != 0)
                    throw new Exception("This item is currently in stock at the Head Office and cannot be marked as inactive.");
            }

            _existingEntity.Status = entity.Status;

            // This query will update Type of All Items having this category
            if (_typeChanged)
            {
                var _allItems = await _dbContext.Items
                    .Where(x => x.CategoryCode == entity.Code)
                    .ExecuteUpdateAsync(x => x
                                            .SetProperty(c => c.TypeCode, c => entity.TypeCode));
            }

            // This query will update PCTCode of All Items having this category
            if (_pctChanged)
            {
                var _allItems = await _dbContext.Items
                    .Where(x => x.CategoryCode == entity.Code)
                    .ExecuteUpdateAsync(x => x
                                            .SetProperty(c => c.PCTCode, c => entity.PCTCode));
            }

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Categories
                .Include(x => x.Type)
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Category> _allItems = _dbContext.Categories.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search
                ));
            }
            return await _allItems.CountAsync();
        }
        public IQueryable<Category> GetCategoriesOfCompany(string code)
        {
            var _allItems = _dbContext.Items.Where(x => x.Category != null && x.Company != null && x.Type != null);

            var _query = code.Split(',');

            var _type = _query[0];
            var _company = _query[1];

            if (_type != "null" && _type.ToLower() != "all")
            {
                _allItems = _allItems.Where(x =>
                x.TypeCode == _type
                );
            }
            if (_company != "null" && _company.ToLower() != "all")
            {
                _allItems = _allItems.Where(x => _company.Contains(x.CompanyCode));
            }

            return _allItems
                .Select(x => new Category { Description = x.Category.Description, Code = x.Category.Code })
                .Where(x => x.Description != ".")
                .Distinct()
                .OrderBy(x => x.Description)
                .AsNoTracking();

        }

        public async Task<List<Category>> GetIncentiveCategoryList()
        {
            var _categoryList = _dbContext.Categories.Where(x => x.IncentiveAbbreviation != null);

            return await _categoryList
                .Select(x => new Category { Description = x.IncentiveAbbreviation, Code = x.IncentiveAbbreviation })
                .Distinct()
                .OrderBy(x => x.Description)
                .AsNoTracking()
                .ToListAsync();

        }

        public async Task<int> InsertOrUpdate(Category category)
        {
            if (category.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Categories
                .Where(x => x.Code.ToLower() == category.Code.ToLower())
                .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                // Compare before the new values are copied in, otherwise the item updates below never run
                var _pctChanged = _duplicateCheck.PCTCode != category.PCTCode;
                var _typeChanged = _duplicateCheck.TypeCode != category.TypeCode;

                _duplicateCheck.Abbreviation = category.Abbreviation;
                _duplicateCheck.Description = category.Description;
                _duplicateCheck.PCTCode = category.PCTCode;
                _duplicateCheck.TypeCode = category.TypeCode;
                _duplicateCheck.Description = category.Description;
                _duplicateCheck.Status = category.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;


                if (_pctChanged)
                {
                    var _allItems = await _dbContext.Items
                        .Where(x => x.CategoryCode == category.Code)
                        .ExecuteUpdateAsync(x => x
                                                .SetProperty(c => c.PCTCode, c => category.PCTCode));
                }

                if (_typeChanged)
                {
                    var _allItems = await _dbContext.Items
                        .Where(x => x.CategoryCode == category.Code)
                        .ExecuteUpdateAsync(x => x
                                                .SetProperty(c => c.TypeCode, c => category.TypeCode));
                }
            }
            else
            {
                category.CreationDate = DateTime.UtcNow;
                _dbContext.Categories.Add(category);
            }

            return await _dbContext.SaveChangesAsync();
        }
    }
}
