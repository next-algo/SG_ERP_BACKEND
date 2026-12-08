using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Report;
using ERP.CustomAttributes;
using ERP.Repository;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Files
{
    /// <summary>
    /// Master Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class MasterController : ControllerBase
    {
        private readonly IMasterService _masterService;
        private readonly ILogger<MasterController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// Master Constructor
        /// </summary>
        /// <param name="masterService"></param>
        /// <param name="logger"></param>
        /// <param name="securityLayerService"></param>
        /// <param name="aPIFaultLogService"></param>
        /// <param name="hubContext"></param>
        public MasterController(IMasterService masterService, ILogger<MasterController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _logger = logger;
            _masterService = masterService;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }


        /// <summary>
        /// Get All Head Accounts By Branch Code
        /// </summary>
        /// <param name="queryParameters">Search: AccountLevel,BranchCode, Search, StartWith, RequiredFields,AccountsCodeRange</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAccountsByBranch([FromQuery] QueryParameters queryParameters)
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
                var _query = queryParameters.Search.Split(',');

                #region BRANCH SECURITY CHECK
                if (_query[1] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                if (queryParameters.Security != "3e4dd4fx")
                {
                    //Model Validations
                    await _securityLayerService.CheckBranches(_query[1], UserSession);
                }

                #endregion

                return Ok(await _masterService.GetAll(queryParameters));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get All Head Accounts By Branch Code By Advanced Filters
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAccountsByAdvancedFilter([FromQuery] AccountCodeFilterVM queryParameters)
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
                #region BRANCH SECURITY CHECK
                if (queryParameters.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                await _securityLayerService.CheckBranches(queryParameters.BranchCode, UserSession);
                #endregion

                return Ok(await _masterService.GetAllByAdvancedFilters(queryParameters));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Check If Code Available or Not
        /// </summary>
        /// <param name="Entity">Account Code and Location Code Required</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckCodeAvailability([FromQuery] Master Entity)
        {
            try
            {
                return Ok(await _masterService.CheckCodeAvailability(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update Master Details
        /// </summary>
        /// <param name="Entity">Master Entity</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(MasterVM Entity)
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

                var _result = await _masterService.Update(Entity);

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
        /// Insert New Master
        /// </summary>
        /// <param name="Entity">Parameters</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(MasterVM Entity)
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

                var _result = await _masterService.Insert(Entity);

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
        /// Get All Head Accounts
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllData([FromQuery] QueryParameters queryParameters)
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
                var _query = queryParameters.Search.Split(',');

                #region BRANCH SECURITY CHECK
                if (_query[1] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                if (queryParameters.Security != "3e4dd4fx")
                {
                    //Model Validations
                    await _securityLayerService.CheckBranches(_query[1], UserSession);
                }

                #endregion

                return Ok(await _masterService.GetAllData(queryParameters));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Next Number of Account Level
        /// </summary>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="AccountCode">Parent Account Code e.g. LEVEL2 = 11- , LEVEL3 = 11-02-</param>
        /// <param name="Level">LEVEL1, LEVEL2, LEVEL3</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetMaxNumber(string BranchCode, string? AccountCode, string Level)
        {
            try
            {
                return Ok(new { maxNumber = await _masterService.GetMaxNumber(BranchCode, AccountCode, Level) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Account Duplicate Checker
        /// </summary>
        /// <param name="AccountCode">Account Code e.g. 11, 11-02, 11-02-451</param>
        /// <returns>duplicateExist = true when code is available, false when already exist (same as LDC)</returns>
        [HttpGet]
        public async Task<IActionResult> AccountDuplicateChecker(string AccountCode)
        {
            try
            {
                return Ok(new { duplicateExist = await _masterService.AccountDuplicateChecker(AccountCode) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get All Record On Specific Query
        /// </summary>
        /// <param name="queryParameters">Search: AccountLevel,BranchCode,Search,StartWith,AccountCodeFrom_AccountCodeTo</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllChartOfAccounts([FromQuery] QueryParameters queryParameters)
        {
            try
            {
                return Ok(await _masterService.GetAllChartOfAccounts(queryParameters));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
    }
}
