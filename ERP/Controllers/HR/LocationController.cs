using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.CustomAttributes;
using ERP.Service.Services;
using ERP.Service.Services.Account;
using ERP.Service.Services.Complaint;
using ERP.Service.Services.HR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// HR Location Maintenance — the work locations an employee can be tagged to (Head Office,
    /// a branch, a warehouse...). BasicMaintenance rows of Type "LOC", same contract as
    /// EmployeeDocumentController.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class LocationController : ControllerBase
    {
        private readonly IBasicMaintenanceService _basicMaintenanceService;
        private readonly ILogger<LocationController> _logger;
        private readonly IMasterEmployeeService _masterEmployeeService;
        private readonly IAccountService _accountService;
        private readonly ISecurityLayerService _securityLayerService;

        /// <summary>
        /// Location Controller
        /// </summary>
        /// <param name="basicMaintenanceService"></param>
        public LocationController(IBasicMaintenanceService basicMaintenanceService, ILogger<LocationController> logger, IMasterEmployeeService masterEmployeeService, IAccountService accountService, ISecurityLayerService securityLayerService)
        {
            _basicMaintenanceService = basicMaintenanceService;
            this._logger = logger;
            _masterEmployeeService = masterEmployeeService;
            _accountService = accountService;
            _securityLayerService = securityLayerService;
        }

        /// <summary>
        /// Locations (Id, Code, Name) assigned to a user - a Super Admin gets every location
        /// </summary>
        /// <param name="userCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetUserLocations([FromQuery] string userCode)
        {
            try
            {
                return Ok(await _accountService.GetLocationsByUserCode(userCode));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Departments that have still-employed staff at a location, with the head count — the
        /// choices in User → HR → Location Access → Departments.
        /// </summary>
        /// <param name="locationId">Location (BasicMaintenance LOC row) Id</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetLocationDepartments([FromQuery] int locationId)
        {
            try
            {
                return Ok(await _masterEmployeeService.GetLocationDepartments(locationId));
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [LocationController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get All Location List (Status filter via FilterDescription: "All" / "1" active / "2" in-active)
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QueryParameters Parameters)
        {
            try
            {
                // Always scoped to locations, whatever the caller sends.
                Parameters.ReportType = BasicMaintenanceType.Location;
                var result = (await _basicMaintenanceService.GetAllLocation(Parameters)).ToList();

                // Employees tagged to each location — the clickable count on the list screen.
                var _counts = await _masterEmployeeService.GetLocationEmployeeCounts();
                foreach (var loc in result)
                    loc.EmployeeCount = _counts.TryGetValue(loc.Id, out var n) ? n : 0;

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
                };

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Every still-employed employee with their current location and active branches —
        /// feeds the "Assign Employees" and "Location Employees" popups.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeAssignments()
        {
            try
            {
                return Ok(await _masterEmployeeService.GetLocationAssignments());
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Employees (EmpNo, Name) tagged to a location - one code, comma-separated codes, or "ALL"
        /// </summary>
        /// <param name="locationCode"></param>
        /// <param name="DepartmentCode"></param>
        /// <param name="DesignationCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeesByLocationCode([FromQuery] string locationCode, string DepartmentCode, string DesignationCode)
        {
            try
            {
                var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

                // Super Admin: as sent ("ALL" = every employee). Others: only their own locations, "ALL" = all of their own.
                locationCode = await _securityLayerService.CheckLocations(locationCode, UserSession);

                // Inside those locations, only the departments given in Location Access (STM-1390).
                var _accessScope = await _securityLayerService.GetHrAccessScope(UserSession);

                var result = await _masterEmployeeService.GetEmployeesByLocationCode(locationCode, DepartmentCode, DesignationCode, _accessScope);

                var paginationMetadata = new
                {
                    totalCount = result.Count
                };

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(paginationMetadata));

                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Bulk-tag employees to a location (LocationId null removes the tag). Only employees
        /// whose location actually changes are updated; each gets a change-log entry.
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AssignEmployees(LocationAssignVM Entity)
        {
            try
            {
                Entity.UserName = UserSession.UserName;
                var _updated = await _masterEmployeeService.AssignLocation(Entity);
                return Ok(new { updated = _updated });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Check if Code Available or Not
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckCodeAvailability([FromQuery] string code)
        {
            try
            {
                var result = await _basicMaintenanceService.CheckCodeAvailability(code, BasicMaintenanceType.Location);
                return Ok(new { result });
            }
            catch (Exception ex)
            {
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
                return Ok(new { result = await _basicMaintenanceService.GetNextCode(BasicMaintenanceType.Location) });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity Object</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(LocationVM Entity)
        {
            try
            {
                Entity.Type = BasicMaintenanceType.Location;
                return Ok(await _basicMaintenanceService.Insert(Entity));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update Entity
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(LocationVM Entity)
        {
            try
            {
                Entity.Type = BasicMaintenanceType.Location;
                return Ok(await _basicMaintenanceService.Update(Entity));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Every location with the count and usernames of the users assigned to it
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetLocationListForUserWithUserCount()
        {
            try
            {
                return Ok(await _basicMaintenanceService.GetLocationListForUserWithUserCount());
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: [LocationController] \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
