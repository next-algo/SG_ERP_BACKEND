using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class ZoneService : IZoneService
    {
        private readonly IZoneRepo _zoneRepository;

        public ZoneService(IZoneRepo zoneRepository)
        {
            _zoneRepository = zoneRepository;
        }
        public Task<int> Count(QueryParameters queryParameters)
        {
            return _zoneRepository.Count(queryParameters);
        }

        public Task<List<Zone>> GetAll(QueryParameters queryParameters)
        {
            return _zoneRepository.GetAll(queryParameters);
        }

        public Task<int> GetTotalZone()
        {
            return _zoneRepository.GetMaxIdInZone();
        }

        public Task<Zone> GetZoneByCode(string code)
        {
            return _zoneRepository.GetZoneByCode(code);
        }

        public Task<Zone> GetZoneByName(string description)
        {
            return _zoneRepository.GetZoneByName(description);
        }

        public Task<List<Zone>> GetZoneListForAdmin()
        {
            return _zoneRepository.GetZoneListForAdmin();
        }

        public Task<List<Zone>> GetZoneListForUser()
        {
            return _zoneRepository.GetZoneListForUser();
        }

        public Task<Zone> InsertZone(Zone zone)
        {
            return _zoneRepository.InsertZone(zone);
        }

        public Task<int> UpdateZone(Zone zone)
        {
            return _zoneRepository.UpdateZone(zone);
        }
    }
}
