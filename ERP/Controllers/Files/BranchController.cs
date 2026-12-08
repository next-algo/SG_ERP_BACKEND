using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using ERP.Common;
using ERP.Common.Helper;
using ERP.PdfTemplates;
using ERP.Repository;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace ERP.Controllers.Files
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [ApiController]
    public class BranchController : Controller
    {
        private readonly IBranchService _branchService;
        private readonly IConverter _converter;
        private readonly ILogger<BranchController> _logger;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        public BranchController(IBranchService branchService, ILogger<BranchController> logger, IConverter converter, ISecurityLayerService securityLayerService, ILogService aPIFaultLogService, IHubContext<UsersHub> hubContext)
        {
            _branchService = branchService;
            _logger = logger;
            _converter = converter;
            _securityLayerService = securityLayerService;
            _aPIFaultLogService = aPIFaultLogService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Will return all branch if it is active or not - Authorize
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/branch/getBranchList_A")]
        [Authorize]
        //_A Means for admin, it wil show all branches whether its active or not
        //[Authorize(Roles = Common.Roles.Admin)]
        public async Task<IActionResult> GetBranchList_A()
        {
            try
            {
                return Ok(await _branchService.GetBranchListForAdmin());
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }

        }

        [HttpGet]
        [Route("api/branch/getBranchList_U")]
        //_U Means for users, it wil show active branches 
        [Authorize]
        public async Task<IActionResult> GetBranchList_U()
        {
            try
            {
                return Ok(await _branchService.GetBranchListForUser());
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        [Route("api/branch/GetBranchListForUserWithUserCount")]
        //_U Means for users, it wil show active branches
        [Authorize]
        public async Task<IActionResult> GetBranchListForUserWithUserCount()
        {
            try
            {
                return Ok(await _branchService.GetBranchListForUserWithUserCount());
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Will update the branch
        /// </summary>
        /// <param name="model">Branch</param>
        /// <returns></returns>
        [HttpPut]
        [Route("api/branch/updateBranch")]
        [Authorize(Roles = Common.Roles.Admin + "," + Common.Roles.SuperAdmin)]
        public async Task<IActionResult> UpdateBranch(Branch model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                model.ModifiedBy = UserSession.UserName;

                var _result = await _branchService.UpdateBranch(model);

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
        /// Used To Create New Branch
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/branch/createBranch")]
        [Authorize(Roles = Common.Roles.Admin + "," + Common.Roles.SuperAdmin)]
        public async Task<IActionResult> CreateBranch(Branch model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                model.CreatedBy = UserSession.UserName;

                var _result = await _branchService.InsertNewBranch(model);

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
        /// Get all branches which are active
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("api/branch/getBranchList")]
        public async Task<IActionResult> GetBranchList([FromQuery] QueryParameters parameters)
        {
            try
            {
                var _result = await _branchService.GetAll(parameters);
                var allItemCount = await _branchService.Count(parameters);

                var paginationMetadata = new
                {
                    totalCount = allItemCount,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));
                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet]
        [Route("api/branch/UserDetailsWithBranch")]
        //_U Means for users, it wil show active branches
        [Authorize]
        public async Task<IActionResult> UserDetailsWithBranch(string BranchCode)
        {
            try
            {
                return Ok(await _branchService.UserDetailsWithBranch(BranchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get all branches of specific zone
        /// </summary>
        /// <param name="code">Zone Code</param>
        /// <returns></returns>
        [HttpGet]
        [Route("api/branch/getBranchesByZoneCode")]
        [Authorize]
        public async Task<IActionResult> GetBranchesByZoneCode(string code)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                    return BadRequest(new { message = "Code cannot be empty!" });

                return Ok(await _branchService.GetBranchesByZoneCode(code));
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Branch By Code
        /// </summary>
        /// <param name="code">Zone Code</param>
        /// <returns></returns>
        [HttpGet]
        [Route("api/branch/GetBranchByCode")]
        [Authorize]
        public async Task<IActionResult> GetBranchByCode(string code)
        {
            try
            {
                if (string.IsNullOrEmpty(code))
                    return BadRequest(new { message = "Code cannot be empty!" });

                return Ok(await _branchService.GetBranchByCode(code));
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Used to download pdf of branch list
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns>PDF File</returns>
        [HttpGet]
        [Route("api/branch/GetBranchListPDF")]
        [Authorize]
        public async Task<IActionResult> GetBranchListPDF([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _branchService.GetAll(parameters);
                var globalSetting = new GlobalSettings
                {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Left = 10, Right = 10 },
                    DocumentTitle = "PDF Report"
                };
                var objectSetting = new ObjectSettings
                {
                    PagesCount = true,
                    HtmlContent = ListPdfTemplate.BranchListTemplate(result),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "StyleSheet", "bootstrap.min.css") },
                    HeaderSettings = { FontName = "time new roman", FontSize = 10, Center = "Branch List", Line = false, Spacing = 0.4 },
                    FooterSettings = { FontName = "time new roman", FontSize = 9, Center = ERP.Common.Client.COMPANY_NAME, Spacing = 0.4, Left = "[date] - [time]", Right = "Page [page] of [toPage]" }
                };

                var pdf = new HtmlToPdfDocument
                {
                    GlobalSettings = globalSetting,
                    Objects = { objectSetting }
                };

                return File(_converter.Convert(pdf), "application/octet-stream", "Branch List.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Used to download excel
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns>Excel File</returns>
        [HttpGet]
        [Route("api/branch/GetBranchListExcel")]
        [Authorize]
        public async Task<IActionResult> GetBranchListExcel([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _branchService.GetAll(parameters);
                using (var workbook = new XLWorkbook())
                {
                    var _worksheet = workbook.Worksheets.Add("Branch List");
                    var _currentRow = 1;
                    _worksheet.Cell(_currentRow, 1).Value = "Code";
                    _worksheet.Cell(_currentRow, 2).Value = "Description";
                    _worksheet.Cell(_currentRow, 3).Value = "Zone";

                    foreach (var item in result)
                    {
                        _currentRow++;
                        _worksheet.Cell(_currentRow, 1).Value = item.Code;
                        _worksheet.Cell(_currentRow, 2).Value = item.Description;
                        _worksheet.Cell(_currentRow, 3).Value = item.Zone;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", "Branch List.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [BranchController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
