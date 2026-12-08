using ERP.Common;
using ERP.Common.Helper;
using ERP.Service;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.Utilities
{

    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [ApiController]

    public class ServiceController : Controller
    {
        private readonly IMenuService _ms;
        private readonly IBranchService _bs;
        private readonly ICompanyService _cs;
        private readonly IExternalSystemService _externalSystemService;
        private readonly ILogService _aPIFaultLogService;

        private readonly ILogger<ServiceController> _logger;
        public ServiceController(IMenuService ms, IBranchService bs, ICompanyService cs, IExternalSystemService externalSystemService, ILogger<ServiceController> logger, ILogService aPIFaultLogService)
        {
            _ms = ms;
            _bs = bs;
            _cs = cs;
            _externalSystemService = externalSystemService;
            _logger = logger;
            _aPIFaultLogService = aPIFaultLogService;
        }

        [HttpGet]
        [Route("api/service/getMenu")]
        [Authorize]
        public IActionResult Get()
        {
            return Ok(_ms.GetMenuList());
        }

        [HttpGet]
        [Route("api/service/GetMenuList_UserCount")]
        //[Authorize]
        public async Task<IActionResult> GetMenuList_UserCount()
        {
            return Ok(await _ms.GetMenuList_UserCount());
        }

        [HttpGet]
        [Route("api/service/GetMenuCodeByURL")]
        [Authorize]
        public async Task<IActionResult> GetMenuCodeByURL(string URL)
        {
            return Ok(new { menuCode = await _ms.GetMenuCodeByURL(URL) });
        }
        [HttpGet]
        [Route("api/service/UserDetailsWithPermission")]
        [Authorize]
        public async Task<IActionResult> UserDetailsWithPermission(string webCode)
        {
            return Ok(new { menuCode = await _ms.UserDetailsWithPermission(webCode) });
        }

        [HttpGet]
        [Route("api/service/getAllowedMenu")]
        [Authorize]
        public IActionResult GetAllowedMenu(string UserId)
        {
            return Ok(_ms.GetAllowedMenu(UserId));
        }

        [HttpGet]
        [Route("api/service/getUserMenuPriviligies")]
        [Authorize]
        public IActionResult GetUserMenuPriviligies(string UserId)
        {
            return Ok(_ms.GetUserMenuPriviligies(UserId));
        }

        /// <summary>
        /// Get ALL MENU LIST (DELETED AS WELL)
        /// </summary>
        [HttpGet]
        [Route("api/service/GetMenuForSA_ALL_MENU")]
        [Authorize(Roles = Roles.SuperAdmin)]
        public async Task<IActionResult> GetMenuForSA_ALL_MENU()
        {
            try
            {
                return Ok(_ms.GetMenuForSA_ALL_MENU());
            }
            catch (Exception ex)
            {

                _logger.LogError("Ctrl: GetMenuForSA_ALL_MENU \n" + ex.Message); ;
            }
            return BadRequest(new { message = "Error occured!" });

        }

        /// <summary>
        /// UpdateMenu
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("api/Service/UpdateMenu")]
        [Authorize(Roles = Roles.SuperAdmin)]
        public IActionResult UpdateMenu(List<MenuVM> menus)
        {
            try
            {
                if (menus == null || menus.Count == 0)
                    return BadRequest(new { message = "Invalid Request!" });

                return Ok(_ms.UpdateMenu(menus));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Use to get value againts key
        /// </summary>
        /// <param name="Key"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("api/Service/GetValueByKey")]
        public async Task<IActionResult> GetValueByKey(string Key)
        {
            try
            {
                //Bank credentials - see BAFL_QR.IsProtectedKey.
                if (BAFL_QR.IsProtectedKey(Key))
                    return BadRequest(new { message = "This setting is not available here." });

                return Ok(new { value = await _externalSystemService.GetKeyValue(Key) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Use to Set value againts key
        /// </summary>
        /// <param name="Object"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/Service/SetValueByKey")]
        [Authorize]
        public async Task<IActionResult> SetValueByKey(KeyValueVM Object)
        {
            try
            {
                if (string.IsNullOrEmpty(Object.Value)) return BadRequest(new { message = "Value Cannot be Null!" });
                if (string.IsNullOrEmpty(Object.Key)) return BadRequest(new { message = "Key Cannot be Null!" });
                if (BAFL_QR.IsProtectedKey(Object.Key)) return BadRequest(new { message = "Change this in Global Settings → Bank Alfalah QR." });
                if (UserSecurity.IsProtectedKey(Object.Key)) return BadRequest(new { message = "Change this in User Management → User Security Center → Settings." });

                // Holds the screen watermark switch (User Security Center) — only an admin may change it.
                if (string.Equals(Object.Key, "UTILITIES_SETTINGS", StringComparison.OrdinalIgnoreCase))
                {
                    var _role = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken().UserRole;
                    if (_role != Roles.Admin && _role != Roles.SuperAdmin)
                        return BadRequest(new { message = "Only an admin can change these settings." });
                }

                return Ok(new { value = await _externalSystemService.SetKeyValue(Object.Key, Object.Value) });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get API Fault Logs
        /// </summary>
        /// <param name="From"></param>
        /// <param name="To"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("api/Service/APIFaultLogs")]
        [Authorize]
        public async Task<IActionResult> GetAPIFaultLogs(DateTime From, DateTime To)
        {
            try
            {
                return Ok(await _aPIFaultLogService.GetAPIFaultReport(From, To));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
