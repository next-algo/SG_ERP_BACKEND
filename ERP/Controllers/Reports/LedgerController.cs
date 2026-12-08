using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using ERP.Service.Services.HR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Reports
{
    /// <summary>
    /// Ledger Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.REPORTS)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class LedgerController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly ILogger<LedgerController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly IMasterEmployeeService _masterEmployeeService;

        /// <summary>
        /// Ledger Constructor
        /// </summary>
        /// <param name="reportService"></param>
        /// <param name="logger"></param>
        /// <param name="securityLayerService"></param>
        public LedgerController(IReportService reportService, ILogger<LedgerController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext, IMasterEmployeeService masterEmployeeService)
        {
            _reportService = reportService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
            _masterEmployeeService = masterEmployeeService;
        }

        /// <summary>
        /// Get general ledger of account
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="AccountCode">Account Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="TransactionType">Transaction Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GeneralLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TransactionType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    AccountCode = AccountCode,
                    FinancialYear = FinancialYear,
                    TransactionType = TransactionType
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.GeneralLedger(From, To, BranchCode, AccountCode, FinancialYear, TransactionType));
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
        /// ESS "My Advance / My Loan / My Medical": the general ledger of ONE of the logged-in
        /// employee's own account heads. Ownership is verified server-side against the JWT user
        /// (not the branch-access list), so an employee sees their own account even in a branch —
        /// e.g. a Head Office medical head — they otherwise cannot open, and can never pull anyone
        /// else's ledger. The branch-authorization check the plain GeneralLedger runs is therefore
        /// skipped ONLY after ownership is confirmed.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> MyLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TransactionType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                var _owns = await _masterEmployeeService.IsAccountOwnedByUser(UserSession.UserId, AccountCode, BranchCode);
                if (!_owns)
                {
                    // Not the employee's own account — return nothing rather than leaking or erroring.
                    return Ok(new List<LedgerVM>());
                }

                // Ownership confirmed → fetch the ledger directly (no CheckBranches gate).
                return Ok(await _reportService.GeneralLedger(From, To, BranchCode, AccountCode, FinancialYear, TransactionType));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get Item History By Serial Number
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="BranchCode"></param>
        /// <param name="StoreCode"></param>
        /// <param name="SerialNumber"></param>
        /// <param name="SearchType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemHistoryBySerialNumber(DateTime? From, DateTime? To, string BranchCode, string StoreCode, string SerialNumber, string SearchType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    StoreCode = StoreCode,
                    SerialNumber = SerialNumber,
                    SearchType = SearchType,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                ////Model Validations
                //BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.GetItemHistoryBySerialNumber(From, To, BranchCode, StoreCode, SerialNumber, SearchType));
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
        /// Get Employee Salary ledger
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="EmployeeCode">Account Code</param>
        /// <param name="SalaryType">Salary Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SalaryLedger(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    EmployeeCode = EmployeeCode
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.GetSalaryLedgers(From, To, BranchCode, EmployeeCode, SalaryType));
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
        /// Get Employee Salary Summary
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="EmployeeCode">Account Code</param>
        /// <param name="SalaryType">SalaryType</param>
        /// <param name="EmployeeStatus">EmployeeType</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SalarySummary(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType, string EmployeeStatus)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    EmployeeCode = EmployeeCode,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.GetSalarySummary(From, To, BranchCode, EmployeeCode, SalaryType, EmployeeStatus));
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
        /// Get Employee Salary Summary - Group by CNIC
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="EmployeeName">Employee Name</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSalarySummary_GroupByCNIC(DateTime From, DateTime To, string EmployeeName)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _reportService.GetSalarySummary_GroupByCNIC(From, To, EmployeeName));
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
        /// Get Employee Salary Detail - by CNIC
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="employeeCNIC">Employee CNIC</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSalaryDetail_ByCNIC(DateTime From, DateTime To, string employeeCNIC)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    EmployeeCNIC = employeeCNIC,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _reportService.GetSalaryDetail_ByCNIC(From, To, employeeCNIC));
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
        /// Get Employee Salary Detail - by CNIC - For Excel
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="EmployeeName">Employee Name</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSalarySummary_GroupByCNIC_ExcelData(DateTime From, DateTime To, string EmployeeName)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    EmployeeName = EmployeeName,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _reportService.GetSalarySummary_GroupByCNIC_ExcelData(From, To, EmployeeName));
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
        /// Get Control ledger of accounts
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="ControlCode">Control Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="TransactionType">Transaction Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ControlLedger(DateTime From, DateTime To, string BranchCode, string ControlCode, string FinancialYear, string TransactionType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    ControlCode = ControlCode,
                    FinancialYear = FinancialYear,
                    TransactionType = TransactionType
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.ControlLedger(From, To, BranchCode, ControlCode, FinancialYear, TransactionType));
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
        /// Get Control Ledger Detail
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="ControlCode">Control Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="TransactionType">Transaction Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ControlLedgerDetail(DateTime From, DateTime To, string BranchCode, string ControlCode, string FinancialYear, string TransactionType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    ControlCode = ControlCode,
                    FinancialYear = FinancialYear,
                    TransactionType = TransactionType
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.ControlLedgerDetail(From, To, BranchCode, ControlCode, FinancialYear, TransactionType));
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
        /// Control Group Ledger (STM-1431): Control Ledger of every control code in the chosen group(s)
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="ControlGroupCode">Control Group Code(s), comma separated</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="TransactionType">Transaction Type</param>
        [HttpGet]
        public async Task<IActionResult> ControlGroupLedger(DateTime From, DateTime To, string BranchCode, string ControlGroupCode, string FinancialYear, string TransactionType)
        {
            return await RunControlGroupLedger(From, To, BranchCode, ControlGroupCode, FinancialYear, TransactionType,
                (branchCode) => _reportService.ControlGroupLedger(From, To, branchCode, ControlGroupCode, FinancialYear, TransactionType));
        }

        /// <summary>
        /// Control Group Detail Ledger (STM-1431): Control Detail Ledger of every control code in the chosen group(s)
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="ControlGroupCode">Control Group Code(s), comma separated</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="TransactionType">Transaction Type</param>
        [HttpGet]
        public async Task<IActionResult> ControlGroupLedgerDetail(DateTime From, DateTime To, string BranchCode, string ControlGroupCode, string FinancialYear, string TransactionType)
        {
            return await RunControlGroupLedger(From, To, BranchCode, ControlGroupCode, FinancialYear, TransactionType,
                (branchCode) => _reportService.ControlGroupLedgerDetail(From, To, branchCode, ControlGroupCode, FinancialYear, TransactionType));
        }

        /// <summary>
        /// Branch check, fault log and error reply shared by the two Control Group ledgers.
        /// </summary>
        private async Task<IActionResult> RunControlGroupLedger(DateTime From, DateTime To, string BranchCode, string ControlGroupCode, string FinancialYear, string TransactionType,
                                                                Func<string, Task<List<LedgerVM>>> report)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    ControlGroupCode = ControlGroupCode,
                    FinancialYear = FinancialYear,
                    TransactionType = TransactionType
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await report(BranchCode));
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
        /// Get Bank Register
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="AccountCode">Account Code</param>
        /// <param name="FinancialYear">Account Code</param>
        /// <param name="TransactionType">Transaction Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BankRegister(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TransactionType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    AccountCode = AccountCode,
                    FinancialYear = FinancialYear,
                    TransactionType = TransactionType
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.BankRegister(From, To, BranchCode, AccountCode, FinancialYear, TransactionType));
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
        /// Get supplier ledger
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="AccountCode">Account Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="TransactionType">Transaction Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SupplierLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear, string TransactionType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    AccountCode = AccountCode,
                    FinancialYear = FinancialYear,
                    TransactionType = TransactionType
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.SupplierLedger(From, To, BranchCode, AccountCode, FinancialYear, TransactionType));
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
        /// Get Item ledger
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="ItemCode">Item Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="TransactionType">Transaction Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemLedger(DateTime From, DateTime To, string BranchCode, string StoreCode, string ItemCode, string TransactionType, string FinancialYear)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    StoreCode = StoreCode,
                    ItemCode = ItemCode,
                    FinancialYear = FinancialYear,
                    TransactionType = TransactionType
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.ItemLedger(From, To, BranchCode, StoreCode, ItemCode, TransactionType, FinancialYear));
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
        /// Get Installment ledger
        /// </summary>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="AccountCode">Account Code</param>

        /// <summary>
        /// Get Mobile ledger
        /// </summary>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="Search">Search</param>

        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetMobileLedger(string BranchCode, string Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    BranchCode = BranchCode,
                    Search = Search,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.GetMobileLedger(BranchCode, Search));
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
        /// Get Serial Number Ledger
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="SerialNumber"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSerialNumberLedger(DateTime From, DateTime To, string SerialNumber, string CompanyCode, string CategoryCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From,
                    To,
                    SerialNumber
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _reportService.SerialNumberLedger(From, To, SerialNumber, CompanyCode, CategoryCode));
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
        /// Cash Book Ledger
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Branch Code</param>
        /// <param name="AccountCode">Account Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CashBookLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    BranchCode = BranchCode,
                    AccountCode = AccountCode,
                    FinancialYear = FinancialYear,
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };
            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.CashBookLedger(From, To, BranchCode, AccountCode, FinancialYear));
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
