using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository
{
    public class InstallerPriceListRepo : IInstallerPriceListRepo
    {
        private readonly DbContext _dbContext;
        public InstallerPriceListRepo(DbContext dbContext)
        {
            this._dbContext = dbContext;
        }

        public async Task<(IEnumerable<InstallerPriceList> List, int TotalCount)> GetAll(QueryParameters queryParameters)
        {
            var _query = _dbContext.InstallerPriceList
                                   .WhereIf(queryParameters.FilterDescription == ((int)Status.Active).ToString(),
                                             x => x.Status == (int)Status.Active)
                                   .WhereIf(queryParameters.FilterDescription.ToUpper() == "NULL" ||
                                             queryParameters.FilterDescription == ((int)Status.NotActive).ToString(),
                                             x => x.Status == (int)Status.NotActive)
                                   .WhereIf(queryParameters.ReportType.ToUpper() != "NULL", x => queryParameters.ReportType.Contains(x.InstallerId.ToString()));

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .Include(x => x.Installer)
                .Include(x => x.Company)
                .Include(x => x.Category)
                .OrderBy(queryParameters.FindSortOrder());
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                 .Skip(queryParameters.Skip)
                 .Take(queryParameters.PageCount)
                 .AsNoTracking()
                 .OrderBy(x => x.Id)
                 .ToListAsync();

            return (list, totalCount);
        }


        public async Task<InstallerPriceList?> Insert(InstallerPriceList entity)
        {
            /*var alreadyExists = await _dbContext.InstallerPriceList.AnyAsync(x => x.CompanyCode == entity.CompanyCode && x.InstallerId == entity.InstallerId);

            if (alreadyExists)
            {
                throw new Exception("Installer already exists for this company.");
            }*/

            entity.CreationDate = DateTime.UtcNow;

            entity.Status = (int)Status.Active;

            entity.Company = null;
            entity.Category = null;
            entity.Installer = null;

            await _dbContext.InstallerPriceList.AddAsync(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.InstallerPriceList
                .Include(x => x.Company)
                .Include(x => x.Installer)
                .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<InstallerPriceList?> Update(InstallerPriceList entity)
        {
            ChangeLog headerChangeLog = new ChangeLog();
            var _existingEntity = await _dbContext.InstallerPriceList
                                                  .FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.InstallerId = _ValueComparison.IsUpdatedValue(_existingEntity.InstallerId, _existingEntity.InstallerId, entity.InstallerId, entity.InstallerId, "InstallerId", ref headerChangeLog, "", "HEADER");
            _existingEntity.CompanyCode = _ValueComparison.IsUpdatedValue(_existingEntity.CompanyCode, _existingEntity.CompanyCode, entity.CompanyCode, entity.CompanyCode, "CompanyCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.CategoryCode = _ValueComparison.IsUpdatedValue(_existingEntity.CategoryCode, _existingEntity.CategoryCode, entity.CategoryCode, entity.CategoryCode, "CategoryCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.Rate = _ValueComparison.IsUpdatedValue(_existingEntity.Rate, _existingEntity.Rate, entity.Rate, entity.Rate, "Rate", ref headerChangeLog, "", "HEADER");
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
            _dbContext.InstallerPriceList.Update(_existingEntity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.InstallerPriceList
                .Include(x => x.Company)
                .Include(x => x.Installer)
                .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }
    }
}
