using ERP.Common;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.CustomAttributes;
using ERP.Service.Services.Complaint;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.Files.Basic
{
    /// <summary>
    /// Technician Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class TechnicianController : ControllerBase
    {
        private readonly IBasicMaintenanceService _basicMaintenanceService;

        /// <summary>
        /// Technician Controller
        /// </summary>
        /// <param name="basicMaintenanceService"></param>
        public TechnicianController(IBasicMaintenanceService basicMaintenanceService)
        {
            _basicMaintenanceService = basicMaintenanceService;
        }
        /// <summary>
        /// Get All Technician List
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var result = await _basicMaintenanceService.GetAllTechnician(Parameters);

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
        /// Check if Code Available or Not
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckCodeAvailability([FromQuery] string code)
        {
            try
            {
                var result = await _basicMaintenanceService.CheckCodeAvailability(code, BasicMaintenanceType.Technician);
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
                return Ok(new { result = await _basicMaintenanceService.GetNextCode(BasicMaintenanceType.Technician) });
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
        public async Task<IActionResult> Insert(TechnicianVM Entity)
        {
            try
            {
                Entity.Type = BasicMaintenanceType.Technician;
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
        public async Task<IActionResult> Update(TechnicianVM Entity)
        {
            try
            {
                Entity.Type = BasicMaintenanceType.Technician;
                return Ok(await _basicMaintenanceService.Update(Entity));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}