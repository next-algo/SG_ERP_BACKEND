using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace ERP.Service
{
    /// <summary>
    /// User Security Center: the sign-in gate, device approval by code, the per-request session
    /// check and the admin actions. Device keys, codes and tickets are only ever stored as HMAC
    /// hashes keyed with the app secret, so a database copy reveals none of them.
    /// </summary>
    public class UserSecurityService : IUserSecurityService
    {
        /// <summary>A session's state is re-read at least this often (several servers share the database).</summary>
        private static readonly TimeSpan STATE_CACHE = TimeSpan.FromSeconds(30);
        /// <summary>LastSeen is written at most this often per session.</summary>
        private static readonly TimeSpan TOUCH_EVERY = TimeSpan.FromMinutes(2);
        private static readonly TimeSpan SETTINGS_CACHE = TimeSpan.FromSeconds(30);

        private readonly IUserSecurityRepo _repo;
        private readonly IExternalSystemRepo _externalSystemRepo;
        private readonly ILogService _logService;
        private readonly IMemoryCache _cache;
        private readonly byte[] _secret;

        public UserSecurityService(IUserSecurityRepo repo, IExternalSystemRepo externalSystemRepo, ILogService logService,
            IMemoryCache cache, IOptions<AppSettings> appSettings)
        {
            _repo = repo;
            _externalSystemRepo = externalSystemRepo;
            _logService = logService;
            _cache = cache;
            _secret = Encoding.UTF8.GetBytes("USC:" + appSettings.Value.Secret);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Sign-in and requests
        // ═══════════════════════════════════════════════════════════════════════

        public string NewSessionId() => Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();

        public async Task<LoginGateResultVM> BeginLogin(User user, SecurityClientVM client, string sessionId)
        {
            var settings = await GetSettingsCached();
            var code = RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6");
            var ticket = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));

            var result = await _repo.BeginLogin(new LoginGateInput
            {
                UserId = user.Id,
                IsSuperAdmin = user.IRole?.Name == Roles.SuperAdmin,
                SingleSession = user.SingleSession,
                DeviceLock = user.DeviceLock,
                Paused = settings.PauseAll,
                MaxDevices = settings.MaxDevices,
                DeviceKeyHash = HashDeviceKey(client.DeviceKey),
                Agent = UserAgentInfo.Parse(client.UserAgent),
                IP = client.IP,
                SessionId = sessionId,
                Code = code,
                CodeHash = Hash("CODE", code),
                Ticket = ticket,
                TicketHash = Hash("TICKET", ticket),
            });

            ForgetSessions(result.EndedSessions);
            return result;
        }

        public async Task<DeviceApprovalPollResultVM> PollApproval(DeviceApprovalPollVM poll)
        {
            if (poll == null || poll.RequestId <= 0 || string.IsNullOrWhiteSpace(poll.Ticket) || poll.Ticket.Length > 128)
                return new DeviceApprovalPollResultVM { Status = UserSecurity.REQUEST_EXPIRED, Message = "This request was not found. Please sign in again." };

            var settings = await GetSettingsCached();
            var result = await _repo.PollApproval(poll, Hash("TICKET", poll.Ticket), NewSessionId(), settings.PauseAll);
            ForgetSessions(result.EndedSessions);
            return result;
        }

        public async Task<SessionCheckResultVM> CheckRequest(string sessionId, string? deviceKey, string? ip)
        {
            var state = await _cache.GetOrCreateAsync("USC:SESSION:" + sessionId, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = STATE_CACHE;
                return _repo.GetSessionState(sessionId);
            });

            if (state == null || !state.Exists || !state.Active)
                return new SessionCheckResultVM { Allowed = false, Code = "SESSION_ENDED", Message = EndedMessage(state?.EndReason) };

            // The token only works from the browser it was issued to.
            if (state.DeviceKeyHash != null && !FixedEquals(state.DeviceKeyHash, HashDeviceKey(deviceKey) ?? ""))
                return new SessionCheckResultVM { Allowed = false, Code = "DEVICE_MISMATCH", Message = "This session belongs to another device. Please sign in again." };

            if (_cache.TryGetValue("USC:TOUCH:" + sessionId, out _) == false)
            {
                _cache.Set("USC:TOUCH:" + sessionId, true, TOUCH_EVERY);
                await _repo.TouchSession(sessionId, ip);
            }

            return new SessionCheckResultVM { Allowed = true };
        }

        public async Task EndOwnSession(string sessionId)
        {
            await _repo.EndOwnSession(sessionId);
            _cache.Remove("USC:SESSION:" + sessionId);
        }

        public void ForgetSessions(IEnumerable<EndedSessionVM> sessions)
        {
            foreach (var s in sessions)
                _cache.Remove("USC:SESSION:" + s.SessionId);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // User Security Center
        // ═══════════════════════════════════════════════════════════════════════

        public Task<SecurityOverviewVM> GetOverview() => OverviewWithPause();

        private async Task<SecurityOverviewVM> OverviewWithPause()
        {
            var overview = await _repo.GetOverview();
            overview.Paused = (await GetSettingsCached()).PauseAll;
            return overview;
        }

        public Task<SecurityUserListVM> GetUsers(SecurityUserQueryVM query) => _repo.GetUsers(query ?? new SecurityUserQueryVM());

        public Task<SecurityUserDetailVM?> GetUserDetail(string userId) => _repo.GetUserDetail(userId);

        public Task<SecurityDeviceListVM> GetDevices(SecurityDeviceQueryVM query) => _repo.GetDevices(query ?? new SecurityDeviceQueryVM());

        public Task<List<SecuritySessionVM>> GetLiveSessions(SecuritySessionQueryVM query) => _repo.GetLiveSessions(query ?? new SecuritySessionQueryVM());

        public Task<SecurityAlertListVM> GetAlerts(SecurityAlertQueryVM query) => _repo.GetAlerts(query);

        public async Task<int> ReviewAlerts(ReviewAlertsVM model, string admin)
        {
            if (model?.AlertIds == null || model.AlertIds.Count == 0)
                throw new Exception("Please select alerts to mark as reviewed.");
            return await _repo.ReviewAlerts(model.AlertIds, admin);
        }

        /// <summary>
        /// Opens the one waiting request whose code the admin typed. Wrong codes are counted per user:
        /// after MAX_WRONG_CODES, lookups for that user pause until the codes have expired.
        /// </summary>
        public async Task<ApprovalLookupResultVM> FindApprovalRequest(ApprovalLookupVM model, string admin)
        {
            var code = CleanCode(model?.Code);
            if (string.IsNullOrWhiteSpace(model?.UserId))
                throw new Exception("Please pick the user.");
            if (code == null)
                throw new Exception("Please enter the 6-digit code shown on the user's screen.");

            var wrongKey = "USC:WRONG:" + model.UserId;
            var wrong = _cache.TryGetValue(wrongKey, out int count) ? count : 0;
            if (wrong >= UserSecurity.MAX_WRONG_CODES)
                throw new Exception($"Too many wrong codes for this user. Try again in {UserSecurity.CODE_VALID_MINUTES} minutes, or ask the user to sign in again for a new code.");

            var found = await _repo.FindApprovalRequest(model.UserId, Hash("CODE", code));
            if (found == null)
            {
                _cache.Set(wrongKey, wrong + 1, TimeSpan.FromMinutes(UserSecurity.CODE_VALID_MINUTES));
                await Log(admin, $"DEVICE APPROVAL - WRONG CODE FOR USER {model.UserId}", Priority.Medium);
                throw new Exception("No waiting request matches this code. Check the code on the user's screen — it changes with every sign-in.");
            }

            _cache.Remove(wrongKey);
            return found;
        }

        public async Task<SecurityActionResultVM> DecideApproval(ApprovalDecisionVM model, string admin)
        {
            var code = CleanCode(model?.Code) ?? throw new Exception("The code is missing.");
            var result = await _repo.DecideApproval(model!, Hash("CODE", code), admin);
            await Log(admin, $"DEVICE APPROVAL - {(model!.Approve ? "APPROVED" : "REJECTED")} REQUEST {model.RequestId}", Priority.High);
            return result;
        }

        public async Task<SecurityActionResultVM> SetUserSwitches(UserSecuritySwitchVM model, string admin)
        {
            if (model?.UserIds == null || model.UserIds.Count == 0)
                throw new Exception("Please select at least one user.");
            if (model.SingleSession == null && model.DeviceLock == null)
                throw new Exception("Nothing to change.");

            var result = await _repo.SetUserSwitches(model, admin);
            ForgetSessions(result.EndedSessions);
            await Log(admin, $"USER SECURITY - {model.UserIds.Count} USER(S): "
                + (model.SingleSession != null ? $"SINGLE SESSION {(model.SingleSession.Value ? "ON" : "OFF")} " : "")
                + (model.DeviceLock != null ? $"DEVICE LOCK {(model.DeviceLock.Value ? "ON" : "OFF")}" : ""), Priority.High);
            return result;
        }

        public async Task<SecurityActionResultVM> DeviceAction(DeviceActionVM model, string admin)
        {
            if (model == null || model.DeviceId <= 0)
                throw new Exception("Please pick a device.");

            var result = await _repo.DeviceAction(model, admin);
            ForgetSessions(result.EndedSessions);
            await Log(admin, $"USER SECURITY - DEVICE {model.DeviceId} {(model.Action ?? "").ToUpper()}", Priority.High);
            return result;
        }

        public async Task<SecurityActionResultVM> EndSessions(EndSessionsVM model, string admin)
        {
            var result = await _repo.EndSessions(model ?? new EndSessionsVM(), admin);
            ForgetSessions(result.EndedSessions);
            await Log(admin, $"USER SECURITY - SIGNED OUT {result.EndedSessions.Count} SESSION(S)", Priority.High);
            return result;
        }

        public async Task<SecuritySettingsVM> GetSettings()
        {
            var pause = await _externalSystemRepo.GetKeyValue(UserSecurity.PAUSE_ALL);
            var max = await _externalSystemRepo.GetKeyValue(UserSecurity.MAX_DEVICES);
            return new SecuritySettingsVM
            {
                PauseAll = pause == "1",
                MaxDevices = int.TryParse(max, out var m) && m >= 1 && m <= 20 ? m : UserSecurity.DEFAULT_MAX_DEVICES,
            };
        }

        public async Task SaveSettings(SecuritySettingsVM model, string admin)
        {
            if (model == null)
                throw new Exception("Nothing to save.");
            if (model.MaxDevices < 1 || model.MaxDevices > 20)
                throw new Exception("Device limit must be from 1 to 20.");

            var before = await GetSettings();
            await _externalSystemRepo.SetKeyValue(UserSecurity.PAUSE_ALL, model.PauseAll ? "1" : "0");
            await _externalSystemRepo.SetKeyValue(UserSecurity.MAX_DEVICES, model.MaxDevices.ToString());
            _cache.Remove("USC:SETTINGS");

            if (before.PauseAll != model.PauseAll)
                await Log(admin, model.PauseAll ? "USER SECURITY - ALL RESTRICTIONS PAUSED" : "USER SECURITY - RESTRICTIONS RESUMED", Priority.High);
            if (before.MaxDevices != model.MaxDevices)
                await Log(admin, $"USER SECURITY - DEVICE LIMIT {before.MaxDevices} → {model.MaxDevices}", Priority.Medium);
        }

        // ═══════════════════════════════════════════════════════════════════════
        // Helpers
        // ═══════════════════════════════════════════════════════════════════════

        private async Task<SecuritySettingsVM> GetSettingsCached()
        {
            return await _cache.GetOrCreateAsync("USC:SETTINGS", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = SETTINGS_CACHE;
                return GetSettings();
            }) ?? new SecuritySettingsVM();
        }

        /// <summary>The browser's key (a UUID) → hash; null when missing or not shaped like one of ours.</summary>
        private string? HashDeviceKey(string? deviceKey)
        {
            var key = (deviceKey ?? "").Trim();
            if (key.Length < 16 || key.Length > 100 || !key.All(c => char.IsLetterOrDigit(c) || c == '-'))
                return null;
            return Hash("DEVICE", key.ToLowerInvariant());
        }

        private string Hash(string purpose, string value)
        {
            return Convert.ToHexString(HMACSHA256.HashData(_secret, Encoding.UTF8.GetBytes(purpose + ":" + value))).ToLowerInvariant();
        }

        /// <summary>"482-913", "482 913" → "482913"; null unless exactly 6 digits.</summary>
        private static string? CleanCode(string? code)
        {
            var digits = new string((code ?? "").Where(char.IsDigit).ToArray());
            return digits.Length == 6 ? digits : null;
        }

        private static bool FixedEquals(string a, string b)
        {
            return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(a), Encoding.ASCII.GetBytes(b));
        }

        private static string EndedMessage(string? reason) => reason switch
        {
            UserSecurity.END_REPLACED => "Your account was signed in on another device, so this session was closed.",
            UserSecurity.END_DEVICE_BLOCKED => "This device was blocked by your admin.",
            UserSecurity.END_DEVICE_REMOVED => "This device was removed by your admin.",
            UserSecurity.END_DEVICE_LOCK_ON => "Device Lock was turned on for your account. Please sign in again.",
            UserSecurity.END_ADMIN => "You were signed out by your admin.",
            UserSecurity.END_LOGOUT => "You have signed out.",
            _ => "Your session has ended. Please sign in again.",
        };

        private async Task Log(string admin, string description, int priority)
        {
            await _logService.Insert_UserActivityLog(new UserActivityLog
            {
                Username = (admin ?? "").ToUpper(),
                Description = description,
                Priority = priority,
            });
        }
    }
}
