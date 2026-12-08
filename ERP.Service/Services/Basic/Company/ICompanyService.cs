using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface ICompanyService
    {
        public Task<dynamic> GetAllCompanies(QueryParameters parameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<CompanyVM> Insert(CompanyVM entity);
        public Task<CompanyVM> Update(CompanyVM entity);

        public Task<int> Count(QueryParameters parameters);
        public Task<List<Company>> GetCompanyOfType(string typeCode);
        public Task<int> InsertOrUpdate(CompanyDVM company);
    }
}
