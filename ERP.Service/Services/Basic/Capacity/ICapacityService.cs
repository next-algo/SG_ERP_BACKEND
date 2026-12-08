using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface ICapacityService
    {
        public Task<dynamic> GetList(QueryParameters parameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<CapacityVM> Insert(CapacityVM entity);
        public Task<CapacityVM> Update(CapacityVM entity);

        public Task<List<Capacity>> GetCapacitiesOfCategory(string code);
        public Task<int> Count(QueryParameters parameters);
        public Task<int> InsertOrUpdate(CapacityDVM capacity);
    }
}
