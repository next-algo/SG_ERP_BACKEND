using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class StoreRepo : IStoreRepo
    {
        //private TestingDbContext _testingDbContext;
        private DbContext _dbContext;
        public StoreRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            var _query = _dbContext.Stores
                .WhereIf(queryParameters.FilterDescription.ToUpper() == "TRUE", x => x.Stock == true)
                .WhereIf(queryParameters.FilterDescription.ToUpper() == "FALSE", x => x.Stock == false)
                .WhereIf(string.IsNullOrEmpty(queryParameters.ReportType) ||
                                              queryParameters.ReportType.ToUpper() == "NULL",
                                                              x => x.Status == (int)Status.Active); ;

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search)
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return (await _query
                .Select(x => new
                {
                    x.Code,
                    x.Description,
                    x.Remarks,
                    x.Abbrivation,
                    x.Stock,
                    x.Status,
                })
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                 .ToListAsync())
                .OrderBy(x => int.Parse(x.Code));
        }
        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Store> _allItems = _dbContext.Stores.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search
                ));
            }
            return await _allItems.CountAsync();
        }

        public async Task<Store?> Insert(Store entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = _DateTime.Now();
            entity.CreatedBy = UserSession.CUser();

            await _dbContext.Stores.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Stores
              .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Store?> Update(Store entity)
        {
            var _entity = await _dbContext.Stores.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_entity == null)
                throw new Exception("Not Found!");

            _entity.ModificationDate = _DateTime.Now();
            _entity.ModifiedBy = UserSession.UserID;

            _entity.Description = entity.Description;
            _entity.Remarks = entity.Remarks;
            _entity.Abbrivation = entity.Abbrivation;
            _entity.Stock = entity.Stock;
            _entity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Stores
               .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<int> GetLatestNumber()
        {
            var code = await _dbContext.Stores.MaxAsync(x => x.Code);
            if (code != null)
            {
                return int.Parse(code);
            }
            // In Case if there is not record available
            return 0;
        }

        public async Task<int> InsertOrUpdate(Store store)
        {
            if (store.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Stores
                .Where(x => x.Code.ToLower() == store.Code.ToLower())
                .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Description = store.Description;
                _duplicateCheck.Remarks = store.Remarks;
                _duplicateCheck.Abbrivation = store.Abbrivation;
                _duplicateCheck.Stock = store.Stock;
                _duplicateCheck.Status = store.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                store.CreationDate = DateTime.UtcNow;
                _dbContext.Stores.Add(store);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Stores
                                   .IgnoreQueryFilters()
                                   .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Stores
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.STORE_LENGTH);
        }
    }
}
