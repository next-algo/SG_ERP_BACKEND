using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository
{
    public class HolidayRepo : IHolidayRepo
    {
        private readonly DbContext _dbContext;

        public HolidayRepo(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        public async Task<Holiday?> Insert(Holiday entity)
        {
            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;
            entity.HolidayStatus = HolidayStatus.Active;

            await _dbContext.Holidays.AddAsync(entity);

            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.Holidays
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<Holiday?> Update(Holiday entity)
        {
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.Holidays.FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.Name = _ValueComparison.IsUpdatedValue(_existingEntity.Name, _existingEntity.Name, entity.Name, entity.Name, "Name", ref headerChangeLog, "", "HEADER");
            _existingEntity.Description = _ValueComparison.IsUpdatedValue(_existingEntity.Description, _existingEntity.Description, entity.Description, entity.Description, "Description", ref headerChangeLog, "", "HEADER");
            _existingEntity.Type = _ValueComparison.IsUpdatedValue(_existingEntity.Type, _existingEntity.Type, entity.Type, entity.Type, "Type", ref headerChangeLog, "", "HEADER");
            _existingEntity.IsOptional = _ValueComparison.IsUpdatedValue(_existingEntity.IsOptional, _existingEntity.IsOptional, entity.IsOptional, entity.IsOptional, "IsOptional", ref headerChangeLog, "", "HEADER");

            _existingEntity.FromDate = _ValueComparison.IsUpdatedValue(_existingEntity.FromDate, _existingEntity.FromDate, entity.FromDate, entity.FromDate, "FromDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.ToDate = _ValueComparison.IsUpdatedValue(_existingEntity.ToDate, _existingEntity.ToDate, entity.ToDate, entity.ToDate, "ToDate", ref headerChangeLog, "", "HEADER");

            _existingEntity.IsRecurringAnnually = _ValueComparison.IsUpdatedValue(_existingEntity.IsRecurringAnnually, _existingEntity.IsRecurringAnnually, entity.IsRecurringAnnually, entity.IsRecurringAnnually, "IsRecurringAnnually", ref headerChangeLog, "", "HEADER");
            _existingEntity.RecurMonth = _ValueComparison.IsUpdatedValue(_existingEntity.RecurMonth, _existingEntity.RecurMonth, entity.RecurMonth, entity.RecurMonth, "RecurMonth", ref headerChangeLog, "", "HEADER");
            _existingEntity.RecurDay = _ValueComparison.IsUpdatedValue(_existingEntity.RecurDay, _existingEntity.RecurDay, entity.RecurDay, entity.RecurDay, "RecurDay", ref headerChangeLog, "", "HEADER");

            _existingEntity.DepartmentId = _ValueComparison.IsUpdatedValue(_existingEntity.DepartmentId, _existingEntity.DepartmentId, entity.DepartmentId, entity.DepartmentId, "DepartmentId", ref headerChangeLog, "", "HEADER");
            _existingEntity.Region = _ValueComparison.IsUpdatedValue(_existingEntity.Region, _existingEntity.Region, entity.Region, entity.Region, "Region", ref headerChangeLog, "", "HEADER");
            _existingEntity.HolidayStatus = _ValueComparison.IsUpdatedValue(_existingEntity.HolidayStatus, _existingEntity.HolidayStatus, entity.HolidayStatus, entity.HolidayStatus, "HolidayStatus", ref headerChangeLog, "", "HEADER");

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
            _dbContext.Holidays.Update(_existingEntity);
            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.Holidays
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<(IEnumerable<Holiday> List, int TotalCount, int All, int Active, int Cancelled)> GetAllHolidays(QueryParameters queryParameters)
        {
            IQueryable<Holiday> _query = _dbContext.Holidays
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == "ACTIVE",
                    x => x.HolidayStatus == HolidayStatus.Active)
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA && queryParameters.ReportType.ToUpper() == "CANCELLED",
                    x => x.HolidayStatus == HolidayStatus.Cancelled);

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                _query = _query.Where(x =>
                    x.FromDate >= fromDate &&
                    x.FromDate < toDate);
            }

            var All = await _query.CountAsync();

            var Active = await _query.CountAsync(x => x.HolidayStatus == HolidayStatus.Active);

            var Cancelled = await _query.CountAsync(x => x.HolidayStatus == HolidayStatus.Cancelled);

            if (queryParameters.OrderBy != "null")
            {
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.Name.ToUpper().Contains(search) ||
                    x.Description.ToUpper().Contains(search) ||
                    x.Region.ToUpper().Contains(search));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount, All, Active, Cancelled);
        }
    }
}
