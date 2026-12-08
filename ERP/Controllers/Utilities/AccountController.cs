using ERP.Common;
using ERP.Common.Helper;
using ERP.Service;
using ERP.Service.Services;
using ERP.Service.Services.Account;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Newtonsoft.Json;
using System.Net.Http.Headers;

namespace ERP.Controllers.Utilities
{
    [ApiExplorerSettings(GroupName = API_CLASSIFICATION.UTILITY)]
    [ApiController]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountController> _logger;
        private readonly IMenuService _menuService;
        private readonly IEmailService _emailService;
        private readonly ISMSService _smsService;
        private readonly ILogService _logService;
        private readonly IWebHostEnvironment _env;
        private readonly IHubContext<UsersHub> _hubContext;
        private readonly IReportService _reportService;
        private readonly ILogService _aPIFaultLogService;
        private readonly ISoftwareInvoiceService _softwareInvoiceService;
        private readonly IUserSecurityService _userSecurityService;


        public AccountController(IAccountService accountService, ILogger<AccountController> logger, IMenuService menuService, IEmailService emailService, ISMSService smsService, ILogService logService, IHubContext<UsersHub> hubContext, IWebHostEnvironment env, IReportService reportService, ILogService aPIFaultLogService, ISoftwareInvoiceService softwareInvoiceService, IUserSecurityService userSecurityService)
        {
            _userSecurityService = userSecurityService;
            _accountService = accountService;
            _menuService = menuService;
            _emailService = emailService;
            _logger = logger;
            _smsService = smsService;
            _logService = logService;
            _hubContext = hubContext;
            _env = env;
            _reportService = reportService;
            _aPIFaultLogService = aPIFaultLogService;
            _softwareInvoiceService = softwareInvoiceService;
        }

