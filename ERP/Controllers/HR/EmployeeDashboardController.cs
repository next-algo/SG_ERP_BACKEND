using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using ERP.Service.Services.HR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// EmployeeDashboard Controller - the HR dashboard screens.
    ///
    /// Each screen is a pair of endpoints: one returns every card (label + count + %),
    /// the other returns the employees behind a clicked slice. A card reports its
    /// FilterName and a slice reports its Key, so drilling down is always
    /// params[card.filterName] = slice.key, then call the matching employees endpoint.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class EmployeeDashboardController : ControllerBase
    {
        private readonly IEmployeeDashboardService _employeeDashboardService;
        private readonly ILogger<EmployeeDashboardController> _logger;
        private readonly ILogService _aPIFaultLogService;

        /// <summary>
        /// EmployeeDashboard Controller
        /// </summary>
        /// <param name="employeeDashboardService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        public EmployeeDashboardController(IEmployeeDashboardService employeeDashboardService, ILogger<EmployeeDashboardController> logger, ILogService logService)
        {
            _employeeDashboardService = employeeDashboardService;
            _logger = logger;
            _aPIFaultLogService = logService;
        }

        /// <summary>
        /// Employees behind a clicked Workforce Demographics slice - takes the same
        /// parameters as GetWorkforceDemographics plus the usual Search / Skip / PageCount /
        /// OrderBy. Returns the employee objects; total row count comes back in X-Pagination.
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetWorkforceEmployees([FromQuery] WorkforceFilterParameters Parameters)
        {
            try
            {
                var (result, totalCount) = await _employeeDashboardService.GetWorkforceEmployees(Parameters);

                var paginationMetadata = new
                {
                    totalCount = totalCount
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
    }
}
