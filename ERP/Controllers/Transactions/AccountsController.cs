using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Header;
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
    /// Voucher Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.TRANSACTION)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class AccountsController : Controller
    {
        private readonly IHeaderService _headerService;
        private readonly ILogger<AccountsController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// Transaction Controller
        /// </summary>
        /// <param name="headerService"></param>
        /// <param name="logger"></param>
        /// <param name="securityLayerService"></param>
        /// <param name="aPIFaultLogService"></param>
        /// <param name="hubContext"></param>
        public AccountsController(IHeaderService headerService, ILogger<AccountsController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _headerService = headerService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Create new Voucher
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(VoucherHeaderVM header)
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
                if (header.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                header.BranchCode = await _securityLayerService.CheckBranches(header.BranchCode, UserSession);
                #endregion

                #region Ledger Checking

                if (header.Ledgers == null || header.Ledgers.Count == 0)
                    throw new Exception("Empty Voucher Cannot be Saved!");

                foreach (var item in header.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.AccountCode) || item.AccountCode.Length != 9 || item.AccountCode.Contains("_"))
                        throw new Exception($"Invalid Account Code {item.AccountCode}");

                    if (string.IsNullOrEmpty(item.Description))
                        throw new Exception($"Account Description Cannot be Empty - {item.AccountCode}");
                }
                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _headerService.InsertVoucher(header);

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

                if (_queryParams.Length != 2) throw new Exception("Invalid Query!");

                if (_queryParams[0] is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);
                #endregion

                var _result = await _headerService.GetVoucher(queryParameters);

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
        /// Update Existing Voucher
        /// </summary>
        /// <param name="header">Header Object</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(VoucherHeaderVM header)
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
                if (header.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                header.BranchCode = await _securityLayerService.CheckBranches(header.BranchCode, UserSession);
                #endregion

                #region Ledger Checking

                if (header.Ledgers == null || header.Ledgers.Count == 0)
                    throw new Exception("Empty Voucher Cannot be Saved!");

                foreach (var item in header.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.AccountCode) || item.AccountCode.Length != 9 || item.AccountCode.Contains("_"))
                        throw new Exception($"Invalid Account Code {item.AccountCode}");

                    if (string.IsNullOrEmpty(item.Description))
                        throw new Exception($"Account Description Cannot be Empty - {item.AccountCode}");
                }
                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateVoucher(header);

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
        /// Create new HO Payment
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> HOPaymentInsert(HOPaymentVM header)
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
                if (header.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                header.BranchCode = await _securityLayerService.CheckBranches(header.BranchCode, UserSession);
                #endregion

                //var _result = new { TransactionNumber = await _headerService.HOPaymentInsert(header, UserSession) };

                var _result = await _headerService.HOPaymentInsert(header, UserSession);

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
        /// Get Payment Receive Status
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPaymentReceiveStatus(DateTime From, DateTime To, string PaymentNature, string Type, string Search, string BranchCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    From = From,
                    To = To,
                    Type = Type,
                    Search = Search,
                    PaymentNature = PaymentNature,
                }),
                TransactionMode = TransactionMode.READ,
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

                var _result = await _headerService.GetPaymentReceiveStatus(From, To, PaymentNature, Type, Search, BranchCode);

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
        /// Get Current Balance of Account
        /// </summary>
        /// <param name="BranchCode"></param>
        /// <param name="AccountCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAccountBalance(string BranchCode, string AccountCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    BranchCode = BranchCode,
                    AccountCode = AccountCode
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);
                #endregion

                var _result = await _headerService.GetAccountBalance(BranchCode, AccountCode, _FinancialYear.GetCurrentFinancialYear());

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(new { balance = _result });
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
        /// Automated JV For Employee All Commissions
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertAutomatedJVForEmployeeAllCommission(CommissionAutoJVVM header)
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
                if (header.EmployeeCommissionAutoJVVMs.FirstOrDefault().BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                await _securityLayerService.CheckBranches(header.EmployeeCommissionAutoJVVMs.FirstOrDefault().BranchCode, UserSession);
                #endregion

                #region Ledger Checking

                if (header.EmployeeCommissionAutoJVVMs == null || header.EmployeeCommissionAutoJVVMs.Count == 0)
                    throw new Exception("Empty Data!");

                foreach (var employee in header.EmployeeCommissionAutoJVVMs)
                {
                    if (string.IsNullOrEmpty(employee.EmpCode) || employee.EmpCode.Length != 3)
                        throw new Exception($"Invalid Employee Code {employee.EmpCode}");

                    if (employee.Total == 0 || employee.Total == null)
                        throw new Exception($"Invalid Commission Data of Employee {employee.EmpCode}");
                }
                #endregion

                header.UserName = UserSession.UserName;

                #region Date Checking

                if (header.Month != _DateTime.Now().AddMonths(-1).Month - 1)
                {
                    throw new Exception($"You cannot add Commission JV Voucher of previous month!");
                }

                if (header.Month == _DateTime.Now().Month - 1)
                {
                    throw new Exception($"You cannot add Commission JV Voucher of current month!");
                }
                #endregion

                var _result = await _headerService.InsertAutomatedJVForEmployeeAllCommission(header);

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
        /// Automated JV For Employee All Commissions
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertAutomatedJVForEmployeeAllCommission_Branchwise(CommissionAutoJVVM header)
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

                if (header.EmployeeCommissionAutoJVBranchWiseVMs == null || header.EmployeeCommissionAutoJVBranchWiseVMs.Count == 0)
                    throw new Exception("Empty Data!");

                foreach (var branch in header.EmployeeCommissionAutoJVBranchWiseVMs)
                {
                    if (string.IsNullOrEmpty(branch.BranchAccountCode))
                        throw new Exception($"Invalid Branch Account Code.");

                    if (branch.Total == 0 || branch.Total == null)
                        throw new Exception($"Invalid Commission Data of Branch {branch.BranchAccountCode}");
                }
                #endregion

                header.UserName = UserSession.UserName;

                #region Date Checking

                if (header.Month != _DateTime.Now().AddMonths(-1).Month - 1)
                {
                    throw new Exception($"You cannot add Commission JV Voucher of previous month!");
                }

                if (header.Month == _DateTime.Now().Month - 1)
                {
                    throw new Exception($"You cannot add Commission JV Voucher of current month!");
                }
                #endregion

                var _result = await _headerService.InsertAutomatedJVForEmployeeAllCommission_BranchWise(header);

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
        /// Get Item Sale Detail For CRV
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemSaleDetailForCRV([FromQuery] GetSaleDetailParameters queryParameters)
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
                    throw new Exception("Branch Code cannot be null");

                //Model Validations
                queryParameters.BranchCode = await _securityLayerService.CheckBranches(queryParameters.BranchCode, UserSession);
                #endregion

                var _result = await _headerService.GetItemSaleDetailForCRV(queryParameters);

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
        /// Create new Automated Invoice CRV
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertAutomatedReceiveVoucher(CRVWithPaymentModeVM header)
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
                if (header.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                header.BranchCode = await _securityLayerService.CheckBranches(header.BranchCode, UserSession);
                #endregion

                #region BUSINESS LOGIC CHECK

                double totalSum = 0;

                if (header.CashPaymentDetail.Amount == 0)
                    header.CashPaymentDetail = null;
                else
                    totalSum += header.CashPaymentDetail.Amount ?? 0;

                if (header.ChequePaymentDetail.Amount == 0)
                    header.ChequePaymentDetail = null;
                else
                {
                    totalSum += header.ChequePaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(header.ChequePaymentDetail.ChequeNumber?.Trim()))
                    {
                        throw new Exception("In Cheque Payment, Cheque Number Cannot Empty!");
                    }
                    if (string.IsNullOrEmpty(header.ChequePaymentDetail.FromBankName?.Trim()))
                    {
                        throw new Exception("In Cheque Payment, Bank Name Cannot Empty!");
                    }

                    if (header.ChequePaymentDetail.SaleTypeDetails != null && header.ChequePaymentDetail.SaleTypeDetails.Count > 0)
                    {
                        int i = 1;
                        foreach (var detail in header.ChequePaymentDetail.SaleTypeDetails)
                        {
                            if (string.IsNullOrEmpty(detail.AccountCode?.Trim()))
                            {
                                throw new Exception($"In Cheque Payment, Account Code Cannot Empty in {i} Row!");
                            }

                            if (string.IsNullOrEmpty(detail.ChequeNumber?.Trim()))
                            {
                                throw new Exception($"In Cheque Payment, Cheque Number Cannot Empty in {i} Row!");
                            }

                            if (string.IsNullOrEmpty(detail.FromBankName?.Trim()))
                            {
                                throw new Exception($"In Cheque Payment, Bank Name Cannot Empty in {i} Row!");
                            }

                            i++;
                        }

                        if (Math.Round(header.ChequePaymentDetail.SaleTypeDetails.Sum(x => x.Amount ?? 0)) != Math.Round(header.ChequePaymentDetail.Amount ?? 0))
                            throw new Exception("In Cheque Payment, Total of all Rows should be equal to Cheque Amount!");
                    }
                }

                if (header.CreditCardPaymentDetail.Amount == 0)
                    header.CreditCardPaymentDetail = null;
                else
                {
                    totalSum += header.CreditCardPaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(header.CreditCardPaymentDetail.TransactionId?.Trim()))
                    {
                        throw new Exception("In Credit Card Payment, Transaction Id Cannot Empty!");
                    }
                    if (header.CreditCardPaymentDetail.CardChargesPercentage == null || header.CreditCardPaymentDetail.CardChargesPercentage == 0)
                    {
                        throw new Exception("In Credit Card Payment, Card Charges Percentage Cannot Empty!");
                    }
                    if (string.IsNullOrEmpty(header.CreditCardPaymentDetail.ToBankName?.Trim()))
                    {
                        throw new Exception("In Credit Card Payment, Bank Name Cannot Empty!");
                    }

                    if (header.CreditCardPaymentDetail.SaleTypeDetails != null && header.CreditCardPaymentDetail.SaleTypeDetails.Count > 0)
                    {
                        int i = 1;
                        foreach (var detail in header.CreditCardPaymentDetail.SaleTypeDetails)
                        {
                            if (string.IsNullOrEmpty(detail.AccountCode?.Trim()))
                            {
                                throw new Exception($"In Credit Card Payment, Account Code Cannot Empty in {i} Row!");
                            }

                            if (string.IsNullOrEmpty(detail.TransactionId?.Trim()))
                            {
                                throw new Exception($"In Credit Card Payment, Transaction Id Cannot Empty in {i} Row!");
                            }
                            if (detail.CardChargesPercentage == null || detail.CardChargesPercentage == 0)
                            {
                                throw new Exception($"In Credit Card Payment, Card Charges Percentage Cannot Empty in {i} Row!");
                            }
                            if (string.IsNullOrEmpty(detail.ToBankName?.Trim()))
                            {
                                throw new Exception($"In Credit Card Payment, Bank Name Cannot Empty in {i} Row!");
                            }

                            i++;
                        }

                        if (Math.Round(header.CreditCardPaymentDetail.SaleTypeDetails.Sum(x => x.Amount ?? 0)) != Math.Round(header.CreditCardPaymentDetail.Amount ?? 0))
                            throw new Exception("In Credit Card Payment, Total of all Rows should be equal to Credit Card Amount!");
                    }
                }


                if (header.OnlinePaymentDetail.Amount == 0)
                    header.OnlinePaymentDetail = null;
                else
                {
                    totalSum += header.OnlinePaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(header.OnlinePaymentDetail.TransactionId?.Trim()))
                    {
                        throw new Exception("In Online Payment, Transaction Id Cannot Empty!");
                    }

                    if (string.IsNullOrEmpty(header.OnlinePaymentDetail.FromBankName?.Trim()))
                    {
                        throw new Exception("In Online Payment, From Bank Cannot Empty!");
                    }

                    if (string.IsNullOrEmpty(header.OnlinePaymentDetail.ToBankName?.Trim()))
                    {
                        throw new Exception("In Online Payment, To Bank Cannot Empty!");
                    }

                    if (header.OnlinePaymentDetail.SaleTypeDetails != null && header.OnlinePaymentDetail.SaleTypeDetails.Count > 0)
                    {
                        int i = 1;
                        foreach (var detail in header.OnlinePaymentDetail.SaleTypeDetails)
                        {
                            if (string.IsNullOrEmpty(detail.AccountCode?.Trim()))
                            {
                                throw new Exception($"In Online Payment, Account Code Cannot Empty in {i} Row!");
                            }

                            if (string.IsNullOrEmpty(detail.TransactionId?.Trim()))
                            {
                                throw new Exception($"In Online Payment, Transaction Id Cannot Empty in {i} Row!");
                            }

                            if (string.IsNullOrEmpty(detail.FromBankName?.Trim()))
                            {
                                throw new Exception($"In Online Payment, From Bank Cannot Empty in {i} Row!");
                            }

                            if (string.IsNullOrEmpty(detail.ToBankName?.Trim()))
                            {
                                throw new Exception($"In Online Payment, To Bank Cannot Empty in {i} Row!");
                            }

                            i++;
                        }

                        if (Math.Round(header.OnlinePaymentDetail.SaleTypeDetails.Sum(x => x.Amount ?? 0)) != Math.Round(header.OnlinePaymentDetail.Amount ?? 0))
                            throw new Exception("In Online Payment, Total of all Rows should be equal to Online Amount!");

                        var _duplicateOnlineEntry = header.OnlinePaymentDetail.SaleTypeDetails
                            .GroupBy(x => new
                            {
                                AccountTitle = x.ChequeNumber?.Trim()?.ToUpper(),
                                x.Amount,
                                ReferenceNumber = x.TransactionId?.Trim()?.ToUpper(),
                                x.FromBankName,
                                x.ToBankName,
                            })
                            .FirstOrDefault(x => x.Count() > 1);

                        if (_duplicateOnlineEntry != null)
                            throw new Exception($"In Online Payment, Same Payment Entered More Than Once Against Transaction Id {_duplicateOnlineEntry.Key.ReferenceNumber}!");
                    }
                }
                #endregion

                header.UserName = UserSession.UserName;

                var _result = await _headerService.InsertAutomatedReceiveVoucher(header);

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
