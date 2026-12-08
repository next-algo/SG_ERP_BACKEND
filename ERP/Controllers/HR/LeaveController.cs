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
    /// Leave Controller
    /// </summary>
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.HR)]
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    [UserSession]
    public class LeaveController : ControllerBase
    {
        private readonly ILeaveService _leaveService;
        private readonly ILogger<LeaveController> _logger;
        private readonly ILogService _aPIFaultLogService;
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly INotificationService _notificationService;

        /// <summary>
        /// Leave Controller
        /// </summary>
        /// <param name="leaveService"></param>
        /// <param name="logger"></param>
        /// <param name="logService"></param>
        /// <param name="hubContext"></param>
        /// <param name="notificationService"></param>
        public LeaveController(ILeaveService leaveService, ILogger<LeaveController> logger, ILogService logService, IHubContext<UsersHub> hubContext, INotificationService notificationService)
        {
            _leaveService = leaveService;
            _logger = logger;
            _aPIFaultLogService = logService;
            _hubContext = hubContext;
            _notificationService = notificationService;
        }

        /// <summary>
        /// Persist + live-push one notification. Centralised here so every Leave
        /// workflow action (Apply/Approve/Reject) notifies the same way — the
        /// SignalR push happens here (not in the Service/Repo layers) because only
        /// the Controller project can see UsersHub (ERP.Service/ERP.Repository
        /// don't reference ERP). Silently no-ops if there's nobody to notify
        /// (e.g. the target employee has no linked login account yet).
        /// </summary>
        private async Task PushNotification((NotificationVM? Notification, string? UserId) result)
        {
            if (result.Notification == null || result.UserId == null)
                return;

            await _hubContext.Clients.Group(result.UserId).SendAsync("ReceiveNotification", result.Notification);
        }

        /// <summary>
        /// Notifications are a side-effect, never the main outcome — wraps a
        /// Notify+push call so a failure there (e.g. a migration not yet applied,
        /// or a transient hub error) is logged and swallowed instead of turning an
        /// otherwise-successful Leave action into an error response for the caller.
        /// </summary>
        private async Task SafeNotify(Func<Task> notifyAction)
        {
            try
            {
                await notifyAction();
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage("Notification", ex?.Message + " - " + ex?.InnerException?.Message));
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
            var Entity = JsonConvert.DeserializeObject<LeaveVM>(data);

            var UserSession = HttpContext.Request.Headers["Authorization"]
                .ToString()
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

                #region Upload Attachment

                if (attachment != null)
                {
                    if (string.IsNullOrWhiteSpace(attachment.FolderName))
                    {
                        return BadRequest(new { message = "Folder Name Cannot be Empty!" });
                    }

                    if (attachment.Files != null && attachment.Files.Count() > 1)
                    {
                        return BadRequest(new { message = "Not Allowed to Upload Multiple Documents!" });
                    }

                    if (attachment.Files != null)
                    {
                        var folderPath = Path.Combine("Resources", attachment.FolderName);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        foreach (var file in attachment.Files)
                        {
                            if (!string.IsNullOrWhiteSpace(Entity.AttachmentUrl))
                            {
                                return BadRequest(new { message = "Attachment Already Uploaded!" });
                            }

                            var fileName = Path.GetFileName(file.FileName);
                            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderPath);
                            var fullPath = Path.Combine(pathToSave, fileName);

                            if (System.IO.File.Exists(fullPath))
                            {
                                return BadRequest(new { message = $"{fileName} already exists!" });
                            }

                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            uploadedFilePath = fullPath;
                            fileUploaded = true;

                            Entity.AttachmentUrl = $"Resources/{attachment.FolderName}/{fileName}";
                        }
                    }
                }

                #endregion

                var result = await _leaveService.Insert(Entity);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                // Rollback uploaded file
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
                        $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}",
                        $"{ex?.Message} - {ex?.InnerException?.Message}"
                    )
                );

                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = $"{ex?.Message} - {ex?.InnerException?.Message}";

                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                return BadRequest(new
                {
                    message = $"{ex?.Message} - {ex?.InnerException?.Message}"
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
            var Entity = JsonConvert.DeserializeObject<LeaveVM>(data);

            var UserSession = HttpContext.Request.Headers["Authorization"]
                .ToString()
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

                #region Upload Attachment

                if (attachment != null)
                {
                    if (string.IsNullOrWhiteSpace(attachment.FolderName))
                    {
                        return BadRequest(new { message = "Folder Name Cannot be Empty!" });
                    }

                    if (attachment.Files != null && attachment.Files.Count() > 1)
                    {
                        return BadRequest(new { message = "Not Allowed to Upload Multiple Documents!" });
                    }

                    if (attachment.Files != null)
                    {
                        var folderPath = Path.Combine("Resources", attachment.FolderName);

                        if (!Directory.Exists(folderPath))
                        {
                            Directory.CreateDirectory(folderPath);
                        }

                        foreach (var file in attachment.Files)
                        {
                            if (!string.IsNullOrWhiteSpace(Entity.AttachmentUrl))
                            {
                                return BadRequest(new { message = "Attachment Already Uploaded!" });
                            }

                            var fileName = Path.GetFileName(file.FileName);
                            var pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderPath);
                            var fullPath = Path.Combine(pathToSave, fileName);

                            if (System.IO.File.Exists(fullPath))
                            {
                                return BadRequest(new { message = $"{fileName} already exists!" });
                            }

                            using (var stream = new FileStream(fullPath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            uploadedFilePath = fullPath;
                            fileUploaded = true;

                            Entity.AttachmentUrl = $"Resources/{attachment.FolderName}/{fileName}";
                        }
                    }
                }

                #endregion

                var result = await _leaveService.Update(Entity);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(result);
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
                        $"{ControllerContext.RouteData.Values["controller"]}/{ControllerContext.RouteData.Values["action"]}",
                        $"{ex?.Message} - {ex?.InnerException?.Message}"
                    )
                );

                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = $"{ex?.Message} - {ex?.InnerException?.Message}";

                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                return BadRequest(new
                {
                    message = $"{ex?.Message} - {ex?.InnerException?.Message}"
                });
            }
        }

        /// <summary>
        /// Get All Leaves with function Tab with Pending / Approved / Rejected Count
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetAllLeaves([FromQuery] QueryParameters Parameters)
        {
            try
            {
                var (result, totalCount) = await _leaveService.GetAllLeaves(Parameters);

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

        // ════════════════════════════════════════════════════════════════════════
        // Employee self-service (ESS dashboard)
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// Employee leave application with the full policy validation chain (backdated
        /// window, notice, service, gender, attachment, once-only, probation, monthly
        /// caps, sandwich expansion, balance pricing). DryRun = true returns the same
        /// result WITHOUT saving — the ESS popup uses it as a live preview.
        /// </summary>
        /// <param name="Entity"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Apply([FromForm] string data, [FromForm] FileUploadVM attachment)
        {
            var Entity = JsonConvert.DeserializeObject<LeaveApplyVM>(data);

            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = data,
                TransactionMode = TransactionMode.CREATE,
                Username = UserSession.UserName
            };

            string uploadedFilePath = null;

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                // Attachment only matters on a real submit — previews skip the upload.
                if (!Entity.DryRun && attachment?.Files != null && attachment.Files.Any())
                {
                    if (attachment.Files.Count() > 1)
                        return BadRequest(new { message = "Not Allowed to Upload Multiple Documents!" });

                    var folderPath = Path.Combine("Resources", string.IsNullOrWhiteSpace(attachment.FolderName) ? "LeaveAttachments" : attachment.FolderName);

                    if (!Directory.Exists(folderPath))
                        Directory.CreateDirectory(folderPath);

                    var file = attachment.Files.First();
                    var fileName = Path.GetFileName(file.FileName);
                    var fullPath = Path.Combine(Directory.GetCurrentDirectory(), folderPath, fileName);

                    if (System.IO.File.Exists(fullPath))
                        return BadRequest(new { message = $"{fileName} already exists!" });

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    uploadedFilePath = fullPath;
                    Entity.AttachmentUrl = $"Resources/{(string.IsNullOrWhiteSpace(attachment.FolderName) ? "LeaveAttachments" : attachment.FolderName)}/{fileName}";
                }

                var _result = await _leaveService.Apply(Entity, UserSession.UserId, UserSession.UserRole);

                // Only a real save (not a dry-run/consent preview) is an actual event
                // worth notifying about — tell the approver, or every HR user when
                // the request has no manager to route to (ReportTo empty / backdated).
                // A head's request for their own team member is approved on the spot — nobody to ask.
                if (_result.Saved && !_result.AutoApproved)
                {
                    await SafeNotify(async () =>
                    {
                        if (_result.ApproverEmployeeId.HasValue)
                        {
                            await PushNotification(await _notificationService.NotifyEmployee(
                                _result.ApproverEmployeeId.Value, NotificationType.Leave,
                                "New Leave Request", "A leave request is waiting for your approval.",
                                "Leave", _result.LeaveId));
                        }
                        else if (_result.RoutedToHr)
                        {
                            foreach (var hrNotification in await _notificationService.NotifyHR(
                                NotificationType.Leave, "New Leave Request", "A leave request is waiting for HR approval.",
                                "Leave", _result.LeaveId))
                            {
                                await PushNotification((hrNotification.Notification, hrNotification.UserId));
                            }
                        }
                    });
                }

                // The consent round-trip did not save — don't leave an orphan file behind.
                if (!_result.Saved && uploadedFilePath != null && System.IO.File.Exists(uploadedFilePath))
                    System.IO.File.Delete(uploadedFilePath);

                // Previews and consent round-trips are not "done" transactions — only log real saves.
                if (Constants.REQUIRED_DONE_API_LOGS && _result.Saved)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_result);
            }
            catch (Exception ex)
            {
                // Failed apply must not leave an orphan attachment on disk.
                if (uploadedFilePath != null && System.IO.File.Exists(uploadedFilePath))
                    System.IO.File.Delete(uploadedFilePath);

                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// The caller's own leave applications (ESS "My Leaves"), newest first.
        /// </summary>
        /// <param name="Year">Optional FromDate-year filter.</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetMyLeaves(int? Year)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                var result = await _leaveService.GetMyLeaves(UserSession.UserId, UserSession.UserRole, Year);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// The caller's direct reports (Report To = caller) — ESS "Apply for", so a head can
        /// apply leave for a team member who has no login.
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTeamMembers()
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                return Ok(await _leaveService.GetTeamMembers(UserSession.UserId, UserSession.UserRole));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// The direct reports' leave applications (ESS "My Team"), newest first.
        /// </summary>
        /// <param name="Year">Optional leave-year filter.</param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetTeamLeaves(int? Year)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                return Ok(await _leaveService.GetTeamLeaves(UserSession.UserId, UserSession.UserRole, Year));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        // ════════════════════════════════════════════════════════════════════════
        // Approval workflow (Leave Approvals inbox)
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// The caller's approval inbox: Pending requests routed to them as line manager
        /// (Leave.ApproverId). HR-level roles (Admin / Super Admin) see every pending request.
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        public async Task<IActionResult> GetPendingApprovals([FromQuery] QueryParameters Parameters)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            try
            {
                var (result, totalCount, pending) = await _leaveService.GetPendingApprovals(UserSession.UserId, UserSession.UserRole, Parameters);

                var paginationMetadata = new
                {
                    totalCount = totalCount,
                    pending = pending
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
        /// Day-wise (partial) approval: the posted dates become Approved, every other pending
        /// day auto-rejects. Paid days debit the leave ledger in the same transaction.
        /// Only the request's approver or an HR-level role may call this.
        /// </summary>
        /// <param name="Entity">{ id, approvedDates[], remarks }</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Approve(LeaveActionVM Entity)
        {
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

                var _result = await _leaveService.Approve(Entity, UserSession.UserId, UserSession.UserRole);

                // Tell the employee whose leave this is — day-wise partial approval
                // still counts as one "your request was actioned" event.
                if (_result.EmpNo.HasValue)
                {
                    await SafeNotify(async () => await PushNotification(await _notificationService.NotifyEmployee(
                        _result.EmpNo.Value, NotificationType.Leave,
                        "Leave Request Actioned", $"Your {_result.LeaveTypeName} leave request is now {_result.LeaveStatus}.",
                        "Leave", _result.Id)));
                }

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
        /// Decline the whole request (rejection reason mandatory). Only the request's
        /// approver or an HR-level role may call this.
        /// </summary>
        /// <param name="Entity">{ id, remarks: rejection reason }</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Reject(LeaveActionVM Entity)
        {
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

                var _result = await _leaveService.Reject(Entity, UserSession.UserId, UserSession.UserRole);

                if (_result.EmpNo.HasValue)
                {
                    await SafeNotify(async () => await PushNotification(await _notificationService.NotifyEmployee(
                        _result.EmpNo.Value, NotificationType.Leave,
                        "Leave Request Rejected", $"Your {_result.LeaveTypeName} leave request was rejected: {Entity.Remarks}",
                        "Leave", _result.Id)));
                }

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
        /// Cancel a request. Pending: the owner withdraws it. Approved: paid days are
        /// credited back to the ledger; past approved days need an HR-level role.
        /// </summary>
        /// <param name="Entity">{ id }</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Cancel(LeaveActionVM Entity)
        {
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

                var _result = await _leaveService.Cancel(Entity, UserSession.UserId, UserSession.UserRole);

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
        /// Delete a request (HR only). A live request is cancelled first — paid approved
        /// days go back to the balance — then it is soft-deleted.
        /// </summary>
        /// <param name="Entity">{ id }</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> Delete(LeaveActionVM Entity)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(Entity),
                TransactionMode = TransactionMode.DELETE,
                Username = UserSession.UserName
            };

            try
            {
                _Security.CheckUserSystemTime(
                    HttpContext.Request.Headers["CurrentTime"].ToString()
                );

                Entity.UserName = UserSession.UserName;

                var _result = await _leaveService.Delete(Entity, UserSession.UserId, UserSession.UserRole);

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
        /// Approve many requests at once (every pending day of each). Same rules as Approve;
        /// each request succeeds or fails on its own — the answer lists both.
        /// </summary>
        /// <param name="Entity">{ ids[], remarks, payBeyondMonthlyLimit }</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> BulkApprove(LeaveActionVM Entity)
        {
            return await RunBulkAction(Entity, true);
        }

        /// <summary>
        /// Reject many requests at once with one reason (mandatory).
        /// </summary>
        /// <param name="Entity">{ ids[], remarks: rejection reason }</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<IActionResult> BulkReject(LeaveActionVM Entity)
        {
            return await RunBulkAction(Entity, false);
        }

        /// <summary>Shared body of BulkApprove / BulkReject: log, action, notify each employee.</summary>
        private async Task<IActionResult> RunBulkAction(LeaveActionVM Entity, bool approve)
        {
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

                var _results = approve
                    ? await _leaveService.BulkApprove(Entity, UserSession.UserId, UserSession.UserRole)
                    : await _leaveService.BulkReject(Entity, UserSession.UserId, UserSession.UserRole);

                foreach (var _done in _results.Where(x => x.Success && x.Leave?.EmpNo != null))
                {
                    var _leave = _done.Leave!;
                    await SafeNotify(async () => await PushNotification(await _notificationService.NotifyEmployee(
                        _leave.EmpNo!.Value, NotificationType.Leave,
                        approve ? "Leave Request Actioned" : "Leave Request Rejected",
                        approve
                            ? $"Your {_leave.LeaveTypeName} leave request is now {_leave.LeaveStatus}."
                            : $"Your {_leave.LeaveTypeName} leave request was rejected: {Entity.Remarks}",
                        "Leave", _leave.Id)));
                }

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _aPIFaultLogService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(_results);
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

        // ════════════════════════════════════════════════════════════════════════
        // HR Leave Dashboard (Step 7)
        // ════════════════════════════════════════════════════════════════════════

        /// <summary>
        /// The days a leave range will charge for this employee — the same days Insert / Update save
        /// (holidays and weekly offs skipped unless the policy's sandwich rule charges them).
        /// Read-only preview for the HR Master Leave popup.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetChargeableDays([FromQuery] int MasterEmployeeId, [FromQuery] DateTime FromDate, [FromQuery] DateTime ToDate)
        {
            try
            {
                return Ok(await _leaveService.GetChargeableLeaveDates(MasterEmployeeId, FromDate, ToDate));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Everyone on an Approved leave day on the given date (today when omitted).</summary>
        /// <param name="Date">Day to look at (yyyy-MM-dd); today when omitted.</param>
        [HttpGet]
        public async Task<IActionResult> GetOnLeaveToday([FromQuery] DateTime? Date)
        {
            try
            {
                return Ok(await _leaveService.GetOnLeaveToday(Date));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>Approved leave days starting tomorrow through the given window (default 7 days).</summary>
        /// <param name="Days">Window size in days.</param>
        [HttpGet]
        public async Task<IActionResult> GetUpcomingLeaves(int Days = 7)
        {
            try
            {
                return Ok(await _leaveService.GetUpcomingLeaves(Days));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
