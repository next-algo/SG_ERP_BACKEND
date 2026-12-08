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
using System.Net.Mail;

namespace ERP.Controllers.HR
{
    /// <summary>
    /// EmployeeForm Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class MasterEmployeeController : ControllerBase
    {
        /// <summary>
        /// File types an employee document may be uploaded as. Resources/ is published by
        /// UseStaticFiles, so anything saved there is publicly fetchable - nothing
        /// executable or server-parsable may be accepted.
        /// </summary>
        private static readonly string[] ALLOWED_DOCUMENT_EXTENSIONS =
            { ".pdf", ".png", ".jpg", ".jpeg", ".doc", ".docx", ".xls", ".xlsx" };

        private readonly IMasterEmployeeService _employeeFormService;
        private readonly ILogger<MasterEmployeeController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly ILogService _logService;

        /// <summary>
        /// EmployeeForm Controller
        /// </summary>
        /// <param name="employeeFormService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        public MasterEmployeeController(IMasterEmployeeService employeeFormService, ILogger<MasterEmployeeController> logger, ILogService logService, IHubContext<UsersHub> hubContext, ILogService _logService)
        {
            _employeeFormService = employeeFormService;
            _logger = logger;
            this._logService = logService;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
        }

        /// <summary>
        /// Upload Document On Server by Dynamic Folder Name.
        /// If a file with the same name already exists, it will be replaced.
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> UploadDocument([FromForm] FileUploadVM files)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"]
                .ToString()
                .Replace("Bearer ", "")
                .CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(new
                {
                    Description = files.Description,
                    FolderName = files.FolderName,
                }),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            try
            {
                if (string.IsNullOrEmpty(files.FolderName))
                {
                    return BadRequest(new { message = "Folder Name Cannot be Empty!" });
                }

                List<DocumentVM> filePaths = new List<DocumentVM>();

                var _folderPath = Path.Combine("Resources", files.FolderName);

                if (!Directory.Exists(_folderPath))
                {
                    Directory.CreateDirectory(_folderPath);
                }

                foreach (var file in files.Files)
                {
                    var fileName = Path.GetFileName(file.FileName);

                    var _pathToSave = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        _folderPath
                    );

                    var _fullPath = Path.Combine(
                        _pathToSave,
                        fileName
                    );

                    var _docURL = Request.Scheme
                        + "://"
                        + Request.Host
                        + "/Resources/"
                        + files.FolderName
                        + "/"
                        + fileName;

                    // FileMode.Create:
                    // - Creates the file if it does not exist.
                    // - Replaces/truncates the existing file if it already exists.
                    using (var stream = new FileStream(
                        _fullPath,
                        FileMode.Create,
                        FileAccess.Write
                    ))
                    {
                        await file.CopyToAsync(stream);
                    }

                    filePaths.Add(new DocumentVM
                    {
                        DocURL = _docURL,
                        DocName = fileName
                    });
                }

                return Ok(filePaths);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    _Logger.GetErrorMessage(
                        ControllerContext.RouteData.Values["controller"]?.ToString()
                            + "/"
                            + ControllerContext.RouteData.Values["action"],
                        ex?.Message
                            + " - "
                            + ex?.InnerException?.Message
                            + " - "
                            + ex?.InnerException?.Message
                    )
                );

                _apiLogObject.Status = 'F';

                _apiLogObject.ErrorMessage =
                    ex?.Message
                    + " - "
                    + ex?.InnerException?.Message;

                await _logService.Insert_API_Faults(_apiLogObject);

                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync(
                    "APIFaultLog_UI",
                    _apiLogObject
                );

