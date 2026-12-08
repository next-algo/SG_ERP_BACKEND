using ERP.Common;

namespace ERP.Service.Services
{
    public interface IRegionalManagerService
    {
        public Task<int> InsertOrUpdate(RegionalManagerDVM regionalManager);

        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<RegionalManagerVM> Insert(RegionalManagerVM entity);
        public Task<RegionalManagerVM> Update(RegionalManagerVM entity);
        public Task<dynamic> GetAll(QueryParameters parameters);
    }
}
