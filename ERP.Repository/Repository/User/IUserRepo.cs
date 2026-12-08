using ERP.Common;
using ERP.Common.ViewModel.Report;

namespace ERP.Repository.Repository
{
    public interface IUserRepo
    {
        /// <summary>
        /// It will display count of all users.
        /// </summary>
        public int GetTotalUsers();
        public User? FindUserByEmail(string email);
        public User? FindUserByUsername(string username);
        public User? FindUserById(string userId);
        public Task<int> UpdateUser(UserVM model);
        public Task<User> UpdateUserWithChangeLogs(User Entity);
        public int UpdateUserProfile(UserVM model);
        public int SetPhoneNumberConfirm(string userName, bool value);
        public Task<List<UserBranch>> FindUserBranchesByUsername(string userId);
        public Task<List<UserBranch>> FindUserBranchesForSA();
        public Task<List<UserLocation>> FindUserLocationsByUsername(string userId);
        public Task<int?> FindUserMasterEmployeeId(string userId);
        public Task<List<UserLocation>> FindUserLocationsForSA();
        public Task<List<UserLocation>> FindUserLocationsByUserCode(string userCode);
        public Task ValidateLocationDepartments(ICollection<UserLocation>? userLocations);
        public Task<int> UpdateLastStatus(string username, bool onlineStatus);
        public Task<int> Random();

        public Task<List<OldUser>> GetOldUsers(string BranchCode);

        public Task<List<dynamic>> GetOldLog(DailyDocumentEditQueryVM dailyDocumentEditQuery);
        public Task<User?> GetDetails(GetDetailsParameters queryParameters);
        public Task<bool> BulkUpdateBranchUsersWithChangeLogs(BulkUserParameter model);
        public Task<bool> BulkUpdateUserPriviligesWithChangeLogs(UserPriviligesParameter model);
        public Task<bool> BulkUpdateUserEmployeeLinkWithChangeLogs(UserEmployeeLinkParameter model);
    }
}
