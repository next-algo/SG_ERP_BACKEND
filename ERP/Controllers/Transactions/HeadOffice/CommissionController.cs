using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace ERP.Controllers.Transactions
{
    /// <summary>
    /// Salary Controller
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.TRANSACTION)]
    [ApiController]
    [Authorize]
    [UserSession]
    public class CommissionController : ControllerBase
    {
        private readonly ICommissionService _commissionService;
        private readonly ILogger<SalaryController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="commissionService"></param>
        /// <param name="logger"></param>
        /// <param name="securityLayerService"></param>
        /// <param name="aPIFaultLogService"></param>
        /// <param name="hubContext"></param>
        public CommissionController(ICommissionService commissionService, ILogger<SalaryController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _commissionService = commissionService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        #region FIX COMMISSION
        /// <summary>
        /// Insert New Fix Commission
        /// </summary>
        /// <param name="commission">Commission VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertFixCommission(CommissionHeaderVM commission)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(commission),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(commission.Type, CommissionType.FIX_COMMISSION, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be FXC!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var detail in commission.CommissionDetails)
                {
                    if (string.IsNullOrEmpty(detail.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }
                }
                #endregion

                commission.UserName = UserSession.UserName;

                var result = await _commissionService.Insert(commission);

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
        /// Update Existing Fix Commission
        /// </summary>
        /// <param name="commission">Commission VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateFixCommission(CommissionHeaderVM commission)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(commission),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(commission.Type, CommissionType.FIX_COMMISSION, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be FXC!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var detail in commission.CommissionDetails)
                {
                    if (string.IsNullOrEmpty(detail.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }
                }
                #endregion

                commission.UserName = UserSession.UserName;

                var _result = await _commissionService.Update(commission);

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
        /// Get Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetFixCommission([FromQuery] QueryParameters queryParameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryParameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                var _queryParams = queryParameters.FilterDescription.Split(',');
                if (_queryParams.Length != 2) return BadRequest(new { message = "Invalid Format!" });

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(_queryParams[1], CommissionType.FIX_COMMISSION, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be FXC!" });
                #endregion

                var _result = await _commissionService.Get(queryParameters);

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
                };

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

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
        #endregion

        #region CASH COMMISSION
        /// <summary>
        /// Insert New CASH Commission
        /// </summary>
        /// <param name="commission">Commission VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertCashCommission(CommissionHeaderVM commission)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(commission),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(commission.Type, CommissionType.CASH_COMMISSION, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be CSC!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var detail in commission.CommissionDetails)
                {
                    if (string.IsNullOrEmpty(detail.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }
                }
                #endregion

                commission.UserName = UserSession.UserName;

                var result = await _commissionService.Insert(commission);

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
        /// Update Existing CASH Commission
        /// </summary>
        /// <param name="commission">Commission VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateCashCommission(CommissionHeaderVM commission)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(commission),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(commission.Type, CommissionType.CASH_COMMISSION, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be CSC!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var detail in commission.CommissionDetails)
                {
                    if (string.IsNullOrEmpty(detail.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }
                }
                #endregion

                commission.UserName = UserSession.UserName;

                var _result = await _commissionService.Update(commission);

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
        /// Get Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCashCommission([FromQuery] QueryParameters queryParameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryParameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                var _queryParams = queryParameters.FilterDescription.Split(',');
                if (_queryParams.Length != 2) return BadRequest(new { message = "Invalid Format!" });

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(_queryParams[1], CommissionType.CASH_COMMISSION, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be CSC!" });
                #endregion

                var _result = await _commissionService.Get(queryParameters);

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
                };

                Response.Headers.Append("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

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
        #endregion

    }
}
