using ERP.Common;
using ERP.Service.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ERP.Controllers.Utilities
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [ApiController]
    [Authorize]
    public class GetIPController : ControllerBase
    {
        private readonly ILogger<GetIPController> _logger;
        private readonly IMenuService _menuService;
        public GetIPController(ILogger<GetIPController> logger, IMenuService ms)
        {
            _logger = logger;
            _menuService = ms;
        }

        [HttpGet]
        [Route("api/getIP")]
        public IActionResult GetIP()
        {
            var IP = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString();
            return Ok(new { Ip = IP });
        }
    }
}