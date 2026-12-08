using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;


namespace ERP.Repository.Repository
{
    public class ControlRepo : IControlRepo
    {
        private DbContext _dbContext;

        public ControlRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            var _query = _dbContext.Controls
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
                .Select(x => new
                {
                    x.Code,
                    x.Name,
                    x.CompanyCode,
                    CompanyName = x.Company.Description,
                    x.ControlGroupCode,
                    ControlGroupName = x.ControlGroup != null ? x.ControlGroup.Name : null,
                    x.Status,
                    Description = x.Code + "-" + x.Name,
                })
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .WhereIf(queryParameters.FilterDescription == "1", x => x.Status == (int)Status.Active)
                .WhereIf(queryParameters.FilterDescription == "0", x => x.Status == (int)Status.NotActive)
                .ToListAsync())
                .OrderBy(x => int.Parse(x.Code));
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Controls
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached 999
            return CodeSequence.Next(list, Constants.CONTROL_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Controls
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }

        public async Task<Control?> Insert(Control entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = _DateTime.Now();

            entity.Company = null;
            entity.ControlGroup = null;
            //A code joins a group only from Control Group Maintenance.
            entity.ControlGroupCode = null;

            await _dbContext.Controls.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Controls
                                   .Include(x => x.Company)
                                   .Include(x => x.ControlGroup)
                                   .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Control?> Update(Control entity)
        {
            var _entity = await _dbContext.Controls.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_entity == null)
                throw new Exception("Not Found!");

            _entity.ModificationDate = _DateTime.Now();
            _entity.ModifiedBy = UserSession.UserID;

            entity.Company = null;
            entity.ControlGroup = null;

            _entity.Name = entity.Name;
            _entity.CompanyCode = entity.CompanyCode;
            _entity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Controls
                                   .Include(x => x.Company)
                                   .Include(x => x.ControlGroup)
                                   .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<int> InsertOrUpdate(Control control)
        {
            if (control.Code.Length >= 5)
                throw new Exception("Code length must be less than 5 characters!");

            var _duplicateCheck = await _dbContext.Controls
                .Where(x => x.Code.ToLower() == control.Code.ToLower())
                .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Name = control.Name;
                _duplicateCheck.Status = control.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                control.CreationDate = DateTime.UtcNow;
                _dbContext.Controls.Add(control);
            }

            return await _dbContext.SaveChangesAsync();
        }
    }
}
