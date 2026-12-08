using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.Dashboard
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.DASHBOARD)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class MarginDashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogger<DashboardController> _logger;
        public MarginDashboardController(ILogger<DashboardController> logger, IDashboardService dashboardService, ISecurityLayerService securityLayerService)
        {
            _dashboardService = dashboardService;
            _logger = logger;
            _securityLayerService = securityLayerService;
        }

        /// <summary>
        /// GetCCISaleWithAQ = Get Cash Credit Instalmment Sale With Amount and Quantity, With Margin
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCCISaleWithAQWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCCISaleWithAQWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Total Sale Month Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTotalSaleMonthWiseWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetTotalSaleMonthWiseWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Total Sale Month Wise Cumulative With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTotalSaleMonthWiseCumulativeWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetTotalSaleMonthWiseCumulativeWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Branch Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetBranchWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetBranchWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Sale Branch and Stock Wise With Margin 
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetBranchWiseSaleAndStockWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetBranchWiseSaleAndStockWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Zone Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetZoneWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetZoneWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary> 
        /// Get Sale Type Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTypeWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetTypeWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary> 
        /// Get Sale Company Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCompanyWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCompanyWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Category Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCategoryWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCategoryWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Capacity Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCapacityWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCapacityWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Series Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSeriesWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetSeriesWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Item Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetItemWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Employee Wise With Margin
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeWiseSaleWithMargin([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetEmployeeWiseSaleWithMargin(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
