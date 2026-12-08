using ERP.Common;

namespace ERP.Service.Services
{
    public interface ICustomerService
    {
        public Task<int> InsertOrUpdate(CustomerDVM customer);

        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code, string branchCode);
        public Task<string?> GetNextCode(string branchCode);
        public Task<CustomerVM> Insert(CustomerVM entity);
        public Task<CustomerVM> Update(CustomerVM entity);
        public Task<List<Dictionary<string, int>>> GetCustomerCounts(string? BranchCode);
    }
}
