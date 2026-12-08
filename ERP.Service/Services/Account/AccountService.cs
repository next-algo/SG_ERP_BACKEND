using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Report;
using ERP.Repository;

//using ERP.Repository.OldModel;
using ERP.Repository.QueryableExtension;
using ERP.Repository.Repository;
using ERP.Service.Services.UniqueCode;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Dynamic.Core;
using System.Security.Claims;

namespace ERP.Service.Services.Account
{
    public class AccountService : IAccountService
    {
        private readonly AppSettings? _appSettings;
        private readonly UserManager<User>? _userManager;
        private readonly IMapper _mapper;
        private readonly SignInManager<User>? _signInManager;
        private readonly IUserRepo _userRepository;
        private readonly IUniqueCodeService _uniqueCodeService;

        public AccountService(UserManager<User> userManager, IMapper mapper, SignInManager<User> signInManager, IOptions<AppSettings> appSettings, IUserRepo userRepository, IUniqueCodeService uniqueCodeService)
        {
            _userManager = userManager;
            _mapper = mapper;
            _signInManager = signInManager;
            this._appSettings = appSettings.Value;
            _userRepository = userRepository;
            _uniqueCodeService = uniqueCodeService;
        }
        /// <summary>
        /// This Method used to Authenticate App Users
        /// </summary>
        /// <param name="loginViewModel">Login Details</param>
        /// <returns>Will Return Application User Having Authorized Token or NULL</returns>
        public async Task<UserVM?> Authenticate(LoginVM loginViewModel, User user, string? sessionId = null)
        {
            /// <summary>
			/// First of All Check Passwords is Correct Or Not
			/// </summary>
            var result = await _signInManager.PasswordSignInAsync(loginViewModel.UserName, loginViewModel.Password, false, true);

            if (result.Succeeded)
                return await IssueLogin(user, sessionId);
            else if (result.RequiresTwoFactor)
            {
                return new UserVM { Id = "-1" };
            }
            else if (result.IsLockedOut)
            {
                return new UserVM { Id = "-2" };
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// Token and user details for a user whose sign-in is complete — after the password, or after
        /// an admin approved their device (User Security Center). sessionId goes into the token as
        /// the "ssid" claim; every request is then checked against that session.
        /// </summary>
        public async Task<UserVM> IssueLogin(User user, string? sessionId)
        {
            {

                #region JWTSecurityToken
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = System.Text.Encoding.ASCII.GetBytes(_appSettings.Secret);
                var claims = new List<Claim> {
                        new Claim(ClaimTypes.NameIdentifier, user.Id),
                        new Claim(ClaimTypes.Role, user.IRole.Name),
                        new Claim(ClaimTypes.Name, user.NormalizedUserName)
                    };
                if (!string.IsNullOrEmpty(sessionId))
                    claims.Add(new Claim(Common.UserSecurity.SESSION_CLAIM, sessionId));
                var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor()
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddHours(8),
                    SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                        new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                        Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
                };
                var token = tokenHandler.CreateToken(tokenDescriptor);
                user.Token = tokenHandler.WriteToken(token);
                #endregion

                var userViewModel = new UserVM
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    JoinDate = user.MasterEmployees?.JoinDate,
                    Dob = user.MasterEmployees?.Dob,
                    Email = user.Email,
                    //Password = user.PasswordHash,
                    MenuType = user.MenuType,
                    PhoneNumber = user.PhoneNumber,
                    UserCode = user.UserCode,
                    UserName = user.UserName,
                    UserImage = user.UserImage,
                    Token = user.Token,
                    SessionExpireTime = user.SessionExpireTime,
                    RoleId = user.IRoleId,
                    RoleName = user.IRole.Name,
                    DefaultCashInHandCode = user.DefaultCashInHandCode,
                    EditDays = user.EditDays,
                    IsPhoneNumberConfirm = user.PhoneNumberConfirmed,
                    IsEmailConfirm = user.EmailConfirmed,
                    TimeFrom = user.TimeFrom.ToString("hh:mm tt"),
                    TimeTo = user.TimeTo.ToString("hh:mm tt"),
                    Branches = (user.IRole.Name == Common.Roles.SuperAdmin)
                    ? ConvertICollectionToList(await _userRepository.FindUserBranchesForSA())
                    : ConvertICollectionToList(await _userRepository.FindUserBranchesByUsername(userId: user.Id)),
                    Locations = (user.IRole.Name == Common.Roles.SuperAdmin)
                    ? ConvertICollectionToList(await _userRepository.FindUserLocationsForSA())
                    : ConvertICollectionToList(await _userRepository.FindUserLocationsByUsername(userId: user.Id)),
                    AllowedSaleType = user.AllowedSaleType,
                    TicketApproval = user.TicketApproval,
                    CreateTicket = user.CreateTicket,
                    TechnicianId = user.TechnicianId,
                    MasterEmployeeId = user.MasterEmployeeId,
                    FranchiseList = user.FranchiseList,
                };

                return userViewModel;
            }
        }

