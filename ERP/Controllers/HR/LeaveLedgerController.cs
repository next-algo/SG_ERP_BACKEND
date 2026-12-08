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
    /// LeaveLedger Controller — leave balance engine (yearly allocation, balance cards,
    /// ledger statement). Debit/CreditBack rows are written by the leave approval flow.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class LeaveLedgerController : ControllerBase
    {
        private readonly ILeaveLedgerService _leaveLedgerService;
        private readonly ILogger<LeaveLedgerController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// LeaveLedger Controller
        /// </summary>
        /// <param name="leaveLedgerService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        public LeaveLedgerController(ILeaveLedgerService leaveLedgerService, ILogger<LeaveLedgerController> logger, ILogService logService, IHubContext<UsersHub> hubContext)
        {
            _leaveLedgerService = leaveLedgerService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Credit the yearly quota (+ carry forward) of every recurring leave type to every
        /// employee for the given year. Idempotent — safe to run again; only fills gaps.
        /// </summary>
        /// <param name="Year">The leave year to allocate (e.g. 2026)</param>
        /// <returns>Number of ledger rows written</returns>
        [HttpPost]
        public async Task<IActionResult> RunYearAllocation([FromQuery] int Year)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Year),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                if (Year < 2020 || Year > DateTime.UtcNow.Year + 1)
                {
                    throw new Exception($"Year '{Year}' is out of the allowed range!");
                }

                var _rowsWritten = await _leaveLedgerService.RunYearAllocation(Year, UserSession.UserName);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(new { rowsWritten = _rowsWritten, message = $"{_rowsWritten} ledger entries written for {Year}." });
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
        /// Balance cards for one employee: one row per active leave type
        /// (quota / used / pending-blocked / available).
        /// </summary>
        /// <param name="MasterEmployeeId">MasterEmployees.Id of the employee</param>
        /// <returns></returns>
        /// <summary>
        /// Current leave year (Global Settings start month) and whether the start month is
        /// locked because leaves are already allocated — for the settings screen.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetLeaveYearInfo()
        {
            try
            {
                return Ok(await _leaveLedgerService.GetLeaveYearInfo());
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetBalance([FromQuery] int MasterEmployeeId)
        {
            try
            {
                var result = await _leaveLedgerService.GetBalance(MasterEmployeeId);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// The raw ledger statement of one employee (audit trail behind the balance card).
        /// </summary>
        /// <param name="MasterEmployeeId">MasterEmployees.Id of the employee</param>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetLedgerEntries([FromQuery] int MasterEmployeeId, [FromQuery] QueryParameters Parameters)
        {
            try
            {
                var (result, totalCount) = await _leaveLedgerService.GetLedgerEntries(MasterEmployeeId, Parameters);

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
        /// HR Leave Dashboard's company-wide balance grid — one row per employee for a single
        /// leave type and leave year, with location / department filters. Column totals over the
        /// whole filtered set come back in the X-Pagination header (totals).
        /// </summary>
        /// <param name="LeaveTypeId">The leave type to report on.</param>
        /// <param name="Year">Leave year (the calendar year it starts in); current when omitted.</param>
        /// <param name="DepartmentName">Department as shown; "__none__" = not tagged.</param>
        /// <param name="LocationName">Location as shown; "__none__" = not tagged.</param>
        /// <param name="Parameters"></param>
        [HttpGet]
        public async Task<IActionResult> GetBalanceReport([FromQuery] int LeaveTypeId, [FromQuery] int? Year, [FromQuery] string? DepartmentName,
            [FromQuery] string? LocationName, [FromQuery] QueryParameters Parameters)
        {
            try
            {
                var (result, totalCount, totals) = await _leaveLedgerService.GetBalanceReport(
                    new LeaveBalanceReportFilterVM { LeaveTypeId = LeaveTypeId, Year = Year, DepartmentName = DepartmentName, LocationName = LocationName },
                    Parameters);

                var paginationMetadata = new
                {
                    totalCount = totalCount,
                    totals = totals
                };

                // camelCase so the nested totals read like the JSON body (opening, available…).
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata,
                    new JsonSerializerSettings { ContractResolver = new Newtonsoft.Json.Serialization.CamelCasePropertyNamesContractResolver() }));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Balance report drop-downs: department / location names tagged on employees, with counts.</summary>
        [HttpGet]
        public async Task<IActionResult> GetReportFilterOptions()
        {
            try
            {
                return Ok(await _leaveLedgerService.GetReportFilterOptions());
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        // ═══════════════ Opening balance (HR go-live) + adjustments ═══════════════

        /// <summary>
        /// Opening Balance screen: one row per employee (eligible at the cut-off date), one
        /// cell per leave type that takes an opening, with source / lock state and chip counts.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetOpeningGrid([FromQuery] LeaveOpeningGridParameters Parameters)
        {
            try
            {
                return Ok(await _leaveLedgerService.GetOpeningGrid(Parameters));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Save opening cells (grid inline edit / Excel import). DryRun = true validates and
        /// returns the preview without saving. Rows with errors are skipped.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> SaveOpenings(LeaveOpeningSaveVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            Entity.UserName = UserSession.UserName;

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new { Entity.Source, Entity.DryRun, Count = Entity.Entries?.Count }),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                var _result = await _leaveLedgerService.SaveOpenings(Entity);

                if (Constants.REQUIRED_DONE_API_LOGS && !Entity.DryRun)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message });
            }
        }

        /// <summary>
        /// Pre-filled Excel template of the current filter (all eligible employees by default):
        /// styled, with per-column validation (days / Yes-No), locked cells marked, and a
        /// "How to fill" sheet.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DownloadOpeningTemplate([FromQuery] LeaveOpeningGridParameters Parameters)
        {
            try
            {
                var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
                Parameters.Skip = 0;
                Parameters.PageCount = int.MaxValue;
                var _grid = await _leaveLedgerService.GetOpeningGrid(Parameters);
                if (!_grid.LiveFrom.HasValue)
                    throw new Exception("Set 'HR Live From' in Global Settings first.");
                if (_grid.Types.Count == 0)
                    throw new Exception("No active leave type takes an opening balance.");

                var _bytes = LeaveOpeningExcel.BuildTemplate(_grid, UserSession.UserName);
                return File(_bytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    $"Leave Opening Balance - {_grid.Cutoff:dd MMM yyyy}.xlsx");
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Import step 1: read an uploaded template and return the PREVIEW (nothing saved).
        /// File-format problems come back as error rows (row number + reason); every readable
        /// cell then runs through the same validation as the grid (SaveOpenings DryRun).
        /// Entries = what to send to SaveOpenings (Source = Excel import) on confirm.
        /// </summary>
        [HttpPost]
        [RequestSizeLimit(LeaveOpeningExcel.MAX_FILE_BYTES + 64 * 1024)]
        public async Task<IActionResult> PreviewOpeningExcel(IFormFile File)
        {
            try
            {
                var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

                if (File == null || File.Length == 0)
                    throw new Exception("Choose the filled template (.xlsx) to upload.");
                if (!string.Equals(Path.GetExtension(File.FileName), ".xlsx", StringComparison.OrdinalIgnoreCase))
                    throw new Exception("Only .xlsx files are accepted — use the downloaded template.");
                if (File.Length > LeaveOpeningExcel.MAX_FILE_BYTES)
                    throw new Exception("The file is larger than 5 MB — this doesn't look like the opening balance template.");

                var _context = await _leaveLedgerService.GetOpeningGrid(new LeaveOpeningGridParameters { PageCount = 1 });
                if (!_context.LiveFrom.HasValue)
                    throw new Exception("Set 'HR Live From' in Global Settings first.");

                using var _ms = new MemoryStream();
                await File.CopyToAsync(_ms);
                _ms.Position = 0;
                var (_entries, _readErrors, _rowsRead) = LeaveOpeningExcel.Read(_ms, _context.Types);

                if (_rowsRead == 0)
                    throw new Exception("No employee rows found in the file.");

                var _result = _entries.Count > 0
                    ? await _leaveLedgerService.SaveOpenings(new LeaveOpeningSaveVM
                    {
                        Entries = _entries,
                        Source = LeaveOpeningSource.Import,
                        DryRun = true,
                        UserName = UserSession.UserName,
                    })
                    : new LeaveOpeningSaveResultVM();

                _result.Rows.AddRange(_readErrors);
                _result.Rows = _result.Rows.OrderBy(x => x.RowNo ?? int.MaxValue).ThenBy(x => x.LeaveTypeName).ToList();
                _result.ErrorCount = _result.Rows.Count(x => x.Result == "Error");
                _result.RowsRead = _rowsRead;
                _result.Saved = false;

                // Only cells that would actually change something go back for the import.
                var _good = _result.Rows
                    .Where(x => x.Result == "New" || x.Result == "Changed")
                    .Select(x => (x.RowNo, x.LeaveTypeId))
                    .ToHashSet();
                _result.Entries = _entries.Where(e => _good.Contains((e.RowNo, e.LeaveTypeId))).ToList();

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Before go-live only: remove every opening balance (test run / wrong import) and
        /// restore the allocations they replaced. Refused once HR is live or leave is posted.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> ClearOpenings()
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = "ClearOpenings",
                TransactionMode = TransactionMode.DELETE,
                Username = UserSession.UserName
            };

            try
            {
                var _removed = await _leaveLedgerService.ClearOpenings(UserSession.UserName);

                // Always logged — a bulk clear should leave a trace even when done-logs are off.
                _apiLogObject.Status = 'D';
                _apiLogObject.Data = $"ClearOpenings: {_removed} opening row(s) removed";
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);

                return Ok(new { removed = _removed });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                return BadRequest(new { message = ex?.Message });
            }
        }

        /// <summary>HR correction of a leave balance: + / − days with a mandatory reason.</summary>
        [HttpPost]
        public async Task<IActionResult> Adjust(LeaveAdjustVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            Entity.UserName = UserSession.UserName;

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                var _result = await _leaveLedgerService.Adjust(Entity);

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
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message });
            }
        }

        /// <summary>Every opening / adjustment entry of one employee (history popup).</summary>
        [HttpGet]
        public async Task<IActionResult> GetOpeningHistory([FromQuery] int MasterEmployeeId)
        {
            try
            {
                return Ok(await _leaveLedgerService.GetOpeningHistory(MasterEmployeeId));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
