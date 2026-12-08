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
    /// <summary>
    /// Company Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class CompanyController : ControllerBase
    {
        /// <summary>
        /// Company Constructor
        /// </summary>
        private readonly ICompanyService _companyService;
        private readonly IConverter _converter;
        private readonly ILogger<CompanyController> _logger;
        public CompanyController(ICompanyService companyService, ILogger<CompanyController> logger, IConverter converter)
        {
            _logger = logger;
            _companyService = companyService;
            _converter = converter;
        }

        /// <summary>
        /// GetCompanyOfType
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCompanyOfType(string code)
        {
            try
            {
                return Ok(await _companyService.GetCompanyOfType(code));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// GetCompanyList
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCompanyList([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _companyService.GetAllCompanies(parameters);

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
                return Ok(new { result = await _companyService.CheckCodeAvailability(Code) });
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
                return Ok(new { result = await _companyService.GetNextCode() });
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
        public async Task<IActionResult> Insert(CompanyVM Entity)
        {
            try
            {
                return Ok(await _companyService.Insert(Entity));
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
        public async Task<IActionResult> Update(CompanyVM Entity)
        {
            try
            {
                return Ok(await _companyService.Update(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetCompanyListPDF([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _companyService.GetAllCompanies(parameters);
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
                    HtmlContent = ListPdfTemplate.CompanyListTemplate(result),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "StyleSheet", "bootstrap.min.css") },
                    HeaderSettings = { FontName = "time new roman", FontSize = 10, Center = "Company List", Line = false, Spacing = 0.4 },
                    FooterSettings = { FontName = "time new roman", FontSize = 9, Center = ERP.Common.Client.COMPANY_NAME, Spacing = 0.4, Left = "[date] - [time]", Right = "Page [page] of [toPage]" }
                };

                var pdf = new HtmlToPdfDocument
                {
                    GlobalSettings = globalSetting,
                    Objects = { objectSetting }
                };

                return File(_converter.Convert(pdf), "application/octet-stream", "Company List.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCompanyListExcel([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _companyService.GetAllCompanies(parameters);
                using (var workbook = new XLWorkbook())
                {
                    var _worksheet = workbook.Worksheets.Add("Company List");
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
                        return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", "Company List.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Used to Insert or Update Company
        /// </summary>
        /// <param name="company"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertOrUpdate(CompanyDVM company)
        {
            try
            {
                return Ok(await _companyService.InsertOrUpdate(company));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
