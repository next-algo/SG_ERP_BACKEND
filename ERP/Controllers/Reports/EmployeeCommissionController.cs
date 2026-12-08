using DinkToPdf.Contracts;
using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.Reports
{
    /// <summary>
    /// Employee Commission Reports Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.REPORTS)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class EmployeeCommissionController : ControllerBase
    {
        private readonly IEmployeeCommissionService _employeeCommissionService;
        private readonly ILogger<ReportController> _logger;
        private readonly IConverter _converter;
        private readonly ISecurityLayerService _securityLayerService;

        public EmployeeCommissionController(IEmployeeCommissionService employeeCommissionService, ILogger<ReportController> logger, IConverter converter, ISecurityLayerService securityLayerService)
        {
            _employeeCommissionService = employeeCommissionService;
            _logger = logger;
            _converter = converter;
            _securityLayerService = securityLayerService;
        }

        /// <summary>
        /// Get Employee Commission Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> EmployeeWiseSaleWithMarginNCommission([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetEmployeeWiseSaleWithMarginNCommission(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Employee Performance Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeWisePerformance([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetEmployeeWisePerformance(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Shop Wise Employee Performance Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetShopWiseEmployeePerformanceComparison([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetShopWiseEmployeePerformanceComparison(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Employee Commission Summary Report
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeCommissionSummary([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetEmployeeCommissionSummary(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Employee Commission Summary For Automated JV
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeCommissionSummaryForAutomatedJV([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetEmployeeCommissionSummaryForAutomatedJV(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Employee Commission Summary For Automated JV Branch Wise
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeCommissionSummaryForAutomatedJV_BranchWise([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                await _securityLayerService.CheckBranches(Constants.HEADOFFICE, UserSession);

                return Ok(await _employeeCommissionService.GetEmployeeCommissionSummaryForAutomatedJV_BranchWise(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Employee Turn Over Commission
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeWiseTurnOverComission([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetEmployeeWiseTurnOverComission(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Branch Wise Turn Over Commission - One Row per Branch (Total of the Branch's Employees) for All Branches
        /// </summary>
        /// <param name="salesFilter">
        /// From (Required) : Start Date (yyyy-MM-dd) &lt;br/&gt;
        /// To (Required) : End Date (yyyy-MM-dd) &lt;br/&gt;
        /// RateType : 01 = Actual Rate, 03 = Purchase Rate, Other = Saleman Rate &lt;br/&gt;
        /// Value : SM Standard Turnover Percentage (e.g. 0.3 = 0.3% of Cost) &lt;br/&gt;
        /// SaleType : Sale Type Code, Empty = All Sales &lt;br/&gt;
        /// BranchCode : Comma Separated Branch Codes, Empty / ALL = All Branches of the User &lt;br/&gt;
        /// ZoneCode : Comma Separated Zone Codes, Empty / ALL = All Zones &lt;br/&gt;
        /// EmployeeCode : Comma Separated Employee Codes, Empty / ALL = All Employees &lt;br/&gt;
        /// EmpCodeFrom / EmpCodeTo : Employee Code Range (Optional) &lt;br/&gt;
        /// CompanyCode / CategoryCode / SubCategoryCode / TypeCode : Comma Separated Item Filters, Empty / ALL = All &lt;br/&gt;
        /// ItemCode : Item Code Search Text, Empty / ALL = All Items
        /// </param>
        /// <returns>List of Branches with BranchCode, BranchName and Total Quantity, Cost, Amount, Margin, OtherExpense, EntertainmentExpense, OtherProfit, TurnOverCommissionAmt</returns>
        [HttpGet]
        public async Task<IActionResult> GetBranchWiseEmployeeRows([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                // Empty Filters mean All, so All Branches' Data is returned by Default
                string AllIfEmpty(string value) => string.IsNullOrWhiteSpace(value) ? Constants.ALLDATA : value;

                salesFilter.BranchCode = AllIfEmpty(salesFilter.BranchCode);
                salesFilter.ZoneCode = AllIfEmpty(salesFilter.ZoneCode);
                salesFilter.EmployeeCode = AllIfEmpty(salesFilter.EmployeeCode);
                salesFilter.CompanyCode = AllIfEmpty(salesFilter.CompanyCode);
                salesFilter.CategoryCode = AllIfEmpty(salesFilter.CategoryCode);
                salesFilter.SubCategoryCode = AllIfEmpty(salesFilter.SubCategoryCode);
                salesFilter.TypeCode = AllIfEmpty(salesFilter.TypeCode);
                salesFilter.ItemCode = AllIfEmpty(salesFilter.ItemCode);

                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetBranchWiseEmployeeRows(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Specific Branch's Employees Turn Over Commission
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetBranchWiseEmployeeTurnoverRows([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                if (string.IsNullOrWhiteSpace(salesFilter.BranchCode) || salesFilter.BranchCode.ToUpper() == Constants.ALLDATA)
                    return BadRequest(new { message = "Please Select a Branch!" });

                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetBranchWiseEmployeeTurnoverRows(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }


        /// <summary>
        /// Get Employee Fix Commission Summary
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeWiseFixCommissionSummary([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetEmployeeWiseFixCommissionSummary(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Fix Commission Detail
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemWiseFixCommission([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetItemWiseFixCommission(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Shop Wise Commission Comparison
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetShopCommissionComparison([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _employeeCommissionService.GetShopCommissionComparison(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
