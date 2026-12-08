using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Reports
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.REPORTS)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]

    public class ItemReportController : ControllerBase
    {
        private readonly IItemReportService _itemReportService;
        private readonly IReportService _reportService;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly ILogger<LedgerController> _logger;

        public ItemReportController(IItemReportService itemReportService, ILogger<LedgerController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext, IReportService reportService)
        {
            _itemReportService = itemReportService;
            _securityLayerService = securityLayerService;
            _logger = logger;
            _hubContext = hubContext;
            _aPIFaultLogService = aPIFaultLogService;
            _reportService = reportService;
        }

        /// <summary>
        /// Item Status Report
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStatusReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStatus(salesFilter);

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
        /// Item Status With Average Rates
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStatusWithAverageRates([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStatusWithAverageRates(salesFilter);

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
        /// Get Item Reorder Level Report
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemReOrderLevelReport_HO([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemReOrderLevelReport_HO(salesFilter);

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
        /// Item Minimum Level Report HO
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemMinimumLevelReport_HO([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                var _result = await _itemReportService.ItemMinimumLevelReport_HO(salesFilter);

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
        /// Get Item Stock
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStockReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStock(salesFilter);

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
        /// Get Item Stock
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStockReport_SerialNumberWise([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStock_SerialNumberWise(salesFilter);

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
        /// Item Stock Serial Number Wise - Opening Stock
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStock_SerialNumberWise_OpeningStock([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStock_SerialNumberWise_OpeningStock(salesFilter);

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
        /// Serial Number Checking
        /// </summary>
        /// <param name="TransactionType"></param>
        /// <param name="BranchCode"></param>
        /// <param name="StoreCode"></param>
        /// <param name="SerialNumber"></param>
        /// <param name="ItemCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SerialNumberChecking(string TransactionType, string BranchCode, string? StoreCode, string SerialNumber, string ItemCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    TransactionType,
                    BranchCode,
                    StoreCode,
                    SerialNumber,
                    ItemCode
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                var _result = await _itemReportService.SerialNumberChecking(TransactionType, BranchCode, StoreCode, SerialNumber, ItemCode);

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
        /// Get Item Stock - Company Wise
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStockReport_CompanyWise([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStock_CompanyWise(salesFilter);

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
        /// Get Item Stock - Category Wise
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStock_CategoryWise([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStock_CategoryWise(salesFilter);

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
        /// Get Item Stock Vs Sale Comparison
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStockVsSaleComparison([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStockVsSaleComparison(salesFilter);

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
        /// Get Item Stock Vs Sale Comparison CompanyWise
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStockVsSaleComparison_CompanyWise([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStockVsSaleComparison_CompanyWise(salesFilter);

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
        /// Get Item Stock Vs Sale Comparison CategoryWise
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemStockVsSaleComparison_CategoryWise([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.ItemStockVsSaleComparison_CategoryWise(salesFilter);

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
        /// All Branch Wise Item Stock
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> AllBranchWiseItemStock([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations (Only For Head Office)
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                var _result = await _itemReportService.BranchWiseItemStock(salesFilter);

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
        /// Stock VS Payable Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> StockVSPayableReport(ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations (Only For Head Office)
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                var _result = await _itemReportService.StockVSPayableReport_DayWiseCalculation(salesFilter);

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
        /// Item Sale Comparison Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> SaleComparison(SaleComparisonVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.SaleComparison(salesFilter);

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
        /// Slow Moving Items
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SlowMovingItems([FromQuery] ItemFilterVM filters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(filters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                filters.BranchCode = await _securityLayerService.CheckBranches(filters.BranchCode, UserSession);

                var _result = await _itemReportService.SlowMovingItems(filters);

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
        /// No Activity Item Report BranchWiseSummary
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> NoActivityItemReport_BranchWiseSummary([FromQuery] ItemFilterVM filters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(filters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                filters.BranchCode = await _securityLayerService.CheckBranches(filters.BranchCode, UserSession);

                var _result = await _itemReportService.NoActivityItemReport_BranchWiseSummary(filters);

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
        /// No Activity Item Report CompanyWiseSummary
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> NoActivityItemReport_CompanyWiseSummary([FromQuery] ItemFilterVM filters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(filters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                filters.BranchCode = await _securityLayerService.CheckBranches(filters.BranchCode, UserSession);

                var _result = await _itemReportService.NoActivityItemReport_CompanyWiseSummary(filters);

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
        /// No Activity Item Report CategoryWiseSummary
        /// </summary>
        /// <param name="filters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> NoActivityItemReport_CategoryWiseSummary([FromQuery] ItemFilterVM filters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(filters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                filters.BranchCode = await _securityLayerService.CheckBranches(filters.BranchCode, UserSession);

                var _result = await _itemReportService.NoActivityItemReport_CategoryWiseSummary(filters);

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
        /// Item Evaluation Report
        /// </summary>
        /// <param name="queryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemEvaluationReport([FromQuery] ItemEvaluationQueryVM queryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryVM),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                queryVM.BranchCode = await _securityLayerService.CheckBranches(queryVM.BranchCode, UserSession);

                var _result = await _reportService.ItemEvaluationReport(queryVM);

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
        /// Monthly Sale Comparison Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> MonthlySaleComparisonReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(salesFilter),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                var _result = await _itemReportService.MonthlySaleComparisonReport(salesFilter);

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
