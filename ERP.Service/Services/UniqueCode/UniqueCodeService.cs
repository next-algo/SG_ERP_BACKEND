using ERP.Repository.Repository;

namespace ERP.Service.Services.UniqueCode
{
    public class UniqueCodeService : IUniqueCodeService
    {
        private readonly IUserRepo _userRepository;
        private readonly IBranchRepo _branchRepository;

        public UniqueCodeService(IUserRepo userRepository, IBranchRepo branchRepository)
        {
            _userRepository = userRepository;
            _branchRepository = branchRepository;
        }
        /// <summary>
        /// Will Generate Unique Branch Code
        /// </summary>
        /// <returns>Unique Branch Code</returns>
        public async Task<string> GetNewBranchCode()
        {
            int result = await _branchRepository.GetMaxIdInBranch();
            return result.ToString("D3");
        }

        /// <summary>
        /// Will Generate Unique User Code
        /// </summary>
        /// <returns>Unique User Code</returns>
        public string GetNewUserCode()
        {
            int result = _userRepository.GetTotalUsers() + 1;
            return result.ToString("D4");
        }
    }
}
