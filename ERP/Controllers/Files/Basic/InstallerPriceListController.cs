using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace ERP.Controllers.Files.Basic
{
    /// <summary>
    /// Complaint Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class InstallerPriceListController : ControllerBase
    {
        private readonly IInstallerPriceListService _installerPriceListService;
        private readonly ILogger<InstallerPriceListController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        public InstallerPriceListController(IInstallerPriceListService installerPriceListService, ILogger<InstallerPriceListController> logger, ILogService logService, IHubContext<UsersHub> hubContext)
        {
            _installerPriceListService = installerPriceListService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
        }




        /// <summary>
        /// Get All Installer Price List
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters Parameters)
        {
            try
            {

                var (result, totalCount) = await _installerPriceListService.GetAll(Parameters);
                var paginationMetadata = new
                {
                    totalCount = totalCount
                    //totalCount = result.Count(),
                };

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity Object</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(InstallerPriceListVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                var _result = await _installerPriceListService.Insert(Entity);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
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
        /// Update Entity
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(InstallerPriceListVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                var _result = await _installerPriceListService.Update(Entity);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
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
