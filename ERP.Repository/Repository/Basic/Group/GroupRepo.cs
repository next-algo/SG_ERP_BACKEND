using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class GroupRepo : IGroupRepo
    {
        private DbContext _dbContext;

        public GroupRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            var _query = _dbContext.Groups
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA ||
                (UserSession.UserRole != Roles.Admin && UserSession.UserRole != Roles.SuperAdmin),
                x => x.Status == (int)Common.Status.Active);

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _query = _query.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Name.Contains(queryParameters.Search)
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return await _query
                .Select(x => new
                {
                    x.Code,
                    x.Name,
                    x.Status,
                })
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToDynamicListAsync();
        }

        public async Task<int> InsertOrUpdate(Group group)
        {
            if (group.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Groups
                                        .Where(x => x.Code.ToLower() == group.Code.ToLower())
                                        .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Name = group.Name;
                _duplicateCheck.Status = group.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                group.CreationDate = DateTime.UtcNow;
                _dbContext.Groups.Add(group);
            }

            return await _dbContext.SaveChangesAsync();
        }
    }
}
