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
    public class ComplaintDasboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;
        private readonly ILogger<ComplaintDasboardController> _logger;
        private readonly ISecurityLayerService _securityLayerService;

        public ComplaintDasboardController(IDashboardService dashboardService, ILogger<ComplaintDasboardController> logger, ISecurityLayerService securityLayerService)
        {
            _dashboardService = dashboardService;
            _logger = logger;
            _securityLayerService = securityLayerService;
        }

        /// <summary>
        /// Get Sale With Complaint 
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Month Wise Sale With Complaint 
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetMonthWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetMonthWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Month Wise Cumulative Sale With Complaint 
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetMonthWiseCumulativeSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetMonthWiseCumulativeSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Branch Wise Sale With Complaint 
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetBranchWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetBranchWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Type Wise Sale With Complaint
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTypeWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetTypeWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Category Wise Sale With Complaint
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCategoryWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCategoryWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Company Wise Sale With Complaint
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCompanyWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCompanyWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Capacity Wise Sale With Complaint
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCapacityWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCapacityWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Series Wise Sale With Complaint
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSeriesWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetSeriesWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Item Wise Sale With Complaint
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemWiseSaleWithComplaint([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetItemWiseSaleWithComplaint(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Complaint Type Wise Data
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetComplaintTypeWiseData([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetComplaintTypeWiseData(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
