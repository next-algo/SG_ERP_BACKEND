using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface ICollectorRepo
    {
        public Task<int> InsertOrUpdate(Collector collector);
        public Task<IEnumerable<Collector>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Collector?> Insert(Collector entity);
        public Task<Collector?> Update(Collector entity);
    }
}
