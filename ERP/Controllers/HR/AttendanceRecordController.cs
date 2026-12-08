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
    /// AttendanceLog Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [UserSession]
    public class AttendanceRecordController : ControllerBase
    {
        private readonly IAttendanceRecordService _attendanceLogService;
        private readonly ILogger<AttendanceRecordController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly ISecurityLayerService _securityLayerService;

        /// <summary>
        /// AttendanceLog Controller
        /// </summary>
        /// <param name="attendanceLogService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        /// <param name="securityLayerService"></param>
        public AttendanceRecordController(IAttendanceRecordService attendanceLogService, ILogger<AttendanceRecordController> logger, ILogService logService, IHubContext<UsersHub> hubContext, ISecurityLayerService securityLayerService)
        {
            _attendanceLogService = attendanceLogService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
            _securityLayerService = securityLayerService;
        }

        /// <summary>
        /// Bulk insert attendance punches polled from the attendance machine.
        /// Payload is a header (MachineId / Source) plus the batch of punches.
        /// </summary>
        /// <param name="Entity">Device bulk payload</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(AttendanceLogBulkVM Entity)
        {
            //var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.CREATE,
                Username = Entity.MachineId,
            };

            try
            {
                /*_Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );*/

                // Machine payloads arrive with no token, and UserSession is a static that still holds
                // whoever last logged in — so stamp the device instead. HR manual entries (no
                // MachineId) keep the logged-in user.
                Entity.UserName = !string.IsNullOrWhiteSpace(Entity.MachineId)
                    ? "MACHINE-" + Entity.MachineId.Trim()
                    : UserSession.UserName;

                var _result = await _attendanceLogService.Insert(Entity);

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
        /// Update a rolled-up daily attendance record (manual correction).
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        [Authorize]
        public async Task<IActionResult> Update(EmployeeAttendanceRecordVM Entity)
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

                var _result = await _attendanceLogService.Update(Entity);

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
        /// Get All rolled-up daily attendance records.
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllAttendanceRecords([FromQuery] QueryParameters Parameters)
        {
            try
            {
                // Location + Department Access (Super Admin: no limit)
                Parameters.AccessScope = await _securityLayerService.GetHrAccessScope(HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken());

                var (result, totalCount) = await _attendanceLogService.GetAllAttendanceRecords(Parameters);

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
        /// Get All Attendance Logs.
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAllAttendanceLogs([FromQuery] QueryParameters Parameters)
        {
            try
            {
                // Location + Department Access (Super Admin: no limit)
                Parameters.AccessScope = await _securityLayerService.GetHrAccessScope(HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken());

                var (result, totalCount) = await _attendanceLogService.GetAllAttendanceLogs(Parameters);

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
        /// The Attendance Logs screen's filtered punches as att2000.mdb, the database of the old
        /// ZKTeco Attendance Management software.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> ExportAttendanceLogsAtt2000([FromQuery] QueryParameters Parameters)
        {
            try
            {
                // Location + Department Access (Super Admin: no limit)
                Parameters.AccessScope = await _securityLayerService.GetHrAccessScope(HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken());

                var bytes = await _attendanceLogService.ExportAtt2000(Parameters);
                return File(bytes, "application/x-msaccess", "att2000.mdb");
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Attendance Summary Report
        /// </summary>
        /// <param name="Entity">Attendance Report Parameters</param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAttendanceSummaryReport([FromQuery] AttendanceReportParameters Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                if (string.IsNullOrEmpty(Entity.EmpNo.Trim()))
                {
                    throw new Exception("Employee Code Cannot be Empty!");
                }

                if (string.IsNullOrEmpty(Entity.BranchCode.Trim()))
                {
                    throw new Exception("Branch Code Cannot be Empty!");
                }

                Entity.LocationCode = await _securityLayerService.CheckLocations(Entity.LocationCode!, UserSession);
                Entity.AccessScope = await _securityLayerService.GetHrAccessScope(UserSession);

                var result = await _attendanceLogService.GetAttendanceSummaryReport(Entity);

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
        /// Daily Attendance Report — one day, one row per employee on staff that day (status,
        /// shift, punches, machines, late / early / overtime, remarks). Department and designation
        /// roll-ups are built by the UI from these rows.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetDailyAttendanceReport([FromQuery] DailyAttendanceParameters Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                if (Entity.Date == default)
                    throw new Exception("Date is required!");

                // Super Admin: as sent. Others: only their Location Access locations ("All" = all of their own).
                Entity.LocationCode = await _securityLayerService.CheckLocations(Entity.LocationCode!, UserSession);
                Entity.AccessScope = await _securityLayerService.GetHrAccessScope(UserSession);

                var result = await _attendanceLogService.GetDailyAttendanceReport(Entity);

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
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Salary Days Report — one row per employee for a month: base days (30-day month), day
        /// statuses, policy deductions (leave balance / salary) and the resulting salary days.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetSalaryDaysReport([FromQuery] SalaryDaysReportParameters Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                if (Entity.Month == default)
                    throw new Exception("Month is required!");

                Entity.LocationCode = await _securityLayerService.CheckLocations(Entity.LocationCode!, UserSession);
                Entity.AccessScope = await _securityLayerService.GetHrAccessScope(UserSession);

                var result = await _attendanceLogService.GetSalaryDaysReport(Entity);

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
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Overtime Report — one row per employee for a month: payable overtime by kind of day
        /// (after the policy's "Overtime Starts After" minutes and daily cap), rate-weighted hours
        /// and amount, with the day-wise breakdown.
        /// </summary>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetOvertimeReport([FromQuery] OvertimeReportParameters Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                if (Entity.Month == default)
                    throw new Exception("Month is required!");

                Entity.LocationCode = await _securityLayerService.CheckLocations(Entity.LocationCode!, UserSession);
                Entity.AccessScope = await _securityLayerService.GetHrAccessScope(UserSession);

                var result = await _attendanceLogService.GetOvertimeReport(Entity);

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
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get Employee Attendance Report (day-by-day detail for a single employee)
        /// </summary>
        /// <param name="Entity">Attendance Report Parameters</param>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetEmployeeAttendanceReport([FromQuery] AttendanceReportParameters Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                if (string.IsNullOrEmpty(Entity.EmpNo.Trim()))
                {
                    throw new Exception("Employee Code Cannot be Empty!");
                }

                if (string.IsNullOrEmpty(Entity.BranchCode.Trim()))
                {
                    throw new Exception("Branch Code Cannot be Empty!");
                }

                Entity.LocationCode = await _securityLayerService.CheckLocations(Entity.LocationCode!, UserSession);
                Entity.AccessScope = await _securityLayerService.GetHrAccessScope(UserSession);

                var result = await _attendanceLogService.GetEmployeeAttendanceReport(Entity);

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
        /// Get Counts
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetCounts([FromQuery] QueryParameters Parameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                //Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {

                // Location + Department Access (Super Admin: no limit)
                Parameters.AccessScope = await _securityLayerService.GetHrAccessScope(HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken());

                var result = await _attendanceLogService.GetCounts(Parameters);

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
    }
}
