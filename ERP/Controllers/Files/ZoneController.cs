using ClosedXML.Excel;
using DinkToPdf;
using DinkToPdf.Contracts;
using ERP.Common;
using ERP.CustomAttributes;
using ERP.PdfTemplates;
using ERP.Repository;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.Files
{
    /// <summary>
    /// Perform CRUD Operations On Zones
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [ApiController]
    [Route("api/[controller]/[action]")]
    [Authorize]
    [UserSession]
    public class ZoneController : Controller
    {
        private readonly IZoneService _zoneService;
        private readonly IConverter _converter;
        private readonly ILogger<BranchController> _logger;

        /// <summary>
        /// Constructor for Zone
        /// </summary>
        public ZoneController(IZoneService zoneService, ILogger<BranchController> logger, IConverter converter)
        {
            _zoneService = zoneService;
            _logger = logger;
            _converter = converter;
        }

        #region Normal Methods

        /// <summary>
        /// - Get Zone List
        /// - Only Active Zones will be return
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetZoneList()
        {
            try
            {
                return Ok(
                    Common.UserSession.UserRole == Common.Roles.SuperAdmin ?
                        (await _zoneService.GetZoneListForAdmin()) :
                        (await _zoneService.GetZoneListForUser())
                        );
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ZoneController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }

        }

        /// <summary>
        /// - Get Zone List On Specific Condition
        /// - Access: Any User
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetZoneListByQuery([FromQuery] QueryParameters parameters)
        {
            try
            {
                return Ok(await _zoneService.GetAll(parameters));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ZoneController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// - Used to download PDF
        /// - Access: Any User
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetZonePDF([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _zoneService.GetAll(parameters);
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
                    HtmlContent = ListPdfTemplate.ZoneListTemplate(result),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "StyleSheet", "bootstrap.min.css") },
                    HeaderSettings = { FontName = "time new roman", FontSize = 10, Center = parameters.FilterDescription, Line = false, Spacing = 0.4 },
                    FooterSettings = { FontName = "time new roman", FontSize = 9, Center = ERP.Common.Client.COMPANY_NAME, Spacing = 0.4, Left = "[date] - [time]", Right = "Page [page] of [toPage]" }
                };

                var pdf = new HtmlToPdfDocument
                {
                    GlobalSettings = globalSetting,
                    Objects = { objectSetting }
                };

                return File(_converter.Convert(pdf), "application/octet-stream", "Zone List.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ZoneController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// - Used to download excel
        /// - Access: Any User
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetZoneExcel([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _zoneService.GetAll(parameters);
                using (var workbook = new XLWorkbook())
                {
                    var _worksheet = workbook.Worksheets.Add("Zone List");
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
                        return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", "Zone List.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ZoneController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }


        #endregion


        #region Special Privileges

        /// <summary>
        /// - Get Zone List
        /// - Active/Non Active Zones will be return
        /// - Access: Admin, SuperAdmin
        /// </summary>
        [HttpGet]
        [Authorize(Roles = Common.Roles.Admin + "," + Common.Roles.SuperAdmin)]
        public async Task<IActionResult> GetZoneListForAdmin()
        {
            try
            {
                return Ok(await _zoneService.GetZoneListForAdmin());
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ZoneController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// - Update Existing Zone
        /// - Code will not update
        /// - Access: Admin, SuperAdmin
        /// </summary>
        [HttpPut]
        [Authorize(Roles = Common.Roles.Admin + "," + Common.Roles.SuperAdmin)]
        public async Task<IActionResult> UpdateZone(Zone model)
        {
            try
            {
                return Ok(await _zoneService.UpdateZone(model));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ZoneController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// - Insert new zone
        /// - Access: Admin, SuperAdmin
        /// </summary>
        [HttpPost]
        [Authorize(Roles = Common.Roles.Admin + "," + Common.Roles.SuperAdmin)]
        public async Task<IActionResult> CreateZone(Zone model)
        {
            try
            {
                return Ok(await _zoneService.InsertZone(model));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ZoneController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion



    }
}