        public async Task<int> UpdateLastStatus(string userName, bool onlineStatus)
        {
            return await _userRepository.UpdateLastStatus(userName, onlineStatus);
        }


        /// <summary>
        /// This method will used to update password
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="model"></param>
        public IdentityResult? UpdatePassword(string userId, ResetPasswordVM model)
        {
            var user = _userManager.FindByIdAsync(userId).ConfigureAwait(false).GetAwaiter().GetResult();
            if (user == null) return null;

            var returnResult = _userManager.ChangePasswordAsync(user, model.OldPassword, model.NewPassword).ConfigureAwait(false).GetAwaiter().GetResult();
            return returnResult;
        }

        /// <summary>
        /// This method will used to reset password
        /// </summary>
        /// <param name="model"></param>
        public IdentityResult? ResetPassword(ResetPasswordVM model)
        {
            //Find User
            var user = FindUserById(model.UserId).ConfigureAwait(false).GetAwaiter().GetResult();

            //Generate token which will be used to reset the password
            string resetToken = _userManager.GeneratePasswordResetTokenAsync(user).ConfigureAwait(false).GetAwaiter().GetResult();
            IdentityResult passwordChangeResult = _userManager.ResetPasswordAsync(user, resetToken, model.NewPassword).ConfigureAwait(false).GetAwaiter().GetResult();
            return passwordChangeResult;
        }

        /// <summary>
        /// This method will used to Forget Password
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public IdentityResult? ForgetPassword(VerificationVM model)
        {
            //Find User
            var user = FindUserByEmail(model.Email);

            IdentityResult passwordChangeResult = _userManager.ResetPasswordAsync(user, model.Token, model.NewPassword).GetAwaiter().GetResult();
            return passwordChangeResult;
        }

        /// <summary>
        /// Used to Verify Email Address
        /// </summary>
        /// <param name="Email"></param>
        /// <param name="Token"></param>
        /// <returns></returns>
        public IdentityResult? ConfirmEmail(string Email, string Token)
        {
            //Find User
            var user = FindUserByEmail(Email);

            IdentityResult passwordChangeResult = _userManager.ConfirmEmailAsync(user, Token).GetAwaiter().GetResult();
            return passwordChangeResult;
        }

        /// <summary>
        /// Used to Find User By ID
        /// </summary>
        /// <param name="id"></param>
        public async Task<User?> FindUserById(string id)
        {
            var returnResult = await _userManager.FindByIdAsync(id);
            return returnResult;
        }

        /// <summary>
        /// Used to check password is correct or not
        /// </summary>
        /// <param name="userModel"></param>
        /// <returns>true if password correct otherwise false</returns>
        public bool IsUserSignIn(LoginVM userModel)
        {
            return _signInManager.PasswordSignInAsync(userModel.UserName, userModel.Password, false, true).ConfigureAwait(false).GetAwaiter().GetResult().Succeeded;
        }

