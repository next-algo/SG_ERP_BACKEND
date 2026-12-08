using ERP.Common;

namespace ERP.Service.Services
{
    public interface ICollectorService
    {
        public Task<int> InsertOrUpdate(CollectorDVM collector);

        public Task<IEnumerable<CollectorVM>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<CollectorVM?> Insert(CollectorVM entity);
        public Task<CollectorVM?> Update(CollectorVM entity);
    }
}
