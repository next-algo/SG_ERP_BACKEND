using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;


namespace ERP.Repository.Repository
{
    public class TypeRepo : ITypeRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public TypeRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Type> _allItems = _dbContext.Types.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search
                ));
            }
            return await _allItems.CountAsync();
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Type> _allItems = _dbContext.Types
                                                   .WhereIf(string.IsNullOrEmpty(queryParameters.FilterDescription) ||
                                                                queryParameters.FilterDescription.ToUpper() == "NULL",
                                                                x => x.Status == (int)Status.Active);


            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.OrderBy == "null")
            {
                _allItems = _allItems
                .OrderBy(x => x.Description);
            }

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search)
                );
            }

            GlobalVariables.TotalCount = await _allItems.CountAsync();

            return (await _allItems
                .Select(x => new Type
                {
                    Code = x.Code,
                    Description = x.Description,
                    Status = x.Status,
                })
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync());
        }

        public async Task<int> InsertOrUpdate(Type type)
        {
            if (type.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Types
                .Where(x => x.Code.ToLower() == type.Code.ToLower())
                .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Description = type.Description;
                _duplicateCheck.Status = type.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                type.CreationDate = DateTime.UtcNow;
                _dbContext.Types.Add(type);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Types
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.TYPE_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Types
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<Type> Insert(Type entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = _DateTime.Now();

            await _dbContext.Types.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<Type> Update(Type type)
        {
            var _entity = await _dbContext.Types.FirstOrDefaultAsync(x => x.Code == type.Code);

            if (_entity == null)
                throw new Exception("Not Found!");

            _entity.ModificationDate = _DateTime.Now();
            _entity.ModifiedBy = UserSession.UserID;

            _entity.Description = type.Description;
            _entity.Status = type.Status;

            await _dbContext.SaveChangesAsync();

            return type;
        }
    }
}