        /// <summary>
        /// Used to create new user
        /// </summary>
        /// <param name="model">Signup View Model</param>
        public async Task<IdentityResult> CreateUser(SignupVM model, string Login_Username)
        {
            var user = new User()
            {
                CreationDate = _DateTime.Now(),
                UserCode = _uniqueCodeService.GetNewUserCode(),
                FirstName = model.FirstName,
                LastName = model.LastName,
                UserName = model.UserName,
                UserImage = model.UserImage,
                MenuType = model.MenuType,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                IRoleId = model.RoleId,
                Status = model.Status,
                CreatedBy = model.ModifyBy,
                IP = model.IP,
                DefaultCashInHandCode = model.DefaultCashInHandCode,
                EditDays = model.EditDays,
                SessionExpireTime = model.SessionExpireTime,
                SMSAlert = model.SMSAlert,
                TwoFactorEnabled = (bool)model.TwoFactorEnabled,
                AllowedSaleType = model.AllowedSaleType,
                TicketApproval = model.TicketApproval,
                CreateTicket = model.CreateTicket,
                FranchiseList = model.FranchiseList,
                TechnicianId = model.TechnicianId,
            };

            if (model.IP == "")
                user.IP = null;

            if (model.TimeFrom != null && model.TimeTo != null)
            {
                user.TimeFrom = TimeOnly.Parse(model.TimeFrom);
                user.TimeTo = TimeOnly.Parse(model.TimeTo);
            }

            if (model.Priviligies.Count != 0)
            {
                ICollection<UserPrivilige> userPriviliges = new List<UserPrivilige>();
                foreach (var item in model.Priviligies)
                {
                    userPriviliges.Add(new UserPrivilige
                    {
                        Code = Guid.NewGuid().ToString(),
                        WebCode = item.WebCode,
                        Permission = _Converter.BoolArrayToString(item.Permission),
                        CreationDate = DateTime.UtcNow,
                        CreatedBy = Login_Username
                    });
                }
                user.UserPriviliges = userPriviliges;
            }

            if (model.Branches.Count != 0)
            {
                ICollection<UserBranch> userBranches = new List<UserBranch>();
                foreach (var item in model.Branches)
                {
                    userBranches.Add(new UserBranch
                    {
                        Code = Guid.NewGuid().ToString(),
                        BranchCode = item.Code,
                        CreationDate = DateTime.UtcNow,
                        CreatedBy = Login_Username
                    });
                }
                user.UserBranches = userBranches;
            }
            
            if (model.Locations != null && model.Locations.Count != 0)
            {
                ICollection<UserLocation> userLocations = new List<UserLocation>();
                foreach (var item in model.Locations)
                {
                    userLocations.Add(new UserLocation
                    {
                        Code = Guid.NewGuid().ToString(),
                        LocationId = item.Id,
                        DepartmentCodes = item.DepartmentCodes,
                        CreationDate = DateTime.UtcNow,
                        CreatedBy = Login_Username
                    });
                }
                await _userRepository.ValidateLocationDepartments(userLocations);
                user.UserLocations = userLocations;
            }

            IdentityResult result = new IdentityResult();

            try
            {
                result = await _userManager.CreateAsync(user, model.Password);
            }
            catch (Exception)
            {
                //Lets try once more to get Unique Code
                user.UserCode = _uniqueCodeService.GetNewUserCode();
                result = await _userManager.CreateAsync(user, model.Password);
                //Otherwise throw error
            }

            if (result.Succeeded)
            {
                var RoleResult = await _userManager.AddToRoleAsync(user, model.RoleName);
                if (!RoleResult.Succeeded)
                    return RoleResult;
            }
            return result;

        }

        /// <summary>
        /// Find User By UserName
        /// </summary>
        /// <param name="username"></param>
        /// <returns>Will Return User Object</returns>
        public User FindUserByUsername(string username)
        {
            var returnResult = _userManager.FindByNameAsync(username).GetAwaiter().GetResult();
            return returnResult;
        }

        /// <summary>
        /// Find User By User Name Using User Repository
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public User FindUserByUsernameR(string username)
        {
            var returnResult = _userRepository.FindUserByUsername(username);
            return returnResult;
        }

        /// <summary>
        /// Find User By Email by Using User Repository
        /// </summary>
        /// <param name="email"></param>
        /// <returns>Will Return User Object</returns>
        public User FindUserByEmail(string email)
        {
            return _userRepository.FindUserByEmail(email);
        }

