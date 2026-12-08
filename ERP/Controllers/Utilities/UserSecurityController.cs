using ERP.Common;
using ERP.Common.Helper;
using ERP.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Utilities
{
    /// <summary>
    /// User Management → User Security Center: devices, sessions, device approvals by code, alerts,
    /// per-user Single Session / Device Lock, emergency pause. Admin and Super Admin only — checked
    /// here on the server for every call, not just by the menu.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class UserSecurityController : ControllerBase
    {
        private readonly IUserSecurityService _userSecurityService;
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly ILogger<UserSecurityController> _logger;

        public UserSecurityController(IUserSecurityService userSecurityService, IHubContext<UsersHub> hubContext, ILogger<UserSecurityController> logger)
        {
            _userSecurityService = userSecurityService;
            _hubContext = hubContext;
            _logger = logger;
        }

        [HttpGet]
        public Task<IActionResult> Overview() => Run(_ => _userSecurityService.GetOverview());

        [HttpGet]
        public Task<IActionResult> Users([FromQuery] SecurityUserQueryVM query) => Run(_ => _userSecurityService.GetUsers(query));

        [HttpGet]
        public Task<IActionResult> UserDetail(string userId) => Run(async _ =>
            await _userSecurityService.GetUserDetail(userId) ?? throw new Exception("User not found."));

        [HttpGet]
        public Task<IActionResult> Devices([FromQuery] SecurityDeviceQueryVM query) => Run(_ => _userSecurityService.GetDevices(query));

        [HttpGet]
        public Task<IActionResult> LiveSessions([FromQuery] SecuritySessionQueryVM query) => Run(_ => _userSecurityService.GetLiveSessions(query));

        [HttpGet]
        public Task<IActionResult> Alerts([FromQuery] SecurityAlertQueryVM query) => Run(_ => _userSecurityService.GetAlerts(query));

        [HttpPost]
        public Task<IActionResult> ReviewAlerts(ReviewAlertsVM model) => Run(async admin =>
            new { reviewed = await _userSecurityService.ReviewAlerts(model, admin) });

        /// <summary>Admin typed the user's code: opens that one waiting request (or says none matches).</summary>
        [HttpPost]
        public Task<IActionResult> FindApprovalRequest(ApprovalLookupVM model) => Run(admin => _userSecurityService.FindApprovalRequest(model, admin));

        [HttpPost]
        public Task<IActionResult> DecideApproval(ApprovalDecisionVM model) => Act(admin => _userSecurityService.DecideApproval(model, admin));

        [HttpPost]
        public Task<IActionResult> SetUserSwitches(UserSecuritySwitchVM model) => Act(admin => _userSecurityService.SetUserSwitches(model, admin));

        [HttpPost]
        public Task<IActionResult> DeviceAction(DeviceActionVM model) => Act(admin => _userSecurityService.DeviceAction(model, admin));

        [HttpPost]
        public Task<IActionResult> EndSessions(EndSessionsVM model) => Act(admin => _userSecurityService.EndSessions(model, admin));

        [HttpGet]
        public Task<IActionResult> Settings() => Run(_ => _userSecurityService.GetSettings());

        [HttpPost]
        public Task<IActionResult> SaveSettings(SecuritySettingsVM model) => Run(async admin =>
        {
            await _userSecurityService.SaveSettings(model, admin);
            return await _userSecurityService.GetSettings();
        });

        /// <summary>Any signed-in user: their own sign-out closes the session on the server too.</summary>
        [HttpPost]
        public async Task<IActionResult> EndMySession()
        {
            var sessionId = User.FindFirst(UserSecurity.SESSION_CLAIM)?.Value;
            if (!string.IsNullOrEmpty(sessionId))
                await _userSecurityService.EndOwnSession(sessionId);
            return Ok();
        }

        // ── helpers ────────────────────────────────────────────────────────────

        /// <summary>Admin check, then the work; errors come back as { message } in plain English.</summary>
        private async Task<IActionResult> Run<T>(Func<string, Task<T>> work)
        {
            try
            {
                return Ok(await work(RequireAdmin()));
            }
            catch (UnauthorizedAccessException ex)
            {
                return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "User Security Center call failed");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>An action that may close sessions: their browsers are told at once.</summary>
        private Task<IActionResult> Act(Func<string, Task<SecurityActionResultVM>> work) => Run(async admin =>
        {
            var result = await work(admin);
            foreach (var s in result.EndedSessions)
                await _hubContext.Clients.Group(UsersHub.SessionGroup(s.SessionId)).SendAsync("SessionEnded", new { reason = s.Reason, message = s.Message });
            return new { message = result.Message, signedOut = result.EndedSessions.Count };
        });

        private string RequireAdmin()
        {
            var session = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            if (session.UserRole != Roles.Admin && session.UserRole != Roles.SuperAdmin)
                throw new UnauthorizedAccessException("User Security Center is available to Admin only.");
            return session.UserName;
        }
    }
}
