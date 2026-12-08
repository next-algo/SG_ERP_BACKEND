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
    /// Branch Item Sale Controller
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.TRANSACTION)]
    [ApiController]
    [Authorize]
    [UserSession]
    public class BranchItemCashSaleController : ControllerBase
    {
        private readonly IHeaderService _headerService;
        private readonly ILogger<BranchItemCashSaleController> _logger;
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
        public BranchItemCashSaleController(IHeaderService headerService, ILogger<BranchItemCashSaleController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _headerService = headerService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Insert New Branch Item Sale
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(BranchItemCashSaleHeaderVM entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(entity),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                if (entity.BranchCode is null)
                    throw new Exception("Branch Code cannot be null");

                //Model Validations
                entity.BranchCode = await _securityLayerService.CheckBranches(entity.BranchCode, UserSession);

                if (entity.BranchCode == Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");
                #endregion

                #region TYPE CHECK
                if (string.Compare(entity.Type, TransactionType.INV, StringComparison.OrdinalIgnoreCase) != 0)
                    throw new Exception("The Type should be INV!");
                #endregion

                #region BUSINESS LOGIC CHECK

                double totalSum = 0;

                if (entity.CashPaymentDetail.Amount == 0)
                    entity.CashPaymentDetail = null;
                else
                    totalSum += entity.CashPaymentDetail.Amount ?? 0;

                if (entity.ChequePaymentDetail.Amount == 0)
                    entity.ChequePaymentDetail = null;
                else
                {
                    totalSum += entity.ChequePaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(entity.ChequePaymentDetail.ChequeNumber?.Trim()))
                    {
                        throw new Exception("In Cheque Payment, Cheque Number Cannot Empty!");
                    }
                    if (string.IsNullOrEmpty(entity.ChequePaymentDetail.FromBankName?.Trim()))
                    {
                        throw new Exception("In Cheque Payment, Bank Name Cannot Empty!");
                    }

                    int i = 1;
                    foreach (var detail in entity.ChequePaymentDetail.SaleTypeDetails)
                    {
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
                }

                if (entity.CreditCardPaymentDetail.Amount == 0)
                    entity.CreditCardPaymentDetail = null;
                else
                {
                    totalSum += entity.CreditCardPaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(entity.CreditCardPaymentDetail.TransactionId?.Trim()))
                    {
                        throw new Exception("In Credit Card Payment, Transaction Id Cannot Empty!");
                    }
                    if (entity.CreditCardPaymentDetail.CardChargesPercentage == null || entity.CreditCardPaymentDetail.CardChargesPercentage == 0)
                    {
                        throw new Exception("In Credit Card Payment, Card Charges Percentage Cannot Empty!");
                    }
                    if (entity.CardCharges == 0)
                    {
                        throw new Exception("In Credit Card Payment, Card Charges Amount Cannot Empty!");
                    }
                    if (string.IsNullOrEmpty(entity.CreditCardPaymentDetail.ToBankName?.Trim()))
                    {
                        throw new Exception("In Credit Card Payment, Bank Name Cannot Empty!");
                    }

                    int i = 1;
                    foreach (var detail in entity.CreditCardPaymentDetail.SaleTypeDetails)
                    {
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
                }


                if (entity.OnlinePaymentDetail.Amount == 0)
                    entity.OnlinePaymentDetail = null;
                else
                {
                    totalSum += entity.OnlinePaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(entity.OnlinePaymentDetail.TransactionId?.Trim()))
                    {
                        throw new Exception("In Online Payment, Transaction Id Cannot Empty!");
                    }

                    if (string.IsNullOrEmpty(entity.OnlinePaymentDetail.FromBankName?.Trim()))
                    {
                        throw new Exception("In Online Payment, From Bank Cannot Empty!");
                    }

                    if (string.IsNullOrEmpty(entity.OnlinePaymentDetail.ToBankName?.Trim()))
                    {
                        throw new Exception("In Online Payment, To Bank Cannot Empty!");
                    }

                    int i = 1;
                    foreach (var detail in entity.OnlinePaymentDetail.SaleTypeDetails)
                    {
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
                }

                if (entity.TemporaryPaymentDetail.Amount == 0)
                    entity.TemporaryPaymentDetail = null;
                else
                    totalSum += entity.TemporaryPaymentDetail.Amount ?? 0;


                if (entity.Transactions.Sum(x => x.DebitAmount) != totalSum)
                    throw new Exception("Invalid Amount Entered!");


                if (!string.IsNullOrEmpty(entity.ReferenceCode))
                    throw new Exception("Account Code Should be Empty!");

                foreach (var item in entity.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.EmployeeCode?.Trim()))
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }
                }

                if (entity.Ledgers is not null && entity.Ledgers.Count != 0)
                    throw new Exception("Entry in Ledgers Not Allowed! ");

                #endregion

                entity.UserName = UserSession.UserName;

                var result = await _headerService.InsertBranchItemCashSale(entity);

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
        /// Update Existing Branch Item Sale
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(BranchItemCashSaleHeaderVM entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(entity),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                #region BRANCH SECURITY CHECK
                if (entity.BranchCode is null)
                    throw new Exception("Branch Code cannot be null");

                //Model Validations
                entity.BranchCode = await _securityLayerService.CheckBranches(entity.BranchCode, UserSession);

                if (entity.BranchCode == Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");

                #endregion

                #region TYPE CHECK
                if (string.Compare(entity.Type, TransactionType.INV, StringComparison.OrdinalIgnoreCase) != 0)
                    throw new Exception("The Type should be INV!");
                #endregion

                #region BUSINESS LOGIC CHECK

                double totalSum = 0;

                if (entity.CashPaymentDetail.Amount == 0)
                    entity.CashPaymentDetail = null;
                else
                    totalSum += entity.CashPaymentDetail.Amount ?? 0;

                if (entity.ChequePaymentDetail.Amount == 0)
                    entity.ChequePaymentDetail = null;
                else
                {
                    totalSum += entity.ChequePaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(entity.ChequePaymentDetail.ChequeNumber?.Trim()))
                    {
                        throw new Exception("In Cheque Payment, Cheque Number Cannot Empty!");
                    }
                    if (string.IsNullOrEmpty(entity.ChequePaymentDetail.FromBankName?.Trim()))
                    {
                        throw new Exception("In Cheque Payment, Bank Name Cannot Empty!");
                    }

                    int i = 1;
                    foreach (var detail in entity.ChequePaymentDetail.SaleTypeDetails)
                    {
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

                }

                if (entity.CreditCardPaymentDetail.Amount == 0)
                    entity.CreditCardPaymentDetail = null;
                else
                {
                    totalSum += entity.CreditCardPaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(entity.CreditCardPaymentDetail.TransactionId?.Trim()))
                    {
                        throw new Exception("In Credit Card Payment, Transaction Id Cannot Empty!");
                    }
                    if (entity.CreditCardPaymentDetail.CardChargesPercentage == null || entity.CreditCardPaymentDetail.CardChargesPercentage == 0)
                    {
                        throw new Exception("In Credit Card Payment, Card Charges Percentage Cannot Empty!");
                    }
                    if (entity.CardCharges == 0)
                    {
                        throw new Exception("In Credit Card Payment, Card Charges Amount Cannot Empty!");
                    }
                    if (string.IsNullOrEmpty(entity.CreditCardPaymentDetail.ToBankName?.Trim()))
                    {
                        throw new Exception("In Credit Card Payment, Bank Name Cannot Empty!");
                    }

                    int i = 1;
                    foreach (var detail in entity.CreditCardPaymentDetail.SaleTypeDetails)
                    {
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
                }


                if (entity.OnlinePaymentDetail.Amount == 0)
                    entity.OnlinePaymentDetail = null;
                else
                {
                    totalSum += entity.OnlinePaymentDetail.Amount ?? 0;

                    if (string.IsNullOrEmpty(entity.OnlinePaymentDetail.TransactionId?.Trim()))
                    {
                        throw new Exception("In Online Payment, Transaction Id Cannot Empty!");
                    }

                    if (string.IsNullOrEmpty(entity.OnlinePaymentDetail.FromBankName?.Trim()))
                    {
                        throw new Exception("In Online Payment, From Bank Cannot Empty!");
                    }

                    if (string.IsNullOrEmpty(entity.OnlinePaymentDetail.ToBankName?.Trim()))
                    {
                        throw new Exception("In Online Payment, To Bank Cannot Empty!");
                    }

                    int i = 1;
                    foreach (var detail in entity.OnlinePaymentDetail.SaleTypeDetails)
                    {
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
                }

                if (entity.TemporaryPaymentDetail.Amount == 0)
                    entity.TemporaryPaymentDetail = null;
                else
                    totalSum += entity.TemporaryPaymentDetail.Amount ?? 0;


                if (entity.Transactions.Sum(x => x.DebitAmount) != totalSum)
                    throw new Exception("Invalid Amount Entered!");


                if (!string.IsNullOrEmpty(entity.ReferenceCode))
                    throw new Exception("Account Code Should be Empty!");

                foreach (var item in entity.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.EmployeeCode?.Trim()))
                    {
                        throw new Exception("Employee Code Cannot be Null! ");
                    }
                }

                if (entity.Ledgers is not null && entity.Ledgers.Count != 0)
                    throw new Exception("Entry in Ledgers Not Allowed! ");

                #endregion

                entity.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateBranchItemCashSale(entity);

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
                    throw new Exception("Branch Code cannot be null");

                //Model Validations
                _queryParams[0] = await _securityLayerService.CheckBranches(_queryParams[0], UserSession);

                if (_queryParams[0] == Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");
                #endregion

                var _result = await _headerService.GetBranchItemCashSale(queryParameters);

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

        /// <summary>
        /// Get Sale Detail
        /// </summary>
        /// <param name="queryParameters">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDetail([FromQuery] GetSaleDetailParameters queryParameters)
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
                if (queryParameters.BranchCode is null)
                    throw new Exception("Branch Code cannot be null");

                //Model Validations
                queryParameters.BranchCode = await _securityLayerService.CheckBranches(queryParameters.BranchCode, UserSession);

                if (queryParameters.BranchCode == Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");
                #endregion

                var _result = await _headerService.GetItemCashSaleDetail(queryParameters);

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
    }
}
