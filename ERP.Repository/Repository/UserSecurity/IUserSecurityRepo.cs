using ERP.Common;
using ERP.Common.Helper;

namespace ERP.Repository.Repository
{
    /// <summary>Everything the sign-in gate needs about one attempt. Code and ticket come in already made (and hashed) by the service.</summary>
    public class LoginGateInput
    {
        public string UserId { get; set; } = string.Empty;
        public bool IsSuperAdmin { get; set; }
        public bool SingleSession { get; set; }
        public bool DeviceLock { get; set; }
        public bool Paused { get; set; }
        public int MaxDevices { get; set; }
        public string? DeviceKeyHash { get; set; }
        public UserAgentInfo Agent { get; set; } = UserAgentInfo.Parse(null);
        public string? IP { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public string CodeHash { get; set; } = string.Empty;
        public string Ticket { get; set; } = string.Empty;
        public string TicketHash { get; set; } = string.Empty;
    }

    public interface IUserSecurityRepo
    {
        //Sign-in and requests
        public Task<User?> GetUserWithRole(string userId);
        public Task<LoginGateResultVM> BeginLogin(LoginGateInput input);
        public Task<DeviceApprovalPollResultVM> PollApproval(DeviceApprovalPollVM poll, string ticketHash, string newSessionId, bool paused);
        public Task<SessionStateVM> GetSessionState(string sessionId);
        public Task TouchSession(string sessionId, string? ip);
        public Task EndOwnSession(string sessionId);

        //User Security Center
        public Task<SecurityOverviewVM> GetOverview();
        public Task<SecurityUserListVM> GetUsers(SecurityUserQueryVM query);
        public Task<SecurityUserDetailVM?> GetUserDetail(string userId);
        public Task<SecurityDeviceListVM> GetDevices(SecurityDeviceQueryVM query);
        public Task<List<SecuritySessionVM>> GetLiveSessions(SecuritySessionQueryVM query);
        public Task<SecurityAlertListVM> GetAlerts(SecurityAlertQueryVM query);
        public Task<int> ReviewAlerts(List<int> alertIds, string admin);

        public Task<ApprovalLookupResultVM?> FindApprovalRequest(string userId, string codeHash);
        public Task<SecurityActionResultVM> DecideApproval(ApprovalDecisionVM decision, string codeHash, string admin);
        public Task<SecurityActionResultVM> SetUserSwitches(UserSecuritySwitchVM model, string admin);
        public Task<SecurityActionResultVM> DeviceAction(DeviceActionVM model, string admin);
        public Task<SecurityActionResultVM> EndSessions(EndSessionsVM model, string admin);
    }
}
