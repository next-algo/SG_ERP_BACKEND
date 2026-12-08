using ERP.Common;
using ERP.Common.Helper;
using ERP.CustomAttributes;
using ERP.Service;
using ERP.Service.Services;
using ERP.Service.Services.HR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// JobApplication Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class JobApplicationController : ControllerBase
    {
        private readonly IJobApplicationService _jobApplicationService;
        private readonly ILogger<JobApplicationController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;

        /// <summary>
        /// JobApplication Controller
        /// </summary>
        /// <param name="jobApplicationService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        public JobApplicationController(IJobApplicationService jobApplicationService, ILogger<JobApplicationController> logger, ILogService logService, IHubContext<UsersHub> hubContext)
        {
            _jobApplicationService = jobApplicationService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Insert New Entity
        /// </summary>
        /// <param name="data">Data</param>
        /// <param name="attachment">Attachment</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Insert([FromForm] string data, [FromForm] FileUploadVM attachment)
        {
            var Entity = JsonConvert.DeserializeObject<JobApplicationVM>(data);

            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                #region Upload Document

                /*if (Entity.FileUpload?.Files != null && Entity.FileUpload?.Files?.Count() > 1)
                {
                    return BadRequest(new { message = "Not Allowed to Upload Multiple Documents!" });
                }

                if (Entity.FileUpload?.Files != null)
                {
                    if (string.IsNullOrEmpty(Entity.FileUpload?.FolderName))
                    {
                        return BadRequest(new { message = "Folder Name Cannot be Empty!" });
                    }

                    List<DocumentVM> filePaths = new List<DocumentVM>();
                    var _folderPath = Path.Combine("Resources", Entity.FileUpload.FolderName);

                    if (!Directory.Exists(_folderPath))
                    {
                        Directory.CreateDirectory(_folderPath);
                    }

                    foreach (var file in Entity.FileUpload.Files)
                    {
                        if (!string.IsNullOrEmpty(Entity.Attachment))
                        {
                            return BadRequest(new { message = "Document Already Uploaded!" });
                        }

                        var fileName = Path.GetFileName(file.FileName);
                        var _pathToSave = Path.Combine(Directory.GetCurrentDirectory(), _folderPath);
                        var _fullPath = Path.Combine(_pathToSave, fileName);

                        if (System.IO.File.Exists(_fullPath))
                        {
                            return BadRequest(new { message = $"{fileName} is already exist!" });
                        }

                        var _docURL = "Resources/" + Entity.FileUpload.FolderName + "/" + fileName;
                        using (var stream = new FileStream(_fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        Entity.Attachment = _docURL;
                    }
                }*/
                if (string.IsNullOrEmpty(attachment.FolderName))
                {
                    return BadRequest(new { message = "Folder Name Cannot be Empty!" });
                }

                if (attachment.Files != null && attachment.Files.Count() > 1)
                {
                    return BadRequest(new { message = "Not Allowed to Upload Multiple Documents!" });
                }

                if (attachment.Files != null)
                {
                    List<DocumentVM> filePaths = new List<DocumentVM>();
                    var _folderPath = Path.Combine("Resources", attachment.FolderName);

                    if (!Directory.Exists(_folderPath))
                    {
                        Directory.CreateDirectory(_folderPath);
                    }

                    foreach (var file in attachment.Files)
                    {
                        if (!string.IsNullOrEmpty(Entity.Attachment))
                        {
                            return BadRequest(new { message = "Document Already Uploaded!" });
                        }

                        var fileName = Path.GetFileName(file.FileName);
                        var _pathToSave = Path.Combine(Directory.GetCurrentDirectory(), _folderPath);
                        var _fullPath = Path.Combine(_pathToSave, fileName);

                        if (System.IO.File.Exists(_fullPath))
                        {
                            return BadRequest(new { message = $"{fileName} is already exist!" });
                        }

                        var _docURL = "Resources/" + attachment.FolderName + "/" + fileName;
                        using (var stream = new FileStream(_fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        Entity.Attachment = _docURL;
                    }
                }

                #endregion

                var _result = await _jobApplicationService.Insert(Entity);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Update Entity
        /// </summary>
        /// <param name="data">Data</param>
        /// <param name="attachment">Attachment</param>
        /// <returns></returns>
        [HttpPut]
        public async Task<IActionResult> Update([FromForm] string data, [FromForm] FileUploadVM attachment)
        {
            var Entity = JsonConvert.DeserializeObject<JobApplicationVM>(data);

            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                #region Upload Document

                /*if (Entity.FileUpload?.Files != null && Entity.FileUpload?.Files?.Count() > 1)
                {
                    return BadRequest(new { message = "Not Allowed to Upload Multiple Documents!" });
                }

                if (Entity.FileUpload?.Files != null)
                {
                    if (string.IsNullOrEmpty(Entity.FileUpload.FolderName))
                    {
                        return BadRequest(new { message = "Folder Name Cannot be Empty!" });
                    }

                    List<DocumentVM> filePaths = new List<DocumentVM>();
                    var _folderPath = Path.Combine("Resources", Entity.FileUpload.FolderName);

                    if (!Directory.Exists(_folderPath))
                    {
                        Directory.CreateDirectory(_folderPath);
                    }

                    foreach (var file in Entity.FileUpload.Files)
                    {
                        if (!string.IsNullOrEmpty(Entity.Attachment))
                        {
                            return BadRequest(new { message = "Document Already Uploaded!" });
                        }

                        var fileName = Path.GetFileName(file.FileName);
                        var _pathToSave = Path.Combine(Directory.GetCurrentDirectory(), _folderPath);
                        var _fullPath = Path.Combine(_pathToSave, fileName);

                        if (System.IO.File.Exists(_fullPath))
                        {
                            return BadRequest(new { message = $"{fileName} is already exist!" });
                        }

                        var _docURL = "Resources/" + Entity.FileUpload.FolderName + "/" + fileName;
                        using (var stream = new FileStream(_fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        Entity.Attachment = _docURL;
                    }
                }*/
                if (string.IsNullOrEmpty(attachment.FolderName))
                {
                    return BadRequest(new { message = "Folder Name Cannot be Empty!" });
                }

                if (attachment.Files != null && attachment.Files.Count() > 1)
                {
                    return BadRequest(new { message = "Not Allowed to Upload Multiple Documents!" });
                }

                if (attachment.Files != null)
                {
                    List<DocumentVM> filePaths = new List<DocumentVM>();
                    var _folderPath = Path.Combine("Resources", attachment.FolderName);

                    if (!Directory.Exists(_folderPath))
                    {
                        Directory.CreateDirectory(_folderPath);
                    }

                    foreach (var file in attachment.Files)
                    {
                        if (!string.IsNullOrEmpty(Entity.Attachment))
                        {
                            return BadRequest(new { message = "Document Already Uploaded!" });
                        }

                        var fileName = Path.GetFileName(file.FileName);
                        var _pathToSave = Path.Combine(Directory.GetCurrentDirectory(), _folderPath);
                        var _fullPath = Path.Combine(_pathToSave, fileName);

                        if (System.IO.File.Exists(_fullPath))
                        {
                            return BadRequest(new { message = $"{fileName} is already exist!" });
                        }

                        var _docURL = "Resources/" + attachment.FolderName + "/" + fileName;
                        using (var stream = new FileStream(_fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        Entity.Attachment = _docURL;
                    }
                }

                #endregion

                var _result = await _jobApplicationService.Update(Entity);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get All Job Applications
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllJobApplications([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var (result, totalCount) = await _jobApplicationService.GetAllJobApplications(Parameters);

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

        /// <summary>
        /// Screen Applicants: get the JobPosting header (above) and its Applications (below)
        /// by the JobPosting Transaction Number.
        /// </summary>
        /// <param name="JobPostingNumber">JobPosting Transaction Number</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetApplicantsByJobPosting(string JobPostingNumber)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new { JobPostingNumber }),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _result = await _jobApplicationService.GetApplicantsByJobPosting(JobPostingNumber);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get the number of applicants in each ApplicationStatus as hardcoded key/value pairs
        /// e.g. { "Applied": 2, "ShortList": 0, "Interview": 0, ... }
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetJobApplicationStatusCounts([FromQuery] QueryParameters Parameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Parameters),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                var _result = await _jobApplicationService.GetJobApplicationStatusCounts(Parameters);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
    }
}
