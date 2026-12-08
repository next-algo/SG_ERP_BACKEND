using ERP.Common;
using ERP.Common.ViewModel.Report;

namespace ERP.Repository.Repository
{
    public interface IMasterRepo
    {
        public Task CheckChartOfAccountExist(IEnumerable<string?>? ChartOfAccount, string BranchCode);
        public Task<IQueryable<Master>> Get();
        public Task<List<dynamic>> GetAll(QueryParameters queryParameters);
        public Task<List<dynamic>> GetAllByAdvancedFilters(AccountCodeFilterVM queryParameters);
        public Task<bool> CheckCodeAvailability(Master Entity);
        public Task<Master> Update(Master Entity);
        public Task<Master> Insert(Master Entity);
        public Task<List<Master>> GetAllData(QueryParameters queryParameters);
        public Task<int> InsertOrUpdate(Master master);
        public Task<List<ChartOfAccountVM>> GetAllChartOfAccounts(QueryParameters queryParameters);
        public Task<string> GetMaxNumber(string BranchCode, string? AccountCode, string Level);
        public Task<bool> AccountDuplicateChecker(string AccountCode);
    }
}
