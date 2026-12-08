using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IZoneService
    {
        public Task<List<Zone>> GetZoneListForAdmin(); //Active + Non Active
        public Task<List<Zone>> GetZoneListForUser(); // Active
        public Task<Zone> GetZoneByCode(string code);
        public Task<Zone> GetZoneByName(string description);
        public Task<Zone> InsertZone(Zone zone);
        public Task<int> UpdateZone(Zone zone);
        public Task<int> GetTotalZone(); // Get Total Count Of Zone
        public Task<List<Zone>> GetAll(QueryParameters queryParameters); // Return Count According To the Query
        public Task<int> Count(QueryParameters queryParameters); // Return Count According To the Query
    }
}
