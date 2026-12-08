using ERP.Common.ViewModel;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class AccountCodeUpdationService : IAccountCodeUpdationService
    {
        private readonly IAccountCodeUpdationRepo _accountCodeUpdationRepo;

        public AccountCodeUpdationService(IAccountCodeUpdationRepo accountCodeUpdationRepo)
        {
            _accountCodeUpdationRepo = accountCodeUpdationRepo;
        }

        public async Task<List<AccountCodeOptionVM>> SearchAccounts(string? branchCode, string? search, int limit)
        {
            return await _accountCodeUpdationRepo.SearchAccounts(branchCode, search, limit);
        }

        public async Task<AccountCodeDetailVM> GetAccountDetail(string accountCode, AccountCodeUpdationQueryVM scope)
        {
            return await _accountCodeUpdationRepo.GetAccountDetail(accountCode, scope);
        }

        public async Task<AccountCodeUpdationPreviewVM> Preview(AccountCodeUpdationQueryVM query)
        {
            return await _accountCodeUpdationRepo.Preview(query);
        }

        public async Task<AccountCodeUpdationResultVM> Execute(AccountCodeUpdationQueryVM query, string userName)
        {
            return await _accountCodeUpdationRepo.Execute(query, userName);
        }

        public async Task<int> Undo(int runId, string userName)
        {
            return await _accountCodeUpdationRepo.Undo(runId, userName);
        }

        public async Task<List<AccountCodeUpdationLogVM>> GetLogs(int limit)
        {
            return await _accountCodeUpdationRepo.GetLogs(limit);
        }
    }
}
