using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Repository;
using ERP.Repository.Model.Domain;
using ERP.Service;
using ERP.Service.Services.Complaint;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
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
    public class ComplaintController : ControllerBase
    {
        private readonly IComplaintService _complaintService;
        private readonly ILogger<ComplaintController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// Complaint Controller
        /// </summary>
        /// <param name="complaintService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        public ComplaintController(IComplaintService complaintService, ILogger<ComplaintController> logger, ILogService logService, IHubContext<UsersHub> hubContext)
        {
            _complaintService = complaintService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity Object</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(ComplaintVM Entity)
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

                var _result = await _complaintService.Insert(Entity);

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
        /// Send the "Customer Complaint Message" WhatsApp to the complaint's customer again.
        /// Insert already sends it automatically; use this when that send failed or the number was corrected.
        /// </summary>
        /// <param name="Id">Complaint Id</param>
        /// <returns>WhatsappMessageLogs row - Status 2 = Sent, 3 = Failed (reason in Response.Message)</returns>
        [HttpPost]
        public async Task<IActionResult> SendWhatsappMessage(int Id)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new { Id }),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                var _result = await _complaintService.SendWhatsappMessage(Id, UserSession.UserName);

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
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Entity
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(ComplaintVM Entity)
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

                var _result = await _complaintService.Update(Entity);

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
        /// Get All Customers Complaints with function Tab
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllComplaints([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var (result, totalCount) = await _complaintService.GetAllComplaints(Parameters);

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
        /// Get All Customers Complaints with UpAndDown Function
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetComplaintDetails([FromQuery] GetDetailsParameters Parameters)
        {
            try
            {
                var result = await _complaintService.GetDetails(Parameters);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get All Complaints Status Count
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetComplaintStatusCounts([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var result = await _complaintService.GetComplaintStatusCounts(Parameters);

                var paginationMetadata = new
                {
                    totalCount = result.Count(),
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
        /// Get All Repeated Complaints
        /// </summary>
        /// <param name="InvoiceNo">Enter Invoice Id</param>
        /// <param name="ItemCode">Enter Item Code</param>
        /// <param name="PhoneNumber">Enter Phone Number</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetRepeatedComplaints(int? InvoiceNo, string? ItemCode, string? PhoneNumber)
        {
            try
            {
                var (result, totalCount) = await _complaintService.GetRepeatedComplaints(InvoiceNo, ItemCode, PhoneNumber);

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
        /// Get Te Technician Report
        /// </summary>
        /// <param name="ToDate">MM/dd/yyyy</param>
        /// <param name="FromDate">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        ///  <param name="DaysGap">Days Gap</param>
        ///  <param name="CategoryCode">Category Code</param>
        ///  <param name="CapacityCode">Capacity Code</param>
        ///  <param name="CompanyCode">Company Code</param>
        ///  <param name="TypeCode">Type Code</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> TechnicianAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                return Ok(await _complaintService.TechnicianAgeingReport(FromDate, ToDate, BranchCode, DaysGap, CategoryCode, CapacityCode, CompanyCode, TypeCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
