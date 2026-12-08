using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Header;
using ERP.CustomAttributes;
using ERP.Repository;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace ERP.Controllers.Transactions
{
    /// <summary>
    /// HeadOffice Item Receive Controller
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.TRANSACTION)]
    [ApiController]
    [Authorize]
    [UserSession]
    public class HeadOfficeItemReceiveController : ControllerBase
    {
        private readonly IHeaderService _headerService;
        private readonly ILogger<HeadOfficeItemReceiveController> _logger;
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
        public HeadOfficeItemReceiveController(IHeaderService headerService, ILogger<HeadOfficeItemReceiveController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _headerService = headerService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Insert New HeadOffice Item Receive
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(HeadOfficeItemReceiveHeaderVM entity)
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
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                entity.BranchCode = await _securityLayerService.CheckBranches(entity.BranchCode, UserSession);

                if (entity.BranchCode != Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");
                #endregion

                #region TYPE CHECK
                if (string.Compare(entity.Type, TransactionType.REC, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be REC!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in entity.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.StoreCode))
                    {
                        throw new Exception("Store Code Cannot be Null! ");
                    }
                }
                foreach (var item in entity.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.AccountCode))
                    {
                        throw new Exception("AccountCode Cannot be Null! ");
                    }
                }
                #endregion

                entity.UserName = UserSession.UserName;

                var result = await _headerService.InsertHeadOfficeItemReceive(entity);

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
                return ex is GodownSourceChangedException _changed ? BadRequest(new { message = _changed.Message, code = _changed.Code }) : BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Existing HeadOffice Item Receive
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(HeadOfficeItemReceiveHeaderVM entity)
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
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                entity.BranchCode = await _securityLayerService.CheckBranches(entity.BranchCode, UserSession);

                if (entity.BranchCode != Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");

                #endregion

                #region TYPE CHECK
                if (string.Compare(entity.Type, TransactionType.REC, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be REC!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in entity.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.StoreCode))
                    {
                        throw new Exception("Store Code Cannot be Null! ");
                    }
                }
                foreach (var item in entity.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.AccountCode))
                    {
                        throw new Exception("AccountCode Cannot be Null! ");
                    }
                }
                #endregion

                entity.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateHeadOfficeItemReceive(entity);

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

                if (_queryParams[0] != Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");
                #endregion

                var _result = await _headerService.GetHeadOfficeItemReceive(queryParameters);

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
        /// Get Item Receive Auto HeadOffice
        /// </summary>
        /// <param name="Type"></param>
        /// <param name="Search">Issue Number, Do Number, Rec Number</param>
        /// <param name="StoreCode"></param>
        /// <param name="FinancialYear"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemReceiveAuto_HeadOffice(string Type, string Search, string StoreCode, string? FinancialYear)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Type = Type,
                    Search = Search,
                    StoreCode = StoreCode,
                    FinancialYear = FinancialYear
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

                var _result = await _headerService.GetItemReceiveAuto_HeadOffice(Type, Search, StoreCode, FinancialYear);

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
        /// Get Item Sale Return Status HeadOffice
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="Type"></param>
        /// <param name="Search">Issue Number, Customer Name, Transaction Number</param>
        /// <param name="StoreCode"></param>
        /// <param name="FinancialYear"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemSaleReturnStatus_HeadOffice(DateTime From, DateTime To, string Type, string Search, string StoreCode, string? FinancialYear)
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
                    StoreCode = StoreCode,
                    FinancialYear = FinancialYear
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

                var _result = await _headerService.GetItemSaleReturnStatus_HeadOffice(From, To, Type, Search, StoreCode, FinancialYear);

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
        /// Insert Item Sale Return Transactions
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertItemSaleReturnTransactions(SaleReturnStatusVM entity)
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
                if (entity.HeadOfficeItemReceiveHeader.BranchCode is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                await _securityLayerService.CheckBranches(entity.HeadOfficeItemReceiveHeader.BranchCode, UserSession);

                if (entity.HeadOfficeItemReceiveHeader.BranchCode != Constants.HEADOFFICE)
                    throw new Exception("Invalid Branch For this Transaction!");
                #endregion

                #region TYPE CHECK
                if (string.Compare(entity.HeadOfficeItemReceiveHeader.Type, TransactionType.REC, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be REC!" });

                if (string.Compare(entity.BranchItemIssueHeader.Type, TransactionType.ISS, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be ISS!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                foreach (var item in entity.HeadOfficeItemReceiveHeader.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.StoreCode))
                    {
                        throw new Exception("Store Code Cannot be Null! ");
                    }
                }
                foreach (var item in entity.HeadOfficeItemReceiveHeader.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.AccountCode))
                    {
                        throw new Exception("AccountCode Cannot be Null! ");
                    }
                }

                foreach (var item in entity.BranchItemIssueHeader.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception("Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.StoreCode))
                    {
                        throw new Exception("Store Code Cannot be Null! ");
                    }
                }
                foreach (var item in entity.BranchItemIssueHeader.Ledgers)
                {
                    if (string.IsNullOrEmpty(item.AccountCode))
                    {
                        throw new Exception("AccountCode Cannot be Null! ");
                    }
                }
                #endregion

                entity.HeadOfficeItemReceiveHeader.UserName = UserSession.UserName;
                entity.BranchItemIssueHeader.UserName = UserSession.UserName;

                //Before anything is written: the branch issue below is saved first and is not rolled back
                //if the receive is refused, so a repeated receive (second tab / second user) or a changed
                //sale return has to stop the whole save here. The lock makes two saves of the same sale
                //return take turns, so the second one's duplicate check sees the first one's receive.
                await using var _saveLock = await _headerService.LockHeadOfficeReceive(entity.HeadOfficeItemReceiveHeader);
                await _headerService.EnsureHeadOfficeReceiveNotDuplicate(entity.HeadOfficeItemReceiveHeader);
                await _headerService.EnsureHeadOfficeReceiveSourceUnchanged(entity.HeadOfficeItemReceiveHeader);

                var result_branchItemIssue = await _headerService.InsertBranchItemIssue(entity.BranchItemIssueHeader);

                entity.HeadOfficeItemReceiveHeader.IssueNumber = result_branchItemIssue.TransactionNumber;

                var result_headOfficeItemReceive = await _headerService.InsertHeadOfficeItemReceive(entity.HeadOfficeItemReceiveHeader);

                await _headerService.UpdateSerialNumberInTransactions(
                    entity.BranchItemIssueHeader.Transactions
                        .Select(x => new Transaction
                        {
                            ItemCode = x.ItemCode,
                            StoreCode = x.StoreCode,
                            SerialNumbers = x.SerialNumbers
                        })
                        .ToList(),
                    entity.HeadOfficeItemReceiveHeader.FromTransactionNumber,
                    entity.BranchItemIssueHeader.BranchCode,
                    _FinancialYear.GetCurrentFinancialYearFromDate(
                        entity.BranchItemIssueHeader.TransactionDate
                    ),
                    TransactionType.SRN,
                    UserSession.UserName
                );

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(new
                {
                    result_branchItemIssue = result_branchItemIssue,
                    result_headOfficeItemReceive = result_headOfficeItemReceive
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return ex is GodownSourceChangedException _changed ? BadRequest(new { message = _changed.Message, code = _changed.Code }) : BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
    }
}
