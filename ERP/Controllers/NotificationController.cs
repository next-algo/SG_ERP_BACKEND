using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers
{
    /// <summary>
    /// The generic Notification center — every logged-in user's own bell-icon feed.
    /// Any module notifies through INotificationService; this controller only ever
    /// reads/marks-read the CALLING user's own rows (never another user's).
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;
        private readonly ILogger<NotificationController> _logger;

        public NotificationController(INotificationService notificationService, ILogger<NotificationController> logger)
        {
            _notificationService = notificationService;
            _logger = logger;
        }

        /// <summary>The caller's own notifications, most recent first.</summary>
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications(bool unreadOnly = false, int skip = 0, int pageCount = 20)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                var (list, totalCount, unreadCount) = await _notificationService.GetMyNotifications(UserSession.UserId, unreadOnly, skip, pageCount);

                Response.Headers.Add("X-Pagination", System.Text.Json.JsonSerializer.Serialize(new { totalCount, unreadCount }));

                return Ok(list);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message));
                return BadRequest(new { message = ex?.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                await _notificationService.MarkAsRead(id, UserSession.UserId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message));
                return BadRequest(new { message = ex?.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> MarkAllAsRead()
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                await _notificationService.MarkAllAsRead(UserSession.UserId);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message));
                return BadRequest(new { message = ex?.Message });
            }
        }
    }
}
