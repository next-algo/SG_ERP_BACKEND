using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IBankRepo
    {
        public Task<int> Count(QueryParameters queryParameters);
        public Task<IEnumerable<Bank>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Bank?> Insert(Bank entity);
        public Task<Bank?> Update(Bank entity);
    }
}