        /// <summary>
        /// Used to Get Reset Password Token
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public string ForgotPasswordToken(User user)
        {
            return _userManager.GeneratePasswordResetTokenAsync(user).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Used to Get Email Confirmation Token
        /// </summary>
        /// <param name="user"></param>
        /// <returns></returns>
        public string EmailConfirmationToken(string email)
        {
            return _userManager.GenerateEmailConfirmationTokenAsync(FindUserByEmail(email)).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Find User By UserName
        /// </summary>
        /// <param name="username"></param>
        /// <returns>Will Return User Object</returns>
        public UserVM FindUserByUsernameVM(string username)
        {
            var returnResult = _userManager.FindByNameAsync(username).GetAwaiter().GetResult();
            return new UserVM { Id = returnResult.Id, UserCode = returnResult.UserCode };
        }

        /// <summary>
        /// It will return the users list according to branch id
        /// </summary>
        /// <param name="branch"></param>
        /// <returns>User List</returns>
        public List<UserVM> GetUserList()
        {
            List<User> userList = new List<User>();

            userList = _userManager.Users
              .Include(x => x.UserPriviliges)
              .Include(x => x.UserBranches)
              .ThenInclude(x => x.Branch)
              .Include(x => x.IRole)
              .Where(x => x.IRole.Name != Common.Roles.SuperAdmin)
              .OrderBy(x => x.UserCode)
              .AsNoTracking()
              .ToList();

            //Filter Only Required Fields
            return userList.Select(n => new UserVM
            {
                Id = n.Id,
                UserCode = n.UserCode,
                FirstName = n.FirstName,
                LastName = n.LastName,
                MenuType = n.MenuType,
                UserName = n.UserName,
                IsEmailConfirm = n.EmailConfirmed,
                UserImage = n.UserImage,
                Email = n.Email,
                LastLogin = n.LastLogin,
                PhoneNumber = n.PhoneNumber,
                RoleId = n.IRoleId,
                RoleName = n.IRole.Name,
                Status = n.Status,
                SMSAlert = n.SMSAlert,
                IsOnline = n.IsOnline,
                SessionExpireTime = n.SessionExpireTime,
                IP = n.IP,
                DefaultCashInHandCode = n.DefaultCashInHandCode,
                EditDays = n.EditDays,
                TimeFrom = n.TimeFrom.ToString("hh:mm tt"),
                TimeTo = n.TimeTo.ToString("hh:mm tt"),
                TwoFactorEnabled = n.TwoFactorEnabled,
                Priviligies = ConvertICollectionToList(n.UserPriviliges),
                Branches = ConvertICollectionToList(n.UserBranches),
                AllowedSaleType = n.AllowedSaleType,
                TicketApproval = n.TicketApproval,
                CreateTicket = n.CreateTicket,
                FranchiseList = n.FranchiseList,
                TechnicianId = n.TechnicianId,
                ChangeLogs = n.ChangeLogs != null
                    ? n.ChangeLogs.Select(cl => new ChangeLogVM
                    {
                        DateTime = cl.DateTime,
                        UpdatedBy = cl.UpdatedBy,
                        Details = cl.Details != null
                                ? cl.Details.Select(d => new ChangeLogDetailVM
                                {
                                    NewValue = d.NewValue,
                                    OldValue = d.OldValue,
                                    EntryType = d.EntryType,
                                    Info = d.Info,
                                    Reference = d.Reference,
                                    Type = d.Type,
                                    VariableName = d.VariableName
                                }).ToList()
                                : new List<ChangeLogDetailVM>()
                    }).ToList()
                    : new List<ChangeLogVM>()
            }).ToList();
        }

        public List<dynamic> GetUserListByBranchCode(string BranchCode)
        {
            List<User> userList = new List<User>();

            userList = _userManager.Users
                                  .Include(x => x.UserBranches)
                                  .Where(x => x.IRole.Name != Common.Roles.SuperAdmin)
                                  .OrderBy(x => x.UserCode)
                                  .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => x.UserBranches.Select(x => x.BranchCode).Contains(BranchCode))
                                  .AsNoTracking()
                                  .ToList();

            //Filter Only Required Fields
            return userList.Select(n => new
            {
                Id = n.Id,
                UserCode = n.UserCode,
                FirstName = n.FirstName,
                LastName = n.LastName,
                UserName = n.UserName,
                FullName = n.UserCode + " - " + n.FullName,
                Status = n.Status
            }).ToDynamicList();
        }

        public dynamic GetUserById(string UserId)
        {
            var userList = _userManager.Users
                                   .Include(x => x.UserPriviliges)
                                   .Include(x => x.IRole)
                                   .Where(x => x.IRole.Name != Common.Roles.SuperAdmin)
                                   .OrderBy(x => x.UserCode)
                                   .AsNoTracking()
                                   .FirstOrDefault(x => x.Id == UserId);

            //Filter Only Required Fields
            return new
            {
                Id = userList.Id,
                UserCode = userList.UserCode,
                FirstName = userList.FirstName,
                LastName = userList.LastName,
                UserName = userList.UserName,
                IsEmailConfirm = userList.EmailConfirmed,
                UserImage = userList.UserImage,
                Email = userList.Email,
                LastLogin = userList.LastLogin,
                PhoneNumber = userList.PhoneNumber,
                RoleName = userList.IRole.Name,
                Status = userList.Status,
                TimeFrom = userList.TimeFrom.ToString("hh:mm tt") + " - " + userList.TimeTo.ToString("hh:mm tt"),
                Priviligies = ConvertICollectionToList(userList.UserPriviliges),
                TechnicianId = userList.TechnicianId,
            };
        }

        /// <summary>
        /// It will update the user details
        /// </summary>
        /// <param name="model"></param>
        /// <returns>return true if updated successfully</returns>
        public async Task<bool> UpdateUser(UserVM model)
        {
            if (model.Id == null)
                return false;

            if (await _userRepository.UpdateUser(model) > 0)
                return true;

            return false;
        }
        /// <summary>
        /// It will update the user details with ChangeLogs
        /// </summary>
        /// <param name="model"></param>
        public async Task<UserVM> UpdateUserWithChangeLogs(UserVM model)
        {
            //var entity = new User
            //{
            //    Id = model.Id,
            //    FirstName = model.FirstName,
            //    LastName = model.LastName,
            //    UserName = model.UserName,
            //    Email = model.Email,
            //    IP = model.IP,
            //    DefaultCashInHandCode = model.DefaultCashInHandCode,
            //    EditDays = model.EditDays,
            //    SessionExpireTime = model.SessionExpireTime,
            //    MenuType = model.MenuType,
            //    PhoneNumber = model.PhoneNumber,
            //    Status = model.Status,
            //    UserImage = model.UserImage,
            //    IRoleId = model.RoleId,
            //    SMSAlert = model.SMSAlert,
            //    AllowedSaleType = model.AllowedSaleType,
            //    TicketApproval = model.TicketApproval,
            //    TechnicianId = model.TechnicianId,
            //    FranchiseList = model.FranchiseList,
            //    ModifiedBy = model.ModifyBy,

            //    UserPriviliges = model.Priviligies?
            //        .Select(x => new UserPrivilige
            //        {
            //            Code = x.Code,
            //            WebCode = x.WebCode,
            //            Permission = _Converter.BoolArrayToString(x.Permission),
            //            Status = x.Status
            //        }).ToList(),

            //    UserBranches = model.Branches?
            //        .Select(x => new UserBranch
            //        {
            //            Code = x.Code,
            //            BranchCode = x.Code,
            //            UserId = model.Id,
            //            Status = x.Status
            //        }).ToList()
            //};

            var _entity = _mapper.Map<User>(model);
            _entity.ModifiedBy = model.UserName;
            return _mapper.Map<UserVM>(await _userRepository.UpdateUserWithChangeLogs(_entity));
        }

        /// <summary>
        /// Used to update user profile
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public bool UpdateUserProfile(UserVM model)
        {
            if (model.Id == null)
                return false;

            if (_userRepository.UpdateUserProfile(model) > 0)
                return true;
            return false;
        }

        /// <summary>
        /// Used to Set Phone Number Confirm Field
        /// </summary>
        /// <param name="model"></param>
        /// <returns>return true if updated successfully</returns>
        public int PhoneNumberConfirm(string UserName, bool value)
        {
            return _userRepository.SetPhoneNumberConfirm(UserName, value);
        }

        /// <summary>
        /// Generate Token For Two Factor Authentication
        /// </summary>
        /// <param name="userName"></param>
        /// <returns></returns>
        public string GenerateToken(string userName)
        {
            return _userManager.GenerateTwoFactorTokenAsync(FindUserByUsername(userName), TokenOptions.DefaultPhoneProvider).GetAwaiter().GetResult();
        }

        /// <summary>
        /// Verify the Two Factor Token
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="token"></param>
        /// <param name="_userDetails"></param>
        /// <returns></returns>
        public UserVM VerifyToken(string userName, string token, User _userDetails, string? sessionId = null)
        {
            if (_userManager.VerifyTwoFactorTokenAsync(FindUserByUsername(userName), TokenOptions.DefaultPhoneProvider, token).GetAwaiter().GetResult())
            {
                #region JWTSecurityToken
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = System.Text.Encoding.ASCII.GetBytes(_appSettings.Secret);
                var claims = new List<Claim> {
                        new Claim(ClaimTypes.NameIdentifier, _userDetails.Id),
                        new Claim(ClaimTypes.Role, _userDetails.IRole.Name),
                        new Claim(ClaimTypes.Name, _userDetails.FullName)
                    };
                if (!string.IsNullOrEmpty(sessionId))
                    claims.Add(new Claim(Common.UserSecurity.SESSION_CLAIM, sessionId));
                var tokenDescriptor = new Microsoft.IdentityModel.Tokens.SecurityTokenDescriptor()
                {
                    Subject = new ClaimsIdentity(claims),
                    Expires = DateTime.UtcNow.AddHours(8),
                    SigningCredentials = new Microsoft.IdentityModel.Tokens.SigningCredentials(
                        new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(key),
                        Microsoft.IdentityModel.Tokens.SecurityAlgorithms.HmacSha256Signature)
                };
                var _token = tokenHandler.CreateToken(tokenDescriptor);
                _userDetails.Token = tokenHandler.WriteToken(_token);
                #endregion

                var userViewModel = new UserVM
                {
                    Id = _userDetails.Id,
                    FirstName = _userDetails.FirstName,
                    LastName = _userDetails.LastName,
                    Email = _userDetails.Email,
                    PhoneNumber = _userDetails.PhoneNumber,
                    UserCode = _userDetails.UserCode,
                    UserName = _userDetails.UserName,
                    Token = _userDetails.Token,
                    RoleId = _userDetails.IRoleId,
                    RoleName = _userDetails.Role,
                    Branches = ConvertICollectionToList(_userRepository.FindUserBranchesByUsername(userId: _userDetails.Id).GetAwaiter().GetResult()),
                    AllowedSaleType = _userDetails.AllowedSaleType,
                    TicketApproval = _userDetails.TicketApproval,
                    FranchiseList = _userDetails.FranchiseList,
                    TechnicianId = _userDetails.TechnicianId,
                };

                return userViewModel;
            }
            else
            {
                return new UserVM { Id = "-1" };
            }
        }

        public bool VerifyOTP(string userName, string token)
        {
            return _userManager.VerifyTwoFactorTokenAsync(FindUserByUsername(userName), TokenOptions.DefaultPhoneProvider, token).GetAwaiter().GetResult();

        }


        //public async Task<string> CheckBranchAuthorization(string BranchCode)
        //{
        //    var allowedBranches = await _userRepository.FindUserBranchesByUsername(Common.UserSession.UserID);

        //    if (BranchCode == Common.Constants.ALLDATA)
        //    {
        //        return string.Join(",", allowedBranches.Select(x => x.BranchCode));
        //    }
        //    else
        //    {
        //        var allowedBranchesCodeList = allowedBranches.Select(b => b.BranchCode).ToArray();
        //        var toCheckBranchArray = BranchCode.Split(',');

        //        // Check whether the user has access to all the branches in the salesFilter
        //        if (toCheckBranchArray.Any(x => !allowedBranchesCodeList.Contains(x)))
        //        {
        //            return "";
        //        }

        //    }
        //    return BranchCode;
        //}

        #region Converters
        public List<UserPriviligiesVM> ConvertICollectionToList(ICollection<UserPrivilige> userPriviliges)
        {
            if (userPriviliges == null || userPriviliges.Count == 0)
                return new List<UserPriviligiesVM>();

            List<UserPriviligiesVM> list = new List<UserPriviligiesVM>();
            foreach (var item in userPriviliges)
            {
                list.Add(new UserPriviligiesVM { WebCode = item.WebCode, Permission = ConvertStringToBoolArray(item.Permission) });
            }
            return list;

        }

        public List<BranchVM> ConvertICollectionToList(ICollection<UserBranch> userBranches)
        {
            if (userBranches == null || userBranches.Count == 0)
                return new List<BranchVM>();

            List<BranchVM> list = new List<BranchVM>();
            foreach (var item in userBranches)
            {
                list.Add(new BranchVM { Code = item.Branch.Code, Name = item.Branch.Name, Abbreviation = item.Branch.Abbreviation, Status = item.Branch.Status, POSId = item.Branch.POSId, ZoneCode = item.Branch.ZoneCode, NTN = item.Branch.NTN, STRN = item.Branch.STRN });
            }
            return list;
        }

        public List<Common.ViewModel.BasicMaintenance.LocationVM> ConvertICollectionToList(ICollection<UserLocation> userLocations)
        {
            if (userLocations == null || userLocations.Count == 0)
                return new List<Common.ViewModel.BasicMaintenance.LocationVM>();

            List<Common.ViewModel.BasicMaintenance.LocationVM> list = new List<Common.ViewModel.BasicMaintenance.LocationVM>();
            foreach (var item in userLocations)
            {
                list.Add(new Common.ViewModel.BasicMaintenance.LocationVM { Id = item.Location.Id, Code = item.Location.Code, Name = item.Location.Name, Type = item.Location.Type, Status = item.Location.Status, DepartmentCodes = item.DepartmentCodes });
            }
            return list;
        }

        public bool[] ConvertStringToBoolArray(string permissions)
        {
            var _tempArray = permissions.Split(",");
            bool[] result = new bool[_tempArray.Length];

            for (int i = 0; i < _tempArray.Length; i++)
            {
                result[i] = Convert.ToBoolean(_tempArray[i].ToLower());
            }
            return result;
        }

        public async Task<int> Random()
        {
            return await _userRepository.Random();
        }

        public async Task<List<OldUser>> GetOldUsers(string BranchCode)
        {
            return await _userRepository.GetOldUsers(BranchCode);
        }

        public async Task<List<dynamic>> GetOldLog(DailyDocumentEditQueryVM dailyDocumentEditQuery)
        {
            return await _userRepository.GetOldLog(dailyDocumentEditQuery);
        }
        #endregion
        public async Task<UserVM?> GetDetails(GetDetailsParameters queryParameters)
        {
            return _mapper.Map<UserVM>(await _userRepository.GetDetails(queryParameters));
        }

        public async Task<List<Common.ViewModel.BasicMaintenance.LocationVM>> GetLocationsByUserCode(string userCode)
        {
            return ConvertICollectionToList(await _userRepository.FindUserLocationsByUserCode(userCode));
        }

        public async Task<List<UserBasicInfoVM>> GetList()
        {
            List<User> userList = await _userManager.Users
                .Include(x => x.IRole)
                //Linked HR employee - feeds MasterEmployeeId/EmployeeNo/EmployeeName on the VM
                //so the bulk Employee Link grid can render the current link straight from this list.
                .Include(x => x.MasterEmployees)
                .Where(x => x.IRole.Name != Common.Roles.SuperAdmin)
                .OrderBy(x => x.FirstName)
                .AsNoTracking()
                .ToListAsync();
            return _mapper.Map<List<UserBasicInfoVM>>(userList);
        }

        public async Task<bool> BulkUpdateBranchUsersWithChangeLogs(BulkUserParameter model)
        {
            return await _userRepository.BulkUpdateBranchUsersWithChangeLogs(model);
        }
        public async Task<bool> BulkUpdateUserPriviligesWithChangeLogs(UserPriviligesParameter model)
        {
            return await _userRepository.BulkUpdateUserPriviligesWithChangeLogs(model);
        }
        public async Task<bool> BulkUpdateUserEmployeeLinkWithChangeLogs(UserEmployeeLinkParameter model)
        {
            return await _userRepository.BulkUpdateUserEmployeeLinkWithChangeLogs(model);
        }
    }
}
