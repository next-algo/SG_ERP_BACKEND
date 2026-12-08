using ERP.Common;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.Repository.Model;

namespace ERP.Repository.Repository.Complaint
{
    public interface IBasicMaintenanceRepository
    {
        public Task<IEnumerable<BasicMaintenance>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code, string type);
        public Task<string?> GetNextCode(string type);
        public Task<BasicMaintenance?> Insert(BasicMaintenance entity);
        public Task<BasicMaintenance?> Update(BasicMaintenance entity);
        public Task<List<LocationVM>> GetLocationListForUserWithUserCount();

    }
}
