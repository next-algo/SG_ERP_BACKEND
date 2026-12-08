using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IZoneRepo
    {
        public Task<List<Zone>> GetZoneListForAdmin(); //Active + Non Active
        public Task<List<Zone>> GetZoneListForUser(); // Active
        public Task<Zone> GetZoneByCode(string code);
        public Task<Zone> GetZoneByName(string description);
        public Task<Zone> InsertZone(Zone zone);
        public Task<int> UpdateZone(Zone zone);
        public Task<int> GetMaxIdInZone(); // Get Total Count Of Zone
        public Task<List<Zone>> GetAll(QueryParameters queryParameters); // Return Count According To the Query
        public Task<int> Count(QueryParameters queryParameters); // Return Count According To the Query
    }
}
