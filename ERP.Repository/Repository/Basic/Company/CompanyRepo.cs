using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class CompanyRepo : ICompanyRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public CompanyRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Company> _allItems = _dbContext.Companies.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search
                ));
            }
            return await _allItems.CountAsync();
        }

        public async Task<IEnumerable<Company>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Company> _query = _dbContext.Companies;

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
                x.Description.Contains(queryParameters.Search
                ));
            }

            #region For Filters
            if (!string.IsNullOrEmpty(queryParameters.Search))
            {
                var _filters = queryParameters.ReportType.Split(",");
                if (_filters.Count() == 1)
                {
                    _query = _query
                    .WhereIf(_filters[0].ToUpper() == "1", x => x.Status == (int)Status.Active)
                    .WhereIf(_filters[0].ToUpper() == "2", x => x.Status == (int)Status.NotActive);
                }
            }
            #endregion

            GlobalVariables.TotalCount = await _query.CountAsync();

            IEnumerable<Company> _result = await _query
                .WhereIf(!string.IsNullOrEmpty(queryParameters.FilterDescription) && queryParameters.FilterDescription.ToUpper() != Constants.ALLDATA, x => x.IsIncentiveAllowed)
                .Include(x => x.Control)
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .Select(x => new Company
                {
                    Code = x.Code,
                    Abbreviation = x.Abbreviation,
                    IncentiveAbbreviation = x.IncentiveAbbreviation,
                    Description = x.Description,
                    ControlCode = x.ControlCode,
                    IncentiveDebitCode = x.IncentiveDebitCode,
                    IncentiveCreditCode = x.IncentiveCreditCode,
                    Control = x.Control,
                    IsIncentiveAllowed = x.IsIncentiveAllowed,
                    IncentiveApplicableOn = x.IncentiveApplicableOn,
                    Status = x.Status,
                })
                .ToListAsync();

            if (queryParameters.OrderBy == "Code")
            {
                _result = _result.OrderBy(x => int.Parse(x.Code));
            }

            return _result;
        }

        public IQueryable<Company> GetCompanyOfType(string typeCode)
        {
            var _allItems = _dbContext.Items.Where(x => x.Type != null);

            if (typeCode != "null")
            {
                _allItems = _allItems.Where(x =>
                 x.TypeCode == typeCode
                 );
            }

            return _allItems
                .Select(x => new Company { Description = x.Company.Description, Code = x.Company.Code })
                .Distinct()
                .OrderBy(x => x.Description)
                .AsNoTracking();
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Companies
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.COMPANY_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Companies
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<Company?> Insert(Company entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = _DateTime.Now();

            entity.Control = null;

            await _dbContext.Companies.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Companies
                .Include(x => x.Control)
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Company?> Update(Company entity)
        {
            var _existingEntity = await _dbContext.Companies.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = _DateTime.Now();
            _existingEntity.ModifiedBy = UserSession.UserID;

            _existingEntity.Abbreviation = entity.Abbreviation;
            _existingEntity.IncentiveAbbreviation = entity.IncentiveAbbreviation;
            _existingEntity.Description = entity.Description;
            _existingEntity.ControlCode = entity.ControlCode;
            _existingEntity.IncentiveDebitCode = entity.IncentiveDebitCode;
            _existingEntity.IncentiveCreditCode = entity.IncentiveCreditCode;
            _existingEntity.IsIncentiveAllowed = entity.IsIncentiveAllowed;
            _existingEntity.IncentiveApplicableOn = entity.IncentiveApplicableOn;

            if (_existingEntity.Status == (int)Status.Active && entity.Status == (int)Status.NotActive)
            {
                //Find Stock Branch
                var _itemStockBranch = await _dbContext.Transactions
                    .FromDate(_FinancialYear.GetCurrentFinancialYear())
                    .Where(x => x.CompanyCode != Constants.HEADOFFICE && x.Item.CompanyCode == entity.Code && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.Item.CompanyCode })
                    .Select(x => new ItemVM
                    {
                        ItemCode = x.Key.CompanyCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (_itemStockBranch != null && _itemStockBranch.Stock != 0)
                    throw new Exception("This item is currently in stock at the branch and cannot be marked as inactive.");

                //Find Stock HO
                var _itemStockHO = await _dbContext.Transactions
                    .FromDate(_FinancialYear.GetCurrentFinancialYear())
                    .Where(x => x.CompanyCode == Constants.HEADOFFICE && x.Item.CompanyCode == entity.Code && x.TransactionStatus != TransactionStatus.PENDING)
                    .GroupBy(x => new { x.Item.CompanyCode })
                    .Select(x => new ItemVM
                    {
                        ItemCode = x.Key.CompanyCode,
                        Stock = x.Sum(x => (x.Type == Common.TransactionType.INV || x.Type == Common.TransactionType.PRN || x.Type == Common.TransactionType.ISS) ? -x.Quantity : x.Quantity),
                    })
                    .AsNoTracking()
                    .FirstOrDefaultAsync();

                if (_itemStockHO != null && _itemStockHO.Stock != 0)
                    throw new Exception("This item is currently in stock at the Head Office and cannot be marked as inactive.");
            }

            _existingEntity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Companies
                .Include(x => x.Control)
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<int> InsertOrUpdate(Company company)
        {
            if (company.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Companies
                .Where(x => x.Code.ToLower() == company.Code.ToLower())
                .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Abbreviation = company.Abbreviation;
                _duplicateCheck.Description = company.Description;
                _duplicateCheck.ControlCode = company.ControlCode;
                _duplicateCheck.Status = company.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                company.CreationDate = DateTime.UtcNow;
                _dbContext.Companies.Add(company);
            }

            return await _dbContext.SaveChangesAsync();
        }
    }
}
