using ERP.Common;
using ERP.Common.Helper;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Utilities
{
    /// <summary>
    /// Connector Controller
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [ApiController]
    public class ConnectorController : ControllerBase
    {
        private readonly ILogger<ConnectorController> _logger;
        private readonly ILogService _logService;
        private readonly IItemService _itemService;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;
        private string _barerToken = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1lddaWQiOiIyOWZjN2I3Yi01ODdkLTQ3OTEtYmY3NS0wMTgxMDk3MDU3YzEiLCJyb2xlIjoiU3VwZXIgQWRtaW4iLCJ1bmlxdWVfbmFtZSI6IlNBRE1JTiIsIm5iZiI6MTc1ODYyNTE0MSwiZXhwIjoxNzU4NjUzOTQxLCJpYXQiOjE3NTg2MjUxNDF9.SyPT5M7onOz2KDaG5NiEqHB8vqilqvz3TaRBh6FLzKU";

        /// <summary>
        /// Connector Controller
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="itemService"></param>
        /// <param name="securityLayerService"></param>
        /// <param name="aPIFaultLogService"></param>
        /// <param name="hubContext"></param>
        public ConnectorController(ILogger<ConnectorController> logger, ILogService logService, IItemService itemService, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _logger = logger;
            _logService = logService;
            _itemService = itemService;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Get Items By Search
        /// </summary>
        /// <param name="Search"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemsBySearch(string? Search)
        {
            var JWTToken = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            if (JWTToken != _barerToken)
            {
                return BadRequest(new { message = "Invalid API Token!" });
            }

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Search),
                TransactionMode = TransactionMode.READ,
                Username = "CONNECTOR-API"
            };
            try
            {
                var result = await _itemService.GetItemsBySearch(Search);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Attendance Punch
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> AttendancePunch()
        {
            //var JWTToken = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "");

            //if (JWTToken != _barerToken)
            //{
            //    return BadRequest(new { message = "Invalid API Token!" });
            //}

            using var reader = new StreamReader(Request.Body);
            string Data = await reader.ReadToEndAsync();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = Data,
                TransactionMode = TransactionMode.READ,
                Username = "CONNECTOR-API"
            };
            try
            {
                //Do Some operation

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
    }
}
