using ERP.Common;
using ERP.Common.ViewModel;
using ERP.CustomAttributes;
using ERP.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Utilities
{
    /// <summary>
    /// In-house WhatsApp inbox: sends every Meta Cloud API message type and receives
    /// Meta's webhook (inbound messages + delivery/read status), replacing OnCloudAPI.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class WhatsappInboxController : ControllerBase
    {
        private readonly IWhatsappInboxService _whatsappInboxService;
        private readonly ILogger<WhatsappInboxController> _logger;
        private readonly IHubContext<UsersHub> _hubContext;

        public WhatsappInboxController(IWhatsappInboxService whatsappInboxService, ILogger<WhatsappInboxController> logger, IHubContext<UsersHub> hubContext)
        {
            _whatsappInboxService = whatsappInboxService;
            _logger = logger;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Meta's webhook verification handshake. Anonymous on purpose - Meta calls this directly,
        /// with no user token. Configure this exact URL as the Callback URL in Meta Business Manager.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Webhook([FromQuery(Name = "hub.mode")] string hubMode,
                                      [FromQuery(Name = "hub.verify_token")] string hubVerifyToken,
                                      [FromQuery(Name = "hub.challenge")] string hubChallenge)
        {
            try
            {
                var challenge = _whatsappInboxService.HandleWebhookVerification(hubMode, hubVerifyToken, hubChallenge);
                return Content(challenge);
            }
            catch (UnauthorizedAccessException)
            {
                return Forbid();
            }
        }

        /// <summary>
        /// Receives every inbound message + delivery/read status event from Meta. Anonymous on
        /// purpose - same reasoning as the GET verification action above.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Webhook()
        {
            try
            {
                using var reader = new StreamReader(Request.Body);
                var rawJson = await reader.ReadToEndAsync();

                var events = await _whatsappInboxService.ProcessWebhook(rawJson);
                foreach (var (eventName, payload) in events)
                    await _hubContext.Clients.All.SendAsync(eventName, payload);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Whatsapp webhook processing failed");
                // 500 so Meta re-delivers it later (it retries for up to 7 days). Answering 200 here
                // silently threw away every message that failed to save.
                return StatusCode(500);
            }
        }

        /// <summary>One page of the chat list (newest first). Search matches number or name.</summary>
        [HttpGet]
        public async Task<IActionResult> GetConversations(string? search, string? templateName, bool unreadOnly = false, int skip = 0, int take = 50)
        {
            return Ok(await _whatsappInboxService.GetConversations(search, templateName, unreadOnly, skip, take));
        }

        /// <summary>Message counts (sent/delivered/read/failed/received) for a given month. Defaults to the current month.</summary>
        [HttpGet]
        public async Task<IActionResult> GetMonthlyStats(int? year, int? month, string? templateName)
        {
            var now = DateTime.UtcNow;
            return Ok(await _whatsappInboxService.GetMonthlyStats(year ?? now.Year, month ?? now.Month, templateName));
        }

        /// <summary>
        /// Photo / video / voice / document of a message. Anonymous because &lt;img&gt;/&lt;audio&gt;
        /// tags can't send the JWT header; the WhatsApp message id (wamid) is a long random value,
        /// so it works as an unguessable link to that one file.
        /// </summary>
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Media(string wamId, bool download = false)
        {
            if (string.IsNullOrWhiteSpace(wamId) || !wamId.StartsWith("wamid.")) return NotFound();
            var media = await _whatsappInboxService.GetMediaContent(wamId);
            if (media == null) return NotFound();

            var (bytes, mimeType, fileName) = media.Value;
            if (string.IsNullOrEmpty(mimeType) && !new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider().TryGetContentType(fileName, out mimeType))
                mimeType = "application/octet-stream";
            var displayName = fileName.Contains("__") ? fileName.Substring(fileName.IndexOf("__") + 2) : fileName;

            Response.Headers["Cache-Control"] = "private, max-age=86400";
            return download
                ? File(bytes, mimeType!, displayName)
                : File(bytes, mimeType!, enableRangeProcessing: true);
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomerProfile(string mobileNumber)
        {
            return Ok(await _whatsappInboxService.GetCustomerProfile(mobileNumber));
        }

        // ---- Quick replies (shared saved messages) ----

        [HttpGet]
        public async Task<IActionResult> GetQuickReplies()
        {
            return Ok(await _whatsappInboxService.GetQuickReplies());
        }

        [HttpPost]
        public async Task<IActionResult> SaveQuickReply([FromBody] WhatsappQuickReplyVM reply)
        {
            try { return Ok(await _whatsappInboxService.SaveQuickReply(reply)); }
            catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteQuickReply(string id)
        {
            return Ok(await _whatsappInboxService.DeleteQuickReply(id));
        }

        /// <summary>Delivery / read / reply report. Dates are Pakistan calendar dates (yyyy-MM-dd).</summary>
        [HttpGet]
        public async Task<IActionResult> GetReport(DateTime fromDate, DateTime toDate, string? templateName, string? status)
        {
            if (toDate < fromDate) return BadRequest(new { message = "The end date is before the start date." });
            if ((toDate - fromDate).TotalDays > 366) return BadRequest(new { message = "Pick a range of one year or less." });
            return Ok(await _whatsappInboxService.GetReport(fromDate, toDate, templateName, status));
        }

        // ---- Connection settings: admins only (they hold the WhatsApp access token) ----

        private static bool IsAdmin => UserSession.UserRole == Roles.SuperAdmin || UserSession.UserRole == Roles.Admin;

        [HttpGet]
        public async Task<IActionResult> GetSettings()
        {
            if (!IsAdmin) return Forbid();
            return Ok(await _whatsappInboxService.GetSettings());
        }

        [HttpPost]
        public async Task<IActionResult> SaveSettings([FromBody] WhatsappSettingsVM settings)
        {
            if (!IsAdmin) return Forbid();
            await _whatsappInboxService.SaveSettings(settings);
            return Ok(await _whatsappInboxService.GetSettings());
        }

        [HttpGet]
        public async Task<IActionResult> CheckConnection()
        {
            if (!IsAdmin) return Forbid();
            return Ok(await _whatsappInboxService.CheckConnection());
        }

        [HttpPost]
        public async Task<IActionResult> LinkApp()
        {
            if (!IsAdmin) return Forbid();
            try
            {
                await _whatsappInboxService.LinkAppToWhatsappAccount();
                return Ok(await _whatsappInboxService.CheckConnection());
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTemplates()
        {
            try
            {
                return Ok(await _whatsappInboxService.GetTemplates());
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetMessages(string mobileNumber, int page = 1, int pageSize = 50)
        {
            return Ok(await _whatsappInboxService.GetMessages(mobileNumber, page, pageSize));
        }

        /// <summary>
        /// Uploads a file (image/video/audio/document) to Meta first, returning a media_id
        /// to pass as WhatsappSendVM.MediaId on the Send call - this is the real WhatsApp
        /// "attach a file" flow, as opposed to sending a public MediaUrl link.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> UploadMedia(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file uploaded." });

            try
            {
                using var stream = file.OpenReadStream();
                var (mediaId, mimeType, localPath) = await _whatsappInboxService.UploadMedia(stream, file.FileName, file.ContentType);
                return Ok(new { mediaId, mimeType, fileName = file.FileName, localPath });
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "WhatsApp media upload rejected");
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Send(WhatsappSendVM request)
        {
            var message = await _whatsappInboxService.Send(request);
            await _hubContext.Clients.All.SendAsync("WhatsappMessageReceived", message);
            return Ok(message);
        }

        [HttpPost]
        public async Task<IActionResult> React(WhatsappReactVM request)
        {
            var message = await _whatsappInboxService.React(request);
            await _hubContext.Clients.All.SendAsync("WhatsappMessageReceived", message);
            return Ok(message);
        }

        [HttpPost]
        public async Task<IActionResult> MarkAsRead(string mobileNumber)
        {
            await _whatsappInboxService.MarkAsRead(mobileNumber);
            return Ok();
        }
    }
}
