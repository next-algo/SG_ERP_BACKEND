using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository
{
    public class LeaveTypeRepo : ILeaveTypeRepo
    {
        private readonly DbContext _dbContext;

        public LeaveTypeRepo(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        public async Task<LeaveType?> Insert(LeaveType entity)
        {
            // Type names must stay unique - the whole leave workflow refers to them.
            var _isDuplicate = await _dbContext.LeaveTypes
                .AsNoTracking()
                .AnyAsync(x => x.Name!.ToUpper() == entity.Name!.ToUpper());

            if (_isDuplicate)
                throw new Exception($"Leave Type '{entity.Name}' already exists!");

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;

            await _dbContext.LeaveTypes.AddAsync(entity);

            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.LeaveTypes
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<LeaveType?> Update(LeaveType entity)
        {
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.LeaveTypes.FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            // Renaming must not collide with another type.
            var _isDuplicate = await _dbContext.LeaveTypes
                .AsNoTracking()
                .AnyAsync(x => x.Id != entity.Id && x.Name!.ToUpper() == entity.Name!.ToUpper());

            if (_isDuplicate)
                throw new Exception($"Leave Type '{entity.Name}' already exists!");

            _existingEntity.Name = _ValueComparison.IsUpdatedValue(_existingEntity.Name, _existingEntity.Name, entity.Name, entity.Name, "Name", ref headerChangeLog, "", "HEADER");
            _existingEntity.Description = _ValueComparison.IsUpdatedValue(_existingEntity.Description, _existingEntity.Description, entity.Description, entity.Description, "Description", ref headerChangeLog, "", "HEADER");

            _existingEntity.QuotaDays = _ValueComparison.IsUpdatedValue(_existingEntity.QuotaDays, _existingEntity.QuotaDays, entity.QuotaDays, entity.QuotaDays, "QuotaDays", ref headerChangeLog, "", "HEADER");
            _existingEntity.IsYearlyAllocation = _ValueComparison.IsUpdatedValue(_existingEntity.IsYearlyAllocation, _existingEntity.IsYearlyAllocation, entity.IsYearlyAllocation, entity.IsYearlyAllocation, "IsYearlyAllocation", ref headerChangeLog, "", "HEADER");
            _existingEntity.IsLifetimeQuota = _ValueComparison.IsUpdatedValue(_existingEntity.IsLifetimeQuota, _existingEntity.IsLifetimeQuota, entity.IsLifetimeQuota, entity.IsLifetimeQuota, "IsLifetimeQuota", ref headerChangeLog, "", "HEADER");
            _existingEntity.IsProRata = _ValueComparison.IsUpdatedValue(_existingEntity.IsProRata, _existingEntity.IsProRata, entity.IsProRata, entity.IsProRata, "IsProRata", ref headerChangeLog, "", "HEADER");

            _existingEntity.IsPaid = _ValueComparison.IsUpdatedValue(_existingEntity.IsPaid, _existingEntity.IsPaid, entity.IsPaid, entity.IsPaid, "IsPaid", ref headerChangeLog, "", "HEADER");

            _existingEntity.MaxPerMonth = _ValueComparison.IsUpdatedValue(_existingEntity.MaxPerMonth, _existingEntity.MaxPerMonth, entity.MaxPerMonth, entity.MaxPerMonth, "MaxPerMonth", ref headerChangeLog, "", "HEADER");
            _existingEntity.MinServiceMonths = _ValueComparison.IsUpdatedValue(_existingEntity.MinServiceMonths, _existingEntity.MinServiceMonths, entity.MinServiceMonths, entity.MinServiceMonths, "MinServiceMonths", ref headerChangeLog, "", "HEADER");
            _existingEntity.MinNoticeDays = _ValueComparison.IsUpdatedValue(_existingEntity.MinNoticeDays, _existingEntity.MinNoticeDays, entity.MinNoticeDays, entity.MinNoticeDays, "MinNoticeDays", ref headerChangeLog, "", "HEADER");
            _existingEntity.GenderRestriction = _ValueComparison.IsUpdatedValue(_existingEntity.GenderRestriction, _existingEntity.GenderRestriction, entity.GenderRestriction, entity.GenderRestriction, "GenderRestriction", ref headerChangeLog, "", "HEADER");
            _existingEntity.RequiresAttachment = _ValueComparison.IsUpdatedValue(_existingEntity.RequiresAttachment, _existingEntity.RequiresAttachment, entity.RequiresAttachment, entity.RequiresAttachment, "RequiresAttachment", ref headerChangeLog, "", "HEADER");
            _existingEntity.OncePerEmployment = _ValueComparison.IsUpdatedValue(_existingEntity.OncePerEmployment, _existingEntity.OncePerEmployment, entity.OncePerEmployment, entity.OncePerEmployment, "OncePerEmployment", ref headerChangeLog, "", "HEADER");

            _existingEntity.AllowCarryForward = _ValueComparison.IsUpdatedValue(_existingEntity.AllowCarryForward, _existingEntity.AllowCarryForward, entity.AllowCarryForward, entity.AllowCarryForward, "AllowCarryForward", ref headerChangeLog, "", "HEADER");
            _existingEntity.MaxCarryForwardDays = _ValueComparison.IsUpdatedValue(_existingEntity.MaxCarryForwardDays, _existingEntity.MaxCarryForwardDays, entity.MaxCarryForwardDays, entity.MaxCarryForwardDays, "MaxCarryForwardDays", ref headerChangeLog, "", "HEADER");

            _existingEntity.IsActive = _ValueComparison.IsUpdatedValue(_existingEntity.IsActive, _existingEntity.IsActive, entity.IsActive, entity.IsActive, "IsActive", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = entity.ModifiedBy;

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                headerChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.ChangeLogs.Add(headerChangeLog);
            }

            // Single Update call EF Core tracks entity automatically
            _dbContext.LeaveTypes.Update(_existingEntity);
            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.LeaveTypes
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<(IEnumerable<LeaveType> List, int TotalCount, int All, int Active, int Inactive)> GetAllLeaveTypes(QueryParameters queryParameters)
        {
            IQueryable<LeaveType> _query = _dbContext.LeaveTypes
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == "ACTIVE",
                    x => x.IsActive)
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == "INACTIVE",
                    x => !x.IsActive);

            var All = await _query.CountAsync();

            var Active = await _query.CountAsync(x => x.IsActive);

            var Inactive = await _query.CountAsync(x => !x.IsActive);

            if (queryParameters.OrderBy != "null")
            {
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.Name.ToUpper().Contains(search) ||
                    x.Description.ToUpper().Contains(search));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount, All, Active, Inactive);
        }

        /// <summary>
        /// Active types only, for the employee apply-screen dropdown and other lookups.
        /// </summary>
        public async Task<IEnumerable<LeaveType>> GetActiveLeaveTypes()
        {
            return await _dbContext.LeaveTypes
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .AsNoTracking()
                .ToListAsync();
        }
    }
}
