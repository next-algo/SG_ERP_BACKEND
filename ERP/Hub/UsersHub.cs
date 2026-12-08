using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Service;
using ERP.Service.Services.Account;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;


namespace ERP
{
    /// <summary>
    /// SignalR Hub
    /// </summary>
    public class UsersHub : Hub
    {
        /// <summary>
        /// Admin / Super Admin connections. The live API log (APIFaultLog_UI) is sent only here —
        /// it carries request bodies (rates, customers…), so other users must not receive it.
        /// </summary>
        public const string API_LOG_VIEWERS = "API_LOG_VIEWERS";

        /// <summary>Context.Items key holding the caller's validated session.</summary>
        private const string SESSION_ITEM = "SESSION";

        /// <summary>Every connection of one sign-in (its tabs) — SessionEnded is sent here when the server closes it.</summary>
        public static string SessionGroup(string sessionId) => "SID:" + sessionId;

        private readonly IAccountService _accountService;
        private readonly ILogService _logService;
        private readonly AppSettings _appSettings;

        /// <summary>
        /// Hub Constructor
        /// </summary>
        /// <param name="accountService"></param>
        /// <param name="logService"></param>
        /// <param name="appSettings"></param>
        public UsersHub(IAccountService accountService, ILogService logService, IOptions<AppSettings> appSettings)
        {
            _accountService = accountService;
            _logService = logService;
            _appSettings = appSettings.Value;
        }

        private readonly Dictionary<string, bool> _userStatuses = new Dictionary<string, bool>();

        /// <summary>
        /// When User Connected with SignalR
        /// </summary>
        /// <returns></returns>
        public override async Task OnConnectedAsync()
        {
            // Only a genuine, unexpired token of ours may connect (signature checked, not just read).
            var token = Context.GetHttpContext()?.Request.Query["nego"].ToString();
            var session = ValidateToken(token);
            if (session == null)
            {
                Context.Abort();
                return;
            }
            Context.Items[SESSION_ITEM] = session;
            var userId = session.UserId;

            // User Security Center: lets the server close this sign-in's tabs at once.
            var sessionId = new JwtSecurityTokenHandler().ReadJwtToken(token).Claims
                .FirstOrDefault(c => c.Type == UserSecurity.SESSION_CLAIM)?.Value;
            if (!string.IsNullOrEmpty(sessionId))
                await Groups.AddToGroupAsync(Context.ConnectionId, SessionGroup(sessionId));

            // Join a group named after this user's own Id — lets any server-side
            // code target Clients.Group(userId) (e.g. the Notification center)
            // without a custom IUserIdProvider. SignalR removes the connection
            // from the group automatically on disconnect.
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);

            if (IsAdmin(session))
                await Groups.AddToGroupAsync(Context.ConnectionId, API_LOG_VIEWERS);

            // Set the user status to true (online)
            _userStatuses[userId] = true;

            // Notify all connected clients of the updated user status
            await Clients.All.SendAsync("UserStatusUpdated", userId, true, _DateTime.Now().ToString("yyyy-MM-ddTHH:mm:ss.ffffff"));

            await _accountService.UpdateLastStatus(userId, Common.UserActiveStatus.Online);

            await _logService.Insert_UserActivityLog(new Repository.Model.Domain.UserActivityLog
            {
                Username = session.UserName,
                Description = "CONNECTED TO SERVER...",
                Priority = Priority.Low
            });

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception exception)
        {
            // A connection refused in OnConnectedAsync has no session — nothing to undo.
            var session = CurrentSession;
            if (session == null)
            {
                await base.OnDisconnectedAsync(exception);
                return;
            }
            var userId = session.UserId;

            // Set the user status to false (offline)
            _userStatuses[userId] = false;

            // Notify all connected clients of the updated user status
            await Clients.All.SendAsync("UserStatusUpdated", userId, false, _DateTime.Now().ToString("yyyy-MM-ddTHH:mm:ss.ffffff"));

            await _accountService.UpdateLastStatus(userId, Common.UserActiveStatus.Offline);

            await _logService.Insert_UserActivityLog(new Repository.Model.Domain.UserActivityLog
            {
                Username = session.UserName,
                Description = "DISCONNECTED FROM SERVER...",
                Priority = Priority.Low
            });

            await base.OnDisconnectedAsync(exception);
        }

