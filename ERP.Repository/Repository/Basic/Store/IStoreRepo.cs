using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IStoreRepo
    {
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<int> Count(QueryParameters queryParameters);
        public Task<Store?> Insert(Store store);
        public Task<Store?> Update(Store Entity);
        public Task<int> InsertOrUpdate(Store store);
    }
}
