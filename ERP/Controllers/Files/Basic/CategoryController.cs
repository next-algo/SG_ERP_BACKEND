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
    public class CategoryController : ControllerBase
    {
        private readonly IConverter _converter;
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;
        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger, IConverter converter)
        {
            _categoryService = categoryService;
            _logger = logger;
            _converter = converter;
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
                return Ok(new { result = await _categoryService.CheckCodeAvailability(Code) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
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
                return Ok(new { result = await _categoryService.GetNextCode() });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity Object</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(CategoryVM Entity)
        {
            try
            {
                return Ok(await _categoryService.Insert(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update Entity
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(CategoryVM Entity)
        {
            try
            {
                return Ok(await _categoryService.Update(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        [HttpGet]
        public async Task<IActionResult> GetCategoryList([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _categoryService.GetCategoryList(parameters);

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
                };

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoryListPDF([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _categoryService.GetCategoryList(parameters);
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
                    HtmlContent = ListPdfTemplate.CategoryListTemplate(result),
                    WebSettings = { DefaultEncoding = "utf-8", UserStyleSheet = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "StyleSheet", "bootstrap.min.css") },
                    HeaderSettings = { FontName = "time new roman", FontSize = 10, Center = "Category List", Line = false, Spacing = 0.4 },
                    FooterSettings = { FontName = "time new roman", FontSize = 9, Center = ERP.Common.Client.COMPANY_NAME, Spacing = 0.4, Left = "[date] - [time]", Right = "Page [page] of [toPage]" }
                };

                var pdf = new HtmlToPdfDocument
                {
                    GlobalSettings = globalSetting,
                    Objects = { objectSetting }
                };

                return File(_converter.Convert(pdf), "application/octet-stream", "Category List.pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetCategoryListExcel([FromQuery] QueryParameters parameters)
        {
            try
            {
                var result = await _categoryService.GetCategoryList(parameters);
                using (var workbook = new XLWorkbook())
                {
                    var _worksheet = workbook.Worksheets.Add("Category List");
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
                        return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", "Category List.xlsx");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [CategoryController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Category Bases on Given Codes
        /// </summary>
        /// <param name="code">null,null -> TypeCode,CompanyCode</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCategoriesOfCompany(string code)
        {
            try
            {
                return Ok(await _categoryService.GetCategoriesOfCompany(code));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [CategoryController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Incentive Category List
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetIncentiveCategoryList()
        {
            try
            {
                return Ok(await _categoryService.GetIncentiveCategoryList());
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [CategoryController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Used to Insert or Update Category
        /// </summary>
        /// <param name="category"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> InsertOrUpdate(CategoryDVM category)
        {
            try
            {
                return Ok(await _categoryService.InsertOrUpdate(category));

            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [CategoryController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
