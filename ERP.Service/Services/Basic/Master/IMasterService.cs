using ERP.Common;
using ERP.Common.ViewModel.Report;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IMasterService
    {
        public Task<List<dynamic>> GetAll(QueryParameters queryParameters);
        public Task<List<dynamic>> GetAllByAdvancedFilters(AccountCodeFilterVM queryParameters);
        public Task<bool> CheckCodeAvailability(Master Entity);
        public Task<MasterVM> Update(MasterVM Entity);
        public Task<MasterVM> Insert(MasterVM Entity);
        public Task<List<MasterVM>> GetAllData(QueryParameters queryParameters);
        public Task<int> InsertOrUpdate(MasterDVM master);
        public Task<List<ChartOfAccountVM>> GetAllChartOfAccounts(QueryParameters queryParameters);
        public Task<string> GetMaxNumber(string BranchCode, string? AccountCode, string Level);
        public Task<bool> AccountDuplicateChecker(string AccountCode);
    }
}