        #region CRUD
        /// <summary>
        /// CreateUser - Authorize
        /// </summary>
        /// <param name="model"></param>
        [HttpPost]
        [Route("api/account/createUser")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public async Task<IActionResult> CreateUser(SignupVM model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                //If User name null return error
                if (model.UserName == null)
                {
                    _apiLogObject.Status = 'F';
                    _apiLogObject.ErrorMessage = "Username cannot be null!";
                    await _logService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                    return BadRequest(new { message = "Username cannot be null!" });
                }


                //If User found return error
                var user = _accountService.FindUserByUsername(model.UserName);
                if (user != null)
                {
                    _apiLogObject.Status = 'F';
                    _apiLogObject.ErrorMessage = "Username Already Exist!";
                    await _logService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                    return BadRequest(new { message = "Username Already Exist!" });
                }

                //If User found return error
                if (model.Email != null)
                {
                    user = _accountService.FindUserByEmail(model.Email);
                    if (user != null)
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "Email Already Exist!";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                        return BadRequest(new { message = "Email Already Exist!" });
                    }
                }

                IdentityResult result = new IdentityResult();

                //If Concurrency Problem (Same UserCode Generated For Two or More Users) -
                //Occur the catch block will be activated
                try
                {
                    result = await _accountService.CreateUser(model, UserSession.UserName);
                }
                catch (Exception)
                {
                    return BadRequest(new { message = "Error Occurred! Try Again {UsrCdErr}" });
                }

                if (!result.Succeeded)
                {
                    return BadRequest(new { message = result.Errors.FirstOrDefault().Description });
                }


                if (model.Email != null)
                {
                    #region Send Email

                    var token = _accountService.EmailConfirmationToken(model.Email);

                    var confirmationLink = Client.URL + "/#/auth";
                    confirmationLink += $"?token={Uri.EscapeDataString(token)}&email={model.Email}";

                    var templateBodyParams = new
                    {
                        UserName = model.FirstName + " " + model.LastName,
                        ConfirmationLink = confirmationLink
                    };

                    var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                    _emailService.SendEmailNow(model.Email, Common.EmailTemplate.Email_Verification, serializeBodyParams);

                    #endregion
                }
            }
            catch (Exception ex)
            {
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex.Message;
                await _logService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex.Message });
            }

            //Will Return User Id, and User Code
            return Ok(_accountService.FindUserByUsernameVM(model.UserName));
        }

        /// <summary>
        /// Used to update the user details
        /// </summary>
        /// <param name="model"></param>
        [HttpPut]
        [Route("api/account/updateUser")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public async Task<IActionResult> UpdateUser(UserVM model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };


            try
            {
                //Used to send Verification Email
                var _emailChange = false;

                var user = await _accountService.FindUserById(model.Id);

                //If User found return error
                if (model.UserName != null && user.UserName != model.UserName)
                {
                    var _userByUsername = _accountService.FindUserByUsername(model.UserName);
                    if (_userByUsername != null)
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "Username Already Exist!";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                        return BadRequest(new { message = "Username Already Exist!" });
                    }
                }

                //If User found return error
                if (model.Email != null && user.Email != model.Email)
                {
                    var _userByEmail = _accountService.FindUserByEmail(model.Email);
                    if (_userByEmail != null)
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "Email Already Exist!";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                        return BadRequest(new { message = "Email Already Exist!" });
                    }
                    _emailChange = true;
                }

                if (await _accountService.UpdateUser(model))
                {
                    if (_emailChange)
                    {
                        #region Send Email

                        var token = _accountService.EmailConfirmationToken(model.Email);

                        var confirmationLink = Client.URL + "/#/auth";
                        confirmationLink += $"?token={Uri.EscapeDataString(token)}&email={model.Email}";

                        var templateBodyParams = new
                        {
                            UserName = model.FirstName + " " + model.LastName,
                            ConfirmationLink = confirmationLink
                        };

                        var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                        _emailService.SendEmailNow(model.Email, Common.EmailTemplate.Email_Verification, serializeBodyParams);

                        #endregion
                    }

                    return Ok();
                }

                return BadRequest(new { message = "Error Occured! Try Again" });
            }
            catch (Exception ex)
            {

                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _logService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Get User List in User View Model - Authorize
        /// </summary>
        [HttpGet]
        [Route("api/account/getUserList")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public IActionResult GetUserList()
        {
            try
            {
                return Ok(_accountService.GetUserList());
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: GetUserList \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }

        }

        /// <summary>
        /// Used to update the user details with ChangeLogs
        /// </summary>
        /// <param name="model"></param>
        [HttpPut]
        [Route("api/account/UpdateUserWithChangeLog")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public async Task<IActionResult> UpdateUserWithChangeLog(UserVM model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };

            try
            {
                //Used to send Verification Email
                var _emailChange = false;

                var user = await _accountService.FindUserById(model.Id);

                model.UserName = UserSession.UserName;
                ////If User found return error
                //if (model.UserName != null && user.UserName != model.UserName)
                //{
                //    var _userByUsername = _accountService.FindUserByUsername(model.UserName);
                //    if (_userByUsername != null)
                //    {
                //        _apiLogObject.Status = 'F';
                //        _apiLogObject.ErrorMessage = "Username Already Exist!";
                //        await _logService.Insert_API_Faults(_apiLogObject);
                //        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                //        return BadRequest(new { message = "Username Already Exist!" });
                //    }
                //}

                //If User found return error
                if (model.Email != null && user.Email != model.Email)
                {
                    var _userByEmail = _accountService.FindUserByEmail(model.Email);
                    if (_userByEmail != null)
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "Email Already Exist!";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                        return BadRequest(new { message = "Email Already Exist!" });
                    }
                    _emailChange = true;
                }

                model.ModifyBy = UserSession.UserName;

                var result = await _accountService.UpdateUserWithChangeLogs(model);

                if (result != null)
                {
                    if (_emailChange)
                    {
                        #region Send Email

                        var token = _accountService.EmailConfirmationToken(model.Email);

                        var confirmationLink = Client.URL + "/#/auth";
                        confirmationLink += $"?token={Uri.EscapeDataString(token)}&email={model.Email}";

                        var templateBodyParams = new
                        {
                            UserName = model.FirstName + " " + model.LastName,
                            ConfirmationLink = confirmationLink
                        };

                        var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                        _emailService.SendEmailNow(model.Email, Common.EmailTemplate.Email_Verification, serializeBodyParams);

                        #endregion
                    }

                    return Ok(result);
                }

                return BadRequest(new { message = "Error Occured! Try Again" });
            }
            catch (Exception ex)
            {

                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _logService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }
        #endregion

        #region UTILITIES
        /// <summary>
        /// Authenticate User - Public
        /// </summary>
        /// <param name="loginViewModel"></param>
        [HttpPost]
        [Route("api/account/authenticate")]
        public async Task<IActionResult> Authenticate(LoginVM loginViewModel)
        {
            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(loginViewModel),
                TransactionMode = TransactionMode.READ,
                Username = loginViewModel.UserName

            };

            try
            {
                var TimeZoneDifference = int.Parse(HttpContext.Request.Headers["TimeZoneDiff"].ToString());

                if (TimeZoneDifference != _DateTime.GetUTCOffset())
                {
                    throw new Exception($"Please Correct Your Time Zone! Your Current TimeZone Difference is {TimeZoneDifference}");
                }

                _Security.CheckUserSystemTime(
                   HttpContext.Request.Headers["CurrentTime"].ToString()
               );

                if (loginViewModel.UserName != null || loginViewModel.Password != null)
                {
                    var _user = _accountService.FindUserByUsernameR(loginViewModel.UserName);

                    #region Validation Checks
                    //Check User is valid or not
                    if (_user == null || _user.Status != (int)Status.Active)
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "User not Found!";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                        return BadRequest(new { message = "User not Found!" });
                    }

                    //Check User Account is Activate or Not
                    //if (!_user.EmailConfirmed)
                    //{
                    //    _apiLogObject.Status = 'F';
                    //    _apiLogObject.ErrorMessage = "Please verify your email!";
                    //    await _logService.Insert_API_Faults(_apiLogObject);
                    //    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                    //    return BadRequest(new { message = "Please verify your email!" });
                    //}

                    //IP Check
                    if (_user.IP != null && _user.IP != HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString())
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "Invalid IP!";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                        return BadRequest(new { message = "Invalid IP!" });
                    }

                    #endregion

                    //#region Time Limit Validation
                    //if (_user.TimeFrom != TimeOnly.MinValue && _user.TimeTo != TimeOnly.MinValue)
                    //{
                    //    var now = TimeOnly.FromDateTime(_DateTime.Now());

                    //    if (!now.IsBetween(_user.TimeFrom, _user.TimeTo))
                    //    {
                    //        _apiLogObject.Status = 'F';
                    //        _apiLogObject.ErrorMessage = $"You have no access at this time! \n Allowed Time: {_user.TimeFrom.ToString("hh:mm tt")} - {_user.TimeTo.ToString("hh:mm tt")}";
                    //        await _logService.Insert_API_Faults(_apiLogObject);
                    //        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                    //        return BadRequest(new { message = $"You have no access at this time! \n Allowed Time: {_user.TimeFrom.ToString("hh:mm tt")} - {_user.TimeTo.ToString("hh:mm tt")}" });
                    //    }

                    //}
                    //#endregion

                    var _invoiceAlert = await _softwareInvoiceService.GetPendingInvoiceAlert();

                    // The session this sign-in will open (if the User Security gate allows it) — carried in the token.
                    var _sessionId = _userSecurityService.NewSessionId();
                    var _loginUser = await _accountService.Authenticate(loginViewModel, _user, _sessionId);

                    if (_loginUser == null)
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "Invalid Username or Password";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                        return BadRequest(new { message = "Invalid Username or Password" });
                    }


                    #region Security Check
                    if (_loginUser.Id == "-2")
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = "Your Account Has Been Locked! \nPlease Contact Admin.";
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);

                        return BadRequest(new { message = "Your Account Has Been Locked! \nPlease Contact Admin." });
                    }

                    #endregion

                    #region Two Factor Authentication Case
                    if (_user.TwoFactorEnabled == true && _loginUser.Id == "-1")
                    {
                        var templateBodyParams = new
                        {
                            TwoFactorCode = _accountService.GenerateToken(_user.UserName),
                        };

                        var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                        _smsService.SendSMSNow(_user.PhoneNumber, Common.SMSTemplate.Two_Factor_SMS, serializeBodyParams);
                        return Ok();
                    }
                    #endregion

                    #region User Security Center
                    // Device Lock, Single Session, blocked devices, alerts. The token above already carries
                    // _sessionId; it is only handed out when the gate allows the sign-in.
                    var _gate = await _userSecurityService.BeginLogin(_user, SecurityClient(), _sessionId);
                    await NotifyEndedSessions(_gate.EndedSessions);

                    if (_gate.Outcome == LoginGateOutcome.Deny)
                    {
                        _apiLogObject.Status = 'F';
                        _apiLogObject.ErrorMessage = _gate.Message;
                        await _logService.Insert_API_Faults(_apiLogObject);
                        await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                        return BadRequest(new { message = _gate.Message });
                    }

                    if (_gate.Outcome == LoginGateOutcome.ApprovalRequired)
                    {
                        await _logService.Insert_UserActivityLog(new Repository.Model.Domain.UserActivityLog
                        {
                            Username = _user.UserName.ToUpper(),
                            Description = "SIGN IN HELD - DEVICE WAITING FOR ADMIN APPROVAL",
                            Priority = Priority.Medium
                        });
                        return Ok(new { deviceApproval = _gate.Approval });
                    }
                    #endregion

                    return await CompleteSignIn(_user, _loginUser, _invoiceAlert);
                }

                return BadRequest(new { message = "Invalid Username or Password" });

            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _logService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// The rest of a sign-in once password (and device, if Device Lock is on) are accepted:
        /// menu, privileges, login alert SMS, last-login status, activity log.
        /// </summary>
        private async Task<IActionResult> CompleteSignIn(Repository.User _user, UserVM _loginUser, SoftwareInvoiceAlert? _invoiceAlert)
        {
            var allowedMenu = await Task.Run(() =>
            {
                //If Super Admin - All Menu will show
                if (_user.IRole.Name == Roles.SuperAdmin)
                    return _menuService.GetMenuForSA();

                return _menuService.GetAllowedMenu(_loginUser.Id);
            });

            var userPrivileges = await Task.Run(() =>
            {
                //If Super Admin
                if (_user.IRole.Name == Roles.SuperAdmin)
                    return _menuService.SetAllPermissionForSA();

                return _menuService.GetUserMenuPriviligies(_loginUser.Id);
            });

            //Adding Disable Checks
            foreach (var item in allowedMenu)
            {
                item.Sub.ForEach(x =>
                {
                    var _temp = userPrivileges.Find(y => y.WebCode == x.MCode);
                    //Its mean, the menu will show but it will be disable
                    if (_temp != null && !_temp.Permission[0] && _temp.Permission[5])
                        x.Disable = true;

                    if (x.Sub != null)
                    {
                        x.Sub.ForEach(sx =>
                        {
                            var _xtemp = userPrivileges.Find(y1 => y1.WebCode == sx.MCode);
                            if (_xtemp != null && !_xtemp.Permission[0] && _xtemp.Permission[5])
                                sx.Disable = true;
                        });
                    }
                });
            }

            // User is Verified.

            #region Send SMS Alert

            if (_user.SMSAlert == true && _user.PhoneNumberConfirmed == true)
            {
                var templateBodyParams = new
                {
                    Time = _DateTime.Now().ToString("h:mm tt"),
                    Date = _DateTime.Now().ToString("dd/MM/yyyy"),
                };

                var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                _smsService.SendSMSNow(_user.PhoneNumber, Common.SMSTemplate.Login_Alert, serializeBodyParams);
            }

            #endregion

            //Update User Last Login
            await _accountService.UpdateLastStatus(_loginUser.Id, Common.UserActiveStatus.Online);

            await _logService.Insert_UserActivityLog(new Repository.Model.Domain.UserActivityLog
            {
                Username = _loginUser.UserName.ToUpper(),
                Description = $"LOGIN INTO SOFTWARE!",
                Priority = Priority.Low
            });

            if (_invoiceAlert != null && (_invoiceAlert.IsClosed ?? true) && _user.IRole.Name != Roles.SuperAdmin)
                return Ok(new { user = _loginUser, menu = new List<MenuVM>(), priviligies = new List<UserPriviligiesVM>(), invoiceAlert = _invoiceAlert });

            return Ok(new { user = _loginUser, menu = allowedMenu, priviligies = userPrivileges });
        }

        /// <summary>The browser this request comes from: its device key, User-Agent and IP.</summary>
        private SecurityClientVM SecurityClient()
        {
            return new SecurityClientVM
            {
                DeviceKey = HttpContext.Request.Headers[UserSecurity.DEVICE_KEY_HEADER].ToString(),
                UserAgent = HttpContext.Request.Headers.UserAgent.ToString(),
                IP = UserAgentInfo.ClientIp(HttpContext.Connection.RemoteIpAddress),
            };
        }

        /// <summary>Tells the browsers of sessions the server just closed (Single Session, admin action).</summary>
        private async Task NotifyEndedSessions(List<EndedSessionVM> ended)
        {
            foreach (var s in ended)
                await _hubContext.Clients.Group(UsersHub.SessionGroup(s.SessionId)).SendAsync("SessionEnded", new { reason = s.Reason, message = s.Message });
        }

        /// <summary>
        /// Device waiting screen (anonymous): polls with the request id and its secret ticket. Once the
        /// admin approves the code, this call completes the sign-in and returns the same answer as
        /// authenticate. Status: P waiting · R rejected · E expired / not found.
        /// </summary>
        [HttpPost]
        [AllowAnonymous]
        [Route("api/account/deviceApprovalStatus")]
        public async Task<IActionResult> DeviceApprovalStatus(DeviceApprovalPollVM poll)
        {
            try
            {
                var _poll = await _userSecurityService.PollApproval(poll);
                if (_poll.Status != UserSecurity.REQUEST_APPROVED)
                    return Ok(new { status = _poll.Status, message = _poll.Message });

                await NotifyEndedSessions(_poll.EndedSessions);

                var _user = _accountService.FindUserByUsernameR((await _accountService.FindUserById(_poll.UserId!))!.UserName);
                var _loginUser = await _accountService.IssueLogin(_user, _poll.SessionId);
                var _invoiceAlert = await _softwareInvoiceService.GetPendingInvoiceAlert();
                return await CompleteSignIn(_user, _loginUser, _invoiceAlert);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Device approval poll failed");
                return BadRequest(new { message = "Something went wrong. Please sign in again." });
            }
        }

        /// <summary>
        /// Update Password - Authorize
        /// </summary>
        /// <param name="model"></param>
        [HttpPut]
        [Route("api/account/updatePassword")]
        [Authorize]
        public IActionResult UpdatePassword(ResetPasswordVM model)
        {
            try
            {
                var returnResult = _accountService.IsUserSignIn(new LoginVM() { UserName = model.UserName, Password = model.OldPassword });

                if (!returnResult)
                {
                    return BadRequest(new { message = "Wrong Old Password!" });
                }

                if (model.UserId == null)
                    return BadRequest(new { message = "User ID can not be null!" });

                IdentityResult? res = _accountService.UpdatePassword(model.UserId, new ResetPasswordVM() { NewPassword = model.NewPassword, OldPassword = model.OldPassword });

                if (res != null && !res.Succeeded)
                {
                    return BadRequest(new { message = "Error Occured!" });
                }

                return Ok(true);
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: UpdatePassword \n" + ex.Message); ;
            }
            return BadRequest(new { message = "Error occured!" });

        }

        /// <summary>
        /// Reset Password - Authorize
        /// </summary>
        /// <param name="model"></param>
        [HttpPut]
        [Route("api/account/resetPassword")]
        [Authorize(Roles = Roles.Admin + "," + Roles.SuperAdmin)]
        public async Task<IActionResult> ResetPasswordAsync(ResetPasswordVM model)
        {
            try
            {
                //If User name null return error
                if (model.UserId == null)
                    return BadRequest(new { message = "User Invalid!" });

                //If User not found return error 
                var user = await _accountService.FindUserById(model.UserId);
                if (user == null)
                    return BadRequest(new { message = "User Not Found!" });

                var returnResult = _accountService.ResetPassword(model);

                if (!returnResult.Succeeded)
                {
                    return BadRequest(new { message = "Error!" });
                }
                return Ok(true);
            }
            catch (Exception ex)
            {

                _logger.LogError("Ctrl: ResetPasswordAsync \n" + ex.Message); ;
            }
            return BadRequest(new { message = "Error occured!" });

        }

        /// <summary>
        /// Return OK if token is validate
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/account/tokenValidate")]
        [Authorize]
        public IActionResult tokenValidate()
        {
            return Ok();
        }

        /// <summary>
        /// Used to update the user profile
        /// </summary>
        /// <param name="model"></param>
        [HttpPut]
        [Route("api/account/updateProfile")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(UserVM model)
        {
            try
            {
                //Used to send Verification Email
                var _emailChange = false;

                //If User found return error
                var user = await _accountService.FindUserById(model.Id);

                //If User found return error
                if (model.UserName != null && user.UserName != model.UserName)
                {
                    var _userByUsername = _accountService.FindUserByUsername(model.UserName);
                    if (_userByUsername != null)
                    {
                        return BadRequest(new { message = "Username Already Exist!" });
                    }
                }

                //If User found return error
                if (model.Email != null && user.Email != model.Email)
                {
                    var _userByEmail = _accountService.FindUserByEmail(model.Email);
                    if (_userByEmail != null)
                    {
                        return BadRequest(new { message = "Email Already Exist!" });
                    }
                    _emailChange = true;
                }

                if (_accountService.UpdateUserProfile(model))
                {
                    if (_emailChange)
                    {
                        #region Send Email

                        var token = _accountService.EmailConfirmationToken(model.Email);

                        var confirmationLink = Client.URL + "/#/auth";
                        confirmationLink += $"?token={Uri.EscapeDataString(token)}&email={model.Email}";

                        var templateBodyParams = new
                        {
                            UserName = model.FirstName + " " + model.LastName,
                            ConfirmationLink = confirmationLink
                        };

                        var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                        _emailService.SendEmailNow(model.Email, Common.EmailTemplate.Email_Verification, serializeBodyParams);

                        #endregion
                    }
                    return Ok();
                }


                return BadRequest(new { message = "Error Occured! Try Again" });
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: UpdateProfile \n" + ex.Message); ;
            }
            return BadRequest(new { message = "Error occured!" });
        }

        /// <summary>
        /// Used to reset the user password
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/forgotPassword")]
        public IActionResult ForgotPassword(string email)
        {
            try
            {
                var user = _accountService.FindUserByEmail(email);

                if (user == null)
                {
                    return BadRequest(new { message = "Email not found!" });
                }
                var token = _accountService.ForgotPasswordToken(user);

                var confirmationLink = Client.URL + "/#/auth/reset-password";
                confirmationLink += $"?token={Uri.EscapeDataString(token)}&email={email}";

                #region Send Email

                var templateBodyParams = new
                {
                    UserName = user.FullName,
                    ConfirmationLink = confirmationLink
                };

                var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                _emailService.SendEmailNow(email, Common.EmailTemplate.Forgot_Password, serializeBodyParams);

                #endregion

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }

        }

        /// <summary>
        /// Used to validate the OTP
        /// </summary>
        /// <param name="loginViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/validateToken")]
        public async Task<IActionResult> ValidateToken(OTPVM loginViewModel)
        {
            try
            {
                if (loginViewModel.UserName != null || loginViewModel.OTP != null)
                {
                    //Get User by UserName
                    var _user = _accountService.FindUserByUsernameR(loginViewModel.UserName);

                    //Now Verify the Token
                    var _sessionId = _userSecurityService.NewSessionId();
                    var _loginUser = _accountService.VerifyToken(loginViewModel.UserName, loginViewModel.OTP, _user, _sessionId);

                    //If in reture user ID is -1 that's means Token is Invalid
                    if (_loginUser.Id == "-1")
                        return BadRequest(new { message = "Invalid OTP" });

                    // Same User Security gate as a password sign-in.
                    var _gate = await _userSecurityService.BeginLogin(_user, SecurityClient(), _sessionId);
                    await NotifyEndedSessions(_gate.EndedSessions);
                    if (_gate.Outcome == LoginGateOutcome.Deny)
                        return BadRequest(new { message = _gate.Message });
                    if (_gate.Outcome == LoginGateOutcome.ApprovalRequired)
                        return Ok(new { deviceApproval = _gate.Approval });

                    //Otherwise load the allowed menu and permissions.
                    var allowedMenu = await Task.Run(() =>
                    {
                        return _menuService.GetAllowedMenu(_loginUser.Id);
                    });

                    var userPriviligies = await Task.Run(() =>
                    {
                        return _menuService.GetUserMenuPriviligies(_loginUser.Id);
                    });

                    // User is Verified.

                    #region Send SMS Alert
                    if (_user.SMSAlert == true && _user.PhoneNumberConfirmed == true)
                    {
                        var templateBodyParams = new
                        {
                            Time = _DateTime.Now().ToString("h:mm tt"),
                            Date = _DateTime.Now().ToString("dd/MM/yyyy"),
                        };

                        var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                        _smsService.SendSMSNow(_user.PhoneNumber, Common.SMSTemplate.Login_Alert, serializeBodyParams);

                    }
                    #endregion

                    #region Phone Number Confirmation
                    if (!_user.PhoneNumberConfirmed)
                        _accountService.PhoneNumberConfirm(_user.UserName, true);

                    #endregion

                    return Ok(new { user = _loginUser, menu = allowedMenu, priviligies = userPriviligies });
                }

                return BadRequest(new { message = "Invalid Username or Password" });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// If Token is not send then this API used to send it agai
        /// </summary>
        /// <param name="Username"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/resendToken")]
        public IActionResult ResendToken(string Username)
        {
            try
            {
                if (Username != null)
                {
                    var _user = _accountService.FindUserByUsername(Username);

                    #region Two Factor Authentication Case
                    var templateBodyParams = new
                    {
                        TwoFactorCode = _accountService.GenerateToken(_user.UserName),
                    };

                    var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                    _smsService.SendSMSNow(_user.PhoneNumber, Common.SMSTemplate.Two_Factor_SMS, serializeBodyParams);
                    #endregion

                    return Ok();
                }

                return BadRequest(new { message = "Username can not be null" });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Used to reset the forgot password
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/resetForgotPassword")]
        public IActionResult ResetForgotPassword(VerificationVM model)
        {
            try
            {
                IdentityResult? result = _accountService.ForgetPassword(model);

                if (result.Succeeded)
                {
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            return BadRequest(new { message = "Error" });
        }

        /// <summary>
        /// Used To Confirm User Email
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/confirmEmail")]
        public IActionResult ConfirmEmail(VerificationVM model)
        {
            try
            {
                if (model.Email == null || model.Token == null)
                    return BadRequest(new { message = "NULL Exception" });

                IdentityResult? result = _accountService.ConfirmEmail(model.Email, model.Token);

                if (result.Succeeded)
                {
                    return Ok();
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            return BadRequest(new { message = "Error" });
        }

        /// <summary>
        /// Validate OTP which send to user
        /// </summary>
        /// <param name="loginViewModel"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/validateOTP")]
        public IActionResult ValidateOTP(OTPVM loginViewModel)
        {
            try
            {
                if (loginViewModel.UserName != null || loginViewModel.OTP != null)
                {
                    //Get User by UserName
                    var _user = _accountService.FindUserByUsernameR(loginViewModel.UserName);

                    if (_user == null)
                        return BadRequest(new { message = "User Not Found." });

                    //Now Verify the Token
                    if (!_accountService.VerifyOTP(loginViewModel.UserName, loginViewModel.OTP))
                        return BadRequest(new { message = "Invalid OTP" });

                    #region Phone Number Confirmation
                    if (!_user.PhoneNumberConfirmed)
                        _accountService.PhoneNumberConfirm(_user.UserName, true);
                    #endregion

                    return Ok();
                }

                return BadRequest(new { message = "Invalid OTP" });

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Used to Validate User Email
        /// </summary>
        /// <param name="email"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/verifyEmail")]
        public IActionResult VerifyEmail(string email)
        {
            try
            {
                #region Send Email
                var _user = _accountService.FindUserByEmail(email);

                if (_user == null)
                    return BadRequest(new { message = "User Not Found" });

                var token = _accountService.EmailConfirmationToken(email);

                var confirmationLink = Client.URL + "/#/auth";
                confirmationLink += $"?token={Uri.EscapeDataString(token)}&email={email}";

                var templateBodyParams = new
                {
                    UserName = _user.FirstName + " " + _user.LastName,
                    ConfirmationLink = confirmationLink
                };

                var serializeBodyParams = JsonConvert.SerializeObject(templateBodyParams);

                _emailService.SendEmailNow(email, Common.EmailTemplate.Email_Verification, serializeBodyParams);

                #endregion

                return Ok();

            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }
        #endregion

        /// <summary>
        /// Get User List By Branch Code
        /// </summary>
        [HttpGet]
        [Route("api/account/getUserListByBranchCode")]
        [Authorize]
        public IActionResult GetUserListByBranchCode(string BranchCode)
        {
            try
            {
                return Ok(_accountService.GetUserListByBranchCode(BranchCode));
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: GetUserList \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }

        }

        /// <summary>
        /// Get User By User Id
        /// </summary>
        [HttpGet]
        [Route("api/account/GetUserById")]
        [Authorize]
        public IActionResult GetUserById(string UserId)
        {
            try
            {
                return Ok(_accountService.GetUserById(UserId));
            }
            catch (Exception ex)
            {
                _logger.LogError("Ctrl: GetUserList \n" + ex.Message);
                return BadRequest(new { message = ex.Message });
            }

        }

        /// <summary>
        /// Used to Upload Image On Server
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/uploadImage")]
        [Authorize]
        public IActionResult UploadImage()
        {
            try
            {
                var _file = Request.Form.Files[0];
                var _userIDObject = Request.Form.Files[1];

                var folderName = Path.Combine("Resources", "ProfileImages");
                var _userId = ContentDispositionHeaderValue.Parse(_userIDObject.ContentDisposition).FileName.Trim('"');
                var _ext = new FileInfo(ContentDispositionHeaderValue.Parse(_file.ContentDisposition).FileName.Trim('"')).Extension;

                if (!Directory.Exists(folderName))
                {
                    Directory.CreateDirectory(folderName);
                }

                var _pathToSave = Path.Combine(Directory.GetCurrentDirectory(), folderName);
                var _fileName = _userId + _ext;

                var _fullPath = Path.Combine(_pathToSave, _fileName);

                if (System.IO.File.Exists(_fullPath))
                {
                    System.IO.File.Delete(_fullPath);
                }

                var dbPath = Request.Scheme + "://" + Request.Host + "/Resources/ProfileImages/" + _fileName;
                using (var stream = new FileStream(_fullPath, FileMode.Create))
                {
                    _file.CopyTo(stream);
                }

                return Ok(new { dbPath });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(new { message = ex.Message });
            }
        }

        /// <summary>
        /// Upload Document On Server by Dynamic Folder Name
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("api/account/uploadDocument")]
        [Authorize]
        public async Task<IActionResult> UploadDocument([FromForm] FileUploadVM files)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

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
                    var _pathToSave = Path.Combine(Directory.GetCurrentDirectory(), _folderPath);
                    var _fullPath = Path.Combine(_pathToSave, fileName);

                    if (System.IO.File.Exists(_fullPath))
                    {
                        return BadRequest(new { message = $"{fileName} is already exist!" });
                    }

                    var _docURL = Request.Scheme + "://" + Request.Host + "/Resources/" + files.FolderName + "/" + fileName;
                    using (var stream = new FileStream(_fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    filePaths.Add(new DocumentVM { DocURL = _docURL, DocName = fileName });
                }
                return Ok(filePaths);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _logService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Download Media From Server
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/account/downloadDocument")]
        [Authorize]
        public async Task<IActionResult> DownloadDocument(string URL)
        {
            try
            {
                if (string.IsNullOrEmpty(URL))
                {
                    return NotFound();
                }

                // Download the image file from the URL
                using HttpClient client = new();
                using HttpResponseMessage response = await client.GetAsync(URL);
                if (!response.IsSuccessStatusCode)
                {
                    return NotFound();
                }

                // Determine the MIME type based on the file extension
                string contentType = $"image/{Path.GetExtension(URL).Replace(".", "")}";

                // Read the image file and return it to the client
                byte[] fileBytes = await response.Content.ReadAsByteArrayAsync();
                return File(fileBytes, contentType, Path.GetFileName(URL));
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }

        /// <summary>
        /// Delete Media From Server
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/account/deleteDocument")]
        [Authorize]
        public async Task<IActionResult> DeleteDocument(string URL)
        {
            try
            {
                string rootPath = _env.ContentRootPath;
                string mediaLocalPath = new Uri(URL).LocalPath.TrimStart('/');

                if (string.IsNullOrEmpty(URL))
                {
                    return BadRequest(new { message = "URL cannot be empty!" });
                }

                // Determine the path to the file based on the URL
                string filePath = Path.Combine(rootPath, mediaLocalPath);

                // Check if the file exists
                if (!System.IO.File.Exists(filePath))
                {
                    return BadRequest(new { message = "File doesn't exist!" });
                }

                // Delete the file
                System.IO.File.Delete(filePath);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message));
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }
        }


        /// <summary>
        /// Get Old User List - Authorize
        /// </summary>
        [HttpGet]
        [Route("api/account/getOldUserList")]
        [Authorize]
        public async Task<IActionResult> GetOldUserList(string branchCode)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(branchCode),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };


            try
            {
                var result = await _accountService.GetOldUsers(branchCode);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _logService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _logService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }

        }


        /// <summary>
        /// Get User Logs - Authorize
        /// </summary>
        [HttpGet]
        [Route("api/account/getUserLogs")]
        [Authorize]
        public async Task<IActionResult> GetUserLogs([FromQuery] UserActivityLogQueryVM queryVM)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(queryVM),
                TransactionMode = TransactionMode.READ,
                Username = UserSession.UserName
            };

            try
            {
                var result = await _logService.GetUserLogs(queryVM);

                if (Constants.REQUIRED_DONE_API_LOGS)
                {
                    _apiLogObject.Status = 'D';
                    await _logService.Insert_API_Faults(_apiLogObject);
                    await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"]?.ToString() + "/" + ControllerContext.RouteData.Values["action"], ex?.Message + " - " + ex?.InnerException?.Message + " - " + ex?.InnerException?.Message));
                _apiLogObject.Status = 'F';
                _apiLogObject.ErrorMessage = ex?.Message + " - " + ex?.InnerException?.Message;
                await _logService.Insert_API_Faults(_apiLogObject);
                await _hubContext.Clients.Group(UsersHub.API_LOG_VIEWERS).SendAsync("APIFaultLog_UI", _apiLogObject);
                return BadRequest(new { message = ex?.Message + " - " + ex?.InnerException?.Message });
            }

        }



        /// <summary>
        /// Random Function
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/account/random")]
        public async Task<IActionResult> Random()
        {
            await _accountService.Random();
            return Ok();
        }

        /// <summary>
        /// Get All User with UpAndDown Function
        /// </summary>
        /// <param name="Parameters"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("api/account/GetDetails")]
        public async Task<IActionResult> GetDetails([FromQuery] GetDetailsParameters Parameters)
        {
            try
            {
                var result = await _accountService.GetDetails(Parameters);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Get All User with Basic Info
        /// </summary>
        /// <returns></returns>
        [HttpGet]
        [Route("api/account/GetList")]
        public async Task<IActionResult> GetList()
        {
            try
            {
                var result = await _accountService.GetList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
        /// <summary>
        /// Bulk UserBranches Update Function with Changelogs
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("api/account/bulkUpdateBranchUsersWithChangeLogs")]
        public async Task<IActionResult> BulkUpdateBranchUsersWithChangeLogs(BulkUserParameter model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };
            model.ModifiedBy = UserSession.UserName;

            await _accountService.BulkUpdateBranchUsersWithChangeLogs(model);
            return Ok();
        }

        /// <summary>
        /// Bulk UserPriviliges Update Function with Changelogs
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("api/account/bulkUpdateUserPriviligesWithChangeLogs")]
        public async Task<IActionResult> BulkUpdateUserPriviligesWithChangeLogs(UserPriviligesParameter model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };
            model.ModifiedBy = UserSession.UserName;

            await _accountService.BulkUpdateUserPriviligesWithChangeLogs(model);
            return Ok();
        }

        /// <summary>
        /// Bulk HR Employee Link Update Function with Changelogs
        /// </summary>
        /// <returns></returns>
        [HttpPut]
        [Route("api/account/bulkUpdateUserEmployeeLinkWithChangeLogs")]
        public async Task<IActionResult> BulkUpdateUserEmployeeLinkWithChangeLogs(UserEmployeeLinkParameter model)
        {
            var UserSession = HttpContext.Request.Headers["Authorization"].ToString().Replace("Bearer ", "").CheckJWTToken();

            var _apiLogObject = new Repository.Model.Domain.APIFaultLog
            {
                API_Url = HttpContext.Request.Path,
                Data = System.Text.Json.JsonSerializer.Serialize(model),
                TransactionMode = TransactionMode.UPDATE,
                Username = UserSession.UserName
            };
            model.ModifiedBy = UserSession.UserName;

            try
            {
                await _accountService.BulkUpdateUserEmployeeLinkWithChangeLogs(model);
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(_Logger.GetErrorMessage(ControllerContext.RouteData.Values["controller"].ToString() + "/" + ControllerContext.RouteData.Values["action"], ex.Message));
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
