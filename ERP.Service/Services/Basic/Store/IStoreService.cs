using ERP.Common;

namespace ERP.Service.Services
{
    public interface IStoreService
    {
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<dynamic> GetList(QueryParameters parameters);
        public Task<int> GetCount(QueryParameters parameters);
        public Task<StoreVM?> Insert(StoreVM entity);
        public Task<StoreVM?> Update(StoreVM entity);
        public Task<int> InsertOrUpdate(StoreDVM store);
    }
}
