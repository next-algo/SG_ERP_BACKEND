using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IBranchService
    {

        public Task<List<BranchVM>> GetBranchListForAdmin();
        public Task<List<BranchVM>> GetBranchListForUser();
        public Task<BranchVM> GetBranchByCode(string code);
        public Task<List<Branch>> GetBranchesByZoneCode(string code);
        public Task<Branch> GetBranchByName(string name);
        public Task<Branch> InsertNewBranch(Branch branch);
        public Task<int> UpdateBranch(Branch branch);
        public Task<List<BranchVM>> GetAll(QueryParameters queryParameters);
        //public Task<dynamic> RandomOperations(DateTime From, DateTime To, string SaleType, string Branch, string Search);
        public Task<int> Count(QueryParameters queryParameters);

        public Task<List<BranchVM>> GetBranchListForUserWithUserCount();
        public Task<List<dynamic>> UserDetailsWithBranch(string BranchCode);
    }
}
