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
    /// HeadOffice Item Sale Return Controller
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.TRANSACTION)]
    [ApiController]
    [Authorize]
    [UserSession]
    public class HeadOfficeItemSaleReturnController : ControllerBase
    {
        private readonly IHeaderService _headerService;
        private readonly ILogger<HeadOfficeItemSaleReturnController> _logger;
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
        public HeadOfficeItemSaleReturnController(IHeaderService headerService, ILogger<HeadOfficeItemSaleReturnController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _headerService = headerService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Insert New HeadOffice Item Sale Return
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(HeadOfficeItemSaleReturnHeaderVM entity)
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
                if (string.Compare(entity.Type, TransactionType.SRN, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SRN!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                if (string.IsNullOrEmpty(entity.ReferenceCode))
                {
                    throw new Exception("Reference Code Cannot be Null! ");
                }

                foreach (var item in entity.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception($"Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.StoreCode))
                    {
                        throw new Exception($"Store Code Cannot be Null in Item {item.ItemCode}! ");
                    }

                    if (string.IsNullOrEmpty(item.EmployeeCode?.Trim()))
                    {
                        throw new Exception($"Employee Code Cannot be Null in Item {item.ItemCode}! ");
                    }
                }

                if (entity.Ledgers is not null && entity.Ledgers.Count != 0)
                    throw new Exception("Entry in Ledgers Not Allowed! ");
                #endregion

                entity.UserName = UserSession.UserName;

                var result = await _headerService.InsertHeadOfficeItemSaleReturn(entity);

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
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Existing HeadOffice Item Sale Return
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(HeadOfficeItemSaleReturnHeaderVM entity)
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
                if (string.Compare(entity.Type, TransactionType.SRN, StringComparison.OrdinalIgnoreCase) != 0)
                    return BadRequest(new { message = "The Type should be SRN!" });
                #endregion

                #region BUSINESS LOGIC CHECK
                if (string.IsNullOrEmpty(entity.ReferenceCode))
                {
                    throw new Exception("Reference Code Cannot be Null! ");
                }

                foreach (var item in entity.Transactions)
                {
                    if (string.IsNullOrEmpty(item.ItemCode))
                    {
                        throw new Exception($"Item Code Cannot be Null! ");
                    }

                    if (string.IsNullOrEmpty(item.StoreCode))
                    {
                        throw new Exception($"Store Code Cannot be Null in Item {item.ItemCode}! ");
                    }

                    if (string.IsNullOrEmpty(item.EmployeeCode?.Trim()))
                    {
                        throw new Exception($"Employee Code Cannot be Null in Item {item.ItemCode}! ");
                    }
                }

                if (entity.Ledgers is not null && entity.Ledgers.Count != 0)
                    throw new Exception("Entry in Ledgers Not Allowed! ");
                #endregion

                entity.UserName = UserSession.UserName;

                var _result = await _headerService.UpdateHeadOfficeItemSaleReturn(entity);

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

                var _result = await _headerService.GetHeadOfficeItemSaleReturn(queryParameters);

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
