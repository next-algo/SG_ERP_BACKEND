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
    public class DashboardController : ControllerBase
    {

        private readonly IDashboardService _dashboardService;
        private readonly ISecurityLayerService _securityLayerService;
        private readonly ILogger<DashboardController> _logger;

        public DashboardController(ILogger<DashboardController> logger, IDashboardService dashboardService, ISecurityLayerService securityLayerService)
        {
            _dashboardService = dashboardService;
            _logger = logger;
            _securityLayerService = securityLayerService;
        }

        /// <summary>
        /// GetCCISaleWithAQ = Get Cash Credit Installment Sale With Amount and Quantity
        /// </summary>
        /// <param name="salesFilter"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCCISaleWithAQ([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCCISaleWithAQ(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Total Sale Month Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTotalSaleMonthWise([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetTotalSaleMonthWise(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Total Sale Month Wise Cumulative
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTotalSaleMonthWiseCumulative([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetTotalSaleMonthWiseCumulative(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Branch Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetBranchWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetBranchWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Zone Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetZoneWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetZoneWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Type Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTypeWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetTypeWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Company Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCompanyWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCompanyWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Category Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCategoryWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCategoryWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Capacity Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetCapacityWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetCapacityWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Series Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetSeriesWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetSeriesWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Item Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetItemWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetItemWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Sale Employee Wise
        /// </summary>
        /// <param name="salesFilter">Filters</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeWiseSale([FromQuery] ItemFilterVM salesFilter)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                //Model Validations
                salesFilter.BranchCode = await _securityLayerService.CheckBranches(salesFilter.BranchCode, UserSession);

                return Ok(await _dashboardService.GetEmployeeWiseSale(salesFilter));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet] //Done
        public async Task<IActionResult> GetSale(DateTime From, DateTime To)
        {
            try
            {
                return Ok(await _dashboardService.GetSale(From, To));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet] //Done
        public async Task<IActionResult> GetSaleMonthWise(DateTime From, DateTime To, string SaleType)
        {
            try
            {
                return Ok(await _dashboardService.SaleMonthWise(From, To, SaleType));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet] //Done
        public async Task<IActionResult> GetSaleMonthWiseCumulative(DateTime From, DateTime To, string SaleType)
        {
            try
            {
                return Ok(await _dashboardService.SaleMonthWiseCumulative(From, To, SaleType));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet] //Done
        public async Task<IActionResult> BranchWiseSale(DateTime From, DateTime To, string SaleType, int Count)
        {
            try
            {
                return Ok(await _dashboardService.BranchWiseSale(From, To, SaleType, Count));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> BranchWiseSaleCount(DateTime From, DateTime To, string SaleType, int Count)
        {
            try
            {
                return Ok(await _dashboardService.BranchWiseSaleCount(From, To, SaleType, Count));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> TopEmployee(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            try
            {
                return Ok(await _dashboardService.TopEmployees(From, To, SaleType, Count, SortType));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> TopEmployeeByCount(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            try
            {
                return Ok(await _dashboardService.TopEmployeesByCount(From, To, SaleType, Count, SortType));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get Top Categories
        /// </summary>
        /// <param name="From">DateTime</param>
        /// <param name="To">DateTime</param>
        /// <param name="SaleType">12 - 14 - Credit</param>
        /// <param name="Count">{n} / -1</param>
        /// <param name="SortType">1 > Amount - 2 > Qnty</param>
        /// <returns>Top {n} Categories</returns>
        [HttpGet]
        public async Task<IActionResult> TopCompanies(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            try
            {
                return Ok(await _dashboardService.TopCompanies(From, To, SaleType, Count, SortType));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Top Categories
        /// </summary>
        /// <param name="From">DateTime</param>
        /// <param name="To">DateTime</param>
        /// <param name="SaleType">12 - 14 - Credit</param>
        /// <param name="Count">{n} / -1</param>
        /// <param name="SortType">1 > Amount - 2 > Qnty</param>
        /// <returns>Top {n} Categories</returns>

        [HttpGet]
        public async Task<IActionResult> TopCategories(DateTime From, DateTime To, string SaleType, int Count, int SortType)
        {
            try
            {
                return Ok(await _dashboardService.TopCategory(From, To, SaleType, Count, SortType));
            }
            catch (Exception ex)
            {
                _logger.LogError("\nCtrl: [DashboardController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
