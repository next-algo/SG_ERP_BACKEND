using ERP.Common;
using ERP.Common.ViewModel.Complaint;
using ERP.CustomAttributes;
using ERP.Service.Services.Complaint;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace ERP.Controllers.Files.Basic
{
    /// <summary>
    /// Customer Complaint Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class ComplaintTypeController : ControllerBase
    {
        private readonly IBasicMaintenanceService _basicMaintenanceService;

        /// <summary>
        /// Complaint Type Controller
        /// </summary>
        /// <param name="basicMaintenanceService"></param>
        public ComplaintTypeController(IBasicMaintenanceService basicMaintenanceService)
        {
            _basicMaintenanceService = basicMaintenanceService;
        }
        /// <summary>
        /// Get All Complaint List
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var result = await _basicMaintenanceService.GetAll(Parameters);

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
                var result = await _basicMaintenanceService.CheckCodeAvailability(code, BasicMaintenanceType.Complaint);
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
                return Ok(new { result = await _basicMaintenanceService.GetNextCode(BasicMaintenanceType.Complaint) });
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
        public async Task<IActionResult> Insert(ComplaintTypeVM Entity)
        {
            try
            {
                Entity.Type = BasicMaintenanceType.Complaint;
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
        public async Task<IActionResult> Update(ComplaintTypeVM Entity)
        {
            try
            {
                Entity.Type = BasicMaintenanceType.Complaint;
                return Ok(await _basicMaintenanceService.Update(Entity));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}