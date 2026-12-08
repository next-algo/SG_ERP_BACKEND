namespace ERP.Common
{
    // ─────────────────────────────────────────────────────────────────────────────
    // Sign-in gate (AccountController.Authenticate → UserSecurityService.BeginLogin)
    // ─────────────────────────────────────────────────────────────────────────────

    /// <summary>The device a sign-in or request comes from.</summary>
    public class SecurityClientVM
    {
        /// <summary>The browser's own random key (X-Device-Key header); null from an old frontend.</summary>
        public string? DeviceKey { get; set; }
        public string? UserAgent { get; set; }
        public string? IP { get; set; }
    }

    public enum LoginGateOutcome
    {
        Allow,
        ApprovalRequired,
        Deny,
    }

    /// <summary>A session closed by something the server did - the hub tells its browser at once.</summary>
    public class EndedSessionVM
    {
        public string SessionId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Reason { get; set; } = string.Empty;
        /// <summary>English sentence shown on that browser.</summary>
        public string Message { get; set; } = string.Empty;
    }

    public class LoginGateResultVM
    {
        public LoginGateOutcome Outcome { get; set; }
        /// <summary>Allow: the session the token carries.</summary>
        public string? SessionId { get; set; }
        /// <summary>Deny: why, in plain English.</summary>
        public string? Message { get; set; }
        /// <summary>ApprovalRequired: what the waiting screen needs.</summary>
        public DeviceApprovalPendingVM? Approval { get; set; }
        public List<EndedSessionVM> EndedSessions { get; set; } = new();
    }

    /// <summary>Sent to the waiting screen. Code and ticket are shown once and only stored as hashes.</summary>
    public class DeviceApprovalPendingVM
    {
        public int RequestId { get; set; }
        /// <summary>"482913" — the user reads it to the admin.</summary>
        public string Code { get; set; } = string.Empty;
        /// <summary>Secret the waiting screen polls with; whoever lacks it cannot finish the sign-in.</summary>
        public string Ticket { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        /// <summary>Suggested from the browser; the user can change them on the waiting screen.</summary>
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public bool IsMobile { get; set; }
    }

    /// <summary>Waiting screen poll (anonymous). Name and type are what the user has typed so far.</summary>
    public class DeviceApprovalPollVM
    {
        public int RequestId { get; set; }
        public string? Ticket { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
    }

    /// <summary>P waiting · A approved (now signed in) · R rejected · E expired / ended.</summary>
    public class DeviceApprovalPollResultVM
    {
        public string Status { get; set; } = string.Empty;
        public string? Message { get; set; }
        /// <summary>A: the user to issue a token for, and the session it carries.</summary>
        public string? UserId { get; set; }
        public string? SessionId { get; set; }
        public List<EndedSessionVM> EndedSessions { get; set; } = new();
    }

    /// <summary>What the per-request check needs to know about a session (cached briefly).</summary>
    public class SessionStateVM
    {
        public bool Exists { get; set; }
        public bool Active { get; set; }
        public string? EndReason { get; set; }
        /// <summary>Null when the session was started without a device key (old frontend).</summary>
        public string? DeviceKeyHash { get; set; }
    }

    // ─────────────────────────────────────────────────────────────────────────────
    // User Security Center screens (admin)
    // ─────────────────────────────────────────────────────────────────────────────

    public class SecurityOverviewVM
    {
        public int OnlineNow { get; set; }
        public int PendingApprovals { get; set; }
        public int OpenAlerts { get; set; }
        public int DeviceLockUsers { get; set; }
        public int SingleSessionOffUsers { get; set; }
        public int BlockedDevices { get; set; }
        public int ActiveUsers { get; set; }
        public bool Paused { get; set; }
        public List<SecurityAlertVM> RecentAlerts { get; set; } = new();
        public List<SecurityPendingRequestVM> PendingRequests { get; set; } = new();

        //Navigation counts and the posture card
        public int OnlineSessions { get; set; }
        public int DeviceCount { get; set; }
        public int SingleSessionOnUsers { get; set; }

        /// <summary>Sign-ins today (local day) per hour 0-23, and the total.</summary>
        public int[] SignInsTodayByHour { get; set; } = new int[24];
        public int SignInsToday { get; set; }

        /// <summary>Newest sign-ins, waiting devices and alerts, merged newest first.</summary>
        public List<SecurityActivityVM> Activity { get; set; } = new();
    }

    /// <summary>One line of the Overview's live activity.</summary>
    public class SecurityActivityVM
    {
        public DateTime At { get; set; }
        /// <summary>SIGN_IN · WAITING · or a UserSecurity.ALERT_* type.</summary>
        public string Kind { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? IP { get; set; }
        /// <summary>Alert details, when the line is an alert.</summary>
        public string? Details { get; set; }
    }

    /// <summary>A pending request as listed (no code — the admin must type it to open one).</summary>
    public class SecurityPendingRequestVM
    {
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? IP { get; set; }
        public DateTime AskedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
    }

    public class SecurityUserQueryVM
    {
        public string? Search { get; set; }
        public string? BranchCode { get; set; }
        public string? RoleName { get; set; }
        /// <summary>ALL · ONLINE · LOCK_ON · SINGLE_OFF · PENDING · ALERTS.</summary>
        public string? Filter { get; set; }
    }

    public class SecurityUserRowVM
    {
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? RoleName { get; set; }
        public bool IsSuperAdmin { get; set; }
        public string? Branches { get; set; }
        public int BranchCount { get; set; }
        public bool SingleSession { get; set; }
        public bool DeviceLock { get; set; }
        public bool Online { get; set; }
        public int ApprovedDevices { get; set; }
        public int PendingDevices { get; set; }
        public int BlockedDevices { get; set; }
        public int TotalDevices { get; set; }
        public int OpenAlerts { get; set; }
        public int PendingRequests { get; set; }
        public DateTime? LastSignIn { get; set; }
    }

    public class SecurityUserListVM
    {
        public List<SecurityUserRowVM> Rows { get; set; } = new();
        public int AllCount { get; set; }
        public int OnlineCount { get; set; }
        public int LockOnCount { get; set; }
        public int SingleOffCount { get; set; }
        public int PendingCount { get; set; }
        public int AlertsCount { get; set; }
    }

    /// <summary>One device row (per user), with the other users seen on the same browser.</summary>
    public class SecurityDeviceVM
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        /// <summary>First 12 characters of the key hash — groups one browser across users.</summary>
        public string DeviceGroup { get; set; } = string.Empty;
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? Browser { get; set; }
        public string? OS { get; set; }
        public string? Model { get; set; }
        public string? FirstIP { get; set; }
        public string? LastIP { get; set; }
        public DateTime FirstSeen { get; set; }
        public DateTime? LastSeen { get; set; }
        public string ApprovalStatus { get; set; } = string.Empty;
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public bool Online { get; set; }
        public List<string> AlsoUsedBy { get; set; } = new();
    }

    public class SecurityUserDetailVM
    {
        public SecurityUserRowVM User { get; set; } = new();
        public List<SecurityDeviceVM> Devices { get; set; } = new();
        public List<SecuritySessionVM> Sessions { get; set; } = new();
        public List<SecurityAlertVM> Alerts { get; set; } = new();
        /// <summary>Sign-ins per hour of day (0-23), last 14 days.</summary>
        public int[] SignInsByHour { get; set; } = new int[24];
    }

    public class SecurityDeviceQueryVM
    {
        public string? Search { get; set; }
        /// <summary>ALL · APPROVED · NOT_APPROVED · BLOCKED · MOBILE · LAPTOP · PC · SHARED.</summary>
        public string? Filter { get; set; }
    }

    /// <summary>One browser, with every user who signed in on it.</summary>
    public class SecurityDeviceGroupVM
    {
        public string DeviceGroup { get; set; } = string.Empty;
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? Browser { get; set; }
        public string? OS { get; set; }
        public string? Model { get; set; }
        public string? LastIP { get; set; }
        public DateTime? LastSeen { get; set; }
        public bool Online { get; set; }
        public int UserCount { get; set; }
        public List<SecurityDeviceVM> Users { get; set; } = new();
    }

    public class SecurityDeviceListVM
    {
        public List<SecurityDeviceGroupVM> Rows { get; set; } = new();
        public int AllCount { get; set; }
        public int ApprovedCount { get; set; }
        public int NotApprovedCount { get; set; }
        public int BlockedCount { get; set; }
        public int MobileCount { get; set; }
        public int LaptopCount { get; set; }
        public int PcCount { get; set; }
        public int SharedCount { get; set; }
    }

    public class SecuritySessionVM
    {
        public string SessionId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public int? DeviceId { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? Browser { get; set; }
        public string? OS { get; set; }
        public string? IP { get; set; }
        /// <summary>Same IP as the user's branch devices right now (null = nothing to compare with).</summary>
        public bool? BranchNetwork { get; set; }
        public DateTime StartedAt { get; set; }
        public DateTime LastSeen { get; set; }
        public DateTime? EndedAt { get; set; }
        public string? EndReason { get; set; }
        public string? EndedBy { get; set; }
        public bool Online { get; set; }
    }

    public class SecuritySessionQueryVM
    {
        public string? Search { get; set; }
        /// <summary>ALL · MOBILE · DESKTOP · UNCOMMON_IP.</summary>
        public string? Filter { get; set; }
    }

    public class SecurityAlertQueryVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        /// <summary>OPEN · REVIEWED · ALL.</summary>
        public string? Status { get; set; }
        /// <summary>UserSecurity.ALERT_* or ALL.</summary>
        public string? AlertType { get; set; }
        public string? Search { get; set; }
    }

    public class SecurityAlertVM
    {
        public int Id { get; set; }
        public string AlertType { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public int? DeviceId { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? IP { get; set; }
        public string? Details { get; set; }
        public DateTime RaisedAt { get; set; }
        public string ReviewStatus { get; set; } = string.Empty;
        public string? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }

    public class SecurityAlertListVM
    {
        public List<SecurityAlertVM> Rows { get; set; } = new();
        public int OpenCount { get; set; }
        public Dictionary<string, int> CountByType { get; set; } = new();
    }

    /// <summary>Admin types the code the user read out.</summary>
    public class ApprovalLookupVM
    {
        public string? UserId { get; set; }
        public string? Code { get; set; }
    }

    public class ApprovalLookupResultVM
    {
        public int RequestId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
        public string? Browser { get; set; }
        public string? OS { get; set; }
        public string? Model { get; set; }
        public string? IP { get; set; }
        public bool? BranchNetwork { get; set; }
        public DateTime AskedAt { get; set; }
        public DateTime ExpiresAt { get; set; }
        /// <summary>The user's devices that are already approved.</summary>
        public List<SecurityDeviceVM> ApprovedDevices { get; set; } = new();
        /// <summary>Other requests for this user waiting right now — a sign someone else has the password.</summary>
        public int OtherPendingRequests { get; set; }
    }

    public class ApprovalDecisionVM
    {
        public int RequestId { get; set; }
        /// <summary>The same code again — the decision only applies to the request it opens.</summary>
        public string? Code { get; set; }
        public bool Approve { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
    }

    /// <summary>Bulk switch: null = leave as is.</summary>
    public class UserSecuritySwitchVM
    {
        public List<string> UserIds { get; set; } = new();
        public bool? SingleSession { get; set; }
        public bool? DeviceLock { get; set; }
    }

    /// <summary>RENAME · BLOCK · UNBLOCK · REMOVE · LOGOUT.</summary>
    public class DeviceActionVM
    {
        public int DeviceId { get; set; }
        public string? Action { get; set; }
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }
    }

    public class EndSessionsVM
    {
        public string? SessionId { get; set; }
        public string? UserId { get; set; }
    }

    public class ReviewAlertsVM
    {
        public List<int> AlertIds { get; set; } = new();
    }

    public class SecuritySettingsVM
    {
        /// <summary>Emergency switch: Single Session and Device Lock stop applying for everyone (tracking goes on).</summary>
        public bool PauseAll { get; set; }
        public int MaxDevices { get; set; } = UserSecurity.DEFAULT_MAX_DEVICES;
    }

    /// <summary>The result of an admin action: sessions to close in the browsers right now.</summary>
    public class SecurityActionResultVM
    {
        public string Message { get; set; } = string.Empty;
        public List<EndedSessionVM> EndedSessions { get; set; } = new();
    }
}
