using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class BankRepo : IBankRepo
    {
        private DbContext _dbContext;

        public BankRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<IEnumerable<Bank>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Bank> _query = _dbContext.Banks;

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
                x.Description.Contains(queryParameters.Search)
                );
            }

            #region For Filters
            if (!string.IsNullOrEmpty(queryParameters.ReportType))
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

            IEnumerable<Bank> _result = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            if (queryParameters.OrderBy == "Code")
            {
                _result = _result.OrderBy(x => int.Parse(x.Code));
            }

            return _result;
        }
        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Banks
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.BANK_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Banks
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<Bank?> Insert(Bank entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;

            await _dbContext.Banks.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Banks
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Bank?> Update(Bank entity)
        {
            var _existingEntity = await _dbContext.Banks.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = _DateTime.Now();
            _existingEntity.ModifiedBy = UserSession.UserID;

            _existingEntity.Description = entity.Description;
            _existingEntity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Banks
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }
        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Bank> _allItems = _dbContext.Banks.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search
                ));
            }
            return await _allItems.CountAsync();
        }
    }
}
