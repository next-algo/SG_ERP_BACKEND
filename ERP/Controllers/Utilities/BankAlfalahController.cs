using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.Utilities
{
    /// <summary>
    /// Bank Alfalah Raast QR payments. The bank calls QRNotification after crediting a payment.
    /// This URL is the one given to the bank for whitelisting - keep the route exactly as it is:
    /// https://api.stm-erp.com/api/BankAlfalah/QRNotification
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class BankAlfalahController : ControllerBase
    {
        private readonly IBankAlfalahQRService _bankAlfalahQRService;
        private readonly ILogger<BankAlfalahController> _logger;

        public BankAlfalahController(IBankAlfalahQRService bankAlfalahQRService, ILogger<BankAlfalahController> logger)
        {
            _bankAlfalahQRService = bankAlfalahQRService;
            _logger = logger;
        }

        /// <summary>
        /// Payment notification from the bank. Anonymous on purpose - the bank sends no user token; it
        /// is checked by UserId/Password, the Datahash and (once configured) its IP addresses instead.
        /// Always answers HTTP 200 with the spec's StatusCode/StatusDescription; the reply uses the
        /// spec's PascalCase names, so it is serialized here rather than by the camelCase default.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> QRNotification()
        {
            BAFLNotificationResponseVM _response;

            try
            {
                using var reader = new StreamReader(Request.Body);
                var rawJson = await reader.ReadToEndAsync();

                _response = await _bankAlfalahQRService.ProcessNotification(rawJson, HttpContext.Connection.RemoteIpAddress?.MapToIPv4().ToString());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Bank Alfalah QR notification failed");
                _response = new BAFLNotificationResponseVM { StatusCode = BAFL_QR.CODE_ERROR, StatusDescription = "Something went wrong" };
            }

            return Content(JsonConvert.SerializeObject(_response), "application/json");
        }

        /// <summary>Utilities → Alfa QR Payments: every notification in a date range, with totals per status.</summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetPayments([FromQuery] BankQrPaymentQueryVM query)
        {
            try
            {
                return Ok(await _bankAlfalahQRService.GetPayments(query));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Alfa QR payments list failed");
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Global Settings → Bank Alfalah QR. Super Admin only; password and hash key are never returned.</summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetSettings()
        {
            try
            {
                RequireSuperAdmin();
                return Ok(await _bankAlfalahQRService.GetSettings());
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> SaveSettings(BankQrSettingsSaveVM settings)
        {
            try
            {
                var _session = RequireSuperAdmin();
                await _bankAlfalahQRService.SaveSettings(settings);

                _logger.LogInformation("Bank Alfalah QR settings changed by {User}", _session.UserName);
                return Ok(await _bankAlfalahQRService.GetSettings());
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        private UserSessionVM RequireSuperAdmin()
        {
            var _session = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            if (_session.UserRole != Roles.SuperAdmin)
                throw new Exception("Bank Alfalah QR settings are available to Super Admin only.");

            return _session;
        }
    }
}
