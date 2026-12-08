using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class RegionalManagerRepo : IRegionalManagerRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public RegionalManagerRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.RegionalManagers
                                   .IgnoreQueryFilters()
                                   .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<IEnumerable<RegionalManager>> GetAll(QueryParameters queryParameters)
        {
            var _query = _dbContext.RegionalManagers
                                   .WhereIf(string.IsNullOrEmpty(queryParameters.FilterDescription) ||
                                                                 queryParameters.FilterDescription.ToUpper() == "NULL",
                                                                 x => x.Status == (int)Status.Active);

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Name.ToUpper().Contains(queryParameters.Search.ToUpper())
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return (await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync())
                .OrderBy(x => int.Parse(x.Code));
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.RegionalManagers
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.REGIONAL_MANAGER_LENGTH);
        }

        public async Task<RegionalManager?> Insert(RegionalManager entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = UserSession.CUser();

            entity.Status = (int)Status.Active;

            await _dbContext.RegionalManagers.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.RegionalManagers
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<int> InsertOrUpdate(RegionalManager regionalManager)
        {
            if (regionalManager.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.RegionalManagers
                                        .Where(x => x.Code.ToLower() == regionalManager.Code.ToLower())
                                        .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Name = regionalManager.Name;
                _duplicateCheck.Status = regionalManager.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                regionalManager.CreationDate = DateTime.UtcNow;
                _dbContext.RegionalManagers.Add(regionalManager);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<RegionalManager?> Update(RegionalManager entity)
        {
            var _existingEntity = await _dbContext.RegionalManagers.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = UserSession.UserID;

            _existingEntity.Name = entity.Name;
            _existingEntity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.RegionalManagers
                .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }
    }
}
