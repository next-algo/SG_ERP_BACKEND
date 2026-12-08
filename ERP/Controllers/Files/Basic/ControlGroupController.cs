using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.Files
{
    /// <summary>
    /// Control Group API (STM-1431): groups of control codes for the Control Group ledgers.
    /// Anyone signed in can read the list; adding, editing and deleting is for Admin / Super Admin.
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class ControlGroupController : ControllerBase
    {
        private readonly IControlGroupService _controlGroupService;
        private readonly ILogger<ControlGroupController> _logger;

        /// <summary>
        /// Control Group controller
        /// </summary>
        public ControlGroupController(IControlGroupService controlGroupService, ILogger<ControlGroupController> logger)
        {
            _controlGroupService = controlGroupService;
            _logger = logger;
        }

        /// <summary>
        /// Paged Control Group list (search, sort, status filter)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var result = await _controlGroupService.GetAll(Parameters);

                Response.Headers.Add("X-Pagination", JsonConvert.SerializeObject(new { totalCount = GlobalVariables.TotalCount }));

                return Ok(result);
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// Every control code with the group it is in (for the group popup)
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetControlCodes()
        {
            try
            {
                return Ok(await _controlGroupService.GetControlCodes());
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// One Control Group with its control codes
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string Code)
        {
            try
            {
                var result = await _controlGroupService.Get(Code);

                return result == null ? NotFound(new { message = "Control Group not found." }) : Ok(result);
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// Check If Code Available or Not
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> CheckCodeAvailability([FromQuery] string Code)
        {
            try
            {
                return Ok(new { result = await _controlGroupService.CheckCodeAvailability(Code) });
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// Get Next Available Code
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetNextCode()
        {
            try
            {
                return Ok(new { result = await _controlGroupService.GetNextCode() });
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// Add a Control Group with its control codes
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Insert(ControlGroupVM Entity)
        {
            try
            {
                CheckAdmin();

                return Ok(await _controlGroupService.Insert(Entity));
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// Update a Control Group and the control codes in it
        /// </summary>
        [HttpPut]
        public async Task<IActionResult> Update(ControlGroupVM Entity)
        {
            try
            {
                CheckAdmin();

                return Ok(await _controlGroupService.Update(Entity));
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        /// <summary>
        /// Delete a Control Group (its control codes are freed, nothing else changes)
        /// </summary>
        [HttpDelete]
        public async Task<IActionResult> Delete([FromQuery] string Code)
        {
            try
            {
                CheckAdmin();

                return Ok(new { result = await _controlGroupService.Delete(Code) });
            }
            catch (Exception ex)
            {
                return Failed(ex);
            }
        }

        private void CheckAdmin()
        {
            var _session = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            if (_session.UserRole != Roles.SuperAdmin && _session.UserRole != Roles.Admin)
                throw new Exception("Only Admin can change Control Groups.");
        }

        private IActionResult Failed(Exception ex)
        {
            _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" +
                                                     ControllerContext.RouteData.Values["action"],
                                                     ex?.Message + " - " + ex?.InnerException?.Message));

            return BadRequest(new { message = ex?.Message });
        }
    }
}
