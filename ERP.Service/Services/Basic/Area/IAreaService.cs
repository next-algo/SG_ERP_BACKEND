using ERP.Common;

namespace ERP.Service.Services
{
    public interface IAreaService
    {
        public Task<int> InsertOrUpdate(AreaDVM area);

        public Task<IEnumerable<AreaVM>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<AreaVM?> Insert(AreaVM entity);
        public Task<AreaVM?> Update(AreaVM entity);
    }
}
