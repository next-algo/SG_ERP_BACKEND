using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;
using ERP.Service.Services.UniqueCode;

namespace ERP.Service.Services
{
    public class BranchService : IBranchService
    {
        private readonly IUniqueCodeService _uniqueCodeService;
        private readonly IBranchRepo _branchRepository;
        private readonly IMapper _mapper;

        public BranchService(IUniqueCodeService uniqueCodeService, IBranchRepo branchRepository, IMapper mapper)
        {
            _uniqueCodeService = uniqueCodeService;
            _branchRepository = branchRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// Get Branch By Id
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Branch</returns>
        public async Task<BranchVM> GetBranchByCode(string code)
        {
            return _mapper.Map<BranchVM>(await _branchRepository.GetBranchByCode(code));
        }

        /// <summary>
        /// Get Branch By Name
        /// </summary>
        /// <param name="name"></param>
        /// <returns>Branch</returns>
        public async Task<Branch> GetBranchByName(string name)
        {
            return await _branchRepository.GetBranchByName(name);
        }

        public async Task<List<Branch>> GetBranchesByZoneCode(string code)
        {
            return await _branchRepository.GetBranchesByZoneCode(code);
        }

        /// <summary>
        /// Get Branch List For Admin
        /// </summary>
        /// <returns>List<Branch></returns>
        public async Task<List<BranchVM>> GetBranchListForAdmin()
        {
            return await _branchRepository.GetBranchListForAdmin();
        }

        /// <summary>
        /// Get Branch List For User
        /// </summary>
        /// <returns>List<Branch></returns>
        public async Task<List<BranchVM>> GetBranchListForUser()
        {
            return await _branchRepository.GetBranchListForUser();
        }

        /// <summary>
        /// Get Branch List For User With User Count
        /// </summary>
        /// <returns>List<Branch></returns>

        public async Task<List<BranchVM>> GetBranchListForUserWithUserCount()
        {
            return await _branchRepository.GetBranchListForUserWithUserCount();
        }

        public async Task<List<BranchVM>> GetAll(QueryParameters queryParameters)
        {
            return await _branchRepository.GetAll(queryParameters);
        }
        public async Task<List<dynamic>> UserDetailsWithBranch(string BranchCode)
        {
            return await _branchRepository.UserDetailsWithBranch(BranchCode);
        }

        /// <summary>
        /// Insert New Branch
        /// </summary>
        /// <param name="branch"></param>
        /// <returns>Branch</returns>
        public async Task<Branch> InsertNewBranch(Branch branch)
        {
            return await _branchRepository.InsertNewBranch(branch);
        }


        /// <summary>
        /// Update Branch
        /// </summary>
        /// <param name="branch"></param>
        public async Task<int> UpdateBranch(Branch branch)
        {
            return await _branchRepository.UpdateBranch(branch);
        }


        public async Task<int> Count(QueryParameters queryParameters)
        {
            return await _branchRepository.Count(queryParameters);
        }

        //public async Task<dynamic> RandomOperations(DateTime From, DateTime To, string SaleType, string Branch, string Search)
        //{
        //    return await _branchRepository.RandomOperations(From, To, SaleType, Branch, Search);

        //}

    }
}
