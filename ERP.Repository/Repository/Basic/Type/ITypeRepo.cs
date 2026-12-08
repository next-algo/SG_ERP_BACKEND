using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ITypeRepo
    {
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<int> Count(QueryParameters queryParameters);
        public Task<int> InsertOrUpdate(Type type);

        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Type> Insert(Type type);
        public Task<Type> Update(Type type);
    }
}
