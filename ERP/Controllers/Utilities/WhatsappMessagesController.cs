using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.Utilities
{
    /// <summary>
    /// Email Controller
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [ApiController]
    [Authorize]
    [UserSession]
    public class WhatsappMessagesController : ControllerBase
    {
        private readonly IWhatsappMessageLogsService _whatsappMessageLogsService;
        private readonly ILogger<WhatsappMessagesController> _logger;
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="whatsappMessageLogsService"></param>
        public WhatsappMessagesController(IWhatsappMessageLogsService whatsappMessageLogsService, ILogger<WhatsappMessagesController> logger)
        {
            _whatsappMessageLogsService = whatsappMessageLogsService;
            _logger = logger;
        }

        /// <summary>
        /// Get Sent Emails
        /// </summary>
        /// <param name="queryParameters">Parameters</param>
        /// <param name="status">Parameters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters queryParameters, int status)
        {
            try
            {
                var result = await _whatsappMessageLogsService.GetWhatsappMessagesList(queryParameters, status);

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
                };

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
    }
}
