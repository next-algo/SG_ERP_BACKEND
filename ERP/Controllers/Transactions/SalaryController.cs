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
    public class SalaryController : ControllerBase
    {
        private readonly IHeaderService _headerService;
        private readonly ILogger<SalaryController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="headerService"></param>
        /// <param name="logger"></param>
        /// <param name="securityLayerService"></param>
        /// <param name="aPIFaultLogService"></param>
        /// <param name="hubContext"></param>
        public SalaryController(IHeaderService headerService, ILogger<SalaryController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _headerService = headerService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Insert New Salary
        /// </summary>
        /// <param name="salary">Header VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(SalaryVM salary)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salary),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                //return BadRequest(new { message = "Salary Module is Under Maintenance!" });

                #region BRANCH SECURITY CHECK
                if (salary.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                salary.BranchCode = await _securityLayerService.CheckBranches(salary.BranchCode, UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(salary.Type, TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in salary.Details)
                {
                    if (string.IsNullOrEmpty(item.EmployeeCode))
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }

                    if (item.EmployeeDay > 30 || item.EmployeeDay < 0)
                    {
                        throw new Exception($"Invalid Employee ({item.EmployeeCode}) Days !");
                    }

                    if (item.TotalAdvanceAmount > 0)
                    {
                        if (item.TotalAdvanceAmount > item.AdvanceAmount && item.AdvanceAmount < (item.SalaryAmount + item.IncentiveAmount) * 0.1)
                        {
                            throw new Exception($"Advance Deduction should atleast 10% of Gross Amount - Employee ({item.EmployeeCode}) !");
                        }
                    }
                }
                #endregion

                salary.UserName = UserSession.UserName;

                var result = await _headerService.InsertSalary(salary);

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
        /// Update Existing Salary
        /// </summary>
        /// <param name="salary">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(SalaryVM salary)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salary),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                if (salary.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                salary.BranchCode = await _securityLayerService.CheckBranches(salary.BranchCode, UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(salary.Type, TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in salary.Details)
                {
                    if (string.IsNullOrEmpty(item.EmployeeCode))
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }

                    if (item.EmployeeDay > 30 || item.EmployeeDay < 0)
                    {
                        throw new Exception($"Invalid Employee ({item.EmployeeCode}) Days !");
                    }

                    if (item.TotalAdvanceAmount > 0)
                    {
                        if (item.TotalAdvanceAmount > item.AdvanceAmount && item.AdvanceAmount < item.GrossAmount * 0.1)
                        {
                            throw new Exception($"Advance Deduction should atleast 10% of Gross Amount - Employee ({item.EmployeeCode}) !");
                        }
                    }
                }
                #endregion

                salary.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateSalary(salary);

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
        public async Task<IActionResult> Get([FromQuery] QueryParameters queryParameters)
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
                if (string.Compare(_queryParams[1], TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                var _result = await _headerService.GetSalaries(queryParameters);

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

        /// <summary>
        /// Delete Existing Salary
        /// </summary>
        /// <param name="salary">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Delete(SalaryVM salary)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salary),
                TransactionMode = TransactionMode.DELETE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                if (salary.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                salary.BranchCode = await _securityLayerService.CheckBranches(salary.BranchCode, UserSession);
                #endregion

                #region TYPE CHECK
                if (string.Compare(salary.Type, TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in salary.Details)
                {
                    if (string.IsNullOrEmpty(item.EmployeeCode))
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }

                    if (item.EmployeeDay > 30 || item.EmployeeDay < 0)
                    {
                        throw new Exception($"Invalid Employee ({item.EmployeeCode}) Days !");
                    }

                    if (item.TotalAdvanceAmount > 0)
                    {
                        if (item.TotalAdvanceAmount > item.AdvanceAmount && item.AdvanceAmount < item.SalaryAmount * 0.1)
                        {
                            throw new Exception($"Advance Deduction should atleast 10% - Employee ({item.EmployeeCode}) !");
                        }
                    }
                }
                #endregion

                salary.Status = (int)Status.Deleted;
                salary.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateSalary(salary);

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
        /// Get Head Office Sale
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetHeadOfficeSale(string monthName)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    monthName = monthName,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _result = new { saleAmount = await _headerService.GetHeadOfficeSale(monthName) };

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
        /// Insert New Salary Welfare
        /// </summary>
        /// <param name="salary">Header VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertSalaryWelfare(SalaryWelfareVM salary)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salary),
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
                if (string.Compare(salary.Type, TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in salary.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.EmployeeCode) && item.DebitAmount > 0)
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }
                }
                #endregion

                salary.UserName = UserSession.UserName;

                var result = await _headerService.InsertSalaryWelfare(salary);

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
        /// Update Existing Salary Welfare
        /// </summary>
        /// <param name="salary">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateSalaryWelfare(SalaryWelfareVM salary)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salary),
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
                if (string.Compare(salary.Type, TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in salary.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.EmployeeCode) && item.DebitAmount > 0)
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }
                }
                #endregion

                salary.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateSalaryWelfare(salary);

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
        public async Task<IActionResult> GetSalaryWelfare([FromQuery] QueryParameters queryParameters)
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
                if (string.Compare(_queryParams[1], TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                var _result = await _headerService.GetSalariesWelfare(queryParameters);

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



        /// <summary>
        /// Insert New Salary Welfare
        /// </summary>
        /// <param name="salary">Header VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertSalaryExtraWelfare(SalaryExtraWelfareVM salary)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salary),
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
                if (string.Compare(salary.Type, TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in salary.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.EmployeeCode) && item.DebitAmount > 0)
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }
                }
                #endregion

                salary.UserName = UserSession.UserName;

                var result = await _headerService.InsertSalaryExtraWelfare(salary);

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
        /// Update Existing Salary Welfare
        /// </summary>
        /// <param name="salary">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateSalaryExtraWelfare(SalaryExtraWelfareVM salary)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salary),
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
                if (string.Compare(salary.Type, TransactionType.SLY, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SLY!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in salary.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.EmployeeCode) && item.DebitAmount > 0)
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }
                }
                #endregion

                salary.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateSalaryExtraWelfare(salary);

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

    }
}
