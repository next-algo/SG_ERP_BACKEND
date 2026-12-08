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
    /// BlackList Mobile Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.BASIC)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class BlackListController : ControllerBase
    {
        private readonly IBlackListService _blackListService;
        private readonly ILogger<BlackListController> _logger;
        /// <summary>
        /// BlackList Mobile Constructor
        /// </summary>
        /// <param name="blackListService"></param>
        /// <param name="logger"></param>
        public BlackListController(IBlackListService blackListService, ILogger<BlackListController> logger)
        {
            _logger = logger;
            _blackListService = blackListService;
        }

        /// <summary>
        /// Get All BlackList
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var result = await _blackListService.GetAll(Parameters);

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

        /// <summary>
        /// Check If MobileNumber in BlackList
        /// </summary>
        /// <param name="MobileNumber"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckCodeAvailability(string MobileNumber)
        {
            try
            {
                return Ok(new { result = await _blackListService.CheckCodeAvailability(MobileNumber) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Check Mobile Number From Customer Mobile Directory
        /// </summary>
        /// <param name="MobileNumber"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckMobileFromDirectory(string MobileNumber)
        {
            try
            {
                return Ok(new { result = await _blackListService.CheckMobileNumber(MobileNumber) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Check Mobile Number From Customer Mobile Directory Branch Wise
        /// </summary>
        /// <param name="MobileNumber"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> CheckMobileFromDirectoryBranchWise(string MobileNumber, string BranchCode)
        {
            try
            {
                return Ok(new { result = await _blackListService.CheckMobileNumberBranchWise(MobileNumber, BranchCode) });
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="Entity"> Entity Object</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert(BlackListVM Entity)
        {
            try
            {
                return Ok(await _blackListService.Insert(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Update Entity
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update(BlackListVM Entity)
        {
            try
            {
                return Ok(await _blackListService.Update(Entity));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
