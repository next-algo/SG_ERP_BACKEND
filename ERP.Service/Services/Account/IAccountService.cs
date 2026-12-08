using ERP.Common;
using ERP.Common.ViewModel.Report;
using ERP.Repository;
using Microsoft.AspNetCore.Identity;

namespace ERP.Service.Services.Account
{
    public interface IAccountService
    {
        public Task<UserVM?> Authenticate(LoginVM loginViewModel, User user, string? sessionId = null);
        public Task<UserVM> IssueLogin(User user, string? sessionId);
        public IdentityResult? UpdatePassword(string userId, ResetPasswordVM model);
        public Task<User?> FindUserById(string id);
        public bool IsUserSignIn(LoginVM userModel);
        public Task<int> UpdateLastStatus(string userName, bool onlineStatus);
        public Task<IdentityResult> CreateUser(SignupVM model, string Login_Username);
        public User FindUserByUsername(string username);
        public User FindUserByEmail(string email);
        public string ForgotPasswordToken(User user);
        public string EmailConfirmationToken(string email);
        public IdentityResult? ConfirmEmail(string Email, string Token);
        public IdentityResult? ForgetPassword(VerificationVM model);
        public UserVM FindUserByUsernameVM(string username);
        public List<UserVM> GetUserList();
        public List<dynamic> GetUserListByBranchCode(string BranchCode);
        public dynamic GetUserById(string UserId);
        public Task<bool> UpdateUser(UserVM model);
        public Task<UserVM> UpdateUserWithChangeLogs(UserVM model);
        public bool UpdateUserProfile(UserVM model);
        public IdentityResult? ResetPassword(ResetPasswordVM model);
        public string GenerateToken(string userName);
        public UserVM VerifyToken(string userName, string token, User user, string? sessionId = null);
        public int PhoneNumberConfirm(string UserName, bool value);
        public User FindUserByUsernameR(string username);

        public bool VerifyOTP(string userName, string token);

        //public Task<string> CheckBranchAuthorization(string BranchCode);


        public Task<int> Random();

        public Task<List<OldUser>> GetOldUsers(string BranchCode);
        public Task<List<dynamic>> GetOldLog(DailyDocumentEditQueryVM dailyDocumentEditQuery);
        public Task<UserVM?> GetDetails(GetDetailsParameters queryParameters);
        public Task<List<Common.ViewModel.BasicMaintenance.LocationVM>> GetLocationsByUserCode(string userCode);
        public Task<List<UserBasicInfoVM>> GetList();
        public Task<bool> BulkUpdateBranchUsersWithChangeLogs(BulkUserParameter model);
        public Task<bool> BulkUpdateUserPriviligesWithChangeLogs(UserPriviligesParameter model);
        public Task<bool> BulkUpdateUserEmployeeLinkWithChangeLogs(UserEmployeeLinkParameter model);
    }
}
