using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using ERP.Service.Services.HR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// Machine Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class MachineController : ControllerBase
    {
        private readonly IMachineService _machineService;
        private readonly ILogger<MachineController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// Machine Controller
        /// </summary>
        /// <param name="machineService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        public MachineController(IMachineService machineService, ILogger<MachineController> logger, ILogService logService, IHubContext<UsersHub> hubContext)
        {
            _machineService = machineService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Get Next Available Code
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetNextCode()
        {
            try
            {
                return Ok(new { result = await _machineService.GetNextCode() });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(MachineVM Entity)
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

                var _result = await _machineService.Insert(Entity);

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
        public async Task<IActionResult> Update(MachineVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                var _result = await _machineService.Update(Entity);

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
        /// Machine heartbeat. The attendance service (running on the PC next to a machine) POSTs
        /// this every ~5 minutes. The call proves the PC/service is alive; Connected reports
        /// whether that PC can reach the biometric device — so HR can tell a machine fault
        /// (PC up, Connected=false → Machine Offline) apart from a PC/service fault (no call →
        /// Machine Unknown). Separate from punch-data arrival (LastSync). Anonymous on purpose:
        /// the service runs unattended with no user token; it only stamps server-side timestamps.
        /// Body: { "machineId": "08-003-001", "connected": true, "laptopName": "HO Reception PC" }
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Heartbeat(MachineHeartbeatVM Entity)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Entity?.MachineId))
                    return BadRequest(new { message = "machineId is required." });

                var _found = await _machineService.RecordHeartbeat(Entity.MachineId.Trim(), Entity.LaptopName, Entity.Connected);
                if (!_found)
                    return NotFound(new { message = $"Machine '{Entity.MachineId}' not found." });

                return Ok(new { ok = true, machineId = Entity.MachineId.Trim(), connected = Entity.Connected, at = DateTime.UtcNow });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Ask an ADMS machine to re-send its punches for a date range (e.g. history from before it was
        /// switched to ADMS). Commands are handed to the device on its next polls; the punches arrive
        /// through /iclock and duplicates are dropped. Relay machines are read by their laptop instead.
        /// </summary>
        [HttpPost]
        public IActionResult RequestAdmsBackfill(string machineId, DateTime from, DateTime to)
        {
            if (string.IsNullOrWhiteSpace(machineId))
                return BadRequest(new { message = "machineId is required." });
            if (to < from)
                return BadRequest(new { message = "'to' must be after 'from'." });
            if ((to - from).TotalDays > 3 * 366)
                return BadRequest(new { message = "Ask for at most 3 years at a time." });

            var _queued = ERP.Controllers.HR.AdmsCommandQueue.EnqueueAttendanceQuery(machineId.Trim(), from.Date, to.Date.AddDays(1).AddSeconds(-1));
            return Ok(new { queued = _queued, pending = ERP.Controllers.HR.AdmsCommandQueue.Pending(machineId.Trim()) });
        }

        /// <summary>
        /// Get All Machines
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllMachines([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var (result, totalCount) = await _machineService.GetAllMachines(Parameters);

                var paginationMetadata = new
                {
                    totalCount = totalCount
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
        /// Active users (id, login, name) for the machine popup's "show on dashboard to" picker.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetUserOptions()
        {
            try
            {
                return Ok(await _machineService.GetUserOptions());
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Dashboard "My Attendance Machines": the active machines this user was picked for,
        /// with live PC / machine status.
        /// Empty when hidden for this user.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMyMachines()
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                return Ok(await _machineService.GetMyMachines(UserSession.UserId, UserSession.UserRole));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
