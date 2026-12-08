using ClosedXML.Excel;
using DinkToPdf.Contracts;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Report;
using ERP.CustomAttributes;
using ERP.PdfTemplates;
using ERP.Service.Services;
using ERP.Service.Services.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.Reports
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.REPORTS)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class ReportController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly IItemReportService _itemReportService;
        private readonly IAccountService _accountService;
        private readonly ILogger<ReportController> _logger;
        private readonly IConverter _converter;
        private readonly ISecurityLayerService _securityLayerService;

        public ReportController(IReportService reportService,
            ILogger<ReportController> logger,
            IConverter converter,
            ISecurityLayerService securityLayerService,
            IAccountService accountService,
            IItemReportService itemReportService)
        {
            _reportService = reportService;
            _logger = logger;
            _converter = converter;
            _securityLayerService = securityLayerService;
            _accountService = accountService;
            _itemReportService = itemReportService;
        }

        /// <summary>
        /// Get Customer Report
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Search">Search Filter</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CustomerReport(DateTime From, DateTime To, string SaleType, string Branch, string Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.CustomerReport(From, To, SaleType, Branch, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Customer Report with Repeated Mobi;le Number 
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="Status">Status</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CustomerReportWithRepeatedMobileNumber(DateTime From, DateTime To, string SaleType, string Branch, string Search, char Status)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.CustomerReportWithRepeatedMobileNumber(From, To, SaleType, Branch, Search, Status);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Category Wise Sale With Margin
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        /// <param name="CustomerCode">Customer Code</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="CategoryCode">CategoryCode</param>
        /// <param name="CapacityCode">CapacityCode</param>
        /// <param name="SeriesCode">CapacityCode</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CategoriesSale(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? CapacityCode, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.CategoriesSale(From, To, Branch, SaleType, Count, CompanyCode, RateType, CustomerCode, Search, CategoryCode, CapacityCode, SeriesCode);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Branch Wise Sale With Fix And Lock Rate
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        /// <param name="CustomerCode">Customer Code</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="CategoryCode">CategoryCode</param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchWiseSaleWithFixAndLockRate(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.BranchWiseSaleWithFixAndLockRate(From, To, Branch, SaleType, Count, CompanyCode, RateType, CustomerCode, Search, CategoryCode, SeriesCode);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Category Wise Sale With Fix And Lock Rate
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        /// <param name="CustomerCode">Customer Code</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="CategoryCode">CategoryCode</param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CategoriesSaleWithFixAndLockRate(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CompanyCode, string RateType, string CustomerCode, string? Search, string? CategoryCode, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.CategoriesSaleWithFixAndLockRate(From, To, Branch, SaleType, Count, CompanyCode, RateType, CustomerCode, Search, CategoryCode, SeriesCode);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Categories Sale Comparison
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CategoriesSaleComparison([FromQuery] YearlyItemSaleComparisonQueryVM saleComparisonQueryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (saleComparisonQueryVM.BranchCode.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    saleComparisonQueryVM.BranchCode = await _securityLayerService.CheckBranches(saleComparisonQueryVM.BranchCode, UserSession);

                var _result = await _reportService.CategoriesSaleComparison(saleComparisonQueryVM);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Branch Sale Comparison
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchSaleComparison([FromQuery] YearlyItemSaleComparisonQueryVM saleComparisonQueryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (saleComparisonQueryVM.BranchCode.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    saleComparisonQueryVM.BranchCode = await _securityLayerService.CheckBranches(saleComparisonQueryVM.BranchCode, UserSession);

                var _result = await _reportService.BranchSaleComparison(saleComparisonQueryVM);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        ///// <summary>
        ///// Get Category Wise Sale Report With Margin
        ///// </summary>
        ///// <param name="From">MM/dd/yyyy</param>
        ///// <param name="To">MM/dd/yyyy</param>
        ///// <param name="Branch">Type Branch Code</param>
        ///// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        ///// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        ///// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        ///// <param name="ReportType">PDF: For PDF Report, EXCEL: For Excel Report</param>
        ///// <param name="ReportDescription">Description Includes Information About Applied Filters</param>
        ///// <param name="CustomerCode">Customer Code</param>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> CategoriesSalePrint(DateTime From, DateTime To, string Branch, string SaleType, int Count, string RateType, string ReportType, string CompanyCode, string ReportDescription, string CustomerCode)
        //{
        //    var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

        //    try
        //    {
        //        if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
        //            //Model Validations
        //            Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

        //        var _result = await _reportService.CategoriesSale(From, To, Branch, SaleType, Count, CompanyCode, RateType, CustomerCode);
        //        var _reportName = "Categories Wise Sale Report";
        //        //Find Required Data
        //        var _quantitySum = _result.Sum(x => x.Count);
        //        var _amountSum = _result.Sum(x => x.Total);
        //        var _marginSum = _result.Sum(x => x.Count3);
        //        var _itemsData = _result.Select(x => new
        //        {
        //            x.Code,
        //            CategoryDescription = x.Name,
        //            Quantity = x.Count.ToString("n0"),
        //            QuanityPrntge = ((double)x.Count / _quantitySum * 100).ToString("00.##"),
        //            Amount = x.Total.ToString("n0"),
        //            AmountPrntge = ((double)x.Total / _amountSum * 100).ToString("00.##"),
        //            Margin = ((double)x.Count3).ToString("n0"),
        //            MarginPrntge = ((double)x.Count3 / x.Total * 100).ToString("00.##")
        //        });

        //        //Creating Custom Model
        //        PdfVM[] models = new PdfVM[] {
        //            new PdfVM { ColumnName = "Code" , FieldName = "Code"},
        //            new PdfVM {ColumnName = "Category Description", FieldName = "CategoryDescription"},
        //            new PdfVM {ColumnName = "Qnty", FieldName = "Quantity", Footer = _quantitySum.ToString("n0"), CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "QuanityPrntge", CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "Amount", FieldName = "Amount", Footer = _amountSum.ToString("n0"), CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "AmountPrntge", CSS_Classes ="text-right"},
        //            new PdfVM {ColumnName = "Margin", FieldName = "Margin", Footer = ((double)_marginSum).ToString("n0"), CSS_Classes ="text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "MarginPrntge", Footer = ((double)_marginSum/_amountSum*100).ToString("00.##"), CSS_Classes ="text-right"}
        //        };

        //        if (ReportType == Common.ReportType.PDF)
        //        {
        //            var _HtmlContent = ListPdfTemplate.GenericListTemplate(_itemsData, models, ReportDescription);
        //            var _doc = PDFHelper.HtmlToPdfDocument(ref _HtmlContent, _reportName);
        //            return File(_converter.Convert(_doc), "application/octet-stream", _reportName + ".pdf");
        //        }
        //        else if (ReportType == Common.ReportType.EXCEL)
        //        {
        //            using (var workbook = new XLWorkbook())
        //            {
        //                var _currentRow = 0;
        //                //Create New Worksheet
        //                var _worksheet = workbook.Worksheets.Add(_reportName);
        //                //Adding Title and Description
        //                _worksheet.Cell(++_currentRow, 1).Value = _reportName;
        //                _worksheet.Cell(++_currentRow, 1).Value = ReportDescription;

        //                //Create Headings
        //                ++_currentRow;
        //                for (int i = 0; i < models.Length; i++)
        //                {
        //                    _worksheet.Cell(_currentRow, i + 1).Value = models[i].ColumnName;
        //                }

        //                //Create List
        //                foreach (var item in _itemsData)
        //                {
        //                    _currentRow++;
        //                    for (int i = 0; i < models.Length; i++)
        //                    {
        //                        _worksheet.Cell(_currentRow, i + 1).Value = (XLCellValue)item.GetType().GetProperty(models[i].FieldName).GetValue(item, null);
        //                    }
        //                }

        //                //Create Footer
        //                _currentRow++;
        //                for (int i = 0; i < models.Length; i++)
        //                {
        //                    _worksheet.Cell(_currentRow, i + 1).Value = models[i].Footer;
        //                }

        //                using (var stream = new MemoryStream())
        //                {
        //                    workbook.SaveAs(stream);
        //                    return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", _reportName + ".xlsx");
        //                }
        //            }
        //        }

        //        return BadRequest();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}

        /// <summary>
        /// Get Category Wise Sale With Margin
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        /// <param name="CustomerCode">Customer Code</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="CompanyCode">Company Code</param>
        /// <param name="CapacityCode">Company Code</param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        [HttpGet]
        public async Task<IActionResult> CompaniesSale(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? CapacityCode, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.CompaniesSale(From, To, Branch, SaleType, Count, CategoryCode, RateType, CustomerCode, Search, CompanyCode, CapacityCode, SeriesCode);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Category Wise Sale With Fix And Lock Rate
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        /// <param name="CustomerCode">Customer Code</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="CompanyCode">Company Code</param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        [HttpGet]
        public async Task<IActionResult> CompaniesSaleWithFixAndLockRate(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CategoryCode, string RateType, string CustomerCode, string? Search, string? CompanyCode, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.CompaniesSaleWithFixAndLockRate(From, To, Branch, SaleType, Count, CategoryCode, RateType, CustomerCode, Search, CompanyCode, SeriesCode);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Companies Sale Comparison
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CompaniesSaleComparison([FromQuery] YearlyItemSaleComparisonQueryVM saleComparisonQueryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (saleComparisonQueryVM.BranchCode.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    saleComparisonQueryVM.BranchCode = await _securityLayerService.CheckBranches(saleComparisonQueryVM.BranchCode, UserSession);

                var _result = await _reportService.CompaniesSaleComparison(saleComparisonQueryVM);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        ///// <summary>
        ///// Get Category Wise Sale Report With Margin
        ///// </summary>
        ///// <param name="From">MM/dd/yyyy</param>
        ///// <param name="To">MM/dd/yyyy</param>
        ///// <param name="Branch">Type Branch Code</param>
        ///// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        ///// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        ///// <param name="CategoryCode">Type Category Code</param>
        ///// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        ///// <param name="ReportType">PDF: For PDF Report, EXCEL: For Excel Report</param>
        ///// <param name="ReportDescription">Description Includes Information About Applied Filters</param>
        //[HttpGet]
        //public async Task<IActionResult> CompaniesSalePrint(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CategoryCode, string RateType, string ReportType, string ReportDescription, string CustomerCode)
        //{
        //    var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

        //    try
        //    {
        //        if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
        //            //Model Validations
        //            Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

        //        var _result = await _reportService.CompaniesSale(From, To, Branch, SaleType, Count, CategoryCode, RateType, CustomerCode);

        //        var _reportName = "Companies Wise Sale Report";
        //        //Find Required Data
        //        var _quantitySum = _result.Sum(x => x.Count);
        //        var _amountSum = _result.Sum(x => x.Total);
        //        var _marginSum = _result.Sum(x => x.Count3);
        //        var _itemsData = _result.Select(x => new
        //        {
        //            x.Code,
        //            CompanyDescription = x.Name,
        //            Quantity = x.Count.ToString("n0"),
        //            QuanityPrntge = ((double)x.Count / _quantitySum * 100).ToString("00.##"),
        //            Amount = x.Total.ToString("n0"),
        //            AmountPrntge = ((double)x.Total / _amountSum * 100).ToString("00.##"),
        //            Margin = ((double)x.Count3).ToString("n0"),
        //            MarginPrntge = ((double)x.Count3 / x.Total * 100).ToString("00.##")
        //        });

        //        //Creating Custom Model
        //        PdfVM[] models = new PdfVM[] {
        //            new PdfVM { ColumnName = "Code" , FieldName = "Code"},
        //            new PdfVM {ColumnName = "Company Description", FieldName = "CompanyDescription"},
        //            new PdfVM {ColumnName = "Qnty", FieldName = "Quantity", Footer = _quantitySum.ToString("n0"), CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "QuanityPrntge", CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "Amount", FieldName = "Amount", Footer = _amountSum.ToString("n0"), CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "AmountPrntge", CSS_Classes ="text-right"},
        //            new PdfVM {ColumnName = "Margin", FieldName = "Margin", Footer = ((double)_marginSum).ToString("n0"), CSS_Classes ="text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "MarginPrntge", Footer = ((double)_marginSum/_amountSum*100).ToString("00.##"), CSS_Classes ="text-right"}
        //        };

        //        if (ReportType == Common.ReportType.PDF)
        //        {
        //            var _HtmlContent = ListPdfTemplate.GenericListTemplate(_itemsData, models, ReportDescription);
        //            var _doc = PDFHelper.HtmlToPdfDocument(ref _HtmlContent, _reportName);
        //            return File(_converter.Convert(_doc), "application/octet-stream", _reportName + ".pdf");
        //        }
        //        else if (ReportType == Common.ReportType.EXCEL)
        //        {
        //            using (var workbook = new XLWorkbook())
        //            {
        //                var _currentRow = 0;
        //                //Create New Worksheet
        //                var _worksheet = workbook.Worksheets.Add(_reportName);
        //                //Adding Title and Description
        //                _worksheet.Cell(++_currentRow, 1).Value = _reportName;
        //                _worksheet.Cell(++_currentRow, 1).Value = ReportDescription;

        //                //Create Headings
        //                ++_currentRow;
        //                for (int i = 0; i < models.Length; i++)
        //                {
        //                    _worksheet.Cell(_currentRow, i + 1).Value = models[i].ColumnName;
        //                }

        //                //Create List
        //                foreach (var item in _itemsData)
        //                {
        //                    _currentRow++;
        //                    for (int i = 0; i < models.Length; i++)
        //                    {
        //                        _worksheet.Cell(_currentRow, i + 1).Value = (XLCellValue)item.GetType().GetProperty(models[i].FieldName).GetValue(item, null);
        //                    }
        //                }

        //                //Create Footer
        //                _currentRow++;
        //                for (int i = 0; i < models.Length; i++)
        //                {
        //                    _worksheet.Cell(_currentRow, i + 1).Value = models[i].Footer;
        //                }

        //                using (var stream = new MemoryStream())
        //                {
        //                    workbook.SaveAs(stream);
        //                    return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", _reportName + ".xlsx");
        //                }
        //            }
        //        }

        //        return BadRequest();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}


        /// <summary>
        /// Get Item Wise Sale With Margin
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="CapacityCode">CapacityCode Filter</param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        [HttpGet]
        public async Task<IActionResult> ItemSale(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? CapacityCode, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.ItemSale(From, To, Branch, SaleType, Count, CategoryCode, CompanyCode, RateType, Search, CapacityCode, SeriesCode);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item Wise Sale With Fix And Lock Rate
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        /// <param name="Search">Search Filter</param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        [HttpGet]
        public async Task<IActionResult> ItemSaleWithFixAndLockRate(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string? Search, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                var _result = await _reportService.ItemSaleWithFixAndLockRate(From, To, Branch, SaleType, Count, CategoryCode, CompanyCode, RateType, Search, SeriesCode);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Item Sale Comparison
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemSaleComparison([FromQuery] YearlyItemSaleComparisonQueryVM saleComparisonQueryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (saleComparisonQueryVM.BranchCode.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    saleComparisonQueryVM.BranchCode = await _securityLayerService.CheckBranches(saleComparisonQueryVM.BranchCode, UserSession);

                var _result = await _reportService.ItemSaleComparison(saleComparisonQueryVM);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Get Branch Wise BM Turnover
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="Search">Search Filter</param>
        [HttpGet]
        public async Task<IActionResult> BranchWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {

                await _securityLayerService.CheckBranches(BranchCode, UserSession);

                var _result = await _reportService.BranchWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Company Wise BM Turnover
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="Search">Search Filter</param>
        [HttpGet]
        public async Task<IActionResult> CompanyWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {

                await _securityLayerService.CheckBranches(BranchCode, UserSession);

                var _result = await _reportService.CompanyWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Category Wise BM Turnover
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="Search">Search Filter</param>
        [HttpGet]
        public async Task<IActionResult> CategoryWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {

                await _securityLayerService.CheckBranches(BranchCode, UserSession);

                var _result = await _reportService.CategoryWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Wise BM Turnover
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="CategoryCode">Type Category Code</param>
        /// <param name="CompanyCode">Type Company Code</param>
        /// <param name="Search">Search Filter</param>
        [HttpGet]
        public async Task<IActionResult> SaleWiseBMTurnover(DateTime From, DateTime To, string BranchCode, string SaleType, string CompanyCode, string? CategoryCode, string? Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {

                await _securityLayerService.CheckBranches(BranchCode, UserSession);

                var _result = await _reportService.SaleWiseBMTurnover(From, To, BranchCode, SaleType, CompanyCode, CategoryCode, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        ///// <summary>
        ///// Get Item Wise Sale Report With Margin
        ///// </summary>
        ///// <param name="From">MM/dd/yyyy</param>
        ///// <param name="To">MM/dd/yyyy</param>
        ///// <param name="Branch">Type Branch Code</param>
        ///// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        ///// <param name="Count"> -1: To Get All, {n}: n will be any number</param>
        ///// <param name="CategoryCode">Type Category Code</param>
        ///// <param name="CompanyCode">Type Company Code</param>
        ///// <param name="RateType">01: ActualRate, 02: SMRate, 03: PurchaseRate</param>
        ///// <param name="ReportType">PDF: For PDF Report, EXCEL: For Excel Report</param>
        ///// <param name="ReportDescription">Description Includes Information About Applied Filters</param>
        ///// <returns></returns>
        //[HttpGet]
        //public async Task<IActionResult> ItemSalePrint(DateTime From, DateTime To, string Branch, string SaleType, int Count, string CategoryCode, string CompanyCode, string RateType, string ReportType, string ReportDescription)
        //{
        //    var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

        //    try
        //    {
        //        if (Branch.ToUpper() != Common.Constants.PRIMARY_SALE)
        //            //Model Validations
        //            Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

        //        var _reportName = "Item Wise Sale Report";

        //        var _result = await _reportService.ItemSale(From, To, Branch, SaleType, Count, CategoryCode, CompanyCode, RateType);

        //        //Find Required Data
        //        var _quantitySum = _result.Sum(x => x.Count);
        //        var _amountSum = _result.Sum(x => x.Total);
        //        var _marginSum = _result.Sum(x => x.Count3);
        //        var _itemsData = _result.Select(x => new
        //        {
        //            x.Code,
        //            ItemDescription = x.Name,
        //            Quantity = x.Count.ToString("n0"),
        //            QuanityPrntge = ((double)x.Count / _quantitySum * 100).ToString("00.##"),
        //            Amount = x.Total.ToString("n0"),
        //            AmountPrntge = ((double)x.Total / _amountSum * 100).ToString("00.##"),
        //            Margin = ((double)x.Count3).ToString("n0"),
        //            MarginPrntge = ((double)x.Count3 / x.Total * 100).ToString("00.##")
        //        });

        //        //Creating Custom Model
        //        PdfVM[] models = new PdfVM[] {
        //            new PdfVM { ColumnName = "Code" , FieldName = "Code"},
        //            new PdfVM {ColumnName = "Item Description", FieldName = "ItemDescription"},
        //            new PdfVM {ColumnName = "Qnty", FieldName = "Quantity", Footer = _quantitySum.ToString("n0"), CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "QuanityPrntge", CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "Amount", FieldName = "Amount", Footer = _amountSum.ToString("n0"), CSS_Classes = "text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "AmountPrntge", CSS_Classes ="text-right"},
        //            new PdfVM {ColumnName = "Margin", FieldName = "Margin", Footer = ((double)_marginSum).ToString("n0"), CSS_Classes ="text-right"},
        //            new PdfVM {ColumnName = "%age", FieldName = "MarginPrntge", Footer = ((double)_marginSum/_amountSum*100).ToString("00.##"), CSS_Classes ="text-right"}
        //        };

        //        if (ReportType == Common.ReportType.PDF)
        //        {
        //            var _HtmlContent = ListPdfTemplate.GenericListTemplate(_itemsData, models, ReportDescription);
        //            var _doc = PDFHelper.HtmlToPdfDocument(ref _HtmlContent, _reportName);
        //            return File(_converter.Convert(_doc), "application/octet-stream", _reportName + ".pdf");
        //        }
        //        else if (ReportType == Common.ReportType.EXCEL)
        //        {
        //            using (var workbook = new XLWorkbook())
        //            {
        //                var _currentRow = 0;
        //                //Create New Worksheet
        //                var _worksheet = workbook.Worksheets.Add(_reportName);
        //                //Adding Title and Description
        //                _worksheet.Cell(++_currentRow, 1).Value = _reportName;
        //                _worksheet.Cell(++_currentRow, 1).Value = ReportDescription;

        //                //Create Headings
        //                ++_currentRow;
        //                for (int i = 0; i < models.Length; i++)
        //                {
        //                    _worksheet.Cell(_currentRow, i + 1).Value = models[i].ColumnName;
        //                }

        //                //Create List
        //                foreach (var item in _itemsData)
        //                {
        //                    _currentRow++;
        //                    for (int i = 0; i < models.Length; i++)
        //                    {
        //                        _worksheet.Cell(_currentRow, i + 1).Value = (XLCellValue)item.GetType().GetProperty(models[i].FieldName).GetValue(item, null);
        //                    }
        //                }

        //                //Create Footer
        //                _currentRow++;
        //                for (int i = 0; i < models.Length; i++)
        //                {
        //                    _worksheet.Cell(_currentRow, i + 1).Value = models[i].Footer;
        //                }

        //                using (var stream = new MemoryStream())
        //                {
        //                    workbook.SaveAs(stream);
        //                    return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", _reportName + ".xlsx");
        //                }
        //            }
        //        }

        //        return BadRequest();
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
        //        return BadRequest(new { message = ex.Message });
        //    }
        //}


        /// <summary>
        /// Get Daily Sale With Filters
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="ItemFilter">null,null,null,null: TypeCode,CompanyCode,CategoryCode,CapacityCode,StoreCode</param>
        /// <param name="Search">Search Will Apply on Item Code and Item Description Field Only</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemSaleReport(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (BranchCode.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                var _result = await _reportService.ItemSaleReport(From, To, BranchCode, SaleType, ItemFilter, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                    totalAmount = _result.Sum(x => x.Amount)
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));
                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Report Print
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="ItemFilter">null,null,null,null: TypeCode,CompanyCode,CategoryCode,CapacityCode</param>
        /// <param name="Search">Search Will Apply on Item Code and Item Description Field Only</param>
        /// <param name="ReportType">PDF: For PDF Report, EXCEL: For Excel Report</param>
        /// <param name="ReportDescription">Description Includes Information About Applied Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemSaleReportPrint(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search, string ReportType, string ReportDescription)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                var _reportName = "Item Sale Report";

                var _result = await _reportService.ItemSaleReport(From, To, BranchCode, SaleType, ItemFilter, Search);

                //Find Required Data
                var _quantitySum = _result.Sum(x => x.Quantity);
                var _amountSum = _result.Sum(x => x.Amount);
                var _itemsData = _result.Select(x => new
                {
                    x.Code,
                    ItemDescription = x.Name,
                    Rate = x.Rate.ToString("n0"),
                    Quantity = x.Quantity.ToString("n0"),
                    QuanityPrntge = ((double)x.Quantity / _quantitySum * 100).ToString("00.##"),
                    Amount = x.Amount.ToString("n0"),
                    AmountPrntge = ((double)x.Amount / _amountSum * 100).ToString("00.##"),
                });

                //Creating Custom Model
                PdfVM[] models = new PdfVM[] {
                    new PdfVM { ColumnName = "Code" , FieldName = "Code"},
                    new PdfVM {ColumnName = "Item Description", FieldName = "ItemDescription"},
                    new PdfVM {ColumnName = "Rate", FieldName = "Rate", CSS_Classes = "text-right"},
                    new PdfVM {ColumnName = "Qnty", FieldName = "Quantity", Footer = _quantitySum.ToString("n0"), CSS_Classes = "text-right"},
                    new PdfVM {ColumnName = "%age", FieldName = "QuanityPrntge", CSS_Classes = "text-right"},
                    new PdfVM {ColumnName = "Amount", FieldName = "Amount", Footer = _amountSum.ToString("n0"), CSS_Classes = "text-right"},
                    new PdfVM {ColumnName = "%age", FieldName = "AmountPrntge", CSS_Classes ="text-right"},
                };

                if (ReportType == Common.ReportType.PDF)
                {
                    var _HtmlContent = ListPdfTemplate.GenericListTemplate(_itemsData, models, ReportDescription);
                    var _doc = PDFHelper.HtmlToPdfDocument(ref _HtmlContent, _reportName);
                    return File(_converter.Convert(_doc), "application/octet-stream", _reportName + ".pdf");
                }
                else if (ReportType == Common.ReportType.EXCEL)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var _currentRow = 0;
                        //Create New Worksheet
                        var _worksheet = workbook.Worksheets.Add(_reportName);
                        //Adding Title and Description
                        _worksheet.Cell(++_currentRow, 1).Value = _reportName;
                        _worksheet.Cell(++_currentRow, 1).Value = ReportDescription;

                        //Create Headings
                        ++_currentRow;
                        for (int i = 0; i < models.Length; i++)
                        {
                            _worksheet.Cell(_currentRow, i + 1).Value = models[i].ColumnName;
                        }

                        //Create List
                        foreach (var item in _itemsData)
                        {
                            _currentRow++;
                            for (int i = 0; i < models.Length; i++)
                            {
                                _worksheet.Cell(_currentRow, i + 1).Value = (XLCellValue)item.GetType().GetProperty(models[i].FieldName).GetValue(item, null);
                            }
                        }

                        //Create Footer
                        _currentRow++;
                        for (int i = 0; i < models.Length; i++)
                        {
                            _worksheet.Cell(_currentRow, i + 1).Value = models[i].Footer;
                        }

                        using (var stream = new MemoryStream())
                        {
                            workbook.SaveAs(stream);
                            return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", _reportName + ".xlsx");
                        }
                    }
                }

                return BadRequest();
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Report Group By Branch With Filters
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="ItemFilter">null,null,null,null: TypeCode,CompanyCode,CategoryCode,CapacityCode</param>
        /// <param name="Search">Search Will Apply on Item Code and Item Description Field Only</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemSaleReportGroupByBranch(DateTime From, DateTime To, string SaleType, string ItemFilter, string Search)
        {
            try
            {
                var _result = await _reportService.ItemSaleReportGroupByBranch(From, To, SaleType, ItemFilter, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));
                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Report Group By Saleman With Filters
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="ItemFilter">null,null,null,null: TypeCode,CompanyCode,CategoryCode,CapacityCode</param>
        /// <param name="Search">Search Will Apply on Item Code and Item Description Field Only</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemSaleReportGroupBySaleMan(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            try
            {
                var _result = await _reportService.ItemSaleReportGroupBySaleMan(From, To, BranchCode, SaleType, ItemFilter, Search);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));
                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Category Wise Sale Report With Margin
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="ItemFilter">Filters</param>
        /// <param name="Search">Any Search Query</param>
        /// <param name="ReportType">PDF: For PDF Report, EXCEL: For Excel Report</param>
        /// <param name="ReportDescription">Description Includes Information About Applied Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemSaleReportGroupBySaleManPrint(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search, string ReportType, string ReportDescription)
        {
            try
            {
                var _result = await _reportService.ItemSaleReportGroupBySaleMan(From, To, BranchCode, SaleType, ItemFilter, Search);
                var _reportName = "Item Sale Report Saleman Wise";
                //Find Required Data
                var _quantitySum = _result.Sum(x => x.Quantity);
                var _itemsData = _result.Select(x => new
                {
                    EmployeeCode = x.Code,
                    EmployeeName = x.Name,
                    Quantity = x.Quantity.ToString("n0"),
                    QuanityPrntge = ((double)x.Quantity / _quantitySum * 100).ToString("00.##"),
                });

                //Creating Custom Model
                PdfVM[] models = new PdfVM[] {
                    new PdfVM { ColumnName = "Employee Code" , FieldName = "EmployeeCode"},
                    new PdfVM {ColumnName = "Employee Name", FieldName = "EmployeeName"},
                    new PdfVM {ColumnName = "Quantity", FieldName = "Quantity", Footer = _quantitySum.ToString("n0"), CSS_Classes = "text-right"},
                    new PdfVM {ColumnName = "%age", FieldName = "QuanityPrntge", CSS_Classes = "text-right"},
                };

                if (ReportType == Common.ReportType.PDF)
                {
                    var _HtmlContent = ListPdfTemplate.GenericListTemplate(_itemsData, models, ReportDescription);
                    var _doc = PDFHelper.HtmlToPdfDocument(ref _HtmlContent, _reportName);
                    return File(_converter.Convert(_doc), "application/octet-stream", _reportName + ".pdf");
                }
                else if (ReportType == Common.ReportType.EXCEL)
                {
                    using (var workbook = new XLWorkbook())
                    {
                        var _currentRow = 0;
                        //Create New Worksheet
                        var _worksheet = workbook.Worksheets.Add(_reportName);
                        //Adding Title and Description
                        _worksheet.Cell(++_currentRow, 1).Value = _reportName;
                        _worksheet.Cell(++_currentRow, 1).Value = ReportDescription;

                        //Create Headings
                        ++_currentRow;
                        for (int i = 0; i < models.Length; i++)
                        {
                            _worksheet.Cell(_currentRow, i + 1).Value = models[i].ColumnName;
                        }

                        //Create List
                        foreach (var item in _itemsData)
                        {
                            _currentRow++;
                            for (int i = 0; i < models.Length; i++)
                            {
                                _worksheet.Cell(_currentRow, i + 1).Value = (XLCellValue)item.GetType().GetProperty(models[i].FieldName).GetValue(item, null);
                            }
                        }

                        //Create Footer
                        _currentRow++;
                        for (int i = 0; i < models.Length; i++)
                        {
                            _worksheet.Cell(_currentRow, i + 1).Value = models[i].Footer;
                        }

                        using (var stream = new MemoryStream())
                        {
                            workbook.SaveAs(stream);
                            return File(stream.ToArray(), "application/vnd.openxm1formats-officedocument.spreadsheetml.sheet", _reportName + ".xlsx");
                        }
                    }
                }

                return BadRequest();
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [ReportController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Daily Sale in Graph Format
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="SaleType">All: Get All Type, 12: Cash Sale, 14: Installment Salem, Credit: Credit Sale</param>
        /// <param name="ItemFilter">null,null,null,null: TypeCode,CompanyCode,CategoryCode,CapacityCode</param>
        /// <param name="Search">Search Will Apply on Item Code and Item Description Field Only</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemSaleQuantityAmountGraph(DateTime From, DateTime To, string BranchCode, string SaleType, string ItemFilter, string Search)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                if (BranchCode.ToUpper() != Common.Constants.PRIMARY_SALE)
                    //Model Validations
                    BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.ItemSaleQuantityAmountGraph(From, To, BranchCode, SaleType, ItemFilter, Search));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Get Payment Report
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">BranchCode</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> PaymentReport(DateTime From, DateTime To, string BranchCode, string FinancialYear)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(new
                {
                    Summary = await _reportService.PaymentAndCollectionGroupByCodeWithBalance(From, To, BranchCode, Constants.PAYMENT, FinancialYear),
                    Detail = await _reportService.PaymentAndCollectionVoucherDetail(From, To, BranchCode, Constants.PAYMENT)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Collection Report
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">BranchCode</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CollectionReport(DateTime From, DateTime To, string BranchCode, string FinancialYear)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(new
                {
                    Summary = await _reportService.PaymentAndCollectionGroupByCodeWithBalance(From, To, BranchCode, Constants.COLLECTION, FinancialYear),
                    Detail = await _reportService.PaymentAndCollectionVoucherDetail(From, To, BranchCode, Constants.COLLECTION),
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Expense Report
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">BranchCode</param>
        /// <param name="Type">Type</param>
        /// <param name="SaleType">Type</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchExpenseReport(DateTime From, DateTime To, string BranchCode, string Type, string SaleType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(new
                {
                    Summary = await _reportService.BranchExpenseGroupByCode(From, To, BranchCode, Type, SaleType),
                    Detail = await _reportService.BranchExpense(From, To, BranchCode, Type, SaleType)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Branch Wise Expense Comparison
        /// </summary>
        /// <param name="PreviousFrom"></param>
        /// <param name="PreviousTo"></param>
        /// <param name="CurrentFrom"></param>
        /// <param name="CurrentTo"></param>
        /// <param name="BranchCode"></param>
        /// <param name="SaleType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchWiseExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.BranchWiseExpenseComparison(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode, SaleType));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Branch Wise Expense Comparison Second Level
        /// </summary>
        /// <param name="PreviousFrom"></param>
        /// <param name="PreviousTo"></param>
        /// <param name="CurrentFrom"></param>
        /// <param name="CurrentTo"></param>
        /// <param name="BranchCode"></param>
        /// <param name="SaleType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchWiseExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.BranchWiseExpenseComparison_SecondLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode, SaleType));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Branch Wise Expense Comparison Third Level
        /// </summary>
        /// <param name="PreviousFrom"></param>
        /// <param name="PreviousTo"></param>
        /// <param name="CurrentFrom"></param>
        /// <param name="CurrentTo"></param>
        /// <param name="BranchCode"></param>
        /// <param name="SaleType"></param>
        /// <param name="SecondLevelAccount"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchWiseExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType, string SecondLevelAccount)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.BranchWiseExpenseComparison_ThirdLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode, SaleType, SecondLevelAccount));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// HO Expense Yearly Comparison - First Level
        /// </summary>
        /// <param name="PreviousFrom"></param>
        /// <param name="PreviousTo"></param>
        /// <param name="CurrentFrom"></param>
        /// <param name="CurrentTo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> HeadOfficeExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string? BranchCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                return Ok(await _reportService.HeadOfficeExpenseComparison(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, BranchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// HO Expense Yearly Comparison - Second Level
        /// </summary>
        /// <param name="PreviousFrom"></param>
        /// <param name="PreviousTo"></param>
        /// <param name="CurrentFrom"></param>
        /// <param name="CurrentTo"></param>
        /// <param name="FirstLevelAccount">Code returned by the first level, 71-21-000 or 71-11-000</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> HeadOfficeExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string FirstLevelAccount, string? BranchCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                return Ok(await _reportService.HeadOfficeExpenseComparison_SecondLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, FirstLevelAccount, BranchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// HO Expense Yearly Comparison - Third Level
        /// </summary>
        /// <param name="PreviousFrom"></param>
        /// <param name="PreviousTo"></param>
        /// <param name="CurrentFrom"></param>
        /// <param name="CurrentTo"></param>
        /// <param name="SecondLevelAccount">Code returned by the second level, e.g. 71-11</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> HeadOfficeExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string SecondLevelAccount, string? BranchCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                return Ok(await _reportService.HeadOfficeExpenseComparison_ThirdLevel(PreviousFrom, PreviousTo, CurrentFrom, CurrentTo, SecondLevelAccount, BranchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }



        /// <summary>
        /// Get JV Report
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="BranchCode">BranchCode</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchJVReport(DateTime From, DateTime To, string BranchCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.JournalVoucher(From, To, BranchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Profit Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchProfitReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(new
                {
                    Sale = await _reportService.GetSaleWithMargin(salesFilter),
                    Expense = await _reportService.BranchExpense(salesFilter.From, salesFilter.To, salesFilter.BranchCode, salesFilter.SaleType, salesFilter.SaleType),
                    OtherIncome = await _reportService.BranchOtherIncome(salesFilter.From, salesFilter.To, salesFilter.BranchCode, Constants.ALLDATA)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Monthly (DayWise) Profit Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchMonthlyProfitReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.GetMonthlyProfitReport(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Profit Report Summary
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetProfitReportSummary([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.GetProfitReportSummary(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Profit Report Summary Yearly
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetBranchProfitReportSummary_Yearly([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.GetBranchProfitReportSummary_Yearly(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Yearly Purchase Comparison (Current vs Previous) grouped by Level (CATEGORY | COMPANY | ITEM)
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> YearlyPurchaseComparison([FromQuery] YearlyPurchaseComparisonQueryVM comparisonQueryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                comparisonQueryVM.BranchCode = await _securityLayerService.CheckBranches(comparisonQueryVM.BranchCode, UserSession);

                var _result = await _reportService.YearlyPurchaseComparison(comparisonQueryVM);
                var paginationMetadata = new
                {
                    totalCount = _result.Count,
                };
                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SaleReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.SaleReport(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Detail Report For HO
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SaleDetailReport_HO([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.SaleDetailReport_HO(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Item Movememt Report For HO
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemMovementReport_HO([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.ItemMovementReport_HO(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Customer Sale Margin Detail Report For HO
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CustomerSaleMarginDetailReport_HO([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.CustomerSaleMarginDetailReport_HO(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Item Issue Receive Comparison HO
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="Type"></param>
        /// <param name="BranchCode"></param>
        /// <param name="SeriesCode">SeriesCode Filter</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemIssueReceiveComparison_HO(DateTime From, DateTime To, string Type, string BranchCode, string? SeriesCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _reportService.ItemIssueReceiveComparison(From, To, Type, BranchCode, SeriesCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Item Issue / Receive Comparison By ItemCode_HO
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="BranchCode"></param>
        /// <param name="ItemCode"></param>
        /// <param name="Type"></param>
        /// <param name="Rate"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ItemIssueReceiveComparisonByItemCode_HO(DateTime From, DateTime To, string BranchCode, string ItemCode, string Type, double Rate)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _reportService.ItemIssueReceiveComparisonByItemCode(From, To, BranchCode, ItemCode, Type, Rate));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Customer Sale Margin Summary Report For HO
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CustomerSaleMarginSummaryReport_HO([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.CustomerSaleMarginSummaryReport_HO(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Return Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SaleReturnReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.SaleReturnReport(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Purchase Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> PurchaseReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.PurchaseReport(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Purchase Report Summary
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> PurchaseReportSummary([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.PurchaseReportSummary(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Purchase Order Report (CompanyCode, CategoryCode, SubCategoryCode, TypeCode, ItemCode, AccountCode)
        /// ViewType : ALL -> All Data, OS -> Outstanding
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> PurchaseOrderReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.PurchaseOrderReport(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Purchase Order To GRN Report (CompanyCode, CategoryCode, SubCategoryCode, TypeCode, ItemCode, AccountCode)
        /// ViewType : ALL -> All Data, OS -> Outstanding
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> PurchaseOrderToGRNReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.PurchaseOrderToGRNReport(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get GRN To Purchase Report (CompanyCode, CategoryCode, SubCategoryCode, TypeCode, ItemCode, AccountCode)
        /// ViewType : ALL -> All Data, OS -> Outstanding
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GRNToPurchaseReport([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _reportService.GRNToPurchaseReport(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Purchase Tax Register (CompanyCode, CategoryCode, SubCategoryCode, TypeCode, ItemCode, AccountCode)
        /// </summary>
        /// <param name="filter"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> PurchaseTaxRegister(ItemFilterVM filter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                filter.BranchCode = await _securityLayerService.CheckBranches(filter.BranchCode, UserSession);

                return Ok(await _reportService.PurchaseTaxRegister(filter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Trial Balance Report
        /// </summary>
        /// <param name="From">MM/dd/yyyy</param>
        /// <param name="To">MM/dd/yyyy</param>
        /// <param name="Branch">Type Branch Code</param>
        /// <param name="Level">Trial Balance Level</param>
        /// <param name="FinancialYear">Financial Year</param>
        /// <param name="AccountCode">Account Code (00-00-) For Specific Accounts</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> TrialBalance(DateTime From, DateTime To, string Branch, string Level, string FinancialYear, string AccountCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                Branch = await _securityLayerService.CheckBranches(Branch, UserSession);

                return Ok(await _reportService.TrialBalance(From, To, Branch, Level, FinancialYear, AccountCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Balance Report
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BalanceReport([FromQuery] BalanceReportVM balanceReportVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                balanceReportVM.BranchCode = await _securityLayerService.CheckBranches(balanceReportVM.BranchCode, UserSession);

                return Ok(await _reportService.BalanceReport(balanceReportVM));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Control Code Balance Report
        /// </summary>
        /// <param name="balanceReportVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ControlCodeBalanceReport([FromQuery] ControlCodeBalanceReportVM balanceReportVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                balanceReportVM.BranchCode = await _securityLayerService.CheckBranches(balanceReportVM.BranchCode, UserSession);

                return Ok(await _reportService.ControlCodeBalanceReport(balanceReportVM));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Shop Balance Comparison Report (Only send data in To, Financial Year)
        /// </summary>
        /// <param name="balanceReportVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ShopBalanceComparisonReport([FromQuery] BalanceReportVM balanceReportVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                balanceReportVM.BranchCode = await _securityLayerService.CheckBranches(balanceReportVM.BranchCode, UserSession);

                return Ok(await _reportService.ShopBalanceComparisonReport(balanceReportVM));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Receivable Ageing Report
        /// </summary>
        /// <param name="ToDate">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        ///  <param name="DaysGap">Days Gap</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> ReceivableAgeingReport(DateTime ToDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.ReceivableAgeing(ToDate, BranchCode, AccountCode, FinancialYear, DaysGap));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Payable Ageing Report
        /// </summary>
        /// <param name="ToDate">MM/dd/yyyy</param>
        /// <param name="BranchCode">Type Branch Code</param>
        /// <param name="FinancialYear">Financial Year</param>
        ///  <param name="DaysGap">Days Gap</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> PayableAgeingReport(DateTime ToDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.PayableAgeing(ToDate, BranchCode, AccountCode, FinancialYear, DaysGap));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        ///  Get Customer Booking
        /// </summary>
        /// <param name="dailyDocumentEditQueryVM">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDailyDocumentEditReport([FromQuery] DailyDocumentEditQueryVM dailyDocumentEditQueryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                dailyDocumentEditQueryVM.BranchCode = await _securityLayerService.CheckBranches(dailyDocumentEditQueryVM.BranchCode, UserSession);

                return Ok(await _accountService.GetOldLog(dailyDocumentEditQueryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        ///  Sale Tax Register
        /// </summary>
        /// <param name="filter">Query</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SaleTaxRegister([FromQuery] ItemFilterVM filter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                filter.BranchCode = await _securityLayerService.CheckBranches(filter.BranchCode, UserSession);

                return Ok(await _reportService.SaleTaxRegister(filter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Tax Deduction Register
        /// </summary>
        /// <param name="queryVM"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> TaxDeductionRegister(TaxDeductionRegisterQueryVM queryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _reportService.TaxDeductionRegister(queryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// FBR Sale Report Header
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="Type"></param>
        /// <param name="Status"></param>
        /// <param name="BranchCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> FBRSaleReportHeader(DateTime From, DateTime To, string Type, string Status, string BranchCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                BranchCode = await _securityLayerService.CheckBranches(BranchCode, UserSession);

                return Ok(await _reportService.FBRSaleReportHeader(From, To, Type, Status, BranchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// FBR Sale Report Detail
        /// </summary>
        /// <param name="TransactionId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> FBRSaleReportDetail(int TransactionId)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                return Ok(await _reportService.FBRSaleReportDetail(TransactionId));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Send Invoice Again To FBR
        /// </summary>
        /// <param name="TransactionId"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> SendInvoiceAgainToFBR(int TransactionId)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                return Ok(new { InvoiceNumber = await _reportService.SendInvoiceAgainToFBR(TransactionId, UserSession) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// HeadOffice Income Statement
        /// </summary>
        /// <param name="FinancialYear"></param>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> HeadOfficeIncomeStatement(string FinancialYear, DateTime From, DateTime To)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);
                #endregion

                var _result = await _reportService.HeadOfficeIncomeStatement(FinancialYear, From, To);
                _result.OpeningStockValue = (await _itemReportService.ItemStock(new ItemFilterVM
                {
                    To = From.AddDays(-1),
                    FinancialYear = FinancialYear,
                    ViewType = Constants.ALLDATA,
                    SaleType = Constants.ALLDATA,
                    RateType = RatesCode.AveragePurchaseRate,
                    ZoneCode = "fc921c55",
                    BranchCode = Constants.HEADOFFICE,
                    EmployeeCode = Constants.ALLDATA,
                    TypeCode = Constants.ALLDATA,
                    CompanyCode = Constants.ALLDATA,
                    CategoryCode = Constants.ALLDATA,
                    ItemCode = Constants.ALLDATA,
                    Status = Constants.ALLDATA,
                    StoreCode = Constants.ALLDATA,
                    SubCategoryCode = Constants.ALLDATA,
                })).Sum(x => x.Amount) ?? 0;


                _result.ClosingStockValue = (await _itemReportService.ItemStock(new ItemFilterVM
                {
                    To = To,
                    FinancialYear = FinancialYear,
                    ViewType = Constants.ALLDATA,
                    SaleType = Constants.ALLDATA,
                    RateType = RatesCode.AveragePurchaseRate,
                    ZoneCode = "fc921c55",
                    BranchCode = Constants.HEADOFFICE,
                    EmployeeCode = Constants.ALLDATA,
                    TypeCode = Constants.ALLDATA,
                    CompanyCode = Constants.ALLDATA,
                    CategoryCode = Constants.ALLDATA,
                    ItemCode = Constants.ALLDATA,
                    Status = Constants.ALLDATA,
                    StoreCode = Constants.ALLDATA,
                    SubCategoryCode = Constants.ALLDATA,
                })).Sum(x => x.Amount) ?? 0;

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Branch Income Statement
        /// </summary>
        /// <param name="FinancialYear"></param>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <param name="BranchCode"></param>
        /// <param name="AverageType"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> BranchIncomeStatement(string FinancialYear, DateTime From, DateTime To, string BranchCode, string AverageType)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                #region BRANCH SECURITY CHECK
                //Model Validations
                await _securityLayerService.CheckBranches(BranchCode, UserSession);
                #endregion

                var _result = await _reportService.BranchIncomeStatement(FinancialYear, From, To, BranchCode);
                _result.OpeningStockValue = (await _itemReportService.ItemStock(new ItemFilterVM
                {
                    To = From.AddDays(-1),
                    FinancialYear = FinancialYear,
                    ViewType = Constants.ALLDATA,
                    SaleType = Constants.ALLDATA,
                    RateType = RatesCode.AverageSMRate,
                    ZoneCode = "fc921c55",
                    BranchCode = BranchCode,
                    EmployeeCode = Constants.ALLDATA,
                    TypeCode = Constants.ALLDATA,
                    CompanyCode = Constants.ALLDATA,
                    CategoryCode = Constants.ALLDATA,
                    ItemCode = Constants.ALLDATA,
                    Status = Constants.ALLDATA,
                    StoreCode = Constants.ALLDATA,
                    SubCategoryCode = Constants.ALLDATA,
                    AverageType = AverageType,
                })).Sum(x => x.Amount) ?? 0;


                _result.ClosingStockValue = (await _itemReportService.ItemStock(new ItemFilterVM
                {
                    To = To,
                    FinancialYear = FinancialYear,
                    ViewType = Constants.ALLDATA,
                    SaleType = Constants.ALLDATA,
                    RateType = RatesCode.AverageSMRate,
                    ZoneCode = "fc921c55",
                    BranchCode = BranchCode,
                    EmployeeCode = Constants.ALLDATA,
                    TypeCode = Constants.ALLDATA,
                    CompanyCode = Constants.ALLDATA,
                    CategoryCode = Constants.ALLDATA,
                    ItemCode = Constants.ALLDATA,
                    Status = Constants.ALLDATA,
                    StoreCode = Constants.ALLDATA,
                    SubCategoryCode = Constants.ALLDATA,
                    AverageType = AverageType,
                })).Sum(x => x.Amount) ?? 0;

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Get Invoice Payment Report
        /// </summary>
        /// <param name="queryVM"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetInvoicePaymentReport([FromQuery] InvoicePaymentQueryVM queryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(queryVM.BranchCode, UserSession);

                return Ok(await _reportService.GetInvoicePaymentReport(queryVM));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}
