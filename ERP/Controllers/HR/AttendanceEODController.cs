using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services.HR;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// Step 10 EOD day-close engine. RunDayClose is hit by Windows Task Scheduler with
    /// no Authorization header — [UserSession] (not [Authorize]) is the same pattern
    /// AttendanceRecordController already uses for machine polls: a JWT is parsed and
    /// captured when present, but its absence does not block the call.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [UserSession]
    public class AttendanceEODController : ControllerBase
    {
        private readonly IAttendanceEODService _attendanceEODService;
        private readonly ILogger<AttendanceEODController> _logger;
        private readonly ILogService _aPIFaultLogService;

        public AttendanceEODController(IAttendanceEODService attendanceEODService, ILogger<AttendanceEODController> logger, ILogService logService)
        {
            _attendanceEODService = attendanceEODService;
            _logger = logger;
            _aPIFaultLogService = logService;
        }

        /// <summary>
        /// Closes a single date, or — with no date given — the rolling catch-up window
        /// (last 45 days through yesterday). Safe to call repeatedly; every step is idempotent.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> RunDayClose(DateTime? date)
        {
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = date?.ToString("yyyy-MM-dd") ?? "catch-up",
                TransactionMode = TransactionMode.CREATE,
                Username = string.IsNullOrEmpty(UserSession.UserName) ? "TASK_SCHEDULER" : UserSession.UserName,
            };

            try
            {
                var _actedBy = string.IsNullOrEmpty(UserSession.UserName) ? "SYSTEM" : UserSession.UserName;
                var _result = await _attendanceEODService.RunDayClose(date, _actedBy);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Re-runs policy classification over punched records in [from, to] — all employees,
        /// or one when MasterEmployeeId is given. Use after a classification rule is fixed or
        /// a policy is changed so past days follow. Idempotent; deductions re-evaluated.
        /// Bulk mode can be narrowed by DepartmentCode / DesignationCode / LocationCode
        /// (comma separated codes, 'All' = no filter).
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Reclassify(DateTime from, DateTime to, int? MasterEmployeeId,
            string? DepartmentCode = null, string? DesignationCode = null, string? LocationCode = null)
        {
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = $"{from:yyyy-MM-dd}..{to:yyyy-MM-dd} emp={MasterEmployeeId?.ToString() ?? "All"} dept={DepartmentCode ?? "All"} desig={DesignationCode ?? "All"} loc={LocationCode ?? "All"}",
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName,
            };

            try
            {
                if (to.Date < from.Date)
                    return BadRequest(new { message = "The To date must be on or after the From date." });

                var _actedBy = string.IsNullOrEmpty(UserSession.UserName) ? "SYSTEM" : UserSession.UserName;
                var _result = await _attendanceEODService.ReclassifyRange(from, to, MasterEmployeeId, _actedBy, DepartmentCode, DesignationCode, LocationCode);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>Live-derived check (not a stored flag) of whether a date range looks closed — for HR visibility.</summary>
        [HttpGet]
        public async Task<IActionResult> GetDayCloseStatus(DateTime from, DateTime to)
        {
            try
            {
                var _result = await _attendanceEODService.GetDayCloseStatus(from, to);
                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>Still-outstanding attendance-driven salary deductions for one employee
        /// (not yet consumed by a Salary Sheet) — ESS "My Leaves" pending-deduction banner.</summary>
        [HttpGet]
        public async Task<IActionResult> GetPendingSalaryDeductions(int MasterEmployeeId)
        {
            try
            {
                var _result = await _attendanceEODService.GetPendingSalaryDeductions(MasterEmployeeId);
                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>Live "where do I stand" for each of the employee's deduction-rule
        /// counters (Late/HalfDay/ShortLeave/…) this month/leave-year — ESS visibility so a
        /// deduction is never a surprise.</summary>
        [HttpGet]
        public async Task<IActionResult> GetCounterStatus(int MasterEmployeeId)
        {
            try
            {
                var _result = await _attendanceEODService.GetCounterStatus(MasterEmployeeId);
                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
    }
}