        /// <summary>
        /// Logout Call From Client. The caller's role comes from the validated connection, not from
        /// the token argument (kept only so the existing frontend call still matches).
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="token"></param>
        [HubMethodName("LogoutCall")]
        public async Task LogoutCall(string userId, string token)
        {
            var caller = CurrentSession;
            if (caller == null || !IsAdmin(caller))
                throw new HubException("Access Denied!");

            await Clients.AllExcept(Context.ConnectionId).SendAsync("LogoutNow", userId);

            var _userDetail = await _accountService.FindUserById(userId);

            await _logService.Insert_UserActivityLog(new Repository.Model.Domain.UserActivityLog
            {
                Username = caller.UserName.ToUpper(),
                Description = $"LOGOUT THE USER - {_userDetail.UserName.ToUpper()} !",
                Priority = Priority.Medium
            });

            await _logService.Insert_UserActivityLog(new Repository.Model.Domain.UserActivityLog
            {
                Username = _userDetail.UserName.ToUpper(),
                Description = $"LOGOUT BY ADMIN - {caller.UserName.ToUpper()} !",
                Priority = Priority.Medium
            });
        }

        /// <summary>
        /// User Activity Log. Written under the connection's own user — a client cannot log as someone else.
        /// </summary>
        [HubMethodName("UserActivityLog")]
        public async Task UserActivityLog(UserActivityLog userActivityLog)
        {
            var caller = CurrentSession;
            if (caller == null || userActivityLog == null)
                return;

            userActivityLog.Id = 0;
            userActivityLog.CreationDate = DateTime.UtcNow;
            userActivityLog.Username = caller.UserName.ToUpper();
            await _logService.Insert_UserActivityLog(userActivityLog);
        }

        /// <summary>
        /// A godown status screen (Sale Status, Sale Return Status, Item Receive Auto) starts listening to one godown.
        /// It then gets GodownDocChanged whenever a document on that godown is saved, edited or deleted.
        /// </summary>
        [HubMethodName("JoinGodownFeed")]
        public async Task JoinGodownFeed(string storeCode)
        {
            if (CurrentSession != null && IsValidStoreCode(storeCode))
                await Groups.AddToGroupAsync(Context.ConnectionId, GodownFeed.GroupOf(storeCode));
        }

        /// <summary>The screen closed or switched to another godown.</summary>
        [HubMethodName("LeaveGodownFeed")]
        public async Task LeaveGodownFeed(string storeCode)
        {
            if (IsValidStoreCode(storeCode))
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, GodownFeed.GroupOf(storeCode));
        }

        //Store codes are short ("01", "05", "24") - anything else is not a godown
        private static bool IsValidStoreCode(string? storeCode) =>
            !string.IsNullOrWhiteSpace(storeCode) && storeCode.Trim().Length <= 4 && storeCode.Trim().All(char.IsLetterOrDigit);

        private UserSessionVM? CurrentSession =>
            Context.Items.TryGetValue(SESSION_ITEM, out var session) ? session as UserSessionVM : null;

        private static bool IsAdmin(UserSessionVM session) =>
            session.UserRole == Common.Roles.Admin || session.UserRole == Common.Roles.SuperAdmin;

        /// <summary>
        /// The session in a token, or null when the token is missing, forged (bad signature) or expired —
        /// the same checks the API's JWT bearer does, plus lifetime.
        /// </summary>
        private UserSessionVM? ValidateToken(string? token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return null;

            try
            {
                new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(System.Text.Encoding.ASCII.GetBytes(_appSettings.Secret)),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(5),
                }, out _);

                return token.CheckJWTToken();
            }
            catch
            {
                return null;
            }
        }
    }
}
