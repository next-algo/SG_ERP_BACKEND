using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Header;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace ERP.Controllers.Utilities
{
    /// <summary>
    /// Security Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class f25ceController : ControllerBase
    {
        private readonly IHeaderService _headerService;
        private readonly IItemReportService _itemReportService;
        private readonly ILogger<f25ceController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IWhatsappMessageLogsService _whatsappMessageLogsService;
        private readonly IPriceChangeService _priceChangeService;
        private readonly IHubContext<UsersHub> _hubContext;


        /// <summary>
        /// Transaction Controller
        /// </summary>
        /// <param name="headerService"></param>
        /// <param name="logger"></param>
        /// <param name="securityLayerService"></param>
        public f25ceController(IHeaderService headerService, ILogger<f25ceController> logger, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext, IItemReportService itemReportService, IWhatsappMessageLogsService whatsappMessageLogsService, IPriceChangeService priceChangeService)
        {
            _headerService = headerService;
            _logger = logger;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
            _itemReportService = itemReportService;
            _whatsappMessageLogsService = whatsappMessageLogsService;
            _priceChangeService = priceChangeService;
        }

        /// <summary>
        /// To Get Document Posting Data
        /// </summary>
        /// <param name="f6605">From</param>
        /// <param name="ae79e">To</param>
        /// <param name="a1fa2">Type</param>
        /// <param name="bce06">Search</param>
        /// <param name="d6c66">BranchCode</param>
        /// <param name="d6c99">Nature</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> a3ae47365d(DateTime f6605, DateTime ae79e, string a1fa2, string bce06, string d6c66, string d6c99)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new { f6605 = f6605, ae79e = ae79e, a1fa2 = a1fa2, bce06 = bce06, d6c66 = d6c66, d6c99 = d6c99 }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                if (d6c66 is null)
                    return BadRequest(new { message = "Branch Code cannot be null" });

                //Model Validations
                d6c66 = await _securityLayerService.CheckBranches(d6c66, UserSession);

                return Ok(await _headerService.GetDocumentPostingData(f6605, ae79e, a1fa2, bce06, d6c66, d6c99));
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
        /// Update Document Posting Data
        /// </summary>
        /// <param name="entity">Header VM</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> c8b9ad8a18(List<TransactionPostingVM> entity)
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
                return Ok(await _headerService.UpdateDocumentPostingData(entity));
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
        /// CLOSE_FINANCIAL_YEAR_ACCOUNTS
        /// </summary>
        /// <param name="FinancialYear">FinancialYear</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> CLOSE_FINANCIAL_YEAR_ACCOUNTS(string FinancialYear)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(FinancialYear),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                return Ok(await _headerService.CloseFinancialYear(FinancialYear));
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
        /// CLOSE_FINANCIAL_YEAR_STOCK
        /// </summary>
        /// <param name="FinancialYear">FinancialYear</param>
        /// <param name="ExcludeBranches">ExcludeBranches</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> CLOSE_FINANCIAL_YEAR_ACCOUNTS_AND_STOCK(string FinancialYear, string ExcludeBranches)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(FinancialYear),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                //List<string> ExcludeBranchList = new List<string>()
                //{
                //    "044",//LED WORLD
                //};

                List<string> ExcludeBranchList = ExcludeBranches.Split(",").ToList();

                return Ok(await _itemReportService.FINANCIAL_YEAR_CLOSING(FinancialYear, ExcludeBranchList));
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
        /// CLOSE_FINANCIAL_YEAR_SERIAL_NUMBER_OPENING (carry forward in-stock serial numbers as next year opening balance)
        /// </summary>
        /// <param name="FinancialYear">FinancialYear</param>
        /// <param name="ExcludeBranches">ExcludeBranches</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> CLOSE_FINANCIAL_YEAR_SERIAL_NUMBER_OPENING(string FinancialYear, string ExcludeBranches)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(FinancialYear),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                List<string> ExcludeBranchList = ExcludeBranches.Split(",").ToList();

                return Ok(await _itemReportService.CLOSE_FINANCIAL_YEAR_SERIAL_NUMBER_OPENING(FinancialYear, ExcludeBranchList));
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
        /// CLOSE_FINANCIAL_YEAR_ACCOUNTS_AND_STOCK_FOR_SPECIFIC_BRANCHES (On the basis of Average SM Rate)
        /// </summary>
        /// <param name="FinancialYear">FinancialYear</param>
        /// <param name="Branches">Branches</param>
        /// <param name="RateType">RateType</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> CLOSE_FINANCIAL_YEAR_ACCOUNTS_AND_STOCK_FOR_SPECIFIC_BRANCHES(string FinancialYear, string Branches, string RateType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(FinancialYear),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                //List<string> BranchList = new List<string>()
                //{
                //    "044",//LED WORLD
                //};

                //string RateType = RatesCode.AverageSMRate;

                List<string> BranchList = Branches.Split(",").ToList();

                return Ok(await _itemReportService.FINANCIAL_YEAR_CLOSING_FOR_SPECIFIC_BRANCH(FinancialYear, BranchList, RateType));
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
        /// UpdatePriceListOnShopifyJob
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UpdatePriceListOnShopifyJob()
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(""),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                await _priceChangeService.UpdatePriceListOnShopifyJob();
                return Ok();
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
        /// ADD OPENING STOCK ENTRIES IN SERIAL NUMBER
        /// </summary>
        /// <param name="serialNumberVM"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> ADD_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(ItemSerialNumberVM serialNumberVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(serialNumberVM),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                return Ok(await _itemReportService.ADD_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(serialNumberVM));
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
        /// UPDATE OPENING STOCK ENTRIES IN SERIAL NUMBER
        /// </summary>
        /// <param name="Id"></param>
        /// <param name="SerialNumber"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id, string SerialNumber)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Id = Id,
                    SerialNumber = SerialNumber
                }),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                return Ok(await _itemReportService.UPDATE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(Id, SerialNumber));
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
        /// DELETE OPENING STOCK ENTRIES IN SERIAL NUMBER
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> DELETE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(int Id)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Id = Id,
                }),
                TransactionMode = TransactionMode.DELETE,
                Username = UserSession.UserName
            };

            try
            {
                return Ok(await _itemReportService.DELETE_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(Id));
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
        /// GET OPENING STOCK ENTRIES IN SERIAL NUMBER
        /// </summary>
        /// <param name="ItemCode"></param>
        /// <param name="BranchCode"></param>
        /// <param name="StoreCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GET_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(string ItemCode, string BranchCode, string? StoreCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    ItemCode = ItemCode,
                    BranchCode = BranchCode,
                    StoreCode = StoreCode
                }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                return Ok(await _itemReportService.GET_OPENING_STOCK_ENTRIES_IN_SERIAL_NUMBER(ItemCode, BranchCode, StoreCode));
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
