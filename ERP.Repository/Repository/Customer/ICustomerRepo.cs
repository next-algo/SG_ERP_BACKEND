using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface ICustomerRepo
    {
        public Task<int> InsertOrUpdate(Customer customer);

        public Task<IEnumerable<Customer>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code, string branchCode);
        public Task<string?> GetNextCode(string branchCode);
        public Task<Customer?> Insert(Customer entity);
        public Task<Customer?> Update(Customer entity);
        public Task<List<Dictionary<string, int>>> GetCustomerCounts(string? BranchCode);
    }
}
