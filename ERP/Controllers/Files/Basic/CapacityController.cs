using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.PdfTemplates;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.Files
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class CapacityController : ControllerBase
    {
        private readonly ICapacityService _capacityService;
        private readonly IConverter _converter;
        private readonly ILogger<CapacityController> _logger;
        public CapacityController(ICapacityService capacityService, ILogger<CapacityController> logger, IConverter converter)
        {
            _capacityService = capacityService;
            _logger = logger;
            _converter = converter;
        }

        /// <summary>
        /// Get Capacity List
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCapacityList([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _capacityService.GetList(parameters);

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
                };

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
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
        /// <param name="Code">Code</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckCodeAvailability([FromQuery] string Code)
        {
            try
            {
                return Ok(new { result = await _capacityService.CheckCodeAvailability(Code) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Next Available Code
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetNextCode()
        {
            try
            {
                return Ok(new { result = await _capacityService.GetNextCode() });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity Object</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(CapacityVM Entity)
        {
            try
            {
                return Ok(await _capacityService.Insert(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update Entity
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(CapacityVM Entity)
        {
            try
            {
                return Ok(await _capacityService.Update(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCapacityListPDF([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _capacityService.GetList(parameters);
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
                    HtmlContent = ListPdfTemplate.CapacityListTemplate(result),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "StyleSheet", "bootstrap.min.css") },
                    HeaderSettings = { FontName = "time new roman", FontSize = 10, Center = "Capacity List", Line = false, Spacing = 0.4 },
                    FooterSettings = { FontName = "time new roman", FontSize = 9, Center = ERP.Common.Client.COMPANY_NAME, Spacing = 0.4, Left = "[date] - [time]", Right = "Page [page] of [toPage]" }
                };

                var pdf = new HtmlToPdfDocument
                {
                    GlobalSettings = globalSetting,
                    Objects = { objectSetting }
                };

                return File(_converter.Convert(pdf), "application/octet-stream", "Capacity List.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCapacityListExcel([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _capacityService.GetList(parameters);
                using (var workbook = new XLWorkbook())
                {
                    var _worksheet = workbook.Worksheets.Add("Capacity List");
                    var _currentRow = 1;
                    _worksheet.Cell(_currentRow, 1).Value = "Code";
                    _worksheet.Cell(_currentRow, 2).Value = "Description";
                    foreach (var item in result)
                    {
                        _currentRow++;
                        _worksheet.Cell(_currentRow, 1).Value = item.Code;
                        _worksheet.Cell(_currentRow, 2).Value = item.Description;
                    }

                    using (var stream = new MemoryStream())
                    {
                        workbook.SaveAs(stream);
                        return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", "Capacity List.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCapacitiesOfCategory(string code)
        {
            try
            {
                return Ok(await _capacityService.GetCapacitiesOfCategory(code));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Used to Insert or Update capacity
        /// </summary>
        /// <param name="capacity"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertOrUpdate(CapacityDVM capacity)
        {
            try
            {
                return Ok(await _capacityService.InsertOrUpdate(capacity));

            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [CategoryController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
