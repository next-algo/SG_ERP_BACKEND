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
    /// Store API Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class GroupController : ControllerBase
    {
        private readonly IGroupService _groupService;
        private readonly ILogger<GroupController> _logger;
        /// <summary>
        /// Store controller
        /// </summary>
        /// <param name="groupService"></param>
        /// <param name="logger"></param>
        public GroupController(IGroupService groupService, ILogger<GroupController> logger)
        {
            _logger = logger;
            _groupService = groupService;
        }

        /// <summary>
        /// Get All Verification Lists
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var result = await _groupService.GetAll(Parameters);

                var paginationMetadata = new
                {
                    totalCount = GlobalVariables.TotalCount,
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
