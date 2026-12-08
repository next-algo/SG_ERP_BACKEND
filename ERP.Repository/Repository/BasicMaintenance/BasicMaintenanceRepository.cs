using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.Repository.Model;
using ERP.Repository.QueryableExtension;
using ERP.Repository.Repository.Complaint;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class BasicMaintenanceRepository : IBasicMaintenanceRepository
    {
        private readonly DbContext _dbContext;

        public BasicMaintenanceRepository(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }
        public async Task<bool> CheckCodeAvailability(string code, string type)
        {
            return (await _dbContext.BasicMaintenances
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.Code == code && x.Type == type)) == null ? true : false;
        }

        public async Task<bool> CheckNameAvailability(string name, string type)
        {
            return (await _dbContext.BasicMaintenances
                                     .IgnoreQueryFilters()
                                     .FirstOrDefaultAsync(x => x.Name.ToUpper() == name.ToUpper() && x.Type == type)) == null ? false : true;
        }

        public async Task<IEnumerable<BasicMaintenance>> GetAll(QueryParameters queryParameters)
        {
            var _query = _dbContext.BasicMaintenances
                                   .WhereIf(queryParameters.FilterDescription == ((int)Status.Active).ToString(),
                                             x => x.Status == (int)Status.Active)
                                   .WhereIf(queryParameters.FilterDescription.ToUpper() == "NULL" ||
                                             queryParameters.FilterDescription == ((int)Status.NotActive).ToString(),
                                             x => x.Status == (int)Status.NotActive)
                                   .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA,
                                            x => x.Type == queryParameters.ReportType.ToUpper());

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

            return (await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync())
                .OrderBy(x => int.Parse(x.Code))
                .ToList();
        }

        public async Task<string?> GetNextCode(string type)
        {
            var list = await _dbContext.BasicMaintenances
                                        .Where(x => x.Type == type)
                                        .IgnoreQueryFilters()
                                        .Select(x => x.Code)
                                        .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.BASIC_MAINTENANCE_LENGTH);
        }

        public async Task<BasicMaintenance?> Insert(BasicMaintenance entity)
        {
            if (!await CheckCodeAvailability(entity.Code, entity.Type))
            {
                throw new Exception("Code Already Exist!");
            }

            if (await CheckNameAvailability(entity.Name, entity.Type))
            {
                throw new Exception("Name Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = UserSession.CUser();

            entity.Status = (int)Status.Active;

            await _dbContext.BasicMaintenances.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.BasicMaintenances
                .FirstOrDefaultAsync(x => x.Code == entity.Code && x.Type == entity.Type);
        }

        public async Task<BasicMaintenance?> Update(BasicMaintenance entity)
        {
            var _existingEntity = await _dbContext.BasicMaintenances
                                                  .FirstOrDefaultAsync(x => x.Code == entity.Code && x.Type == entity.Type);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = UserSession.UserID;

            if (_existingEntity.Name != entity.Name)
            {
                if (await CheckNameAvailability(entity.Name, entity.Type))
                {
                    throw new Exception("Name Already Exist!");
                }
            }

            _existingEntity.Name = entity.Name;
            _existingEntity.Description = entity.Description;
            _existingEntity.MobileNumber = entity.MobileNumber;
            _existingEntity.PhoneNumber = entity.PhoneNumber;
            _existingEntity.Address = entity.Address;
            _existingEntity.WhatsappNumber = entity.WhatsappNumber;
            _existingEntity.TechnicianType = entity.TechnicianType;
            _existingEntity.IsRequired = entity.IsRequired;
            _existingEntity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.BasicMaintenances
                .FirstOrDefaultAsync(x => x.Code == entity.Code && x.Type == entity.Type);
        }

        public async Task<List<LocationVM>> GetLocationListForUserWithUserCount()
        {
            var result = await _dbContext.BasicMaintenances
                .Where(x => x.Type == BasicMaintenanceType.Location)
                .GroupJoin(
                    _dbContext.UserLocations,
                    // UserLocation links by Id: BasicMaintenance's Code is only unique together with Type.
                    l => (int?)l.Id,
                    ul => ul.LocationId,
                    (l, userGroup) => new LocationVM
                    {
                        Id = l.Id,
                        Code = l.Code,
                        Type = l.Type,
                        Name = l.Name,
                        Description = l.Description,
                        Status = l.Status,

                        UserCount = userGroup.Count(),

                        Users = userGroup
                                    .Select(u => u.User.UserName)
                                    .OrderBy(x => x)
                                    .ToList()
                    })
                .OrderBy(x => x.Code)
                .AsNoTracking()
                .ToListAsync();

            return result;
        }
    }
}
