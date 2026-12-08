using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ICompanyRepo
    {
        public Task<IEnumerable<Company>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Company?> Insert(Company entity);
        public Task<Company?> Update(Company entity);

        public Task<int> Count(QueryParameters queryParameters);
        public IQueryable<Company> GetCompanyOfType(string typeCode);
        public Task<int> InsertOrUpdate(Company company);
    }
}