                return BadRequest(new
                {
                    message = ex?.Message
                        + " - "
                        + ex?.InnerException?.Message
                });
            }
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
            var Entity = JsonConvert.DeserializeObject<MasterEmployeeVM>(data);
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString()
                .Replace("Bearer ", "")
                .CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            string uploadedFilePath = null;
            bool fileUploaded = false;

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                #region Upload Document

                if (attachment != null)
                {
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
                                return BadRequest(new { message = $"{fileName} already exists!" });
                            }

                            var _docURL = "Resources/" + attachment.FolderName + "/" + fileName;

                            using (var stream = new FileStream(_fullPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            uploadedFilePath = _fullPath;
                            fileUploaded = true;

                            Entity.Attachment = _docURL;
                        }
                    }
                }

                #endregion

                var _result = await _employeeFormService.Insert(Entity);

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
                // Rollback uploaded attachment
                if (fileUploaded && !string.IsNullOrEmpty(uploadedFilePath))
                {
                    try
                    {
                        if (System.IO.File.Exists(uploadedFilePath))
                        {
                            System.IO.File.Delete(uploadedFilePath);
                        }
                    }
                    catch (Exception fileEx)
                    {
                        _logger.LogError($"File rollback failed: {fileEx.Message}");
                    }
                }

                _logger.LogError(
                    _Logger.GetErrorMessage(
                        ControllerContext.RouteData.Values["controller"]?.ToString() + "/" +
                        ControllerContext.RouteData.Values["action"],
                        ex?.Message + " - " + ex?.InnerException?.Message
                    )
                );

                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;

                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                return BadRequest(new
                {
                    message = ex?.Message + " - " + ex?.InnerException?.Message
                });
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
            var Entity = JsonConvert.DeserializeObject<MasterEmployeeVM>(data);
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString()
                .Replace("Bearer ", "")
                .CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            string uploadedFilePath = null;
            bool fileUploaded = false;

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                #region Upload Document

                if (attachment != null)
                {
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
                                return BadRequest(new { message = $"{fileName} already exists!" });
                            }

                            var _docURL = "Resources/" + attachment.FolderName + "/" + fileName;

                            using (var stream = new FileStream(_fullPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            uploadedFilePath = _fullPath;
                            fileUploaded = true;

                            Entity.Attachment = _docURL;
                        }
                    }
                }

                #endregion

                var _result = await _employeeFormService.Update(Entity);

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
                // Rollback uploaded attachment
                if (fileUploaded && !string.IsNullOrEmpty(uploadedFilePath))
                {
                    try
                    {
                        if (System.IO.File.Exists(uploadedFilePath))
                        {
                            System.IO.File.Delete(uploadedFilePath);
                        }
                    }
                    catch (Exception fileEx)
                    {
                        _logger.LogError($"File rollback failed: {fileEx.Message}");
                    }
                }

                _logger.LogError(
                    _Logger.GetErrorMessage(
                        ControllerContext.RouteData.Values["controller"]?.ToString() + "/" +
                        ControllerContext.RouteData.Values["action"],
                        ex?.Message + " - " + ex?.InnerException?.Message
                    )
                );

                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;

                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                return BadRequest(new
                {
                    message = ex?.Message + " - " + ex?.InnerException?.Message
                });
            }
        }

        /// <summary>
        /// Get All Employee Forms
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllEmployees([FromQuery] QueryParameters Parameters, [FromQuery] MasterEmployeeFilterVM Filter)
        {
            try
            {
                var (result, totalCount) = await _employeeFormService.GetAllMasterEmployees(Parameters, Filter);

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
        /// Excel of Master Employee Maintenance: every employee matching the current status chip,
        /// search and filter popup (no paging), with the basic fields and salary.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetEmployeesForExport([FromQuery] QueryParameters Parameters, [FromQuery] MasterEmployeeFilterVM Filter)
        {
            try
            {
                return Ok(await _employeeFormService.GetMasterEmployeesForExport(Parameters, Filter));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get All Employee Forms
        /// </summary>
        /// <param name="empNo"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> IsEmpNoExists(int empNo)
        {
            try
            {
                var result = await _employeeFormService.IsEmpNoExists(empNo);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Next Code
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetNextCode()
        {
            try
            {
                var result = await _employeeFormService.GetNextCode();
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get the number of EmpStatus in each ApplicationStatus as hardcoded key/value pairs
        /// e.g. { "Contract": 2, "ShortList": 0, "Interview": 0, ... }
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmpFormStatusCounts([FromQuery] QueryParameters Parameters, [FromQuery] MasterEmployeeFilterVM Filter)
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

                var _result = await _employeeFormService.GetEmpFormStatusCounts(Parameters, Filter);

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
        /// Get Employee with UpAndDown Function
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetDetails([FromQuery] GetDetailsParameters Parameters)
        {
            try
            {
                var result = await _employeeFormService.GetDetails(Parameters);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Get the employee reporting hierarchy as a flat list of nodes
        /// ({ id, parentId, name, desgnation, department, imageUrl }) for building the org chart.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetEmployeeHierarchy()
        {
            try
            {
                var result = await _employeeFormService.GetEmployeeHierarchy();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get Employees By Branch Code
        /// </summary>
        /// <param name="branchCode"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetMasterEmployeesByBranchCode(string branchCode)
        {
            try
            {
                var result = await _employeeFormService.GetEmployeesByBranchCode(branchCode);

                var paginationMetadata = new
                {
                    totalCount = result.Count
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
        /// ESS "My Advance / My Loan / My Medical": the employee's ledger account heads
        /// (advance + loan per active branch, plus the Head-Office medical head). The ESS ledger
        /// view pulls each head's General-Ledger movement.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMyAccounts(int masterEmployeeId)
        {
            try
            {
                var result = await _employeeFormService.GetEmployeeAccountHeads(masterEmployeeId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// ESS "My Salary Slip": every branch the employee is (or was) opened in — salary is paid
        /// per branch, active or not.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetMySalaryBranches(int masterEmployeeId)
        {
            try
            {
                var result = await _employeeFormService.GetEmployeeSalaryBranches(masterEmployeeId);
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
