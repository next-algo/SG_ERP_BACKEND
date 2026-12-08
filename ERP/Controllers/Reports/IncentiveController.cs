using DinkToPdf.Contracts;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Header;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Reports
{
    /// <summary>
    /// Incentive Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.REPORTS)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    //[Authorize]
    //[UserSession]
    public class IncentiveController : ControllerBase
    {
        private readonly IIncentiveService _incentiveService;
        private readonly ILogger<IncentiveController> _logger;
        private readonly IConverter _converter;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// Incentive Controller Constructor
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="converter"></param>
        /// <param name="securityLayerService"></param>
        /// <param name="incentiveService"></param>
        /// <param name="aPIFaultLogService"></param>
        /// <param name="hubContext"></param>
        public IncentiveController(
            ILogger<IncentiveController> logger,
            IConverter converter,
            ISecurityLayerService securityLayerService,
            IIncentiveService incentiveService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _logger = logger;
            _converter = converter;
            _securityLayerService = securityLayerService;
            _incentiveService = incentiveService;
            _hubContext = hubContext;
            _aPIFaultLogService = aPIFaultLogService;
        }

        /// <summary>
        /// Get Incentive Of Company CategoryWise
        /// </summary>
        /// <param name="queryParameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetIncentiveOfCompany_CategoryWise([FromQuery] IncentiveQueryParameters queryParameters)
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
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.GetIncentiveOfCompany_CategoryWise(queryParameters);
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
        /// Get Incentive Of Company Item Wise
        /// </summary>
        /// <param name="queryParameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetIncentiveOfCompany_ItemWise([FromQuery] IncentiveQueryParameters queryParameters)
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
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.GetIncentiveOfCompany_ItemWise(queryParameters);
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
        /// Get Incentive Of Company - Purchase Wise
        /// </summary>
        /// <param name="queryParameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetIncentiveOfCompany_PurchaseWise([FromQuery] IncentiveQueryParameters queryParameters)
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
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.GetIncentiveOfCompany_PurchaseWise(queryParameters);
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
        /// Get Incentive Of Company - Sale Wise
        /// </summary>
        /// <param name="queryParameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetIncentiveOfCompany_SaleWise([FromQuery] IncentiveQueryParameters queryParameters)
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
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.GetIncentiveOfCompany_SaleWise(queryParameters);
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
        /// Insert Automated JV For Incentive
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertAutomatedJVForIncentive(IncentiveAutoJVVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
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

                #region Ledger Checking

                if (header.IncentiveReport == null || header.IncentiveReport.Count == 0)
                    throw new Exception("Empty Data!");

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _incentiveService.InsertAutomatedJVForIncentive(header);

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
        /// Update Automated JV For Incentive
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdateAutomatedJVForIncentive(IncentiveAutoJVVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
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

                #region Ledger Checking

                if (header.IncentiveReport == null || header.IncentiveReport.Count == 0)
                    throw new Exception("Empty Data!");

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _incentiveService.UpdateAutomatedJVForIncentive(header);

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
        /// GetIncentiveJVs
        /// </summary>
        /// <param name="companyCode"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetIncentiveJVs(string companyCode, string status)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    companyCode,
                    status
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.GetIncentiveJVs(companyCode, status);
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
        /// Insert Automated JV For Incentive
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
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

                #region Ledger Checking

                if (header.Ledgers == null || header.Ledgers.Count == 0)
                    throw new Exception("Empty Data!");

                foreach (var ledger in header.Ledgers)
                {
                    if (ledger.Amount != 0 && string.IsNullOrEmpty(ledger.DebitAccount))
                        throw new Exception($"Please Select Debit Account of Account {ledger.CreditAccount}");
                }

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _incentiveService.InsertIncentiveReceivableJV(header);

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
        /// Get Incentive Receiving JV Details
        /// </summary>
        /// <param name="jVEntryId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetIncentiveReceivingJVDetails(int jVEntryId)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    jVEntryId
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.GetIncentiveReceivingJVDetails(jVEntryId);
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
        /// Save As Draft Automated JV For Incentive
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> SaveAsDraftIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(header),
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

                #region Ledger Checking

                if (header.Ledgers == null || header.Ledgers.Count == 0)
                    throw new Exception("Empty Data!");

                foreach (var ledger in header.Ledgers)
                {
                    if (ledger.Amount != 0 && string.IsNullOrEmpty(ledger.DebitAccount))
                        throw new Exception($"Please Select Debit Account of Account {ledger.CreditAccount}");
                }

                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _incentiveService.SaveAsDraftIncentiveReceivableJV(header);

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
        /// Incentive Comparison Report Company Wise
        /// </summary>
        /// <param name="FromDate"></param>
        /// <param name="ToDate"></param>
        /// <param name="CompanyCode"></param>
        /// <param name="IncentiveCategory"></param>
        /// <param name="IsAnnualIncentiveRequired"></param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> IncentiveComparisonReport_CompanyWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    FromDate,
                    ToDate,
                    CompanyCode,
                    IncentiveCategory
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.IncentiveComparisonReport_CompanyWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired, SeriesCode);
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
        /// Incentive Comparison Report Incentive Category Wise
        /// </summary>
        /// <param name="FromDate"></param>
        /// <param name="ToDate"></param>
        /// <param name="CompanyCode"></param>
        /// <param name="IncentiveCategory"></param>
        /// <param name="IsAnnualIncentiveRequired"></param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> IncentiveComparisonReport_IncentiveCategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    FromDate,
                    ToDate,
                    CompanyCode,
                    IncentiveCategory
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.IncentiveComparisonReport_IncentiveCategoryWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired, SeriesCode);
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
        /// Incentive Comparison Report Incentive Type Wise
        /// </summary>
        /// <param name="FromDate"></param>
        /// <param name="ToDate"></param>
        /// <param name="CompanyCode"></param>
        /// <param name="IncentiveCategory"></param>
        /// <param name="IsAnnualIncentiveRequired"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> IncentiveComparisonReport_IncentiveTypeWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    FromDate,
                    ToDate,
                    CompanyCode,
                    IncentiveCategory
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.IncentiveComparisonReport_IncentiveTypeWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired);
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
        /// Incentive Comparison Report Category Wise
        /// </summary>
        /// <param name="FromDate"></param>
        /// <param name="ToDate"></param>
        /// <param name="CompanyCode"></param>
        /// <param name="IncentiveCategory"></param>
        /// <param name="IsAnnualIncentiveRequired"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> IncentiveComparisonReport_CategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    FromDate,
                    ToDate,
                    CompanyCode,
                    IncentiveCategory
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.IncentiveComparisonReport_CategoryWise(FromDate, ToDate, CompanyCode, IncentiveCategory, IsAnnualIncentiveRequired);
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
        /// Get Raw Data of Incentive History
        /// </summary>
        /// <param name="HeaderId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllRawDataOfIncentive(int HeaderId)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    HeaderId
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                var _result = await _incentiveService.GetAllRawData(HeaderId);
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
