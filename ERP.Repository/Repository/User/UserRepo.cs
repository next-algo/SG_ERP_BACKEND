using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Report;
using ERP.Repository.Model;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class UserRepo : IUserRepo
    {
        private DbContext _dbContext;

        public UserRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        /// <summary>
        /// It will display count of all users.
        /// </summary>
        public int GetTotalUsers()
        {
            int _count = _dbContext.Users.Count();
            if (_count > 0)
                return int.Parse(_dbContext.Users.Max(x => x.UserCode));
            else
                return 0;
        }

        public User? FindUserByEmail(string email)
        {
            return _dbContext.Users.Where(x => x.NormalizedEmail == email.ToUpper()).FirstOrDefault();
        }

        public User? FindUserByUsername(string username)
        {
            return _dbContext.Users.Where(x => x.NormalizedUserName == username.ToUpper())
                .Include(x => x.IRole)
                .Include(x => x.MasterEmployees)
                .FirstOrDefault();
        }

        public User? FindUserById(string userId)
        {
            return _dbContext.Users.Where(x => x.Id == userId)
                .Include(x => x.IRole)
                .FirstOrDefault();
        }

        public async Task<int> UpdateLastStatus(string username, bool onlineStatus)
        {
            var user = _dbContext.Users
                        .FirstOrDefault(x => x.Id == username);

            user.LastLogin = _DateTime.Now();
            user.IsOnline = onlineStatus;

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<int> UpdateUser(UserVM model)
        {
            //Get User Details
            var _user = _dbContext.Users
                        .Include(x => x.UserPriviliges)
                        .Include(x => x.UserBranches)
                        .AsSplitQuery()
                        .FirstOrDefault(x => x.Id == model.Id);

            if (_user != null)
            {
                //Update User Details
                _user.FirstName = model.FirstName;
                _user.LastName = model.LastName;
                _user.UserName = model.UserName;
                _user.Email = model.Email;
                _user.NormalizedEmail = model.Email?.ToUpper();
                _user.IP = model.IP;
                _user.DefaultCashInHandCode = model.DefaultCashInHandCode;
                _user.EditDays = model.EditDays;
                _user.SessionExpireTime = model.SessionExpireTime;
                _user.MenuType = model.MenuType;
                _user.PhoneNumber = model.PhoneNumber;
                _user.Status = model.Status;
                _user.UserImage = model.UserImage;
                _user.IRoleId = model.RoleId;
                _user.ModifiedBy = model.ModifyBy;
                _user.ModificationDate = _DateTime.Now();
                _user.SMSAlert = model.SMSAlert;
                _user.AllowedSaleType = model.AllowedSaleType;
                _user.TicketApproval = model.TicketApproval;
                _user.CreateTicket = model.CreateTicket;
                _user.TechnicianId = model.TechnicianId;
                _user.FranchiseList = model.FranchiseList;

                if (model.IP == "")
                    _user.IP = null;

                _user.TwoFactorEnabled = (bool)model.TwoFactorEnabled;

                if (model.TimeFrom != null && model.TimeTo != null)
                {
                    _user.TimeFrom = TimeOnly.Parse(model.TimeFrom);
                    _user.TimeTo = TimeOnly.Parse(model.TimeTo);
                }

                #region Update Priviligies
                if (_user.UserPriviliges != null)
                {
                    //Remove Previous Privileges
                    _dbContext.UserPriviliges.RemoveRange(_user.UserPriviliges);
                    await _dbContext.SaveChangesAsync();

                    //Insert New Privileges
                    if (model.Priviligies.Count != 0)
                    {
                        ICollection<UserPrivilige> userPrivileges = new List<UserPrivilige>();
                        foreach (var item in model.Priviligies)
                        {
                            userPrivileges.Add(new UserPrivilige
                            {
                                Code = Guid.NewGuid().ToString(),
                                WebCode = item.WebCode,
                                Permission = _Converter.BoolArrayToString(item.Permission),
                                CreationDate = DateTime.UtcNow,
                                CreatedBy = UserSession.UserID,
                                ModificationDate = DateTime.UtcNow,
                                ModifiedBy = UserSession.UserID,

                            });
                        }
                        //Clear Previous Data
                        _user.UserPriviliges.Clear();
                        _user.UserPriviliges = userPrivileges;
                    }
                }
                #endregion

                #region Update User Branches
                if (_user.UserBranches != null)
                {
                    //Remove Previous Branch List
                    _dbContext.UserBranches.RemoveRange(_user.UserBranches);
                    await _dbContext.SaveChangesAsync();

                    //Insert New Branch List
                    if (model.Branches.Count != 0)
                    {
                        ICollection<UserBranch> userBranches = new List<UserBranch>();
                        foreach (var item in model.Branches)
                        {
                            userBranches.Add(new UserBranch
                            {
                                Code = Guid.NewGuid().ToString(),
                                BranchCode = item.Code,
                                UserId = model.Id,
                                CreationDate = DateTime.UtcNow,
                                CreatedBy = UserSession.UserID,
                                ModificationDate = DateTime.UtcNow,
                                ModifiedBy = UserSession.UserID,
                            });
                        }
                        //Clear Previous Data
                        _user.UserBranches.Clear();
                        _user.UserBranches = userBranches;
                    }
                }
                #endregion

            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<User> UpdateUserWithChangeLogs(User Entity)
        {
            //Get User Details
            var _existingEntity = _dbContext.Users
                        .Include(x => x.UserPriviliges.OrderBy(x => x.WebCode))
                        .Include(x => x.UserBranches.OrderBy(x => x.BranchCode))
                        .Include(x => x.UserLocations.OrderBy(x => x.LocationId))
                        .AsSplitQuery()   // joined, these three lists multiply to 37,000+ rows for one user
                        .FirstOrDefault(x => x.Id == Entity.Id);

            if (_existingEntity == null)
                throw new Exception("User Not Found!");

            //user  ChangeLog Object
            ChangeLog userChangeLog = new ChangeLog();

            _existingEntity.FirstName = _ValueComparison.IsUpdatedValue(_existingEntity.FirstName, _existingEntity.FirstName, Entity.FirstName, Entity.FirstName, "FirstName", ref userChangeLog, "", "USER");
            _existingEntity.LastName = _ValueComparison.IsUpdatedValue(_existingEntity.LastName, _existingEntity.LastName, Entity.LastName, Entity.LastName, "LastName", ref userChangeLog, "", "USER");
            _existingEntity.Email = _ValueComparison.IsUpdatedValue(_existingEntity.Email, _existingEntity.Email, Entity.Email, Entity.Email, "Email", ref userChangeLog, "", "USER");
            _existingEntity.NormalizedEmail = Entity.Email?.ToUpper();
            _existingEntity.PhoneNumber = _ValueComparison.IsUpdatedValue(_existingEntity.PhoneNumber, _existingEntity.PhoneNumber, Entity.PhoneNumber, Entity.PhoneNumber, "PhoneNumber", ref userChangeLog, "", "USER");
            _existingEntity.UserImage = _ValueComparison.IsUpdatedValue(_existingEntity.UserImage, _existingEntity.UserImage, Entity.UserImage, Entity.UserImage, "UserImage", ref userChangeLog, "", "USER");
            //Get the Role Names from the IRole entity (AspNetRoles) so the change log shows names instead of ids
            var oldRoleName = await _dbContext.Roles
               .Where(x => x.Id == _existingEntity.IRoleId)
               .Select(x => x.Name)
               .FirstOrDefaultAsync();

            var newRoleName = await _dbContext.Roles
                .Where(x => x.Id == Entity.IRoleId)
                .Select(x => x.Name)
                .FirstOrDefaultAsync();

            _existingEntity.IRoleId = _ValueComparison.IsUpdatedValue(_existingEntity.IRoleId, oldRoleName, Entity.IRoleId, newRoleName, "Role", ref userChangeLog, "", "USER");


            _existingEntity.IP = _ValueComparison.IsUpdatedValue(_existingEntity.IP, _existingEntity.IP, Entity.IP, Entity.IP, "IP", ref userChangeLog, "", "USER");
            _existingEntity.MasterEmployeeId = _ValueComparison.IsUpdatedValue(_existingEntity.MasterEmployeeId, _existingEntity.MasterEmployeeId, Entity.MasterEmployeeId, Entity.MasterEmployeeId, "MasterEmployeeId", ref userChangeLog, "", "USER");
            _existingEntity.DefaultCashInHandCode = _ValueComparison.IsUpdatedValue(_existingEntity.DefaultCashInHandCode, _existingEntity.DefaultCashInHandCode, Entity.DefaultCashInHandCode, Entity.DefaultCashInHandCode, "DefaultCashInHandCode", ref userChangeLog, "", "USER");
            _existingEntity.EditDays = _ValueComparison.IsUpdatedValue(_existingEntity.EditDays, _existingEntity.EditDays, Entity.EditDays, Entity.EditDays, "EditDays", ref userChangeLog, "", "USER");
            _existingEntity.SessionExpireTime = _ValueComparison.IsUpdatedValue(_existingEntity.SessionExpireTime, _existingEntity.SessionExpireTime, Entity.SessionExpireTime, Entity.SessionExpireTime, "SessionExpireTime", ref userChangeLog, "", "USER");
            _existingEntity.MenuType = _ValueComparison.IsUpdatedValue(_existingEntity.MenuType, _existingEntity.MenuType, Entity.MenuType, Entity.MenuType, "MenuType", ref userChangeLog, "", "USER");
            _existingEntity.SMSAlert = _ValueComparison.IsUpdatedValue(_existingEntity.SMSAlert, _existingEntity.SMSAlert, Entity.SMSAlert, Entity.SMSAlert, "SMSAlert", ref userChangeLog, "", "USER");
            _existingEntity.AllowedSaleType = _ValueComparison.IsUpdatedValue(_existingEntity.AllowedSaleType, _existingEntity.AllowedSaleType, Entity.AllowedSaleType, Entity.AllowedSaleType, "AllowedSaleType", ref userChangeLog, "", "USER");
            _existingEntity.TicketApproval = _ValueComparison.IsUpdatedValue(_existingEntity.TicketApproval, _existingEntity.TicketApproval, Entity.TicketApproval, Entity.TicketApproval, "TicketApproval", ref userChangeLog, "", "USER");
            _existingEntity.CreateTicket = _ValueComparison.IsUpdatedValue(_existingEntity.CreateTicket, _existingEntity.CreateTicket, Entity.CreateTicket, Entity.CreateTicket, "CreateTicket", ref userChangeLog, "", "USER");

            _existingEntity.TechnicianId = _ValueComparison.IsUpdatedValue(_existingEntity.TechnicianId, _existingEntity.TechnicianId, Entity.TechnicianId, Entity.TechnicianId, "TechnicianId", ref userChangeLog, "", "USER");
            _existingEntity.MasterEmployeeId = _ValueComparison.IsUpdatedValue(_existingEntity.MasterEmployeeId, _existingEntity.MasterEmployeeId, Entity.MasterEmployeeId, Entity.MasterEmployeeId, "MasterEmployeeId", ref userChangeLog, "", "USER");
            _existingEntity.FranchiseList = _ValueComparison.IsUpdatedValue(_existingEntity.FranchiseList, _existingEntity.FranchiseList, Entity.FranchiseList, Entity.FranchiseList, "FranchiseList", ref userChangeLog, "", "USER");

            _existingEntity.TwoFactorEnabled = _ValueComparison.IsUpdatedValue(_existingEntity.TwoFactorEnabled, _existingEntity.TwoFactorEnabled, Entity.TwoFactorEnabled, Entity.TwoFactorEnabled, "TwoFactorEnabled", ref userChangeLog, "", "USER");

            _existingEntity.TimeFrom = _ValueComparison.IsUpdatedValue(_existingEntity.TimeFrom, _existingEntity.TimeFrom, Entity.TimeFrom, Entity.TimeFrom, "TimeFrom", ref userChangeLog, "", "USER");
            _existingEntity.TimeTo = _ValueComparison.IsUpdatedValue(_existingEntity.TimeTo, _existingEntity.TimeTo, Entity.TimeTo, Entity.TimeTo, "TimeTo", ref userChangeLog, "", "USER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref userChangeLog, "", "USER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = Entity.ModifiedBy;

            Entity.UserPriviliges = Entity.UserPriviliges.OrderBy(x => x.WebCode).ToList();
            Entity.UserBranches = Entity.UserBranches.OrderBy(x => x.BranchCode).ToList();
            Entity.UserLocations = (Entity.UserLocations ?? new List<UserLocation>()).OrderBy(x => x.LocationId).ToList();
            await ValidateLocationDepartments(Entity.UserLocations);

            //////                                                       //////
            ///      Check if the detail collection has been changed        ///
            //////                                                       //////
            if (!_existingEntity.UserPriviliges.SequenceEqual(Entity.UserPriviliges, new UserPrivilige_Comparer()))
            {
                //Fetch All Menus
                var _menuDictionary = await _dbContext.Menu.ToDictionaryAsync(x => x.MCode + "");

                //////                                    //////
                ///      Get all new or updated Details        ///
                //////                                    //////
                var newOrUpdatedPriviliges = Entity.UserPriviliges.Except(_existingEntity.UserPriviliges, new UserPrivilige_Comparer());


                List<UserPrivilige> _alreadyAddedPrivilige = new();
                _alreadyAddedPrivilige.AddRange(_existingEntity.UserPriviliges);


                //////                                                                        //////
                ///      Add or Update entities that were add or update from in collection       ///
                //////                                                                        //////
                foreach (var privilige in newOrUpdatedPriviliges)
                {
                    //////                                                         //////
                    ///      Checking Status of detail - Its new or updated one      ///
                    //////                                                        //////

                    var _existingDetail = _alreadyAddedPrivilige.Where(x => x.WebCode == privilige.WebCode).FirstOrDefault();

                    if (_existingDetail != null)
                    {
                        var menuName = _menuDictionary.ContainsKey(privilige.WebCode) ? _menuDictionary[privilige.WebCode].Name : "";

                        _existingDetail.Permission = _ValueComparison.IsUpdatedValue(_existingDetail.Permission, _existingDetail.Permission, privilige.Permission, privilige.Permission, "Permission", ref userChangeLog, _existingDetail.WebCode + " - " + menuName, "PRIVILEGE");
                        _existingDetail.WebCode = _ValueComparison.IsUpdatedValue(_existingDetail.WebCode, _existingDetail.WebCode, privilige.WebCode, privilige.WebCode, "WebCode", ref userChangeLog, _existingDetail.WebCode + " - " + menuName, "PRIVILEGE");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        userChangeLog.UpdatedBy = _existingEntity.ModifiedBy;

                    }
                    else
                    {
                        privilige.CreationDate = DateTime.UtcNow;
                        privilige.CreatedBy = _existingEntity.ModifiedBy;

                        privilige.ModificationDate = DateTime.UtcNow;
                        privilige.ModifiedBy = _existingEntity.ModifiedBy;
                        privilige.Status = Entity.Status;

                        privilige.Code = Guid.NewGuid().ToString();
                        privilige.UserId = _existingEntity.Id;

                        var menuName = _menuDictionary.ContainsKey(privilige.WebCode) ? _menuDictionary[privilige.WebCode].Name : "";

                        userChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Menu {privilige.WebCode} - {menuName} is Added.",
                            Type = Common.ChangeLogType.ADD,
                            EntryType = "PRIVILEGE"
                        });

                        _existingEntity.UserPriviliges.Add(privilige);
                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var privilige in _existingEntity.UserPriviliges.Except(Entity.UserPriviliges, new UserPrivilige_Comparer()).ToList())
                {
                    //Update Row Status
                    var _privilige = _existingEntity.UserPriviliges.Where(x => x.WebCode == privilige.WebCode).FirstOrDefault();

                    _privilige.Status = (int)Status.Deleted;
                    _privilige.ModificationDate = DateTime.UtcNow;
                    _privilige.ModifiedBy = _existingEntity.ModifiedBy;

                    var menuName = _menuDictionary.ContainsKey(privilige.WebCode) ? _menuDictionary[privilige.WebCode].Name : "";

                    userChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Menu {privilige.WebCode} - {menuName} is Removed.",
                        Type = Common.ChangeLogType.DELETE,
                        EntryType = "PRIVILEGE"
                    });

                    _dbContext.UserPriviliges.Update(_privilige);
                }
            }
            if (!_existingEntity.UserBranches!.SequenceEqual(Entity.UserBranches!, new UserBranches_Comparer()))
            {
                //Fetch All Branches
                var _branchDictionary = await _dbContext.Branches.ToDictionaryAsync(x => x.Code + "");

                var newOrUpdatedUserBranches = Entity.UserBranches.Except(_existingEntity.UserBranches, new UserBranches_Comparer());

                List<UserBranch> _alreadyAddedBranches = new();
                _alreadyAddedBranches.AddRange(_existingEntity.UserBranches);


                //////                                                                        //////
                ///      Add or Update entities that were add or update from in collection       ///
                //////                                                                        //////
                foreach (var userBranch in newOrUpdatedUserBranches)
                {
                    //////                                                         //////
                    ///      Checking Status of detail - Its new or updated one      ///
                    //////                                                        //////

                    var _existingDetail = _alreadyAddedBranches.Where(x => x.BranchCode == userBranch.BranchCode).FirstOrDefault();

                    if (_existingDetail != null)
                    {
                        _existingDetail.BranchCode = _ValueComparison.IsUpdatedValue(_existingDetail.BranchCode, _existingDetail.BranchCode, userBranch.BranchCode, userBranch.BranchCode, "BranchCode", ref userChangeLog, _existingDetail.BranchCode, "BRANCH");

                        _existingDetail.ModificationDate = DateTime.UtcNow;
                        _existingDetail.ModifiedBy = _existingEntity.ModifiedBy;

                        userChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                    }
                    else
                    {
                        userBranch.CreationDate = DateTime.UtcNow;
                        userBranch.CreatedBy = _existingEntity.ModifiedBy;

                        userBranch.ModificationDate = DateTime.UtcNow;
                        userBranch.ModifiedBy = _existingEntity.ModifiedBy;
                        userBranch.Status = Entity.Status;

                        //New Id will automatically assign to it.
                        userBranch.Code = Guid.NewGuid().ToString();
                        userBranch.UserId = _existingEntity.Id;

                        var branchName = _branchDictionary.ContainsKey(userBranch.BranchCode) ? _branchDictionary[userBranch.BranchCode].Name : "";

                        userChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"New Branch {userBranch.BranchCode} - {branchName} is Added.",
                            Type = Common.ChangeLogType.ADD,
                            EntryType = "BRANCH"
                        });
                        userBranch.Branch = null;
                        _existingEntity.UserBranches.Add(userBranch);
                    }
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var userBranch in _existingEntity.UserBranches.Except(Entity.UserBranches, new UserBranches_Comparer()).ToList())
                {
                    //Update Row Status
                    var _detail = _existingEntity.UserBranches.Where(x => x.BranchCode == userBranch.BranchCode).FirstOrDefault();

                    _detail.Status = (int)Status.Deleted;
                    _detail.ModificationDate = DateTime.UtcNow;
                    _detail.ModifiedBy = _existingEntity.ModifiedBy;

                    var branchName = _branchDictionary.ContainsKey(userBranch.BranchCode) ? _branchDictionary[userBranch.BranchCode].Name : "";

                    userChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Branch {userBranch.Code} - {branchName} is Removed.",
                        Type = Common.ChangeLogType.DELETE,
                        EntryType = "BRANCH"
                    });

                    _dbContext.UserBranches.Update(_detail);
                }
            }
            if (!_existingEntity.UserLocations!.SequenceEqual(Entity.UserLocations!, new UserLocations_Comparer()))
            {
                //Fetch All Locations (BasicMaintenance rows of Type LOC - their Code repeats across other Types)
                var _locationDictionary = await _dbContext.BasicMaintenances
                                                          .Where(x => x.Type == Common.BasicMaintenanceType.Location)
                                                          .ToDictionaryAsync(x => x.Id);

                var newUserLocations = Entity.UserLocations.Except(_existingEntity.UserLocations, new UserLocations_Comparer()).ToList();

                //////                                                                        //////
                ///      Add entities that were added in the collection                         ///
                //////                                                                        //////
                foreach (var userLocation in newUserLocations)
                {
                    if (userLocation.LocationId == null || !_locationDictionary.ContainsKey(userLocation.LocationId.Value))
                        throw new Exception($"Location {userLocation.LocationId} Not Found!");

                    userLocation.CreationDate = DateTime.UtcNow;
                    userLocation.CreatedBy = _existingEntity.ModifiedBy;

                    userLocation.ModificationDate = DateTime.UtcNow;
                    userLocation.ModifiedBy = _existingEntity.ModifiedBy;
                    userLocation.Status = Entity.Status;

                    //New Id will automatically assign to it.
                    userLocation.Code = Guid.NewGuid().ToString();
                    userLocation.UserId = _existingEntity.Id;

                    var location = _locationDictionary[userLocation.LocationId.Value];

                    userChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"New Location {location.Code} - {location.Name} is Added.",
                        Type = Common.ChangeLogType.ADD,
                        EntryType = "LOCATION"
                    });
                    userLocation.Location = null;
                    _existingEntity.UserLocations.Add(userLocation);
                }

                //////                                                           //////
                ///      Remove entities that were removed from the collection      ///
                //////                                                           //////
                foreach (var userLocation in _existingEntity.UserLocations.Except(Entity.UserLocations, new UserLocations_Comparer()).ToList())
                {
                    //Update Row Status
                    userLocation.Status = (int)Status.Deleted;
                    userLocation.ModificationDate = DateTime.UtcNow;
                    userLocation.ModifiedBy = _existingEntity.ModifiedBy;

                    var location = userLocation.LocationId != null && _locationDictionary.ContainsKey(userLocation.LocationId.Value)
                        ? _locationDictionary[userLocation.LocationId.Value]
                        : null;

                    userChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Location {location?.Code} - {location?.Name} is Removed.",
                        Type = Common.ChangeLogType.DELETE,
                        EntryType = "LOCATION"
                    });

                    _dbContext.UserLocations.Update(userLocation);
                }
            }

            //////                                                                   //////
            ///      Department Access changed inside a location that stays ticked     ///
            //////                                                                   //////
            foreach (var userLocation in _existingEntity.UserLocations.Where(x => x.Status != (int)Status.Deleted))
            {
                var _incoming = Entity.UserLocations.FirstOrDefault(x => x.LocationId == userLocation.LocationId);
                if (_incoming == null || userLocation.DepartmentCodes == _incoming.DepartmentCodes)
                    continue;

                var _location = await _dbContext.BasicMaintenances.AsNoTracking()
                    .Where(x => x.Id == userLocation.LocationId)
                    .Select(x => new { x.Code, x.Name })
                    .FirstOrDefaultAsync();

                userChangeLog.Details.Add(new ChangeLogDetail
                {
                    // UPDATE rows show as "VariableName  Old → New" in the change history
                    VariableName = $"Location {_location?.Code} - {_location?.Name} Departments",
                    OldValue = userLocation.DepartmentCodes ?? "None",
                    NewValue = _incoming.DepartmentCodes ?? "None",
                    Type = Common.ChangeLogType.UPDATE,
                    EntryType = "LOCATION"
                });

                userLocation.DepartmentCodes = _incoming.DepartmentCodes;
                userLocation.ModificationDate = DateTime.UtcNow;
                userLocation.ModifiedBy = _existingEntity.ModifiedBy;
            }

            // Append userChangeLog to ChangeLogs
            if (userChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                userChangeLog.UpdatedBy = _existingEntity.ModifiedBy!;
                _existingEntity.ChangeLogs.Add(userChangeLog);
                _dbContext.Users.Update(_existingEntity);
            }

            // Save changes to the database
            var result = await _dbContext.SaveChangesAsync();

            var _updatedResult = _dbContext.Users
                         .Include(x => x.UserPriviliges)
                         .Include(x => x.UserBranches)
                         .AsSplitQuery()
                         .AsNoTracking()
                         .FirstOrDefault(x => x.Id == Entity.Id);

            return _updatedResult;
        }

        public int SetPhoneNumberConfirm(string userName, bool value)
        {
            //Get User Details
            var _user = _dbContext.Users
                        .Include(x => x.UserPriviliges)
                        .FirstOrDefault(x => x.NormalizedUserName == userName.ToUpper());

            if (_user != null)
            {
                //Update User Details
                _user.PhoneNumberConfirmed = value;
            }
            return _dbContext.SaveChanges();
        }

        public int UpdateUserProfile(UserVM model)
        {
            //Get User Details
            var _user = _dbContext.Users
                        .Include(x => x.UserPriviliges)
                        .FirstOrDefault(x => x.Id == model.Id);

            if (_user != null)
            {
                //Update User Details
                _user.FirstName = model.FirstName;
                _user.LastName = model.LastName;
                _user.UserImage = model.UserImage;

                if (_user.Email != model.Email)
                {
                    _user.EmailConfirmed = false;
                    _user.Email = model.Email;
                    _user.NormalizedEmail = model.Email?.ToUpper();
                }
                if (_user.UserName != model.UserName)
                {
                    _user.UserName = model.UserName;
                    _user.NormalizedUserName = model.UserName.ToUpper();
                }
                if (_user.PhoneNumber != model.PhoneNumber)
                {
                    _user.PhoneNumberConfirmed = false;
                    _user.PhoneNumber = model.PhoneNumber;
                }
                _user.ModifiedBy = model.ModifyBy;
                _user.ModificationDate = _DateTime.Now();
            }
            return _dbContext.SaveChanges();
        }

        public async Task<List<UserBranch>> FindUserBranchesByUsername(string userId)
        {
            return await _dbContext.UserBranches
                .Where(x => x.UserId == userId)
                .Include(x => x.Branch)
                .OrderBy(x => x.Branch.Code)
                .Select(x => new UserBranch { BranchCode = x.BranchCode, Branch = new Branch { Code = x.BranchCode, Name = x.Branch.Name.Trim(), Abbreviation = x.Branch.Abbreviation.Trim(), Status = x.Branch.Status, POSId = x.Branch.POSId, ZoneCode = x.Branch.ZoneCode, NTN = x.Branch.NTN, STRN = x.Branch.STRN } })
                .AsNoTracking()
                .ToListAsync();
        }

        // Department Access (STM-1390): every ticked location needs its departments - "ALL" or some codes.
        // Cleans each list in place, then blocks the save naming every location still without a choice.
        public async Task ValidateLocationDepartments(ICollection<UserLocation>? userLocations)
        {
            if (userLocations == null || userLocations.Count == 0)
                return;

            foreach (var userLocation in userLocations)
                userLocation.DepartmentCodes = HrAccessScope.NormalizeDepartmentCodes(userLocation.DepartmentCodes);

            var _missingIds = userLocations.Where(x => x.DepartmentCodes == null).Select(x => x.LocationId).ToList();
            if (_missingIds.Count == 0)
                return;

            var _names = await _dbContext.BasicMaintenances.AsNoTracking()
                .Where(x => x.Type == Common.BasicMaintenanceType.Location && _missingIds.Contains(x.Id))
                .OrderBy(x => x.Code)
                .Select(x => x.Name)
                .ToListAsync();

            throw new Exception($"Select the departments for {string.Join(", ", _names)} in Location Access, or tick All.");
        }

        // Every HR location (BasicMaintenance Type LOC) - what a Super Admin is allowed
        public async Task<List<UserLocation>> FindUserLocationsForSA()
        {
            return await _dbContext.BasicMaintenances
            .AsNoTracking()
                .Where(x => x.Type == Common.BasicMaintenanceType.Location)
                .Select(x => new UserLocation { LocationId = x.Id, DepartmentCodes = HrAccessScope.ALL_DEPARTMENTS, Location = new ERP.Repository.Model.BasicMaintenance { Id = x.Id, Code = x.Code, Name = x.Name, Type = x.Type, Status = x.Status } })
                .OrderBy(x => x.Location.Code)
                .ToListAsync();
        }

        // The locations assigned to one user (UserLocations)
        public async Task<List<UserLocation>> FindUserLocationsByUsername(string userId)
        {
            return await _dbContext.UserLocations
                .Where(x => x.UserId == userId && x.Location != null && x.Location.Type == Common.BasicMaintenanceType.Location)
                .Include(x => x.Location)
                .OrderBy(x => x.Location.Code)
                .Select(x => new UserLocation { LocationId = x.LocationId, DepartmentCodes = x.DepartmentCodes, Location = new ERP.Repository.Model.BasicMaintenance { Id = x.Location.Id, Code = x.Location.Code, Name = x.Location.Name, Type = x.Location.Type, Status = x.Location.Status } })
                .AsNoTracking()
                .ToListAsync();
        }

        // The user's HR Employee Link (MasterEmployees.Id), null when not linked
        public async Task<int?> FindUserMasterEmployeeId(string userId)
        {
            return await _dbContext.Users
                .Where(x => x.Id == userId)
                .Select(x => x.MasterEmployeeId)
                .FirstOrDefaultAsync();
        }

        // Locations of a user found by UserCode: a Super Admin gets every location, any other user only the assigned ones
        public async Task<List<UserLocation>> FindUserLocationsByUserCode(string userCode)
        {
            var _user = await _dbContext.Users
                .Include(x => x.IRole)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserCode == userCode);

            if (_user == null)
                throw new Exception("User Not Found!");

            return _user.IRole?.Name == Common.Roles.SuperAdmin
                ? await FindUserLocationsForSA()
                : await FindUserLocationsByUsername(_user.Id);
        }
        public async Task<List<UserBranch>> FindUserBranchesForSA()
        {
            return await _dbContext.Branches
            .AsNoTracking()
                .Select(x => new UserBranch { BranchCode = x.Code, Branch = new Branch { Code = x.Code, Name = x.Name.Trim(), Abbreviation = x.Abbreviation.Trim(), Status = x.Status, POSId = x.POSId, ZoneCode = x.ZoneCode, NTN = x.NTN, STRN = x.STRN } })
                .OrderBy(x => x.Branch.Code)
                .ToListAsync();
        }

        /// <summary>
        /// Just for Random Task
        /// </summary>
        /// <returns></returns>

        public async Task<int> Random()
        {
            var _requiredItems = await _dbContext.Transactions.Where(x => x.PurchaseRate < 0 && x.HeaderId != null).ToListAsync();
            foreach (var item in _requiredItems)
            {
                var _result = await _dbContext.PriceChangeDetails
                                   .Where(x => x.ItemCode == item.ItemCode &&
                                               x.SalemanRate == item.SalemanRate &&
                                               x.CreationDate <= item.TransactionDate)

                                   .Where(x => x.PriceChangeHeader.SheetType == PriceListSheetType.COST_SHEET ||
                                               x.PriceChangeHeader.SheetType == PriceListSheetType.PRICE_SHEET ||
                                               x.PriceChangeHeader.SheetType == PriceListSheetType.LOCAL_COST_PRICE_SHEET ||
                                               x.PriceChangeHeader.SheetType == null)

                                   .Where(x => x.PriceChangeHeader.CostSheetType == CostSheetType.POLICY ||
                                               x.PriceChangeHeader.CostSheetType == null)

                                   .OrderByDescending(x => x.CreationDate)
                                   .FirstOrDefaultAsync();

                item.PurchaseRate = _result?.PurchaseRate ?? 0;
                item.SaleRate = _result?.SaleRate;
                item.FixRate = _result?.FixRate;
                item.ActualRate = _result?.ActualRate;
                item.HalafRate = _result?.HalafRate;
                item.LockRate = _result?.LockRate;
                item.RetailRate = _result?.RetailRate;
                item.EarlyPaymentDiscount = _result?.EarlyPaymentDiscount ?? 0;
                item.RebateDiscount = _result?.RebateDiscount ?? 0;
                item.SpecialDiscount = _result?.SpecialDiscount ?? 0;
                item.SlabDiscount = _result?.SlabDiscount ?? 0;
                item.SellInIncentive = _result?.SellInIncentive ?? 0;
                item.SellOutIncentive = _result?.SellOutIncentive ?? 0;
                item.QuarterDiscount = _result?.QuarterDiscount ?? 0;
                item.TourDiscount = _result?.TourDiscount ?? 0;
                item.Other1 = _result?.Other1 ?? 0;
                item.Other2 = _result?.Other2 ?? 0;
                item.Other3 = _result?.Other3 ?? 0;
                item.Other4 = _result?.Other4 ?? 0;
                item.Other5 = _result?.Other5 ?? 0;
                item.AnnualIncentive = _result?.AnnualIncentive ?? 0;
                item.HeadOfficeOverhead = _result?.HeadOfficeOverhead ?? 0;
            }
            return await _dbContext.SaveChangesAsync();
        }

        public async Task<List<OldUser>> GetOldUsers(string BranchCode)
        {
            return await _dbContext.OldUsers
                                   .WhereIf(BranchCode != Constants.ALLDATA, x => x.BranchCode == BranchCode)
                                   .ToListAsync();
        }

        public async Task<List<dynamic>> GetOldLog(DailyDocumentEditQueryVM dailyDocumentEditQuery)
        {
            return await _dbContext.OldLogs
                                    .Join(
                                    _dbContext.OldUsers,
                                    oldLogs => new { bc = oldLogs.BranchCode, rc = oldLogs.UserCode },
                                    oldUsers => new { bc = oldUsers.BranchCode, rc = oldUsers.Code },
                                    (oldLogs, oldUsers) => new { oldLogs, oldUsers }
                                     )
                                   .Where(x => x.oldLogs.TransactionDate.Date >= dailyDocumentEditQuery.From.Value.Date && x.oldLogs.TransactionDate.Date <= dailyDocumentEditQuery.To.Value.Date && x.oldLogs.BranchCode == dailyDocumentEditQuery.BranchCode && x.oldLogs.Description.StartsWith("EDIT") && !string.IsNullOrEmpty(x.oldLogs.Type))
                                   .Where(x => x.oldLogs.Type != "ORD" && x.oldLogs.Type != "ARC")
                                   .WhereIf(dailyDocumentEditQuery.Type.ToUpper() != Constants.ALLDATA, x => dailyDocumentEditQuery.Type.Contains(x.oldLogs.Type))
                                   .WhereIf(dailyDocumentEditQuery.UserCode.ToUpper() != Constants.ALLDATA, x => x.oldLogs.UserCode == dailyDocumentEditQuery.UserCode)
                                   .Select(x => new
                                   {
                                       x.oldLogs.TransactionDate,
                                       x.oldLogs.TransactionNumber,
                                       x.oldLogs.Type,
                                       x.oldLogs.AccountCode,
                                       x.oldUsers.UserName,
                                       x.oldLogs.Description,
                                       x.oldLogs.TransactionAmount,
                                       x.oldLogs.OldAmount,
                                   })
                                   .ToDynamicListAsync();
        }

        public async Task<User?> GetDetails(GetDetailsParameters queryParameters)
        {
            string userCode = "";
            string maxUserCode = "";

            User? _user = null;

            IQueryable<User> _query =
                _dbContext.Users
                .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA,
                    x => x.UserBranches != null && x.UserBranches.Any(ub => ub.BranchCode == queryParameters.BranchCode))
                .Where(x => x.UserCode != null)
                .Include(x => x.IRole)
                .Include(x => x.UserBranches)
                .Include(x => x.UserLocations)
                    .ThenInclude(x => x.Location)
                .Include(x => x.UserPriviliges)
                .Include(x => x.Technician)
                // One query per list: joined together, privileges × branches × locations repeat the
                // user's whole row (ChangeLogs included) — 37,000+ rows and over 1 GB for one user.
                .AsSplitQuery()
                .AsNoTracking();

            // =============================================
            // Get Max Transaction Number
            // =============================================

            maxUserCode = await _query
               .Select(x => x.UserCode!)
               .MaxAsync();

            // =============================================
            // If No Transaction Number
            // =============================================

            if (string.IsNullOrEmpty(queryParameters.TransactionNumber))
            {
                userCode = maxUserCode;

                _user = await _query.FirstOrDefaultAsync(x => x.UserCode == userCode);

                return _user;
            }

            userCode = queryParameters.TransactionNumber;

            var transactionNumberInInteger = int.Parse(userCode);

            // =============================================
            // Lower Bound Check
            // =============================================

            if (userCode == Constants.DEFAULT_TRANSACTION_NUMBER && queryParameters.UpOrDown < 0)
            {
                return new User
                {
                    UserCode = userCode
                };
            }

            // =============================================
            // Upper Bound Check
            // =============================================

            if (userCode == maxUserCode && queryParameters.UpOrDown > 0)
            {
                return new User
                {
                    UserCode = userCode
                };
            }

            // =============================================
            // Greater Than Max
            // =============================================

            if (transactionNumberInInteger > int.Parse(maxUserCode ?? "0"))
            {
                _user = await _query.FirstOrDefaultAsync(x => x.UserCode == maxUserCode);

                return _user;
            }

            // =============================================
            // Less Than Default
            // =============================================

            if (transactionNumberInInteger < int.Parse(Constants.DEFAULT_TRANSACTION_NUMBER))
            {
                _user = await _query.FirstOrDefaultAsync(x => x.UserCode == Constants.DEFAULT_TRANSACTION_NUMBER);

                return _user;
            }

            // =============================================
            // NEXT RECORD
            // =============================================

            if (queryParameters.UpOrDown > 0)
            {
                userCode = await _query

                    .Where(x =>
                        x.UserCode.CompareTo(userCode) > 0)
                    .MinAsync(x => x.UserCode!);
            }

            // =============================================
            // PREVIOUS RECORD
            // =============================================

            else if (queryParameters.UpOrDown < 0)
            {
                userCode = await _query

                    .Where(x => x.UserCode.CompareTo(userCode) < 0)
                    .MaxAsync(x => x.UserCode!);
            }

            // =============================================
            // Final Fetch
            // =============================================

            _user = await _query
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserCode == userCode);

            return _user;
        }
        public async Task<bool> BulkUpdateBranchUsersWithChangeLogs(BulkUserParameter model)
        {
            var branchCode = model.BranchCode;
            var userNames = model.UserNames;
            var modifiedBy = model.ModifiedBy;

            var branch = await _dbContext.Branches.AsNoTracking().FirstOrDefaultAsync(x => x.Code == branchCode);
            string branchName = branch?.Name ?? "";

            var existingUserBranches = await _dbContext.UserBranches
                .Where(x => x.BranchCode == branchCode && x.Status != (int)Status.Deleted)
                .AsNoTracking()
                .ToListAsync();

            var existingUserIds = existingUserBranches.Select(x => x.UserId).ToList();

            var targetUserIds = await _dbContext.Users
                .Where(x => userNames.Contains(x.UserName) || userNames.Contains(x.Id))
                .Select(x => x.Id)
                .AsNoTracking()
                .ToListAsync();

            var userIdsToAdd = targetUserIds.Except(existingUserIds).ToList();
            var userIdsToRemove = existingUserIds.Except(targetUserIds).ToList();

            if (!userIdsToAdd.Any() && !userIdsToRemove.Any())
                return true;

            var usersToUpdateIds = userIdsToAdd.Concat(userIdsToRemove).Distinct().ToList();
            var usersToUpdate = await _dbContext.Users
                .Include(x => x.UserBranches.Where(ub => ub.BranchCode == branchCode))
                .Where(x => usersToUpdateIds.Contains(x.Id))
                .ToListAsync();

            foreach (var user in usersToUpdate)
            {
                ChangeLog userChangeLog = new ChangeLog();
                userChangeLog.UpdatedBy = modifiedBy;

                if (userIdsToAdd.Contains(user.Id))
                {
                    var existingBranch = user.UserBranches?.FirstOrDefault(x => x.BranchCode == branchCode);
                    if (existingBranch != null)
                    {
                        existingBranch.Status = (int)Status.Active;
                        existingBranch.ModificationDate = DateTime.UtcNow;
                        existingBranch.ModifiedBy = modifiedBy;
                        _dbContext.UserBranches.Update(existingBranch);
                    }
                    else
                    {
                        var newBranch = new UserBranch
                        {
                            Code = Guid.NewGuid().ToString(),
                            UserId = user.Id,
                            BranchCode = branchCode,
                            CreationDate = DateTime.UtcNow,
                            CreatedBy = modifiedBy,
                            ModificationDate = DateTime.UtcNow,
                            ModifiedBy = modifiedBy,
                            Status = 1
                        };
                        _dbContext.UserBranches.Add(newBranch);
                    }

                    userChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"New Branch {branchCode} - {branchName} is Added.",
                        Type = Common.ChangeLogType.ADD,
                        EntryType = "BRANCH"
                    });
                }
                else if (userIdsToRemove.Contains(user.Id))
                {
                    var existingBranch = user.UserBranches?.FirstOrDefault(x => x.BranchCode == branchCode);
                    if (existingBranch != null)
                    {
                        existingBranch.Status = (int)Status.Deleted;
                        existingBranch.ModificationDate = DateTime.UtcNow;
                        existingBranch.ModifiedBy = modifiedBy;

                        _dbContext.UserBranches.Update(existingBranch);

                        userChangeLog.Details.Add(new ChangeLogDetail
                        {
                            Info = $"Branch {branchCode} - {branchName} is Removed.",
                            Type = Common.ChangeLogType.DELETE,
                            EntryType = "BRANCH"
                        });
                    }
                }

                if (userChangeLog.Details.Count > 0)
                {
                    if (user.ChangeLogs == null)
                        user.ChangeLogs = new List<ChangeLog>();

                    user.ChangeLogs.Add(userChangeLog);
                    _dbContext.Users.Update(user);
                }
            }

            return await _dbContext.SaveChangesAsync() > 0;
        }


        /// <summary>
        /// Bulk sets User.MasterEmployeeId (the HR Employee Link) for many users in one save,
        /// so the links don't have to be set one user at a time from the user form.
        /// Only entries whose value actually differs produce a write + ChangeLog row.
        /// The same employee MAY be linked to more than one login (no uniqueness rule).
        /// </summary>
        public async Task<bool> BulkUpdateUserEmployeeLinkWithChangeLogs(UserEmployeeLinkParameter model)
        {
            var modifiedBy = model.ModifiedBy;

            if (model.Object == null || model.Object.Count == 0)
                return false;

            //Desired link + machine access per User (last entry wins on duplicate usernames)
            var desiredRows = model.Object
                .Where(x => !string.IsNullOrWhiteSpace(x.UserName))
                .GroupBy(x => x.UserName!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.Last(), StringComparer.OrdinalIgnoreCase);
            var desiredLinks = desiredRows.ToDictionary(x => x.Key, x => x.Value.MasterEmployeeId, StringComparer.OrdinalIgnoreCase);

            var userNames = desiredLinks.Keys.ToList();

            var users = await _dbContext.Users
                .Where(x => userNames.Contains(x.UserName))
                .ToListAsync();

            if (users.Count == 0)
                return false;

            //Labels for the ChangeLog ("1611 - ZAHHAD ALI"), covering both the old and the new
            //link of every affected user. MasterEmployeeId stores MasterEmployees.Id, never EmpNo.
            var employeeIds = desiredLinks.Values.Where(x => x.HasValue).Select(x => x!.Value)
                .Concat(users.Where(x => x.MasterEmployeeId.HasValue).Select(x => x.MasterEmployeeId!.Value))
                .Distinct()
                .ToList();

            var employees = await _dbContext.MasterEmployees
                .Where(x => employeeIds.Contains(x.Id))
                .Select(x => new { x.Id, x.EmpNo, x.FullName })
                .AsNoTracking()
                .ToListAsync();

            var employeeLabels = employees.ToDictionary(x => x.Id, x => $"{x.EmpNo} - {x.FullName}");

            //Reject unknown employees up front rather than letting the FK blow up mid-save.
            var unknownId = desiredLinks.Values
                .Where(x => x.HasValue && !employeeLabels.ContainsKey(x!.Value))
                .Select(x => x!.Value)
                .FirstOrDefault();

            if (unknownId != 0)
                throw new Exception($"Employee {unknownId} Not Found!");

            foreach (var user in users)
            {
                if (!desiredRows.TryGetValue(user.UserName ?? "", out var desired))
                    continue;

                var newEmployeeId = desired.MasterEmployeeId;
                if (user.MasterEmployeeId == newEmployeeId)
                    continue;

                ChangeLog userChangeLog = new ChangeLog();
                userChangeLog.UpdatedBy = modifiedBy;

                string Label(int? id) =>
                    id.HasValue && employeeLabels.TryGetValue(id.Value, out var label) ? label : "";

                userChangeLog.Details.Add(new ChangeLogDetail
                {
                    VariableName = "MasterEmployeeId",
                    OldValue = Label(user.MasterEmployeeId),
                    NewValue = Label(newEmployeeId),
                    Type = Common.ChangeLogType.UPDATE,
                    EntryType = "USER"
                });

                user.MasterEmployeeId = newEmployeeId;
                user.ModificationDate = DateTime.UtcNow;
                user.ModifiedBy = modifiedBy;

                user.ChangeLogs ??= new List<ChangeLog>();
                user.ChangeLogs.Add(userChangeLog);
                _dbContext.Users.Update(user);
            }

            return await _dbContext.SaveChangesAsync() > 0;
        }

        public async Task<bool> BulkUpdateUserPriviligesWithChangeLogs(UserPriviligesParameter model)
        {
            var webCode = model.WebCode;
            var modifiedBy = model.ModifiedBy;

            if (string.IsNullOrWhiteSpace(webCode) || model.Object == null || model.Object.Count == 0)
                return false;

            //Get Menu Name for the ChangeLog message
            var menu = await _dbContext.Menu.AsNoTracking().FirstOrDefaultAsync(x => x.MCode == webCode);
            string menuName = menu?.Name ?? "";

            //Desired Permission per User (last entry wins on duplicate usernames)
            var desiredPermissions = model.Object
                .Where(x => !string.IsNullOrWhiteSpace(x.UserName))
                .GroupBy(x => x.UserName!, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => _Converter.BoolArrayToString(g.Last().UserPriviliges), StringComparer.OrdinalIgnoreCase);

            var userNames = desiredPermissions.Keys.ToList();

            //Get Users along with their existing Privilige (if any) for this Menu
            var users = await _dbContext.Users
                .Include(x => x.UserPriviliges.Where(p => p.WebCode == webCode))
                .Where(x => userNames.Contains(x.UserName) ||
                            x.UserPriviliges.Any(p => p.WebCode == webCode && p.Status != (int)Status.Deleted))
                .ToListAsync();

            foreach (var user in users)
            {
                var existingPrivilige = user.UserPriviliges?.FirstOrDefault(x => x.WebCode == webCode);

                ChangeLog userChangeLog = new ChangeLog();
                userChangeLog.UpdatedBy = modifiedBy;

                if (desiredPermissions.TryGetValue(user.UserName ?? "", out var newPermission))
                {
                    var newPermissions = _Converter.ConvertStringToBoolArray(newPermission);
                    if (existingPrivilige == null)
                    {
                        //Add New Privilege
                        user.UserPriviliges ??= new List<UserPrivilige>();
                        user.UserPriviliges.Add(new UserPrivilige
                        {
                            Code = Guid.NewGuid().ToString(),
                            WebCode = webCode,
                            UserId = user.Id,
                            Permission = newPermission,
                            Status = (int)Status.Active,
                            CreationDate = DateTime.UtcNow,
                            CreatedBy = modifiedBy,
                            ModificationDate = DateTime.UtcNow,
                            ModifiedBy = modifiedBy
                        });

                        AddPriviligeChangeLogs(userChangeLog, new bool[6], newPermissions, $"{webCode} - {menuName}");
                    }
                    else
                    {
                        //Update Existing Privilege (re-activates it if it was previously removed)
                        var oldPermissions = !string.IsNullOrWhiteSpace(existingPrivilige.Permission)
                            ? _Converter.ConvertStringToBoolArray(existingPrivilige.Permission)
                            : new bool[6];

                        AddPriviligeChangeLogs(userChangeLog, oldPermissions, newPermissions, $"{webCode} - {menuName}");

                        existingPrivilige.Permission = newPermission;
                        existingPrivilige.Status = (int)Status.Active;
                        existingPrivilige.ModificationDate = DateTime.UtcNow;
                        existingPrivilige.ModifiedBy = modifiedBy;
                    }
                }
                else if (existingPrivilige != null)
                {
                    //Remove Privilege - User is no longer in the request for this Menu
                    existingPrivilige.Status = (int)Status.Deleted;
                    existingPrivilige.ModificationDate = DateTime.UtcNow;
                    existingPrivilige.ModifiedBy = modifiedBy;

                    userChangeLog.Details.Add(new ChangeLogDetail
                    {
                        Info = $"Privilege for {webCode} - {menuName} is Removed.",
                        Type = Common.ChangeLogType.DELETE,
                        EntryType = "PRIVILEGE"
                    });
                }

                if (userChangeLog.Details.Count > 0)
                {
                    user.ChangeLogs ??= new List<ChangeLog>();
                    user.ChangeLogs.Add(userChangeLog);
                    _dbContext.Users.Update(user);
                }
            }

            return await _dbContext.SaveChangesAsync() > 0;
        }

        // Index 0 (Show) and Index 5 (Disable/Hide flag) together determine Visibility:
        // 0=true => SHOW (index 5 irrelevant), 0=false & 5=true => DISABLE, 0=false & 5=false => HIDE
        private static void AddPriviligeChangeLogs(ChangeLog changeLog, bool[] oldPermissions, bool[] newPermissions, string reference)
        {
            string GetVisibility(bool[] permissions) =>
                permissions[0] ? "SHOW" : (permissions[5] ? "DISABLE" : "HIDE");

            string GetAllowed(bool value) => value ? "Allowed" : "Not Allowed";

            var oldVisibility = GetVisibility(oldPermissions);
            var newVisibility = GetVisibility(newPermissions);

            if (oldVisibility != newVisibility)
            {
                changeLog.Details.Add(new ChangeLogDetail
                {
                    VariableName = "Visibility",
                    OldValue = oldVisibility,
                    NewValue = newVisibility,
                    Type = Common.ChangeLogType.UPDATE,
                    Reference = reference,
                    EntryType = "PRIVILEGE"
                });
            }

            var fields = new (int Index, string Name)[]
            {
                (1, "EDIT"),
                (2, "INSERT"),
                (3, "PRINT"),
                (4, "EXCEL")
            };

            foreach (var (index, name) in fields)
            {
                if (oldPermissions[index] != newPermissions[index])
                {
                    changeLog.Details.Add(new ChangeLogDetail
                    {
                        VariableName = name,
                        OldValue = GetAllowed(oldPermissions[index]),
                        NewValue = GetAllowed(newPermissions[index]),
                        Type = Common.ChangeLogType.UPDATE,
                        Reference = reference,
                        EntryType = "PRIVILEGE"
                    });
                }
            }
        }
    }
}
