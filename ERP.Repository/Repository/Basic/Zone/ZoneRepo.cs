using ERP.Common;
using ERP.Common.Helper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class ZoneRepo : IZoneRepo
    {
        private DbContext _dbContext;

        public ZoneRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Return Count According To the Query
        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Zone> _allRecord = _dbContext.Zones.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allRecord = _allRecord.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search
                ));
            }
            return await _allRecord.CountAsync();
        }

        // Return Count According To the Query
        public async Task<List<Zone>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Zone> _allRecord = _dbContext.Zones.Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.OrderBy != "null")
            {
                _allRecord = _allRecord
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allRecord = _allRecord.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search)
                );
            }

            return await _allRecord
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();
        }

        // Get Total Count Of Zone - Use to assign new ID
        public async Task<int> GetMaxIdInZone()
        {
            var code = await _dbContext.Zones.MaxAsync(x => x.Code);

            if (code != null)
            {
                return int.Parse(code);
            }

            // In Case if there is not record available
            return 0;
        }

        public async Task<Zone> GetZoneByCode(string code)
        {
            return await _dbContext.Zones.Where(x => x.Code == code).FirstOrDefaultAsync();
        }

        public async Task<Zone> GetZoneByName(string description)
        {
            return await _dbContext.Zones.Where(x => x.Description == description).FirstOrDefaultAsync();
        }

        //Active + Non Active
        public async Task<List<Zone>> GetZoneListForAdmin()
        {
            return await _dbContext.Zones
                .OrderBy(x => x.Code)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<List<Zone>> GetZoneListForUser()
        {
            return await _dbContext.UserBranches
                .Where(x => x.UserId == Common.UserSession.UserID)
                .Where(x => x.Branch.Status != (int)Common.Status.NotActive)
                .Where(x => x.Branch.Zone != null && x.Branch.Zone.Status != (int)Common.Status.NotActive)
                .Select(x => x.Branch.Zone)
                .Distinct()
                .AsNoTracking()
                .ToListAsync();

            /*return await _dbContext.Zones
                 .Where(x=>x.Status != (int)Common.Status.NotActive)
                 .OrderBy(x => x.Code)
                 .AsNoTracking()
                 .ToListAsync();*/
        }

        public async Task<Zone> InsertZone(Zone zone)
        {
            var newZoneId = await GetMaxIdInZone();
            zone.Code = (newZoneId + 1).ToString().PadLeft(2, '0');
            zone.CreationDate = _DateTime.Now();
            await _dbContext.Zones.AddAsync(zone);
            await _dbContext.SaveChangesAsync();
            return zone;
        }

        public async Task<int> UpdateZone(Zone zone)
        {
            var _zone = await GetZoneByCode(zone.Code);
            _zone.Description = zone.Description;
            _zone.Status = zone.Status;
            _zone.ModificationDate = _DateTime.Now();
            _zone.ModifiedBy = zone.ModifiedBy;
            _dbContext.Zones.Update(_zone);
            return await _dbContext.SaveChangesAsync();
        }
    }
}
