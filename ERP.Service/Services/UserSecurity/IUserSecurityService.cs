using ERP.Common;
using ERP.Repository;

namespace ERP.Service
{
    /// <summary>Outcome of the per-request session check.</summary>
    public class SessionCheckResultVM
    {
        public bool Allowed { get; set; }
        /// <summary>SESSION_ENDED · DEVICE_MISMATCH.</summary>
        public string? Code { get; set; }
        public string? Message { get; set; }
    }

    public interface IUserSecurityService
    {
        //Sign-in and requests
        public Task<LoginGateResultVM> BeginLogin(User user, SecurityClientVM client, string sessionId);
        public Task<DeviceApprovalPollResultVM> PollApproval(DeviceApprovalPollVM poll);
        public Task<SessionCheckResultVM> CheckRequest(string sessionId, string? deviceKey, string? ip);
        public Task EndOwnSession(string sessionId);
        /// <summary>Drops cached state so a session ended by the server is refused on the very next request.</summary>
        public void ForgetSessions(IEnumerable<EndedSessionVM> sessions);
        public string NewSessionId();

        //User Security Center
        public Task<SecurityOverviewVM> GetOverview();
        public Task<SecurityUserListVM> GetUsers(SecurityUserQueryVM query);
        public Task<SecurityUserDetailVM?> GetUserDetail(string userId);
        public Task<SecurityDeviceListVM> GetDevices(SecurityDeviceQueryVM query);
        public Task<List<SecuritySessionVM>> GetLiveSessions(SecuritySessionQueryVM query);
        public Task<SecurityAlertListVM> GetAlerts(SecurityAlertQueryVM query);
        public Task<int> ReviewAlerts(ReviewAlertsVM model, string admin);
        public Task<ApprovalLookupResultVM> FindApprovalRequest(ApprovalLookupVM model, string admin);
        public Task<SecurityActionResultVM> DecideApproval(ApprovalDecisionVM model, string admin);
        public Task<SecurityActionResultVM> SetUserSwitches(UserSecuritySwitchVM model, string admin);
        public Task<SecurityActionResultVM> DeviceAction(DeviceActionVM model, string admin);
        public Task<SecurityActionResultVM> EndSessions(EndSessionsVM model, string admin);
        public Task<SecuritySettingsVM> GetSettings();
        public Task SaveSettings(SecuritySettingsVM model, string admin);
    }
}
