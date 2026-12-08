using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class CapacityRepo : ICapacityRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public CapacityRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<IEnumerable<Capacity>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Capacity> _query = _dbContext.Capacities;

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

            IEnumerable<Capacity> _result = await _query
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
            var list = await _dbContext.Capacities
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.CAPACITY_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Capacities
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<Capacity?> Insert(Capacity entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;

            await _dbContext.Capacities.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Capacities
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Capacity?> Update(Capacity entity)
        {
            var _existingEntity = await _dbContext.Capacities.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = _DateTime.Now();
            _existingEntity.ModifiedBy = UserSession.UserID;

            _existingEntity.Description = entity.Description;
            _existingEntity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Capacities
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }
        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Capacity> _allItems = _dbContext.Capacities.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search
                ));
            }
            return await _allItems.CountAsync();
        }
        public IQueryable<Capacity> GetCapacities(string code)
        {
            var _allItems = _dbContext.Items.Where(x => x.Capacity != null);

            var _query = code.Split(',');

            if (_query.Count() != 3)
                throw new Exception("Incorrect Format!");

            var _type = _query[0];
            var _company = _query[1];
            var _category = _query[2];

            return _allItems
                .WhereIf(_type.ToUpper() != Common.Constants.ALLDATA && _type.ToUpper() != "NULL", x => x.TypeCode == _type)
                .WhereIf(_company.ToUpper() != Common.Constants.ALLDATA && _company.ToUpper() != "NULL", x => x.CompanyCode == _company)
                .WhereIf(_category.ToUpper() != Common.Constants.ALLDATA && _category.ToUpper() != "NULL", x => x.CategoryCode == _category)
                .Select(x => new Capacity { Description = x.Capacity.Description, Code = x.Capacity.Code })
                .Distinct()
                .AsNoTracking()
                .OrderBy(x => x.Description);
        }
        public async Task<int> InsertOrUpdate(Capacity capacity)
        {
            if (capacity.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Capacities
                .Where(x => x.Code.ToLower() == capacity.Code.ToLower())
                .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Description = capacity.Description;
                _duplicateCheck.Status = capacity.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                capacity.CreationDate = DateTime.UtcNow;
                _dbContext.Capacities.Add(capacity);
            }

            return await _dbContext.SaveChangesAsync();
        }
    }
}
