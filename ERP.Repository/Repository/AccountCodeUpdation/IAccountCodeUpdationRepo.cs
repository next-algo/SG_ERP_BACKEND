using ERP.Common.ViewModel;

namespace ERP.Repository.Repository
{
    public interface IAccountCodeUpdationRepo
    {
        public Task<List<AccountCodeOptionVM>> SearchAccounts(string? branchCode, string? search, int limit);
        public Task<AccountCodeDetailVM> GetAccountDetail(string accountCode, AccountCodeUpdationQueryVM scope);
        public Task<AccountCodeUpdationPreviewVM> Preview(AccountCodeUpdationQueryVM query);
        public Task<AccountCodeUpdationResultVM> Execute(AccountCodeUpdationQueryVM query, string userName);
        public Task<int> Undo(int runId, string userName);
        public Task<List<AccountCodeUpdationLogVM>> GetLogs(int limit);
    }
}
