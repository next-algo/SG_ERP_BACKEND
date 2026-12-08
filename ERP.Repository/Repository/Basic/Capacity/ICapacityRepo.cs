using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ICapacityRepo
    {
        // public IQueryable<Capacity> GetAll(QueryParameters queryParameters);
        public IQueryable<Capacity> GetCapacities(string code);
        public Task<int> Count(QueryParameters queryParameters);
        public Task<int> InsertOrUpdate(Capacity capacity);


        public Task<IEnumerable<Capacity>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Capacity?> Insert(Capacity entity);
        public Task<Capacity?> Update(Capacity entity);
    }
}
