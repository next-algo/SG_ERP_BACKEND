namespace ERP.Repository
{
    //public class DataMigrationRepo : IDataMigrationRepo
    //{
    //    private DbContext _dbContext;
    //    private DbContextOld _dbContextOld;
    //    private DbContext2 _dbContext2;
    //    private readonly IBackgroundJobClient _backgroundJobClient;

    //    public DataMigrationRepo(DbContext dbContext, DbContextOld dbContextOld, IBackgroundJobClient backgroundJobClient, DbContext2 dbContext2)
    //    {
    //        _dbContext = dbContext;
    //        _dbContextOld = dbContextOld;
    //        _backgroundJobClient = backgroundJobClient;
    //        _dbContext2 = dbContext2;
    //    }

    //    #region Utility Methods
    //    public async Task<bool> DetailTableStabilityCheck()
    //    {
    //        double _totalDataCount = await _dbContextOld.Detail.CountAsync();

    //        for (int i = 0; i < 5; i++)
    //        {
    //            var _temp = await _dbContextOld.Detail.CountAsync();
    //            if (_temp != _totalDataCount)
    //                return false;
    //        }
    //        return true;
    //    }
    //    public async Task<bool> HeaderTableStabilityCheck()
    //    {
    //        double _totalDataCount = await _dbContextOld.Header.CountAsync();

    //        for (int i = 0; i < 5; i++)
    //        {
    //            var _temp = await _dbContextOld.Header.CountAsync();
    //            if (_temp != _totalDataCount)
    //                return false;
    //        }
    //        return true;
    //    }
    //    public static bool IsJobRunning(string jobName)
    //    {
    //        return JobStorage.Current.GetMonitoringApi()
    //            .ProcessingJobs(0, int.MaxValue)
    //            .Where(x => x.Value.Job.Method.Name == jobName)
    //            .Count() > 1 ?
    //            true : false;
    //    }
    //    #endregion

    //    /// <summary>
    //    /// Migrate User Data From Live To Testing
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> MigrateUserDataFromLiveToTesting()
    //    {
    //        var usersInTestingDatabase = await _dbContext2.Users.OrderBy(x => x.UserCode).ToDictionaryAsync(x => x.Id);
    //        var usersInLiveDatabase = await _dbContext.Users.OrderBy(x => x.UserCode).ToDictionaryAsync(x => x.Id);

    //        //Update User Status
    //        foreach (var user in usersInLiveDatabase.Values)
    //        {
    //            if (usersInTestingDatabase.ContainsKey(user.Id))
    //            {
    //                usersInTestingDatabase[user.Id].EmailConfirmed = user.EmailConfirmed;
    //            }
    //        }

    //        //Users Data
    //        foreach (var user in usersInLiveDatabase.Values)
    //        {
    //            if (!usersInTestingDatabase.ContainsKey(user.Id))
    //            {
    //                await _dbContext2.Users.AddAsync(user);
    //            }
    //        }

    //        var userRolesInTestingDatabase = await _dbContext2.UserRoles.ToDictionaryAsync(x => x.UserId);
    //        var userRolesInLiveDatabase = await _dbContext.UserRoles.ToDictionaryAsync(x => x.UserId);

    //        var userBranchesInLiveDatabase = await _dbContext.UserBranches.ToListAsync();

    //        //Users Data
    //        foreach (var userRole in userRolesInLiveDatabase.Values)
    //        {
    //            if (!userRolesInTestingDatabase.ContainsKey(userRole.UserId))
    //            {
    //                await _dbContext2.UserRoles.AddAsync(userRole);

    //                var _specificUserBranches = userBranchesInLiveDatabase.Where(x => x.UserId == userRole.UserId);

    //                if (_specificUserBranches.Count() > 0)
    //                    await _dbContext2.UserBranches.AddRangeAsync(_specificUserBranches);
    //            }
    //        }

    //        var _result = await _dbContext2.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Migrate User Data From Live To Testing
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> MigrateMenuDataFromLiveToTesting()
    //    {
    //        var menuInTestingDatabase = await _dbContext2.Menu.ToDictionaryAsync(x => x.MCode);
    //        var menuInLiveDatabase = await _dbContext.Menu.ToDictionaryAsync(x => x.MCode);

    //        //Users Data
    //        _dbContext2.Menu.RemoveRange(_dbContext2.Menu);
    //        var _result = await _dbContext2.SaveChangesAsync();

    //        await _dbContext2.Menu.AddRangeAsync(_dbContext.Menu);
    //        _result = await _dbContext2.SaveChangesAsync();

    //        return _result;
    //    }

    //    /// <summary>
    //    /// Migrate Updated Branch Data From Live To Testing
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> MigrateUpdatedBranchDataFromLiveToTesting()
    //    {
    //        var branchInTestingDatabase = await _dbContext2.Branches.ToDictionaryAsync(x => x.Code);
    //        var branchInLiveDatabase = await _dbContext.Branches.ToDictionaryAsync(x => x.Code);

    //        foreach (var branch in branchInLiveDatabase.Values)
    //        {
    //            branchInTestingDatabase[branch.Code].POSId = branchInLiveDatabase[branch.Code].POSId;
    //            branchInTestingDatabase[branch.Code].GroupCode = branchInLiveDatabase[branch.Code].GroupCode;
    //        }

    //        var _result = await _dbContext2.SaveChangesAsync();

    //        return _result;
    //    }


    //    /// <summary>
    //    /// Update Old User Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateOldUserTable()
    //    {
    //        if (IsJobRunning("UpdateOldUserTable")) return 0;

    //        int count = await _dbContext.OldUsers.CountAsync();
    //        int countold = await _dbContextOld.User.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.OldUsers.RemoveRange(_dbContext.OldUsers);

    //            var _data = _dbContextOld.User;

    //            List<OldUser> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new OldUser
    //                {
    //                    Code = item.Code.Trim(),
    //                    UserName = item.UserName.Trim(),
    //                    BranchCode = item.LocationCode.PadLeft(item.LocationCode.Length + 1, '0'),
    //                });
    //            }
    //            await _dbContext.OldUsers.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Old Log Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateOldLogTable()
    //    {
    //        if (IsJobRunning("UpdateOldUserTable")) return 0;

    //        int count = await _dbContext.OldLogs.CountAsync();
    //        int countold = await _dbContextOld.Log.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            string tableName = "OldLogs";
    //            string sqlQuery = $"TRUNCATE TABLE \"{tableName}\";";
    //            //Execute Query
    //            await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery);

    //            var _data = await _dbContextOld.Log.Where(x => x.ttrndsc.StartsWith("EDIT")).ToListAsync();

    //            List<OldLog> list = new();
    //            foreach (var item in _data)
    //            {
    //                DateTime dateTime = (DateTime)item?.ttrndat;

    //                if (!string.IsNullOrWhiteSpace(item.ttrntim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.ttrntim);
    //                    dateTime = dateTime.Add(time);
    //                }

    //                if (dateTime != DateTime.MinValue)
    //                {
    //                    list.Add(new OldLog
    //                    {
    //                        TransactionDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                        TransactionNumber = string.IsNullOrWhiteSpace(item?.ttrnnum) ? null : item.ttrnnum?.Trim(),
    //                        Type = string.IsNullOrWhiteSpace(item?.ttrntyp) ? null : item.ttrntyp?.Trim(),
    //                        AccountCode = string.IsNullOrWhiteSpace(item?.tacccod) ? null : item.tacccod?.Trim(),
    //                        Description = string.IsNullOrWhiteSpace(item?.ttrndsc) ? null : item.ttrndsc?.Trim(),
    //                        TransactionAmount = item.ttrnamt,
    //                        ItemCode = string.IsNullOrWhiteSpace(item?.titmcod) ? null : item.titmcod?.Trim(),
    //                        EmployeeCode = string.IsNullOrWhiteSpace(item?.tempcod) ? null : item.tempcod?.Trim(),
    //                        UserCode = string.IsNullOrWhiteSpace(item?.tusrcod) ? null : item.tusrcod?.Trim(),
    //                        OldAmount = item.toldamt,
    //                        BranchCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                    });
    //                }
    //            }

    //            await _dbContext.BulkInsertAsync(list);
    //        }

    //        return 1;
    //    }

    //    /// <summary>
    //    /// Update Designation Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateDesignationTable()
    //    {
    //        if (IsJobRunning("UpdateDesignationTable")) return 0;

    //        int count = await _dbContext.Designations.CountAsync();
    //        int countold = await _dbContextOld.Designation.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Employees.RemoveRange(_dbContext.Employees);
    //            _dbContext.Designations.RemoveRange(_dbContext.Designations);

    //            var _data = _dbContextOld.Designation;

    //            List<Model.Domain.Designation> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Model.Domain.Designation
    //                {
    //                    Code = item.tdsgcod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Description = item.tdsgdsc.Trim(),
    //                    Status = item.tdsgsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //            await _dbContext.Designations.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Black List Numbers
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateBlackListNumber()
    //    {
    //        if (IsJobRunning("UpdateBlackListNumber")) return 0;

    //        int count = await _dbContext.BlackListNumbers.CountAsync();
    //        int countold = await _dbContextOld.Mobile2.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.BlackListNumbers.RemoveRange(_dbContext.BlackListNumbers);

    //            var _data = _dbContextOld.Mobile2;

    //            List<Model.Domain.BlackListNumber> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Model.Domain.BlackListNumber
    //                {
    //                    MobileNumber = item.tmobnum.Trim(),
    //                    Name = item.tcstnam.Trim(),
    //                    Address = string.IsNullOrWhiteSpace(item?.tadd001.Trim()) ? null : item.tadd001.Trim() + " " + item.tadd002.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Status = (int)Common.Status.Active,
    //                });
    //            }
    //            await _dbContext.BlackListNumbers.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Department Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateDepartmentTable()
    //    {
    //        if (IsJobRunning("UpdateDepartmentTable")) return 0;

    //        int count = await _dbContext.Departments.CountAsync();
    //        int countold = await _dbContextOld.Department.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Employees.RemoveRange(_dbContext.Employees);
    //            _dbContext.Departments.RemoveRange(_dbContext.Departments);

    //            var _data = _dbContextOld.Department;

    //            List<Model.Domain.Department> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Model.Domain.Department
    //                {
    //                    Code = item.tdepcod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Description = item.tdepdsc.Trim(),
    //                    Status = item.tdepsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //            await _dbContext.Departments.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Group Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateGroupTable()
    //    {
    //        if (IsJobRunning("UpdateGroupTable")) return 0;

    //        int count = await _dbContext.Groups.CountAsync();
    //        int countold = await _dbContextOld.Grp.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Groups.RemoveRange(_dbContext.Groups);

    //            var _data = _dbContextOld.Grp;

    //            List<Group> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Group
    //                {
    //                    Code = item.tgrpcod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Name = item.tgrpdsc.Trim(),
    //                    Status = item.tgrpsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //            await _dbContext.Groups.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Area Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateAreaTable()
    //    {
    //        if (IsJobRunning("UpdateAreaTable")) return 0;

    //        int count = await _dbContext.Areas.CountAsync();
    //        int countold = await _dbContextOld.Area.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Areas.RemoveRange(_dbContext.Areas);

    //            var _data = _dbContextOld.Area;

    //            List<Model.Domain.Area> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Model.Domain.Area
    //                {
    //                    Code = item.tarecod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Name = item.taredsc.Trim(),
    //                    Status = item.tarests == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //            await _dbContext.Areas.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Verification Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateVerificationTable()
    //    {
    //        if (IsJobRunning("UpdateVerificationTable")) return 0;

    //        int count = await _dbContext.Verifications.CountAsync();
    //        int countold = await _dbContextOld.Verification.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Verifications.RemoveRange(_dbContext.Verifications);

    //            var _data = _dbContextOld.Verification;

    //            List<Model.Domain.Verification> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Model.Domain.Verification
    //                {
    //                    Code = item.tvrfcod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Name = item.tvrfdsc.Trim(),
    //                    Status = item.tvrfsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //            await _dbContext.Verifications.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Collector Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateCollectorTable()
    //    {
    //        if (IsJobRunning("UpdateCollectorTable")) return 0;

    //        int count = await _dbContext.Collectors.CountAsync();
    //        int countold = await _dbContextOld.Collector.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Collectors.RemoveRange(_dbContext.Collectors);

    //            var _data = _dbContextOld.Collector;

    //            List<Model.Domain.Collector> list = new();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Model.Domain.Collector
    //                {
    //                    Code = item.tcolcod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Name = item.tcolnam.Trim(),
    //                    Status = item.tcolsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //            await _dbContext.Collectors.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Mobile Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateMobileTable()
    //    {
    //        if (IsJobRunning("UpdateMobileTable")) return 0;

    //        var _data = (await _dbContextOld.Mobile
    //                    .Where(x => !string.IsNullOrEmpty(x.tmobnum) && !string.IsNullOrEmpty(x.tloccod))
    //                    .ToListAsync())
    //                    .GroupBy(x => new { x.tmobnum, x.tloccod })
    //                    .Select(g => g.OrderBy(x => x.tmobnum).Last())
    //                    .ToList();

    //        //Remove Existing Data
    //        string tableName = "CustomerMobileDirectories";
    //        string sqlQuery = $"TRUNCATE TABLE \"{tableName}\";";
    //        await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery);

    //        //Again optimize the table

    //        List<CustomerMobileDirectory> mobileNumbers = new List<CustomerMobileDirectory>();

    //        foreach (var item in _data)
    //        {
    //            var _locationCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0');

    //            mobileNumbers.Add(new CustomerMobileDirectory
    //            {
    //                BranchCode = _locationCode,
    //                MobileNumber = string.IsNullOrWhiteSpace(item?.tmobnum.Replace("\0", "").Trim()) ? null : item.tmobnum.Replace("\0", "").Trim(),
    //                CustomerName = string.IsNullOrWhiteSpace(item?.tcstnam.Replace("\0", "").Trim()) ? null : item.tcstnam.Replace("\0", "").Trim(),
    //                Address = string.IsNullOrWhiteSpace(item?.tadd001.Replace("\0", "").Trim()) ? null : item.tadd001.Replace("\0", "").Trim() + " " + item.tadd002.Replace("\0", "").Trim(),
    //                Date = DateOnly.FromDateTime((DateTime)item.tcstdat),
    //                EmployeeCode = string.IsNullOrWhiteSpace(item?.tempcod.Replace("\0", "").Trim()) ? null : item.tempcod.Replace("\0", "").Trim(),
    //                CNIC = string.IsNullOrWhiteSpace(item?.tnicnum.Replace("\0", "").Trim()) ? null : item.tnicnum.Replace("\0", "").Trim(),
    //                NTN = string.IsNullOrWhiteSpace(item?.tntnnum.Replace("\0", "").Trim()) ? null : item.tntnnum.Replace("\0", "").Trim(),
    //                STN = string.IsNullOrWhiteSpace(item?.tstnnum.Replace("\0", "").Trim()) ? null : item.tstnnum.Replace("\0", "").Trim(),
    //                CreationDate = DateTime.UtcNow,
    //                Status = (int)Common.Status.Active,
    //            });
    //        }

    //        var _result = 0;

    //        if (mobileNumbers.Count > 0)
    //        {
    //            var _tempData = mobileNumbers
    //                                        .Where(x => !string.IsNullOrEmpty(x.MobileNumber) && !string.IsNullOrEmpty(x.BranchCode))
    //                                        .GroupBy(x => new { x.MobileNumber, x.BranchCode })
    //                                        .Select(g => g.OrderBy(x => x.MobileNumber).Last())
    //                                        .ToList();

    //            var _dataDictionary = _tempData.ToDictionary(x => x.MobileNumber + x.BranchCode);

    //            await _dbContext.BulkInsertAsync(_dataDictionary.Values);
    //        }

    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Control Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateControlTable()
    //    {
    //        if (IsJobRunning("UpdateControlTable")) return 0;

    //        //int count = await _dbContext.Controls.CountAsync();
    //        //int countold = await _dbContextOld.Control.CountAsync();

    //        //if (count != countold && countold != 0)
    //        //{
    //        //    ////Remove Existing Data
    //        //    //_dbContext.Controls.RemoveRange(_dbContext.Controls);

    //        //    //var _data = _dbContextOld.Control;

    //        //    //List<Model.Domain.Control> list = new();
    //        //    //foreach (var item in _data)
    //        //    //{
    //        //    //    list.Add(new Model.Domain.Control
    //        //    //    {
    //        //    //        Code = item.tctlcod.Trim(),
    //        //    //        CreationDate = DateTime.UtcNow,
    //        //    //        Name = item.tctldsc.Trim(),
    //        //    //        Status = item.tctlsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //        //    //    });
    //        //    //}
    //        //    //await _dbContext.Controls.AddRangeAsync(list);

    //        //}

    //        var _data = (await _dbContextOld.Control
    //                    .Where(x => !string.IsNullOrEmpty(x.tctlcod))
    //                    .ToListAsync())
    //                    .GroupBy(x => new { x.tctlcod })
    //                    .Select(g => g.OrderBy(x => x.tctlcod).Last())
    //                    .ToList();

    //        var _alreadyAdded = await _dbContext.Controls.ToDictionaryAsync(x => x.Code);

    //        foreach (var item in _data)
    //        {
    //            if (_alreadyAdded.ContainsKey(item.tctlcod.Trim()))
    //            {
    //                _alreadyAdded[item.tctlcod.Trim()].Status = item.tctlsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive;
    //                _alreadyAdded[item.tctlcod.Trim()].ModificationDate = DateTime.UtcNow;
    //                _alreadyAdded[item.tctlcod.Trim()].Code = item.tctlcod.Trim();
    //                _alreadyAdded[item.tctlcod.Trim()].Name = item.tctldsc.Trim();
    //                _dbContext.Controls.Update(_alreadyAdded[item.tctlcod.Trim()]);
    //            }
    //            else
    //            {
    //                await _dbContext.Controls.AddAsync(new Model.Domain.Control
    //                {
    //                    Code = item.tctlcod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Name = item.tctldsc.Trim(),
    //                    Status = item.tctlsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Category Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateCategoryTable()
    //    {
    //        if (IsJobRunning("UpdateCategoryTable")) return 0;

    //        //int count = await _dbContext.Categories.CountAsync();
    //        //int countold = await _dbContextOld.Categary.CountAsync();

    //        //if (count != countold && countold != 0)
    //        //{

    //        //}

    //        var _data = (await _dbContextOld.Categary
    //                      .Where(x => !string.IsNullOrEmpty(x.tctgcod))
    //                      .ToListAsync())
    //                      .GroupBy(x => new { x.tctgcod })
    //                      .Select(g => g.OrderBy(x => x.tctgcod).Last())
    //                      .ToList();

    //        var _alreadyAdded = await _dbContext.Categories.ToDictionaryAsync(x => x.Code);

    //        foreach (var item in _data)
    //        {
    //            if (_alreadyAdded.ContainsKey(item.tctgcod.Trim()))
    //            {
    //                _alreadyAdded[item.tctgcod.Trim()].Status = item.tctgsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive;
    //                _alreadyAdded[item.tctgcod.Trim()].ModificationDate = DateTime.UtcNow;
    //                _alreadyAdded[item.tctgcod.Trim()].Code = item.tctgcod.Trim();
    //                _alreadyAdded[item.tctgcod.Trim()].Description = item.tctgdsc.Trim();
    //                _alreadyAdded[item.tctgcod.Trim()].Abbreviation = item.tctgabb?.Trim();
    //                _alreadyAdded[item.tctgcod.Trim()].PCTCode = item.tpctcod?.Trim();
    //                _alreadyAdded[item.tctgcod.Trim()].TypeCode = string.IsNullOrWhiteSpace(item?.ttypcod.Trim()) ? null : item.ttypcod.Trim();
    //                _dbContext.Categories.Update(_alreadyAdded[item.tctgcod.Trim()]);
    //            }
    //            else
    //            {
    //                await _dbContext.Categories.AddAsync(new Category
    //                {
    //                    Status = item.tctgsts == "A" ? (int)Status.Active : (int)Status.NotActive,
    //                    CreationDate = DateTime.UtcNow,
    //                    Code = item.tctgcod?.Trim(),
    //                    Description = item.tctgdsc?.Trim(),
    //                    Abbreviation = item.tctgabb?.Trim(),
    //                    PCTCode = item.tpctcod?.Trim(),
    //                    TypeCode = item.ttypcod?.Trim(),
    //                });
    //            }
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }
    //    /// <summary>
    //    /// Update Item Company Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateCompanyTable()
    //    {
    //        if (IsJobRunning("UpdateCompanyTable")) return 0;

    //        //int count = await _dbContext.Companies.CountAsync();
    //        //int countold = await _dbContextOld.Company.CountAsync();

    //        //if (count != countold && countold != 0)
    //        //{
    //        //    //Remove Existing Data
    //        //    _dbContext.Companies.RemoveRange(_dbContext.Companies);

    //        //    var _data = _dbContextOld.Company;

    //        //    List<Company> list = new List<Company>();
    //        //    foreach (var item in _data)
    //        //    {
    //        //        list.Add(new Company
    //        //        {
    //        //            Code = item.tcmpcod.Trim(),
    //        //            CreationDate = DateTime.UtcNow,
    //        //            Description = item.tcmpdsc?.Trim(),
    //        //            Abbreviation = item.tcmpabb?.Trim(),
    //        //            Status = item.tcmpsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //        //        });
    //        //    }

    //        //    await _dbContext.Companies.AddRangeAsync(list);
    //        //}

    //        var _data = (await _dbContextOld.Company
    //                      .Where(x => !string.IsNullOrEmpty(x.tcmpcod))
    //                      .ToListAsync())
    //                      .GroupBy(x => new { x.tcmpcod })
    //                      .Select(g => g.OrderBy(x => x.tcmpcod).Last())
    //                      .ToList();

    //        var _alreadyAdded = await _dbContext.Companies.ToDictionaryAsync(x => x.Code);

    //        foreach (var item in _data)
    //        {
    //            if (_alreadyAdded.ContainsKey(item.tcmpcod.Trim()))
    //            {
    //                _alreadyAdded[item.tcmpcod.Trim()].Status = item.tcmpsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive;
    //                _alreadyAdded[item.tcmpcod.Trim()].ModificationDate = DateTime.UtcNow;
    //                _alreadyAdded[item.tcmpcod.Trim()].Code = item.tcmpcod.Trim();
    //                _alreadyAdded[item.tcmpcod.Trim()].Description = item.tcmpdsc.Trim();
    //                _alreadyAdded[item.tcmpcod.Trim()].Abbreviation = item.tcmpabb?.Trim();
    //                _alreadyAdded[item.tcmpcod.Trim()].ControlCode = string.IsNullOrWhiteSpace(item?.tctlcod.Trim()) ? null : item.tctlcod.Trim();
    //                _dbContext.Companies.Update(_alreadyAdded[item.tcmpcod.Trim()]);
    //            }
    //            else
    //            {
    //                await _dbContext.Companies.AddAsync(new Company
    //                {
    //                    CreationDate = DateTime.UtcNow,
    //                    Code = item.tcmpcod.Trim(),
    //                    Description = item.tcmpdsc?.Trim(),
    //                    Abbreviation = item.tcmpabb?.Trim(),
    //                    ControlCode = item.tctlcod?.Trim(),
    //                    Status = item.tcmpsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Capacity Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateCapacityTable()
    //    {
    //        if (IsJobRunning("UpdateCapacityTable")) return 0;

    //        int count = await _dbContext.Capacities.CountAsync();
    //        int countold = await _dbContextOld.Capacity.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Capacities.RemoveRange(_dbContext.Capacities);

    //            var _data = _dbContextOld.Capacity;

    //            List<Capacity> list = new List<Capacity>();
    //            foreach (var item in _data)
    //            {
    //                if (string.IsNullOrEmpty(item.tcapcod.Trim()) || item.tcapcod.Trim() == "")
    //                    continue;

    //                list.Add(new Capacity { Code = item.tcapcod.Trim(), Description = item.tcapdsc.Trim(), Status = item.tcapsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive, CreationDate = DateTime.UtcNow });
    //            }

    //            await _dbContext.Capacities.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Store Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateStoreTable()
    //    {
    //        if (IsJobRunning("UpdateStoreTable")) return 0;

    //        if (_dbContextOld.Store.Where(x => !string.IsNullOrWhiteSpace(x.tstrcod)).Count() == 0) return 0;

    //        int count = await _dbContext.Stores.CountAsync();
    //        int countold = await _dbContextOld.Store.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Stores.RemoveRange(_dbContext.Stores);

    //            var _data = _dbContextOld.Store.Where(x => !string.IsNullOrWhiteSpace(x.tstrcod));

    //            foreach (var item in _data)
    //            {
    //                await _dbContext.Stores.AddAsync(new Model.Domain.Store
    //                {
    //                    Status = item.tstrsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                    CreationDate = DateTime.UtcNow,
    //                    Code = item.tstrcod.Trim(),
    //                    Description = item.tstrdsc.Trim(),
    //                    Remarks = string.IsNullOrWhiteSpace(item.tstrrem) ? null : item.tstrrem.Trim(),
    //                    Abbrivation = string.IsNullOrWhiteSpace(item.tstrabb) ? null : item.tstrabb.Trim(),
    //                    Stock = item.tstrstk == "Y" ? true : false,
    //                });
    //            }
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Item Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateItemTable()
    //    {
    //        if (IsJobRunning("UpdateItemTable")) return 0;

    //        if (_dbContextOld.Item.Count() == 0) return 0;

    //        var _data = (await _dbContextOld.Item
    //                        .Where(x => !string.IsNullOrEmpty(x.titmcod))
    //                        .ToListAsync())
    //                        .GroupBy(x => new { x.titmcod })
    //                        .Select(g => g.OrderBy(x => x.titmcod).Last())
    //                        .ToList();

    //        var _alreadyAddedItems = await _dbContext.Items.ToDictionaryAsync(x => x.ItemCode);

    //        var _typeList = await _dbContext.Types.ToDictionaryAsync(x => x.Code);
    //        var _categoryList = await _dbContext.Categories.ToDictionaryAsync(x => x.Code);
    //        var _companyList = await _dbContext.Companies.ToDictionaryAsync(x => x.Code);
    //        var _capacityList = await _dbContext.Categories.ToDictionaryAsync(x => x.Code);


    //        foreach (var item in _data)
    //        {
    //            #region Foreign Key Checks

    //            item.ttypcod = string.IsNullOrWhiteSpace(item.ttypcod) ? null : item.ttypcod.Trim();
    //            item.tctgcod = string.IsNullOrWhiteSpace(item.tctgcod) ? null : item.tctgcod.Trim();
    //            item.tcmpcod = string.IsNullOrWhiteSpace(item.tcmpcod) ? null : item.tcmpcod.Trim();
    //            item.tcapcod = string.IsNullOrWhiteSpace(item.tcapcod) ? null : item.tcapcod.Trim();

    //            if (item.ttypcod != null && !_typeList.ContainsKey(item.ttypcod.Trim()))
    //            {
    //                throw new Exception($"TypeCode {item.ttypcod} is not found!");
    //            }

    //            if (item.tctgcod != null && !_categoryList.ContainsKey(item.tctgcod.Trim()))
    //            {
    //                throw new Exception($"CategoryCode {item.tctgcod} is not found!");
    //            }

    //            if (item.tcmpcod != null && !_companyList.ContainsKey(item.tcmpcod.Trim()))
    //            {
    //                throw new Exception($"CompanyCode {item.tcmpcod} is not found!");
    //            }

    //            if (item.tcapcod != null && !_capacityList.ContainsKey(item.tcapcod.Trim()))
    //            {
    //                throw new Exception($"CapacityCode {item.tcapcod} is not found!");
    //            }

    //            #endregion

    //            if (_alreadyAddedItems.ContainsKey(item.titmcod.Trim()))
    //            {
    //                _alreadyAddedItems[item.titmcod.Trim()].Status = item.titmsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive;
    //                _alreadyAddedItems[item.titmcod.Trim()].ModificationDate = DateTime.UtcNow;
    //                _alreadyAddedItems[item.titmcod.Trim()].ItemCode = item.titmcod.Trim();
    //                _alreadyAddedItems[item.titmcod.Trim()].ItemDescription = item.titmdsc.Trim();
    //                _alreadyAddedItems[item.titmcod.Trim()].CompanyCode = string.IsNullOrWhiteSpace(item.tcmpcod) ? null : item.tcmpcod.Trim();
    //                _alreadyAddedItems[item.titmcod.Trim()].CategoryCode = string.IsNullOrWhiteSpace(item.tctgcod) ? null : item.tctgcod.Trim();
    //                _alreadyAddedItems[item.titmcod.Trim()].CapacityCode = string.IsNullOrWhiteSpace(item.tcapcod) ? null : item.tcapcod.Trim();
    //                _alreadyAddedItems[item.titmcod.Trim()].TypeCode = string.IsNullOrWhiteSpace(item.ttypcod) ? null : item.ttypcod.Trim();
    //                _alreadyAddedItems[item.titmcod.Trim()].TaxStatus = item.ttaxsts;
    //                _alreadyAddedItems[item.titmcod.Trim()].TaxRate = item.ttaxrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].PCTCode = item.tpctcod;

    //                _alreadyAddedItems[item.titmcod.Trim()].ActualRate = (int)item.tactrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].PurchaseRate = (int)item.tpurrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].SalemanRate = (int)item.tmanrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].RetailRate = (int)item.trtlrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].SaleRate = (int)item.tsalrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].FixRate = (int)item.tfixrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].HalafRate = (int)item.thlfrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].LockRate = (int)item.tlckrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].GroupRate = (item.tgrprat) == null ? 0 : (int)item.tgrprat;
    //                _alreadyAddedItems[item.titmcod.Trim()].InstallmentRate = (int)item.tinsrat;
    //                _alreadyAddedItems[item.titmcod.Trim()].InstallmentPercentage = (int)item.tinsprc;
    //                _alreadyAddedItems[item.titmcod.Trim()].WebIndex = (item.twebind) == null ? 0 : (int)item.twebind;
    //                _alreadyAddedItems[item.titmcod.Trim()].CashCommision = item.tcshcom;
    //                _alreadyAddedItems[item.titmcod.Trim()].CashDate = item.tcshdat;
    //                _alreadyAddedItems[item.titmcod.Trim()].FixCommision = item.tfixcom;
    //                _alreadyAddedItems[item.titmcod.Trim()].FixDate = item.tfixdat;
    //                _dbContext.Items.Update(_alreadyAddedItems[item.titmcod.Trim()]);
    //            }
    //            else
    //            {
    //                await _dbContext.Items.AddAsync(new Item
    //                {
    //                    Status = item.titmsts == "A" ? (int)Status.Active : (int)Status.NotActive,
    //                    CreationDate = DateTime.UtcNow,
    //                    ItemCode = item.titmcod.Trim(),
    //                    ItemDescription = item.titmdsc.Trim(),
    //                    CompanyCode = string.IsNullOrWhiteSpace(item.tcmpcod) ? null : item.tcmpcod,
    //                    CategoryCode = string.IsNullOrWhiteSpace(item.tctgcod) ? null : item.tctgcod,
    //                    CapacityCode = string.IsNullOrWhiteSpace(item.tcapcod) ? null : item.tcapcod,
    //                    TypeCode = string.IsNullOrWhiteSpace(item.ttypcod) ? null : item.ttypcod,
    //                    TaxStatus = item.ttaxsts,
    //                    TaxRate = item.ttaxrat,
    //                    PCTCode = item.tpctcod,

    //                    ActualRate = (int)item.tactrat,
    //                    PurchaseRate = (int)item.tpurrat,
    //                    SalemanRate = (int)item.tmanrat,
    //                    RetailRate = (int)item.trtlrat,
    //                    SaleRate = (int)item.tsalrat,
    //                    FixRate = (int)item.tfixrat,
    //                    HalafRate = (int)item.thlfrat,
    //                    LockRate = (int)item.tlckrat,
    //                    GroupRate = (item.tgrprat) == null ? 0 : (int)item.tgrprat,
    //                    InstallmentRate = (int)item.tinsrat,
    //                    InstallmentPercentage = (int)item.tinsprc,
    //                    WebIndex = (item.twebind) == null ? 0 : (int)item.twebind,
    //                    CashCommision = item.tcshcom,
    //                    CashDate = item.tcshdat,
    //                    FixCommision = item.tfixcom,
    //                    FixDate = item.tfixdat,
    //                });
    //            }
    //        }
    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Item Type
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateItemType(List<Item> items)
    //    {
    //        if (IsJobRunning("UpdateItemTable")) return 0;

    //        var _alreadyAddedItems = await _dbContext.Items.ToDictionaryAsync(x => x.ItemCode);

    //        foreach (var item in items)
    //        {
    //            if (_alreadyAddedItems.ContainsKey(item.ItemCode.Trim()))
    //            {
    //                _alreadyAddedItems[item.ItemCode.Trim()].ItemType = item.ItemType.ToUpper() == "LOCAL" ? "LOCAL" : null;

    //            }
    //        }
    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Item Serial Status
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateItemSerialStatus(List<Item> items)
    //    {
    //        if (IsJobRunning("UpdateItemSerialStatus")) return 0;

    //        var _alreadyAddedItems = await _dbContext.Items.ToDictionaryAsync(x => x.ItemCode);

    //        foreach (var item in items)
    //        {
    //            if (_alreadyAddedItems.ContainsKey(item.ItemCode.Trim()))
    //            {
    //                _alreadyAddedItems[item.ItemCode.Trim()].IsSerialNumberRequired = true;
    //            }
    //        }
    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Branch Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateBranchTable()
    //    {
    //        if (IsJobRunning("UpdateBranchTable")) return 0;

    //        int count = await _dbContext.Branches.CountAsync();
    //        int countold = await _dbContextOld.Location.CountAsync();

    //        if (count < countold)
    //        {
    //            var _branchList = await _dbContext.Branches.ToListAsync();
    //            //Remove Existing Data
    //            _dbContext.Branches.RemoveRange(_dbContext.Branches);

    //            var _data = _dbContextOld.Location;

    //            List<Branch> list = new List<Branch>();
    //            foreach (var item in _data)
    //            {
    //                list.Add(new Branch
    //                {
    //                    Code = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                    Description = item.tlocdsc.Trim(),
    //                    Name = item.tlocnam.Trim(),
    //                    Abbreviation = item.tlocabb.Trim(),
    //                    POSId = item.tposid,
    //                    ZoneCode = _branchList.Where(x => x.Code == item.tloccod.PadLeft(item.tloccod.Length + 1, '0')).FirstOrDefault()?.ZoneCode,
    //                    Status = _branchList.Where(x => x.Code == item.tloccod.PadLeft(item.tloccod.Length + 1, '0')).FirstOrDefault()?.Status == null ? (int)Common.Status.NotActive : (int)Common.Status.Active,
    //                    CreationDate = DateTime.UtcNow
    //                });
    //            }

    //            await _dbContext.Branches.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Master Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateMasterTable()
    //    {
    //        if (IsJobRunning("UpdateMasterTable")) return 0;

    //        #region QueryBuilder
    //        var Masters = _dbContext.Masters;
    //        var Master = _dbContextOld.Master.Where(x => x.ttrnyer != null && !string.IsNullOrWhiteSpace(x.tacccod))
    //                                                                              .GroupBy(x => new { x.tacccod, x.tloccod });
    //        #endregion

    //        var MastersCount = await Masters.CountAsync();
    //        var MasterCount = await Master.CountAsync();

    //        if (MastersCount != MasterCount)
    //        {
    //            //Remove Existing Data
    //            //string tableName = "Masters";
    //            //string sqlQuery = $"TRUNCATE TABLE \"{tableName}\";";
    //            ////Again optimize the table
    //            //await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery);

    //            //Remove Existing Data
    //            _dbContext.Masters.RemoveRange(_dbContext.Masters);

    //            var _data = (await _dbContextOld.Master
    //                        .Where(x => x.ttrnyer != null && !string.IsNullOrWhiteSpace(x.tacccod))
    //                        .ToListAsync())
    //                        .GroupBy(x => new { x.tacccod, x.tloccod })
    //                        .Select(g => g.OrderBy(x => x.taccdsc).Last())
    //                        .ToList();

    //            var branchList = await _dbContext.Branches.ToDictionaryAsync(x => x.Code);

    //            foreach (var item in _data)
    //            {
    //                if (!branchList.ContainsKey(item.tloccod.PadLeft(item.tloccod.Length + 1, '0')))
    //                {
    //                    throw new Exception($"Branch Code {item.tloccod} is not found!");
    //                }

    //                await _dbContext.Masters.AddAsync(new Master
    //                {
    //                    BranchCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                    AccountCode = item.tacccod.Trim(),
    //                    AccountDescription = string.IsNullOrWhiteSpace(item.taccdsc) ? null : item.taccdsc.Trim(),
    //                    Status = item.taccsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                    DebitAmount = (double)item.tdbtamt,
    //                    CreditAmount = (double)item.tcrtamt,
    //                    CardPercentage = (double)item.tcrdprc,
    //                    CreditLimit = (double)item.tcrtlim,
    //                    CreditDays = (double)item.tcrtday,
    //                    NTNNumber = string.IsNullOrWhiteSpace(item.tntnnum) ? null : item.tntnnum.Trim(),
    //                    STRNNumber = string.IsNullOrWhiteSpace(item.tstnnum) ? null : item.tstnnum.Trim(),
    //                    ControlCode = string.IsNullOrWhiteSpace(item.tctlcod) ? null : item.tctlcod.Trim(),
    //                    TaxPercentage = (double)item.ttaxprc,
    //                    TransactionYear = item.ttrnyer.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                });
    //            }
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Customer Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateCustomerTable()
    //    {
    //        if (IsJobRunning("UpdateCustomerTable")) return 0;

    //        #region QueryBuilder
    //        var Customers = _dbContext.Customers;
    //        var Customer = _dbContextOld.Customer.Where(x => x.tloccod != null && !string.IsNullOrWhiteSpace(x.tloccod) && x.tcstcod != null && !string.IsNullOrWhiteSpace(x.tcstcod)
    //                                                    && x.tcstdsc != null && !string.IsNullOrWhiteSpace(x.tcstdsc))
    //                                                                              .GroupBy(x => new { x.tcstcod, x.tloccod });
    //        #endregion

    //        var CustomersCount = await Customers.CountAsync();
    //        var CustomerCount = await Customer.CountAsync();

    //        if (CustomersCount != CustomerCount)
    //        {
    //            //Remove Existing Data
    //            string tableName = "Customers";
    //            string sqlQuery = $"TRUNCATE TABLE \"{tableName}\";";
    //            //Again optimize the table
    //            await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery);

    //            var _data = (await _dbContextOld.Customer
    //                        .Where(x => x.tloccod != null && !string.IsNullOrWhiteSpace(x.tloccod) && x.tcstcod != null && !string.IsNullOrWhiteSpace(x.tcstcod)
    //                                                    && x.tcstdsc != null && !string.IsNullOrWhiteSpace(x.tcstdsc))
    //                        .ToListAsync())
    //                        .GroupBy(x => new { x.tcstcod, x.tloccod })
    //                        .Select(g => g.OrderBy(x => x.tcstdsc).Last())
    //                        .ToList();

    //            var verificationsList = await _dbContext.Verifications.ToDictionaryAsync(x => x.Code);
    //            var areaList = await _dbContext.Areas.ToDictionaryAsync(x => x.Code);
    //            var collectorList = await _dbContext.Collectors.ToDictionaryAsync(x => x.Code);
    //            var groupList = await _dbContext.Groups.ToDictionaryAsync(x => x.Code);


    //            foreach (var item in _data)
    //            {
    //                #region VerificationCode Check
    //                var verificationCode = string.IsNullOrWhiteSpace(item.tvrfcod) ? null : item.tvrfcod.Trim();

    //                if (verificationCode == null)
    //                {
    //                    item.tvrfcod = null;
    //                }
    //                else
    //                {
    //                    int? verification = int.Parse(item.tvrfcod.Trim());
    //                    if (verification == 0)
    //                        item.tvrfcod = null;
    //                    else
    //                        item.tvrfcod = (verification).ToString().PadLeft(3, '0');
    //                }

    //                if (item.tvrfcod != null && !verificationsList.ContainsKey(item.tvrfcod))
    //                {
    //                    //throw new Exception("Verification Not Exist: " + item.tvrfcod);
    //                    item.tvrfcod = null;
    //                }
    //                #endregion

    //                #region AreaCode Check
    //                var AreaCode = string.IsNullOrWhiteSpace(item.tarecod) ? null : item.tarecod.Trim();

    //                if (AreaCode == null)
    //                {
    //                    item.tarecod = null;
    //                }
    //                else
    //                {
    //                    int? Area = int.Parse(item.tarecod.Trim());
    //                    if (Area == 0)
    //                        item.tarecod = null;
    //                    else
    //                        item.tarecod = (Area).ToString().PadLeft(2, '0');
    //                }

    //                if (item.tarecod != null && !areaList.ContainsKey(item.tarecod))
    //                {
    //                    item.tarecod = null;
    //                }
    //                #endregion

    //                #region CollectorCode Check
    //                var CollectorCode = string.IsNullOrWhiteSpace(item.tcolcod) ? null : item.tcolcod.Trim();

    //                if (CollectorCode == null)
    //                {
    //                    item.tcolcod = null;
    //                }
    //                else
    //                {
    //                    int? Collector = int.Parse(item.tcolcod.Trim());
    //                    if (Collector == 0)
    //                        item.tcolcod = null;
    //                    else
    //                        item.tcolcod = (Collector).ToString().PadLeft(3, '0');
    //                }

    //                if (item.tcolcod != null && !collectorList.ContainsKey(item.tcolcod))
    //                {
    //                    item.tcolcod = null;
    //                }
    //                #endregion

    //                #region GroupCode Check
    //                var GroupCode = string.IsNullOrWhiteSpace(item.tgrpcod) ? null : item.tgrpcod.Trim();

    //                if (GroupCode == null)
    //                {
    //                    item.tgrpcod = null;
    //                }
    //                else
    //                {
    //                    int? Group = int.Parse(item.tgrpcod.Trim());
    //                    if (Group == 0)
    //                        item.tgrpcod = null;
    //                    else
    //                        item.tgrpcod = (Group).ToString().PadLeft(3, '0');
    //                }

    //                if (item.tgrpcod != null && !groupList.ContainsKey(item.tgrpcod))
    //                {
    //                    item.tgrpcod = null;
    //                }
    //                #endregion

    //                await _dbContext.Customers.AddAsync(new Model.Domain.Customer
    //                {
    //                    BranchCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                    Code = item.tcstcod.Trim(),
    //                    Name = item.tcstdsc.Trim(),
    //                    FatherName = string.IsNullOrWhiteSpace(item.tfthnam) ? null : item.tfthnam.Trim(),
    //                    Address = (string.IsNullOrWhiteSpace(item.tadd001) && string.IsNullOrWhiteSpace(item.tadd002)) ? null : item.tadd001.Trim() + " " + item.tadd002.Trim(),
    //                    PhoneNumber = string.IsNullOrWhiteSpace(item.tphn001) ? null : item.tphn001.Trim(),
    //                    MobileNumber = string.IsNullOrWhiteSpace(item.tmob001) ? null : item.tmob001.Trim(),
    //                    EmailAddress = string.IsNullOrWhiteSpace(item.temladd) ? null : item.temladd.Trim(),
    //                    Profession = string.IsNullOrWhiteSpace(item.tcstprf) ? null : item.tcstprf.Trim(),
    //                    CNIC = string.IsNullOrWhiteSpace(item.tnicnum) ? null : item.tnicnum.Trim(),
    //                    PermanentAddress = (string.IsNullOrWhiteSpace(item.tadd101) && string.IsNullOrWhiteSpace(item.tadd102)) ? null : item.tadd101.Trim() + " " + item.tadd102.Trim(),

    //                    GuarantorName = string.IsNullOrWhiteSpace(item.tgrnnam) ? null : item.tgrnnam.Trim(),
    //                    GuarantorAddress = (string.IsNullOrWhiteSpace(item.tgrnadd1) && string.IsNullOrWhiteSpace(item.tgrnadd2)) ? null : item.tgrnadd1.Trim() + " " + item.tgrnadd2.Trim(),
    //                    GuarantorPhoneNumber = string.IsNullOrWhiteSpace(item.tgrnphn) ? null : item.tgrnphn.Trim(),
    //                    GuarantorMobileNumber = string.IsNullOrWhiteSpace(item.tgrnmob) ? null : item.tgrnmob.Trim(),

    //                    EngineNumber = string.IsNullOrWhiteSpace(item.tengnum) ? null : item.tengnum.Trim(),
    //                    ChassisNumber = string.IsNullOrWhiteSpace(item.tchsnum) ? null : item.tchsnum.Trim(),
    //                    RegistrationNumber = string.IsNullOrWhiteSpace(item.tregnum) ? null : item.tregnum.Trim(),

    //                    Remarks = string.IsNullOrWhiteSpace(item.tcstrem) ? null : item.tcstrem.Replace("\0", "").Trim(),

    //                    EmployeeCode = string.IsNullOrWhiteSpace(item.tempcod) ? null : item.tempcod.Trim(),

    //                    AreaCode = string.IsNullOrWhiteSpace(item.tarecod) ? null : item.tarecod.Trim(),
    //                    CollectorCode = string.IsNullOrWhiteSpace(item.tcolcod) ? null : item.tcolcod.Trim(),
    //                    GroupCode = string.IsNullOrWhiteSpace(item.tgrpcod) ? null : item.tgrpcod.Trim(),
    //                    VerificationCode = string.IsNullOrWhiteSpace(item.tvrfcod) ? null : item.tvrfcod.Trim(),

    //                    CreationDate = DateTime.UtcNow,
    //                    Status = (int)Common.Status.Active,
    //                });
    //            }
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Employee Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateEmployeeTable()
    //    {
    //        if (IsJobRunning("UpdateEmployeeTable")) return 0;

    //        int count = await _dbContext.Employees.CountAsync();
    //        int countold = await _dbContextOld.Employee.CountAsync();

    //        if (count != countold && countold != 0)
    //        {
    //            //Remove Existing Data
    //            _dbContext.Employees.RemoveRange(_dbContext.Employees);

    //            var _data = _dbContextOld.Employee;

    //            List<Employee> list = new List<Employee>();
    //            foreach (var item in _data)
    //            {
    //                #region Designation and Department Code Parsing
    //                if (!string.IsNullOrWhiteSpace(item.tDsgCod.Trim()))
    //                {
    //                    int? dsgCode = int.Parse(item.tDsgCod.Trim());
    //                    if (dsgCode == 0)
    //                        item.tDsgCod = "";
    //                    else
    //                        item.tDsgCod = (dsgCode).ToString().PadLeft(3, '0');
    //                }

    //                if (!string.IsNullOrWhiteSpace(item.tDepCod.Trim()))
    //                {
    //                    int? depCode = int.Parse(item.tDepCod.Trim());
    //                    if (depCode == 0)
    //                        item.tDepCod = "";
    //                    else
    //                        item.tDepCod = (depCode).ToString().PadLeft(3, '0');
    //                }


    //                #endregion


    //                var _empAddress = "";

    //                if (string.IsNullOrWhiteSpace(item.tEmpAdd1.Trim()) && string.IsNullOrWhiteSpace(item.tEmpAdd2.Trim()))
    //                    _empAddress = null;
    //                else
    //                {
    //                    if (item.tEmpAdd1.Trim().EndsWith(","))
    //                        _empAddress = item.tEmpAdd1.Trim() + " " + item.tEmpAdd2.Trim();
    //                    else
    //                        _empAddress = item.tEmpAdd1.Trim() + ", " + item.tEmpAdd2.Trim();
    //                }

    //                var _designations = await _dbContext.Designations.ToListAsync();
    //                var _departments = await _dbContext.Departments.ToListAsync();

    //                if (!string.IsNullOrWhiteSpace(item.tDsgCod.Trim()))
    //                {
    //                    if (!_designations.Select(x => x.Code).Contains(item.tDsgCod.Trim()))
    //                    {
    //                        throw new Exception($"Designation {item.tDsgCod} Not Exist - Employee: {item.tempcod}, {item.tloccod}, {item.tempnam}!");
    //                    }
    //                }

    //                if (!string.IsNullOrWhiteSpace(item.tDepCod.Trim()))
    //                {
    //                    if (!_departments.Select(x => x.Code).Contains(item.tDepCod.Trim()))
    //                    {
    //                        throw new Exception($"Department {item.tDepCod} Not Exist - Employee: {item.tempcod}, {item.tloccod}, {item.tempnam}!");
    //                    }
    //                }

    //                list.Add(new Employee
    //                {
    //                    Code = item.tempcod.Trim(),
    //                    CreationDate = DateTime.UtcNow,
    //                    Name = item.tempnam.Trim(),
    //                    BranchCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                    Salary = item.tEmpSal,
    //                    AccountTitle = string.IsNullOrWhiteSpace(item.tAccTtl.Trim()) ? null : item.tAccTtl.Trim(),
    //                    Address = _empAddress,
    //                    AdvanceCode = string.IsNullOrWhiteSpace(item.tAdvCod.Trim()) ? null : item.tAdvCod.Trim(),
    //                    BankAccount = string.IsNullOrWhiteSpace(item.tBnkAcc.Trim()) ? null : item.tBnkAcc.Trim(),
    //                    CashCommission = item.tCshCom,
    //                    CreditCardCode = string.IsNullOrWhiteSpace(item.tCrdCod.Trim()) ? null : item.tCrdCod.Trim(),
    //                    DeliveryCode = string.IsNullOrWhiteSpace(item.tDlvCod.Trim()) ? null : item.tDlvCod.Trim(),
    //                    DepartmentCode = string.IsNullOrWhiteSpace(item.tDepCod.Trim()) ? null : item.tDepCod.Trim(),
    //                    DesignationCode = string.IsNullOrWhiteSpace(item.tDsgCod.Trim()) ? null : item.tDsgCod.Trim(),
    //                    DiscountCode = string.IsNullOrWhiteSpace(item.tDisCod.Trim()) ? null : item.tDisCod.Trim(),
    //                    DOJ = item.tEMpDoj,
    //                    LeaveDate = item.tLevDat,
    //                    CreditCode = string.IsNullOrWhiteSpace(item.tCrtCod.Trim()) ? null : item.tCrtCod.Trim(),
    //                    LoanDeduction = item.tLonDed,
    //                    CreditCommission = item.tCrtCom,
    //                    CreditLimit = item.tCrtLim,
    //                    Abbreviation = string.IsNullOrWhiteSpace(item.tEMpAbb.Trim()) ? null : item.tEMpAbb.Trim(),
    //                    EOBAmount = item.tEobAmt,
    //                    ExpenseCode = string.IsNullOrWhiteSpace(item.tExpCod.Trim()) ? null : item.tExpCod.Trim(),
    //                    EOBNumber = string.IsNullOrWhiteSpace(item.tEobNum.Trim()) ? null : item.tEobNum.Trim(),
    //                    FatherName = string.IsNullOrWhiteSpace(item.tEmpFth.Trim()) ? null : item.tEmpFth.Trim(),
    //                    IncentiveAmount = item.tIncAmt,
    //                    IncentiveCode = string.IsNullOrWhiteSpace(item.tIncCod.Trim()) ? null : item.tIncCod.Trim(),
    //                    InstallmentCommission = item.tInsCom,
    //                    LeaveRemarks = string.IsNullOrWhiteSpace(item.tLevRem.Trim()) ? null : item.tLevRem.Trim(),
    //                    TaxAmount = item.tTaxAmt,
    //                    LoanCode = string.IsNullOrWhiteSpace(item.tLonCod.Trim()) ? null : item.tLonCod.Trim(),
    //                    NICNumber = string.IsNullOrWhiteSpace(item.tNicNum.Trim()) ? null : item.tNicNum.Trim(),
    //                    OtherCode = string.IsNullOrWhiteSpace(item.tOthCod.Trim()) ? null : item.tOthCod.Trim(),
    //                    ProfitCode = string.IsNullOrWhiteSpace(item.tPftCod.Trim()) ? null : item.tPftCod.Trim(),
    //                    PhoneNumber = string.IsNullOrWhiteSpace(item.tPhnNum.Trim()) ? null : item.tPhnNum.Trim(),
    //                    WelfareStatus = item.twlfsts == "Y" ? "Y" : "N",
    //                    WelfareAmount = item.twlfamt,
    //                    Status = item.tempsts == "A" ? (int)Common.Status.Active : (int)Common.Status.NotActive,
    //                });
    //            }

    //            await _dbContext.Employees.AddRangeAsync(list);
    //        }

    //        var _result = await _dbContext.SaveChangesAsync();
    //        return _result;
    //    }

    //    /// <summary>
    //    /// Update Customer Table
    //    /// </summary>
    //    /// <returns></returns>
    //    public async Task<int> UpdateCustomerBookingTable()
    //    {
    //        if (IsJobRunning("UpdateCustomerBookingTable")) return 0;

    //        #region QueryBuilder
    //        var _newCustomerBookings = _dbContext.CustomerBookings;
    //        var _oldCustomerBooking = _dbContextOld.CustomerBooking;
    //        #endregion

    //        var CustomersCount = await _newCustomerBookings.CountAsync();
    //        var CustomerCount = await _oldCustomerBooking.CountAsync();

    //        List<Model.Domain.CustomerBooking> customerBookings = new();

    //        if (CustomersCount != CustomerCount)
    //        {
    //            //Remove Existing Data
    //            string tableName = "CustomerBookings";
    //            string sqlQuery = $"TRUNCATE TABLE \"{tableName}\";";
    //            //Again optimize the table
    //            await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery);

    //            var _data = await _dbContextOld.CustomerBooking
    //                                            .ToListAsync();

    //            var verificationsList = await _dbContext.Verifications.ToDictionaryAsync(x => x.Code);

    //            foreach (var item in _data)
    //            {
    //                #region VerificationCode Check
    //                var verificationCode = string.IsNullOrWhiteSpace(item.tvrfcod) ? null : item.tvrfcod.Trim();

    //                if (verificationCode == null)
    //                {
    //                    item.tvrfcod = null;
    //                }
    //                else
    //                {
    //                    int? verification = int.Parse(item.tvrfcod.Trim());
    //                    if (verification == 0)
    //                        item.tvrfcod = null;
    //                    else
    //                        item.tvrfcod = (verification).ToString().PadLeft(3, '0');
    //                }

    //                if (item.tvrfcod != null && !verificationsList.ContainsKey(item.tvrfcod))
    //                {
    //                    //throw new Exception("Verification Not Exist: " + item.tvrfcod);
    //                    item.tvrfcod = null;
    //                }
    //                #endregion

    //                DateTime? _transactionDateTime = (DateTime)item?.ttrndat;

    //                if (!string.IsNullOrWhiteSpace(item.ttrntim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.ttrntim);
    //                    _transactionDateTime = _transactionDateTime.Value.Add(time);
    //                }

    //                DateTime? _statusDateTime = (DateTime)item?.tstsdat;

    //                if (_statusDateTime == DateTime.MinValue)
    //                    _statusDateTime = null;

    //                if (!string.IsNullOrWhiteSpace(item.tststim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.tststim);
    //                    _statusDateTime = _statusDateTime.Value.Add(time);
    //                }

    //                customerBookings.Add(new Model.Domain.CustomerBooking
    //                {
    //                    TransactionNumber = item.ttrnnum.Trim(),
    //                    TransactionDate = _transactionDateTime.Value.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                    Name = item.tcstnam.Trim(),
    //                    FatherName = string.IsNullOrWhiteSpace(item.tfthnam) ? null : item.tfthnam.Trim(),
    //                    MobileNumber = string.IsNullOrWhiteSpace(item.tmobnum) ? null : item.tmobnum.Trim(),
    //                    CNIC = string.IsNullOrWhiteSpace(item.tnicnum) ? null : item.tnicnum.Trim(),
    //                    BranchCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),

    //                    BookingRemarks = string.IsNullOrWhiteSpace(item.tbokrem) ? null : item.tbokrem.Trim(),
    //                    ItemDescription = string.IsNullOrWhiteSpace(item.titmdsc) ? null : item.titmdsc.Trim(),

    //                    ItemRate = item.titmrat,
    //                    AdvanceAmount = item.tadvamt,
    //                    InstallmentAmount = item.tinsamt,
    //                    InstallmentNumber = item.tinsnum,

    //                    BookingNumber = string.IsNullOrWhiteSpace(item.tboknum) ? null : item.tboknum.Trim(),
    //                    EmployeeCode = string.IsNullOrWhiteSpace(item.tempcod) ? null : item.tempcod.Trim(),
    //                    VerificationCode = string.IsNullOrWhiteSpace(item.tvrfcod) ? null : item.tvrfcod.Trim(),
    //                    CustomerStatus = string.IsNullOrWhiteSpace(item.tcststs) ? null : item.tcststs.Trim(),
    //                    StatusDate = _statusDateTime == null ? null : _statusDateTime.Value.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),

    //                    Address = string.IsNullOrWhiteSpace(item.tbokadd) ? null : item.tbokadd.Trim(),
    //                    CustomerRemarks = string.IsNullOrWhiteSpace(item.tcstrem) ? null : item.tcstrem.Replace("\0", "").Trim(),

    //                    CreationDate = DateTime.UtcNow,
    //                    Status = (int)Common.Status.Active,
    //                });
    //            }
    //        }

    //        await _dbContext.CustomerBookings.AddRangeAsync(customerBookings);
    //        var _result = await _dbContext.SaveChangesAsync();
    //        return 0;
    //    }

    //    /// <summary>
    //    /// Update Price List Table
    //    /// </summary>
    //    /// <param name="TranYear"></param>
    //    /// <returns></returns>
    //    public async Task<int> UpdatePriceChangeTableRange(string TranYear)
    //    {
    //        if (IsJobRunning("UpdatePriceChangeTableRange")) return 0;

    //        if (!await HeaderTableStabilityCheck()) return 0;
    //        if (!await DetailTableStabilityCheck()) return 0;

    //        #region QueryFactoryArea
    //        var Header = _dbContextOld.Header
    //        .Where(x => x.ttrndat.Value.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.ttrndat.Value.Date <= _FinancialYear.GetEndingDate(TranYear).Date)
    //        .Where(x => x.ttrntyp == Common.TransactionType.ARC);

    //        var Detail = _dbContextOld.Detail
    //        .Where(x => x.ttrndat.Value.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.ttrndat.Value.Date < _FinancialYear.GetEndingDate(TranYear).Date)
    //        .Where(x => x.ttrntyp == Common.TransactionType.ARC);

    //        var PriceChangeHeader = _dbContext.PriceChangeHeaders.Where(x => x.CreationDate >= _FinancialYear.GetStartingDate(TranYear) && x.CreationDate < _FinancialYear.GetEndingDate(TranYear) && x.TransactionYear == TranYear)
    //                                .IgnoreQueryFilters();
    //        var PriceChangeDetails = _dbContext.PriceChangeDetails.Where(x => x.CreationDate >= _FinancialYear.GetStartingDate(TranYear) && x.CreationDate < _FinancialYear.GetEndingDate(TranYear) && x.TransactionYear == TranYear)
    //                                .IgnoreQueryFilters();
    //        #endregion

    //        var headerCount = await Header.CountAsync();
    //        var priceChangeHeaderCount = await PriceChangeHeader.CountAsync();

    //        if (priceChangeHeaderCount != headerCount)
    //        {
    //            var _headerList = await Header
    //                .AsNoTracking()
    //                .ToListAsync();

    //            //Remove Existing Data
    //            _dbContext.PriceChangeDetails.RemoveRange(PriceChangeDetails);
    //            var count = await _dbContext.SaveChangesAsync();

    //            _dbContext.PriceChangeHeaders.RemoveRange(PriceChangeHeader);
    //            count = await _dbContext.SaveChangesAsync();

    //            #region Insert Data into Header
    //            List<PriceChangeHeader> list = new List<PriceChangeHeader>();
    //            foreach (var item in _headerList)
    //            {
    //                DateTime dateTime = (DateTime)item?.ttrndat;

    //                if (!string.IsNullOrWhiteSpace(item.ttrntim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.ttrntim);
    //                    dateTime = dateTime.Add(time);
    //                }

    //                PriceChangeHeader header = new PriceChangeHeader
    //                {
    //                    TransactionNumber = item.ttrnnum?.Trim(),
    //                    TransactionDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                    CreationDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                    TransactionYear = TranYear,
    //                    Description = string.IsNullOrWhiteSpace(item?.ttrnrem.Trim()) ? null : item.ttrnrem.Trim(),
    //                    IsPosted = item.ttrnsts == "Y" ? true : false,
    //                    Status = (int)Common.Status.Active,
    //                };
    //                list.Add(header);
    //            }
    //            _dbContext.BulkInsert(list);
    //            _headerList.Clear();
    //            #endregion

    //            #region Insert Data into PriceChangeDetail

    //            var _headersList = await PriceChangeHeader
    //             .AsNoTracking()
    //             .ToListAsync();

    //            var _allDetailList = await Detail
    //               .AsNoTracking()
    //               .ToListAsync();

    //            var _detailDictionary = _allDetailList
    //                                .GroupBy(item => new
    //                                {
    //                                    TrnNum = item.ttrnnum,
    //                                    TrnYear = item.ttrnyer,
    //                                })
    //                                .ToDictionary(group => group.Key, group => group.ToList());

    //            List<PriceChangeDetail> priceChangeDetails = new();

    //            foreach (var item in _headersList)
    //            {
    //                var key = new
    //                {
    //                    TrnNum = item.TransactionNumber,
    //                    TrnYear = item.TransactionYear,
    //                };

    //                if (_detailDictionary.TryGetValue(key, out var _detailList))
    //                {
    //                    foreach (var detailItem in _detailList)
    //                    {
    //                        priceChangeDetails.Add(new PriceChangeDetail
    //                        {
    //                            PriceChangeHeaderId = item.Id,
    //                            Status = (int)Common.Status.Active,
    //                            CreationDate = item.CreationDate,
    //                            Description = string.IsNullOrWhiteSpace(detailItem.ttrndsc.Trim()) ? null : detailItem.ttrndsc.Trim(),
    //                            TransactionYear = string.IsNullOrWhiteSpace(detailItem.ttrnyer.Trim()) ? null : detailItem.ttrnyer.Trim(),
    //                            TransactionNumber = string.IsNullOrWhiteSpace(detailItem.ttrnnum.Trim()) ? null : detailItem.ttrnnum.Trim(),
    //                            TransactionDate = item.TransactionDate,
    //                            ItemCode = string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) ? null : detailItem.titmcod.Trim(),
    //                            PurchaseRate = detailItem.tpurrat,
    //                            SalemanRate = detailItem.tmanrat,
    //                            ActualRate = detailItem.tactrat,
    //                            AverageRate = detailItem.tavgrat,
    //                            HalafRate = detailItem.thlfrat,
    //                            SaleRate = detailItem.tsalrat,
    //                            FixRate = detailItem.tfixrat,
    //                            LockRate = detailItem.tlckrat,
    //                            RetailRate = detailItem.trtlrat,
    //                            GroupRate = detailItem.tgrprat,
    //                        });
    //                    }
    //                }
    //            }

    //            await _dbContext.BulkInsertAsync(priceChangeDetails);

    //            #endregion
    //        }
    //        return 0;
    //    }

    //    public async Task<int> UpdateHeaderTableRange(string TranYear)
    //    {
    //        if (IsJobRunning("UpdateHeaderTableRange")) return 0;

    //        //if (!await HeaderTableStabilityCheck()) return 0;
    //        //if (!await DetailTableStabilityCheck()) return 0;

    //        #region Update Basic Tables
    //        //await UpdateDesignationTable();
    //        //await UpdateDepartmentTable();
    //        //await UpdateCategoryTable();
    //        //await UpdateCompanyTable();
    //        //await UpdateCapacityTable();
    //        //await UpdateStoreTable();
    //        //await UpdateItemTable();
    //        //await UpdateBranchTable();
    //        //await UpdateMasterTable();
    //        //await UpdateEmployeeTable();

    //        //await UpdateBlackListNumber();
    //        //await UpdateMobileTable();
    //        //await UpdateOldUserTable();

    //        //await UpdateAreaTable();
    //        //await UpdateVerificationTable();
    //        //await UpdateCollectorTable();
    //        //await UpdateControlTable();
    //        //await UpdateGroupTable();
    //        //await UpdateCustomerTable();
    //        //await UpdateCustomerBookingTable();
    //        //await UpdateCommission_Table(TranYear);

    //        //await UpdatePriceChangeTableRange(TranYear);
    //        #endregion

    //        #region QueryFactoryArea
    //        var Detail = _dbContextOld.Detail
    //       .Where(x => x.ttrndat.Value.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.ttrndat.Value.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.ttrnyer == TranYear);

    //        //In Header we dont need opening balances 
    //        var Header = _dbContextOld.Header
    //        .Where(x => x.ttrndat.Value.Date > _FinancialYear.GetStartingDate(TranYear).Date && x.ttrndat.Value.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.ttrnyer == TranYear)
    //        .Where(x =>
    //            (
    //                (x.ttrntyp == Common.TransactionType.CPV ||
    //                x.ttrntyp == Common.TransactionType.CRV ||
    //                x.ttrntyp == Common.TransactionType.JVR ||
    //                x.ttrntyp == null || //For Opening Balance
    //                x.ttrntyp == Common.TransactionType.BRV ||
    //                x.ttrntyp == Common.TransactionType.BPV ||
    //                //Sale & Sale Return
    //                (x.ttrntyp == Common.TransactionType.INV)) ||
    //                (x.ttrntyp == Common.TransactionType.SRN) ||
    //                 //Salary
    //                 (x.ttrntyp == Common.TransactionType.SLY) ||
    //                 //Item Movement
    //                 (x.ttrntyp == Common.TransactionType.MOV) ||
    //                 //Purchase Order
    //                 (x.ttrntyp == Common.TransactionType.ORD) ||
    //                 //Sale Order
    //                 (x.ttrntyp == Common.TransactionType.SOR) ||
    //                //Purchase & Purchase Return
    //                (x.ttrntyp == Common.TransactionType.BIL) ||
    //                (x.ttrntyp == Common.TransactionType.PRN) ||
    //                //Issue & Receive
    //                (x.ttrntyp == Common.TransactionType.ISS) ||
    //                (x.ttrntyp == Common.TransactionType.REC)
    //            )
    //          );


    //        var DemandDetail = _dbContextOld.Dmdtran
    //                                        .Where(x => x.ttrndat.Value.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.ttrndat.Value.Date <= _FinancialYear.GetEndingDate(TranYear).Date);
    //        var DemandKey = _dbContextOld.Dmdkey
    //                                        .Where(x => x.ttrndat.Value.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.ttrndat.Value.Date <= _FinancialYear.GetEndingDate(TranYear).Date);

    //        var HeadersQuery = _dbContext.Headers.IgnoreQueryFilters().Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);
    //        var LedgerQuery = _dbContext.Ledgers.IgnoreQueryFilters().Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);
    //        var TransactionQuery = _dbContext.Transactions.IgnoreQueryFilters().Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);
    //        var DetailQuery = _dbContext.Details.IgnoreQueryFilters().Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);
    //        #endregion

    //        var headersCount = (await HeadersQuery.CountAsync()) - (await DemandKey.CountAsync());
    //        var _headerCount = await Header.CountAsync();
    //        //If any error Occurred then this condition will run.
    //        //if ((headersCount != _headerCount && _headerCount != 0) || (headersCount == _headerCount && _headerCount != 0 && DATA_MIGRATION_STATUS.IS_ERROR_OCCURED))
    //        if ((headersCount < _headerCount) || (headersCount == _headerCount && _headerCount != 0 && DATA_MIGRATION_STATUS.IS_ERROR_OCCURED))
    //        {

    //            var _headerList = await Header
    //                .AsNoTracking()
    //                .ToListAsync();

    //            var _demandList = await DemandKey
    //                                   .AsNoTracking()
    //                                   .ToListAsync();

    //            //Remove Existing Data
    //            _dbContext.Details.RemoveRange(DetailQuery);
    //            var count = await _dbContext.SaveChangesAsync();

    //            _dbContext.Transactions.RemoveRange(TransactionQuery);
    //            count = await _dbContext.SaveChangesAsync();

    //            _dbContext.Ledgers.RemoveRange(LedgerQuery);
    //            count = await _dbContext.SaveChangesAsync();

    //            _dbContext.Headers.RemoveRange(HeadersQuery);
    //            count = await _dbContext.SaveChangesAsync();

    //            //Update Installment data
    //            //await UpdateInstallment_HeaderTable(TranYear);

    //            #region Insert Header Data

    //            List<Header> list = new List<Header>();
    //            //All Data 
    //            foreach (var item in _headerList)
    //            {
    //                DateTime dateTime = (DateTime)item?.ttrndat;

    //                if (!string.IsNullOrWhiteSpace(item.ttrntim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.ttrntim);
    //                    dateTime = dateTime.Add(time);
    //                }

    //                Header header = new Header
    //                {
    //                    BranchCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                    Remarks = item.ttrnrem.Trim(),
    //                    TransactionNumber = item.ttrnnum?.Trim(),
    //                    TransactionDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                    TransactionYear = TranYear,
    //                    Type = item.ttrntyp,
    //                    ReferenceCode = string.IsNullOrWhiteSpace(item?.trefcod.Trim()) ? null : item.trefcod.Trim(),
    //                    Total = (double)item.ttrntot,
    //                    CustomerName = string.IsNullOrWhiteSpace(item?.tcstnam) ? null : item.tcstnam.Trim(),
    //                    CNIC = string.IsNullOrWhiteSpace(item?.tNicNum) ? null : item.tNicNum.Trim(),
    //                    Address = string.IsNullOrWhiteSpace(item?.tadd001.Trim()) ? null : item.tadd001.Trim() + " " + item.tadd002.Trim(),
    //                    MobileNumber = string.IsNullOrWhiteSpace(item?.tmobnum.Trim()) ? null : item.tmobnum.Trim(),
    //                    CashReceived = item.tCshRec,
    //                    InstallmentAmount = item.tInsAmt,
    //                    PromiseDate = item.tPrmDat,
    //                    TotalInstallments = item.tInsNum,
    //                    Subject = string.IsNullOrWhiteSpace(item?.tTrnSub.Trim()) ? null : item.tTrnSub.Trim(),
    //                    CardCharges = item.tCrdChg,
    //                    EmployeeCode = string.IsNullOrWhiteSpace(item?.tempcod.Trim()) ? null : item.tempcod.Trim(),
    //                    ChequeNumber = string.IsNullOrWhiteSpace(item?.tChqNum.Trim()) ? null : item.tChqNum.Trim(),
    //                    TrnId = string.IsNullOrWhiteSpace(item?.ttrnid.Trim()) ? null : item.ttrnid.Trim(),
    //                    BranchCode1 = string.IsNullOrWhiteSpace(item?.tloccod1) ? null : item.tloccod1?.PadLeft(item.tloccod1.Length + 1, '0'),
    //                    FromTransactionNumber = string.IsNullOrWhiteSpace(item?.tbrvnum.Trim()) ? null : item.tbrvnum.Trim(),
    //                    HOCode = string.IsNullOrWhiteSpace(item?.tbnkcod.Trim()) ? null : item.tbnkcod.Trim(),
    //                    ChequeDate = item.tChqDat,
    //                    OrderDate = item.tOrdDat,
    //                    OrderNumber = string.IsNullOrWhiteSpace(item?.tOrdNum.Trim()) ? null : item.tOrdNum.Trim(),
    //                    IssueDate = DateOnly.FromDateTime((DateTime)item.tIssDat),
    //                    IssueNumber = string.IsNullOrWhiteSpace(item?.tissNum.Trim()) ? null : item.tissNum.Trim(),
    //                    SalaryCode = string.IsNullOrWhiteSpace(item?.tSlyCod.Trim()) ? null : item.tSlyCod.Trim(),
    //                    SalaryType = string.IsNullOrWhiteSpace(item?.tslytyp.Trim()) ? null : item.tslytyp.Trim(),
    //                    WelfareAmount = item.twlfamt,
    //                    GroupId = item.tgrpid,
    //                    UniqueCode = string.IsNullOrWhiteSpace(item?.tunqCod.Trim()) ? null : item.tunqCod.Trim(),
    //                    StoreCode = string.IsNullOrWhiteSpace(item?.tStrCod.Trim()) ? null : item.tStrCod.Trim(),
    //                    IsPosted = item.ttrnsts == "Y" ? true : false,
    //                    ReferenceDescription = string.IsNullOrWhiteSpace(item?.tRefDsc.Trim()) ? null : item.tRefDsc.Trim(),

    //                    GSTInv = string.IsNullOrWhiteSpace(item?.tGstInv.Trim()) ? null : item.tGstInv.Trim(),
    //                    InvDate = item.tInvDat,

    //                    Status = (int)Status.Active,
    //                    CreationDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                };
    //                list.Add(header);
    //            }

    //            //Demand Data
    //            foreach (var item in _demandList)
    //            {
    //                DateTime dateTime = (DateTime)item?.ttrndat;

    //                if (!string.IsNullOrWhiteSpace(item.ttrntim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.ttrntim);
    //                    dateTime = dateTime.Add(time);
    //                }

    //                Header header = new Header
    //                {
    //                    BranchCode = item.tloccod?.PadLeft(item.tloccod.Length + 1, '0'),
    //                    Remarks = item.ttrnrem?.Trim(),
    //                    TransactionNumber = item.ttrnnum?.Trim(),
    //                    TransactionDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                    TransactionYear = TranYear,
    //                    Type = TransactionType.DMD,
    //                    Total = (double)item.ttrntot,
    //                    StoreCode = string.IsNullOrWhiteSpace(item.tstrcod?.Trim()) ? null : item.tstrcod?.Trim(),
    //                    Status = (int)Status.Active,
    //                    CreationDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                };
    //                list.Add(header);
    //            }
    //            _dbContext.BulkInsert(list);
    //            _headerList.Clear();

    //            #endregion

    //            #region Insert Transaction and Ledger Data
    //            var _headersList = await HeadersQuery
    //                                    .AsNoTracking()
    //                                    .ToListAsync();

    //            var _allDetailList = await Detail
    //                                       .AsNoTracking()
    //                                       .ToListAsync();

    //            var _allDemandTransactionList = await DemandDetail
    //                                      .AsNoTracking()
    //                                      .ToListAsync();

    //            var _detailDictionary = _allDetailList
    //                                  .GroupBy(item => new
    //                                  {
    //                                      LocCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                                      TrnNum = item.ttrnnum,
    //                                      TrnYear = item.ttrnyer,
    //                                      TrnType = item.ttrntyp
    //                                  })
    //                                  .ToDictionary(group => group.Key, group => group.ToList());

    //            var _demandDictionary = _allDemandTransactionList
    //                                 .GroupBy(item => new
    //                                 {
    //                                     LocCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                                     TrnNum = item.ttrnnum,
    //                                     TrnYear = TranYear,
    //                                     TrnType = item.ttrntyp
    //                                 })
    //                                 .ToDictionary(group => group.Key, group => group.ToList());


    //            List<Transaction> transactions = new();
    //            List<Ledger> ledgers = new();
    //            List<Detail> details = new();
    //            var storeList = await _dbContext.Stores.ToDictionaryAsync(x => x.Code);
    //            var _itemList = await _dbContext.Items.ToDictionaryAsync(x => x.ItemCode);

    //            #region For Opening Balances
    //            var OPENING_BALANCES = _allDetailList.Where(x => x.ttrnnum == null || x.ttrnnum?.Trim() == "");
    //            foreach (var detailItem in OPENING_BALANCES)
    //            {
    //                if (!string.IsNullOrWhiteSpace(detailItem.titmcod?.Trim()))
    //                {
    //                    #region Store Check
    //                    var storeKey = string.IsNullOrWhiteSpace(detailItem.tstrcod.Trim()) ? null : detailItem.tstrcod?.Trim().PadLeft(2, '0');

    //                    if (storeKey == null)
    //                    {
    //                        detailItem.tstrcod = null;
    //                    }
    //                    else if (storeKey != null)
    //                    {
    //                        int? store = int.Parse(detailItem.tstrcod?.Trim());
    //                        if (store == 0)
    //                            detailItem.tstrcod = null;
    //                        else
    //                            detailItem.tstrcod = (store).ToString().PadLeft(2, '0');
    //                    }

    //                    if (detailItem.tstrcod != null && !storeList.ContainsKey(detailItem.tstrcod))
    //                    {
    //                        DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = true;
    //                        throw new Exception("Store Not Exist: " + detailItem.tstrcod);
    //                    }

    //                    if (!string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) && !_itemList.ContainsKey(detailItem.titmcod.Trim()))
    //                    {
    //                        var _itemCode = _itemList.Where(x => x.Value.ItemDescription.ToUpper() == detailItem.ttrndsc.Trim().ToUpper()).FirstOrDefault().Value?.ItemCode;
    //                        if (!string.IsNullOrEmpty(_itemCode))
    //                        {
    //                            detailItem.titmcod = _itemCode;
    //                        }
    //                        else
    //                        {
    //                            DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = true;
    //                            throw new Exception("Item Not Exist: " + detailItem.titmcod);
    //                        }
    //                    }

    //                    #endregion

    //                    transactions.Add(new Transaction
    //                    {
    //                        TransactionYear = TranYear,
    //                        TransactionDate = (DateTime)detailItem.ttrndat,
    //                        Description = Common.Constants.OPENING_STOCK,
    //                        Status = (int)Common.Status.Active,
    //                        CreationDate = (DateTime)detailItem.ttrndat,
    //                        CompanyCode = detailItem.tloccod.PadLeft(detailItem.tloccod.Length + 1, '0'),
    //                        CreditAmount = (double)detailItem.tcrtamt,
    //                        DebitAmount = (double)detailItem.tdbtamt,
    //                        Type = detailItem.ttrntyp,
    //                        TransactionNumber = string.IsNullOrWhiteSpace(detailItem.ttrnnum.Trim()) ? null : detailItem.ttrnnum.Trim(),
    //                        AccountCode = string.IsNullOrWhiteSpace(detailItem.tacccod.Trim()) ? null : detailItem.tacccod.Trim(),
    //                        ReferenceCode = string.IsNullOrWhiteSpace(detailItem.trefcod.Trim()) ? null : detailItem.trefcod.Trim(),
    //                        Quantity = (int)detailItem.titmqnt,
    //                        ItemCode = string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) ? null : detailItem.titmcod.Trim(),
    //                        EmployeeCode = string.IsNullOrWhiteSpace(detailItem.tempcod.Trim()) ? null : detailItem.tempcod.Trim(),
    //                        PurchaseRate = detailItem.tpurrat ?? 0,
    //                        SalemanRate = detailItem.tmanrat,
    //                        ActualRate = detailItem.tactrat,
    //                        AverageRate = detailItem.tavgrat,
    //                        HalafRate = detailItem.thlfrat,
    //                        SaleRate = detailItem.tsalrat,
    //                        FixRate = detailItem.tfixrat,
    //                        LockRate = detailItem.tlckrat,
    //                        RetailRate = detailItem.trtlrat,
    //                        StoreCode = detailItem.tstrcod,
    //                        CashCommission = detailItem.tcshcom == null ? 0 : detailItem.tcshcom,
    //                        FixCommission = detailItem.tfixcom == null ? 0 : detailItem.tfixcom,
    //                    });
    //                }
    //                else
    //                {
    //                    //If the account if of first level then no need to store it.
    //                    if (detailItem.tacccod.Trim().EndsWith("-00-000") || string.IsNullOrEmpty(detailItem.tacccod.Trim()))
    //                        continue;

    //                    //If the account has debit and credit zero then no need to store it
    //                    if (detailItem.tdbtamt == 0 && detailItem.tcrtamt == 0)
    //                        continue;

    //                    ledgers.Add(new Ledger
    //                    {
    //                        TransactionNumber = detailItem.ttrnnum?.Trim(),
    //                        TransactionDate = (DateTime)detailItem.ttrndat,
    //                        CompanyCode = detailItem.tloccod.PadLeft(detailItem.tloccod.Length + 1, '0'),
    //                        CreationDate = (DateTime)detailItem?.ttrndat,
    //                        TransactionYear = TranYear,
    //                        Type = detailItem.ttrntyp,
    //                        AccountCode = string.IsNullOrWhiteSpace(detailItem?.tacccod) ? null : detailItem.tacccod.Trim(),
    //                        ReferenceCode = string.IsNullOrWhiteSpace(detailItem?.trefcod) ? null : detailItem.trefcod.Trim(),
    //                        Description = detailItem.ttrndsc?.Trim(),
    //                        DebitAmount = (double)detailItem.tdbtamt,
    //                        CreditAmount = (double)detailItem.tcrtamt,
    //                        Status = (int)Common.Status.Active,
    //                        InstallmentCode = string.IsNullOrWhiteSpace(detailItem.tinscod) ? null : detailItem.tinscod.Trim(),
    //                        InstallmentAmount = detailItem.tinsamt == null ? 0 : detailItem.tinsamt,
    //                    });
    //                }
    //            }
    //            #endregion

    //            #region Other Data
    //            foreach (var item in _headersList)
    //            {
    //                var key = new
    //                {
    //                    LocCode = item.BranchCode,
    //                    TrnNum = item.TransactionNumber,
    //                    TrnYear = item.TransactionYear,
    //                    TrnType = item.Type
    //                };

    //                if (item.Type == TransactionType.DMD)
    //                {
    //                    if (_demandDictionary.TryGetValue(key, out var _detailList))
    //                    {
    //                        foreach (var detailItem in _detailList)
    //                        {
    //                            #region Store Check
    //                            var storeKey = string.IsNullOrWhiteSpace(detailItem?.tstrcod?.Trim()) ? null : detailItem.tstrcod?.Trim().PadLeft(2, '0');

    //                            if (storeKey == null)
    //                            {
    //                                detailItem.tstrcod = null;
    //                            }
    //                            else if (storeKey != null)
    //                            {
    //                                int? store = int.Parse(detailItem.tstrcod.Trim());
    //                                if (store == 0)
    //                                    detailItem.tstrcod = null;
    //                                else
    //                                    detailItem.tstrcod = (store).ToString().PadLeft(2, '0');
    //                            }

    //                            if (detailItem.tstrcod != null && !storeList.ContainsKey(detailItem.tstrcod))
    //                            {
    //                                DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = true;
    //                                throw new Exception("Store Not Exist: " + detailItem.tstrcod);
    //                            }

    //                            if (!string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) && !_itemList.ContainsKey(detailItem.titmcod.Trim()))
    //                            {
    //                                var _itemCode = _itemList.Where(x => x.Value.ItemDescription.ToUpper() == detailItem.ttrndsc.Trim().ToUpper()).FirstOrDefault().Value?.ItemCode;
    //                                if (!string.IsNullOrEmpty(_itemCode))
    //                                {
    //                                    detailItem.titmcod = _itemCode;
    //                                }
    //                                else
    //                                {
    //                                    DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = true;
    //                                    throw new Exception("Item Not Exist: " + detailItem.titmcod);
    //                                }
    //                            }

    //                            #endregion

    //                            details.Add(new Detail
    //                            {
    //                                HeaderId = item.Id,
    //                                TransactionDate = item.TransactionDate,
    //                                TransactionNumber = detailItem.ttrnnum?.Trim(),
    //                                BranchCode = detailItem.tloccod?.PadLeft(detailItem.tloccod.Length + 1, '0'),
    //                                CreationDate = item.TransactionDate,
    //                                TransactionYear = TranYear,
    //                                Type = detailItem.ttrntyp,

    //                                Description = detailItem.ttrndsc?.Trim(),
    //                                DebitAmount = (double)detailItem.tdbtamt,

    //                                Quantity = (int)detailItem.titmqnt,
    //                                ItemCode = string.IsNullOrWhiteSpace(detailItem.titmcod?.Trim()) ? null : detailItem.titmcod?.Trim(),
    //                                PurchaseRate = detailItem.tpurrat,
    //                                SalemanRate = detailItem.tmanrat,

    //                                StoreCode = string.IsNullOrWhiteSpace(detailItem.tstrcod?.Trim()) ? null : detailItem.tstrcod?.Trim(),

    //                                Status = (int)Common.Status.Active,
    //                            });
    //                        }
    //                    }
    //                }
    //                else
    //                {
    //                    if (_detailDictionary.TryGetValue(key, out var _detailList))
    //                    {
    //                        foreach (var detailItem in _detailList)
    //                        {
    //                            #region Store Check
    //                            var storeKey = string.IsNullOrWhiteSpace(detailItem?.tstrcod?.Trim()) ? null : detailItem.tstrcod?.Trim().PadLeft(2, '0');

    //                            if (storeKey == null)
    //                            {
    //                                detailItem.tstrcod = null;
    //                            }
    //                            else if (storeKey != null)
    //                            {
    //                                int? store = int.Parse(detailItem.tstrcod.Trim());
    //                                if (store == 0)
    //                                    detailItem.tstrcod = null;
    //                                else
    //                                    detailItem.tstrcod = (store).ToString().PadLeft(2, '0');
    //                            }

    //                            if (detailItem.tstrcod != null && !storeList.ContainsKey(detailItem.tstrcod))
    //                            {
    //                                DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = true;
    //                                throw new Exception("Store Not Exist: " + detailItem.tstrcod);
    //                            }

    //                            if (!string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) && !_itemList.ContainsKey(detailItem.titmcod.Trim()))
    //                            {
    //                                var _itemCode = _itemList.Where(x => x.Value.ItemDescription.ToUpper() == detailItem.ttrndsc.Trim().ToUpper()).FirstOrDefault().Value?.ItemCode;
    //                                if (!string.IsNullOrEmpty(_itemCode))
    //                                {
    //                                    detailItem.titmcod = _itemCode;
    //                                }
    //                                else
    //                                {
    //                                    DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = true;
    //                                    throw new Exception("Item Not Exist: " + detailItem.titmcod);
    //                                }
    //                            }

    //                            #endregion

    //                            if (!string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) && detailItem.ttrntyp != TransactionType.ORD && detailItem.ttrntyp != TransactionType.SOR)
    //                            {
    //                                transactions.Add(new Transaction
    //                                {
    //                                    HeaderId = item.Id,
    //                                    Status = (int)Common.Status.Active,
    //                                    TransactionDate = item.TransactionDate,
    //                                    CreationDate = item.TransactionDate,
    //                                    CompanyCode = detailItem.tloccod.PadLeft(detailItem.tloccod.Length + 1, '0'),
    //                                    CreditAmount = (double)detailItem.tcrtamt,
    //                                    DebitAmount = (double)detailItem.tdbtamt,
    //                                    Description = string.IsNullOrWhiteSpace(detailItem.ttrndsc.Trim()) ? null : detailItem.ttrndsc.Trim(),
    //                                    Type = detailItem.ttrntyp,
    //                                    TransactionYear = string.IsNullOrWhiteSpace(detailItem.ttrnyer.Trim()) ? null : detailItem.ttrnyer.Trim(),
    //                                    TransactionNumber = string.IsNullOrWhiteSpace(detailItem.ttrnnum.Trim()) ? null : detailItem.ttrnnum.Trim(),
    //                                    AccountCode = string.IsNullOrWhiteSpace(detailItem.tacccod.Trim()) ? null : detailItem.tacccod.Trim(),
    //                                    ReferenceCode = string.IsNullOrWhiteSpace(detailItem.trefcod.Trim()) ? null : detailItem.trefcod.Trim(),
    //                                    Quantity = (int)detailItem.titmqnt,
    //                                    ItemCode = string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) ? null : detailItem.titmcod.Trim(),
    //                                    ItemSerial = string.IsNullOrWhiteSpace(detailItem.titmser.Trim()) ? null : detailItem.titmser.Trim(),
    //                                    EmployeeCode = string.IsNullOrWhiteSpace(detailItem.tempcod.Trim()) ? null : detailItem.tempcod.Trim(),
    //                                    PurchaseRate = detailItem.tpurrat ?? 0,
    //                                    SalemanRate = detailItem.tmanrat,
    //                                    ActualRate = detailItem.tactrat,
    //                                    AverageRate = detailItem.tavgrat,
    //                                    HalafRate = detailItem.thlfrat,
    //                                    SaleRate = detailItem.tsalrat,
    //                                    FixRate = detailItem.tfixrat,
    //                                    LockRate = detailItem.tlckrat,
    //                                    RetailRate = detailItem.trtlrat,
    //                                    TaxAmount = (double)detailItem.ttaxamt,
    //                                    StoreCode = detailItem.tstrcod,
    //                                    CashCommission = detailItem.tcshcom == null ? 0 : detailItem.tcshcom,
    //                                    FixCommission = detailItem.tfixcom == null ? 0 : detailItem.tfixcom,
    //                                    OrderDate = detailItem.torddat,
    //                                    OrderNumber = string.IsNullOrWhiteSpace(detailItem?.tordnum.Trim()) ? null : detailItem.tordnum.Trim(),

    //                                    FurtherTax = (double)detailItem.tfurtax,
    //                                    DiscountAmount = (double)detailItem.tdisamt,
    //                                    IncomeTax = (double)detailItem.tinctax,
    //                                });
    //                            }
    //                            else if (!string.IsNullOrEmpty(detailItem.tacccod.Trim()))
    //                            {
    //                                //If the account if of first level then no need to store it.
    //                                if (detailItem.tacccod.Trim().EndsWith("-00-000") || string.IsNullOrEmpty(detailItem.tacccod.Trim()))
    //                                    continue;

    //                                //If the account has debit and credit zero then no need to store it
    //                                if (detailItem.tdbtamt == 0 && detailItem.tcrtamt == 0)
    //                                    continue;

    //                                ledgers.Add(new Ledger
    //                                {
    //                                    HeaderId = item.Id,
    //                                    TransactionDate = item.TransactionDate,
    //                                    TransactionNumber = detailItem.ttrnnum?.Trim(),
    //                                    CompanyCode = detailItem.tloccod.PadLeft(detailItem.tloccod.Length + 1, '0'),
    //                                    CreationDate = item.TransactionDate,
    //                                    TransactionYear = TranYear,
    //                                    Type = detailItem.ttrntyp,
    //                                    AccountCode = string.IsNullOrWhiteSpace(detailItem?.tacccod) ? null : detailItem.tacccod.Trim(),
    //                                    ReferenceCode = string.IsNullOrWhiteSpace(detailItem?.trefcod) ? null : detailItem.trefcod.Trim(),
    //                                    Description = detailItem.ttrndsc?.Trim(),
    //                                    DebitAmount = (double)detailItem.tdbtamt,
    //                                    CreditAmount = (double)detailItem.tcrtamt,
    //                                    TransactionStatus = string.IsNullOrWhiteSpace(detailItem?.ttrnsts) ? null : detailItem.ttrnsts.Trim(),
    //                                    ReceiptNumber = string.IsNullOrWhiteSpace(detailItem?.trctnum) ? null : detailItem.trctnum.Trim(),

    //                                    ChequeNumber = string.IsNullOrWhiteSpace(detailItem?.tchqnum) ? null : detailItem.tchqnum.Trim(),
    //                                    ChequeDate = detailItem?.tchqdat == DateTime.MinValue ? null : DateOnly.FromDateTime((DateTime)detailItem.tchqdat),

    //                                    TaxPercentage = (double)detailItem.ttaxprc,
    //                                    GrossAmount = (double)detailItem.tgrsamt,
    //                                    TaxAmount = (double)detailItem.ttaxamt,
    //                                    NetAmount = (double)detailItem.tnetamt,

    //                                    Status = (int)Common.Status.Active,
    //                                    InstallmentCode = string.IsNullOrWhiteSpace(detailItem.tinscod) ? null : detailItem.tinscod.Trim(),
    //                                    InstallmentAmount = detailItem.tinsamt == null ? 0 : detailItem.tinsamt,

    //                                    EmployeeCode = string.IsNullOrWhiteSpace(detailItem?.tempcod) ? null : detailItem.tempcod?.Trim(),
    //                                    BranchCode1 = string.IsNullOrWhiteSpace(detailItem?.tloccod1) ? null : detailItem.tloccod1?.PadLeft(detailItem.tloccod1.Length + 1, '0'),
    //                                    SalaryAmount = (double)detailItem?.tempsal,

    //                                    BankAccount = string.IsNullOrWhiteSpace(detailItem?.tbnkacc) ? null : detailItem.tbnkacc.Trim(),
    //                                    AccountTitle = string.IsNullOrWhiteSpace(detailItem?.taccttl) ? null : detailItem.taccttl.Trim(),
    //                                });
    //                            }
    //                            else
    //                            {
    //                                details.Add(new Detail
    //                                {
    //                                    HeaderId = item.Id,
    //                                    TransactionDate = item.TransactionDate,
    //                                    TransactionNumber = detailItem.ttrnnum?.Trim(),
    //                                    BranchCode = detailItem.tloccod.PadLeft(detailItem.tloccod.Length + 1, '0'),
    //                                    CreationDate = item.TransactionDate,
    //                                    TransactionYear = TranYear,
    //                                    Type = detailItem.ttrntyp,
    //                                    AccountCode = string.IsNullOrWhiteSpace(detailItem?.tacccod) ? null : detailItem.tacccod.Trim(),
    //                                    ReferenceCode = string.IsNullOrWhiteSpace(detailItem?.trefcod) ? null : detailItem.trefcod.Trim(),
    //                                    Description = detailItem.ttrndsc?.Trim(),
    //                                    DebitAmount = (double)detailItem.tdbtamt,
    //                                    CreditAmount = (double)detailItem.tcrtamt,
    //                                    EmployeeCode = string.IsNullOrWhiteSpace(detailItem?.tempcod) ? null : detailItem.tempcod.Trim(),
    //                                    EmployeeDay = detailItem?.tempday,
    //                                    SalaryAmount = detailItem?.tempsal,
    //                                    TaxAmount = (double)detailItem?.ttaxamt,
    //                                    IncentiveAmount = detailItem?.tincamt,
    //                                    OverTime = detailItem?.tovrtim,
    //                                    GrossAmount = detailItem?.tgrsamt,
    //                                    LoanDeduction = detailItem?.tlonded,
    //                                    NetAmount = (double)detailItem?.tnetamt,
    //                                    AdvanceAmount = detailItem?.tadvamt,
    //                                    EOBAmount = detailItem?.teobamt,

    //                                    Quantity = (int)detailItem.titmqnt,
    //                                    ItemCode = string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) ? null : detailItem.titmcod.Trim(),
    //                                    PurchaseRate = detailItem.tpurrat,
    //                                    SalemanRate = detailItem.tmanrat,
    //                                    ActualRate = detailItem.tactrat,
    //                                    HalafRate = detailItem.thlfrat,
    //                                    SaleRate = detailItem.tsalrat,
    //                                    FixRate = detailItem.tfixrat,
    //                                    LockRate = detailItem.tlckrat,
    //                                    RetailRate = detailItem.trtlrat,

    //                                    Status = (int)Common.Status.Active,
    //                                });
    //                            }
    //                        }
    //                    }
    //                }
    //            }
    //            #endregion

    //            await _dbContext.BulkInsertAsync(transactions);
    //            await _dbContext.BulkInsertAsync(ledgers);
    //            await _dbContext.BulkInsertAsync(details);


    //            DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = false;
    //            #endregion
    //        }

    //        //Becauase it is containing alot of data....
    //        await UpdateOldLogTable();

    //        return 0;
    //    }


    //    public async Task<int> UpdateHeaderDataFromTestingDatabase(string TranYear)
    //    {
    //        if (IsJobRunning("UpdateHeaderDataFromTestingDatabase")) return 0;

    //        #region QueryFactoryArea
    //        var HeadersQuery_OldDB = _dbContext2.Headers
    //           .AsNoTracking()
    //           .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);

    //        var DetailsQuery_OldDB = _dbContext2.Details
    //           .AsNoTracking()
    //           .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);

    //        var LedgersQuery_OldDB = _dbContext2.Ledgers
    //           .AsNoTracking()
    //           .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);

    //        var TransactionsQuery_OldDB = _dbContext2.Transactions
    //           .AsNoTracking()
    //           .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);


    //        var HeadersQuery_CurrentDB = _dbContext.Headers
    //            .AsNoTracking()
    //            .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);

    //        var DetailsQuery_CurrentDB = _dbContext.Details
    //          .AsNoTracking()
    //           .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);

    //        var LedgersQuery_CurrentDB = _dbContext.Ledgers
    //           .AsNoTracking()
    //           .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);

    //        var TransactionsQuery_CurrentDB = _dbContext.Transactions
    //           .AsNoTracking()
    //           .Where(x => x.TransactionDate.Date >= _FinancialYear.GetStartingDate(TranYear).Date && x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date && x.TransactionYear == TranYear);

    //        #endregion

    //        var headersCount_oldData = await HeadersQuery_OldDB.CountAsync();
    //        var headersCount_currentDB = await HeadersQuery_CurrentDB.CountAsync();

    //        if ((headersCount_currentDB < headersCount_oldData))
    //        {

    //            var Headers_OldData = await HeadersQuery_OldDB.ToListAsync();

    //            //Remove Existing Data
    //            _dbContext.Details.RemoveRange(DetailsQuery_CurrentDB);
    //            var count = await _dbContext.SaveChangesAsync();

    //            _dbContext.Transactions.RemoveRange(TransactionsQuery_CurrentDB);
    //            count = await _dbContext.SaveChangesAsync();

    //            _dbContext.Ledgers.RemoveRange(LedgersQuery_CurrentDB);
    //            count = await _dbContext.SaveChangesAsync();

    //            _dbContext.Headers.RemoveRange(HeadersQuery_CurrentDB);
    //            count = await _dbContext.SaveChangesAsync();

    //            foreach (var header in Headers_OldData)
    //            {
    //                header.Id = 0;
    //            }

    //            await _dbContext.BulkInsertAsync(Headers_OldData);

    //            var Headers_CurrentData = await HeadersQuery_CurrentDB.ToListAsync();

    //            var Details_Data = await DetailsQuery_OldDB
    //                                           .AsNoTracking()
    //                                           .ToListAsync();

    //            var Details_Data_Dictionary = Details_Data
    //                                            .GroupBy(item => new
    //                                            {
    //                                                LocCode = item.BranchCode,
    //                                                TrnNum = item.TransactionNumber,
    //                                                TrnYear = TranYear,
    //                                                TrnType = item.Type
    //                                            })
    //                                            .ToDictionary(group => group.Key, group => group.ToList());

    //            var Ledgers_Data = await LedgersQuery_OldDB
    //                                           .AsNoTracking()
    //                                           .ToListAsync();

    //            var Ledgers_Data_Dictionary = Ledgers_Data
    //                                            .GroupBy(item => new
    //                                            {
    //                                                LocCode = item.CompanyCode,
    //                                                TrnNum = item.TransactionNumber,
    //                                                TrnYear = TranYear,
    //                                                TrnType = item.Type
    //                                            })
    //                                            .ToDictionary(group => group.Key, group => group.ToList());

    //            var Transactions_Data = await TransactionsQuery_OldDB
    //                                           .AsNoTracking()
    //                                           .ToListAsync();

    //            var Transactions_Data_Dictionary = Transactions_Data
    //                                            .GroupBy(item => new
    //                                            {
    //                                                LocCode = item.CompanyCode,
    //                                                TrnNum = item.TransactionNumber,
    //                                                TrnYear = TranYear,
    //                                                TrnType = item.Type
    //                                            })
    //                                            .ToDictionary(group => group.Key, group => group.ToList());

    //            List<Transaction> transactions = new();
    //            List<Ledger> ledgers = new();
    //            List<Detail> details = new();

    //            #region INSERTING OPENING BALANCES
    //            transactions.AddRange(Transactions_Data.Where(x => x.TransactionNumber == null));
    //            ledgers.AddRange(Ledgers_Data.Where(x => x.TransactionNumber == null));
    //            #endregion

    //            foreach (var header in Headers_CurrentData)
    //            {
    //                var key = new
    //                {
    //                    LocCode = header.BranchCode,
    //                    TrnNum = header.TransactionNumber,
    //                    TrnYear = header.TransactionYear,
    //                    TrnType = header.Type
    //                };


    //                if (Details_Data_Dictionary.TryGetValue(key, out var _detailList))
    //                {
    //                    foreach (var item in _detailList)
    //                    {
    //                        item.Id = 0;
    //                        item.HeaderId = header.Id;
    //                    }

    //                    details.AddRange(_detailList);
    //                }

    //                if (Ledgers_Data_Dictionary.TryGetValue(key, out var _ledgerList))
    //                {
    //                    foreach (var item in _ledgerList)
    //                    {
    //                        item.Id = 0;
    //                        item.HeaderId = header.Id;
    //                    }

    //                    ledgers.AddRange(_ledgerList);
    //                }

    //                if (Transactions_Data_Dictionary.TryGetValue(key, out var _transactionList))
    //                {
    //                    foreach (var item in _transactionList)
    //                    {
    //                        item.Id = 0;
    //                        item.HeaderId = header.Id;
    //                    }

    //                    transactions.AddRange(_transactionList);
    //                }
    //            }

    //            await _dbContext.BulkInsertAsync(transactions);
    //            await _dbContext.BulkInsertAsync(ledgers);
    //            await _dbContext.BulkInsertAsync(details);

    //        }
    //        return 0;
    //    }

    //    public async Task<int> UpdateInstallment_HeaderTable(string TranYear)
    //    {
    //        if (IsJobRunning("UpdateInstallment_HeaderTable")) return 0;

    //        if (!await HeaderTableStabilityCheck()) return 0;
    //        if (!await DetailTableStabilityCheck()) return 0;

    //        #region QueryFactoryArea
    //        var Installment_Detail = _dbContextOld.Detail
    //       .Where(x => !string.IsNullOrEmpty(x.tinscod) && x.tinsamt != 0);

    //        var Installment_Header = _dbContextOld.Header
    //        .Where(x => x.trefcod.StartsWith(SaleCode.Installment) && x.ttrntot != 0);

    //        var Installment_HeadersQuery = _dbContext.Installment_Headers.Where(x => x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date);
    //        var Installment_DetailQuery = _dbContext.Installment_Details.Where(x => x.TransactionDate.Date <= _FinancialYear.GetEndingDate(TranYear).Date);
    //        #endregion

    //        var headersCount = await Installment_HeadersQuery.CountAsync();
    //        var _headerCount = await Installment_Header.GroupBy(x => new { x.trefcod, x.tloccod, x.ttrntyp, x.ttrnyer })
    //                        .Select(g => g.OrderBy(x => x.trefcod).Last())
    //                        .CountAsync();

    //        if ((headersCount != _headerCount && _headerCount != 0))
    //        {
    //            var _headerList = (await Installment_Header
    //                                .AsNoTracking()
    //                                .ToListAsync())
    //                                .GroupBy(x => new { x.trefcod, x.tloccod, x.ttrntyp, x.ttrnyer })
    //                                .Select(g => g.OrderBy(x => x.trefcod).Last()).ToList();

    //            ////Remove Existing Data
    //            //string tableName = "Installment_Details";
    //            //string sqlQuery = $"TRUNCATE TABLE \"{tableName}\";";
    //            //await _dbContext.Database.ExecuteSqlRawAsync(sqlQuery);

    //            _dbContext.Installment_Details.RemoveRange(Installment_DetailQuery);
    //            var count = await _dbContext.SaveChangesAsync();

    //            _dbContext.Installment_Headers.RemoveRange(Installment_HeadersQuery);
    //            count = await _dbContext.SaveChangesAsync();

    //            #region Insert Header Data

    //            List<Installment_Header> list = new List<Installment_Header>();
    //            foreach (var item in _headerList)
    //            {
    //                DateTime dateTime = (DateTime)item?.ttrndat;

    //                if (!string.IsNullOrWhiteSpace(item.ttrntim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.ttrntim);
    //                    dateTime = dateTime.Add(time);
    //                }

    //                Installment_Header installment_header = new Installment_Header
    //                {
    //                    BranchCode = item.tloccod.PadLeft(item.tloccod.Length + 1, '0'),
    //                    Remarks = item.ttrnrem.Trim(),
    //                    TransactionNumber = item.ttrnnum?.Trim(),
    //                    TransactionDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                    TransactionYear = item.ttrnyer,
    //                    Type = item.ttrntyp,
    //                    ReferenceCode = string.IsNullOrWhiteSpace(item?.trefcod.Trim()) ? null : item.trefcod.Trim(),
    //                    Total = (double)item.ttrntot,
    //                    CustomerName = string.IsNullOrWhiteSpace(item?.tcstnam) ? null : item.tcstnam.Trim(),
    //                    Address = string.IsNullOrWhiteSpace(item?.tadd001.Trim()) ? null : item.tadd001.Trim() + " " + item.tadd002.Trim(),
    //                    MobileNumber = string.IsNullOrWhiteSpace(item?.tmobnum.Trim()) ? null : item.tmobnum.Trim(),
    //                    CashReceived = item.tCshRec,
    //                    InstallmentAmount = item.tInsAmt,
    //                    PromiseDate = item.tPrmDat,
    //                    TotalInstallments = item.tInsNum,
    //                    EmployeeCode = string.IsNullOrWhiteSpace(item?.tempcod.Trim()) ? null : item.tempcod.Trim(),
    //                    Status = (int)Status.Active,
    //                    CreationDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                };
    //                list.Add(installment_header);
    //            }
    //            await _dbContext.BulkInsertAsync(list);
    //            _headerList.Clear();

    //            #endregion

    //            #region Insert Details and Ledger Data
    //            var _allDetailList = await Installment_Detail
    //                                       .AsNoTracking()
    //                                       .ToListAsync();

    //            List<Installment_Detail> installmentDetail = new();
    //            var storeList = await _dbContext.Stores.ToDictionaryAsync(x => x.Code);
    //            var _itemList = await _dbContext.Items.ToDictionaryAsync(x => x.ItemCode);

    //            #region Other Data
    //            foreach (var detailItem in _allDetailList)
    //            {
    //                installmentDetail.Add(new Installment_Detail
    //                {
    //                    Status = (int)Common.Status.Active,
    //                    TransactionDate = (DateTime)detailItem.ttrndat,
    //                    CreationDate = (DateTime)detailItem.ttrndat,
    //                    CompanyCode = detailItem.tloccod.PadLeft(detailItem.tloccod.Length + 1, '0'),
    //                    CreditAmount = (double)detailItem.tcrtamt,
    //                    DebitAmount = (double)detailItem.tdbtamt,
    //                    Description = string.IsNullOrWhiteSpace(detailItem.ttrndsc.Trim()) ? null : detailItem.ttrndsc.Trim(),
    //                    Type = detailItem.ttrntyp,
    //                    TransactionYear = string.IsNullOrWhiteSpace(detailItem.ttrnyer.Trim()) ? null : detailItem.ttrnyer.Trim(),
    //                    TransactionNumber = string.IsNullOrWhiteSpace(detailItem.ttrnnum.Trim()) ? null : detailItem.ttrnnum.Trim(),
    //                    AccountCode = string.IsNullOrWhiteSpace(detailItem.tacccod.Trim()) ? null : detailItem.tacccod.Trim(),
    //                    ReferenceCode = string.IsNullOrWhiteSpace(detailItem.trefcod.Trim()) ? null : detailItem.trefcod.Trim(),
    //                    Quantity = (int)detailItem.titmqnt,
    //                    ItemCode = string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) ? null : detailItem.titmcod.Trim(),
    //                    EmployeeCode = string.IsNullOrWhiteSpace(detailItem.tempcod.Trim()) ? null : detailItem.tempcod.Trim(),
    //                    PurchaseRate = detailItem.tpurrat,
    //                    SalemanRate = detailItem.tmanrat,
    //                    ActualRate = detailItem.tactrat,
    //                    HalafRate = detailItem.thlfrat,
    //                    SaleRate = detailItem.tsalrat,
    //                    FixRate = detailItem.tfixrat,
    //                    LockRate = detailItem.tlckrat,
    //                    RetailRate = detailItem.trtlrat,
    //                    StoreCode = string.IsNullOrWhiteSpace(detailItem.tstrcod?.Trim()) ? null : detailItem.tstrcod.Trim(),
    //                    CashCommission = detailItem.tcshcom == null ? 0 : detailItem.tcshcom,
    //                    FixCommission = detailItem.tfixcom == null ? 0 : detailItem.tfixcom,
    //                    InstallmentCode = string.IsNullOrWhiteSpace(detailItem.tinscod) ? null : detailItem.tinscod.Trim(),
    //                    InstallmentAmount = detailItem.tinsamt == null ? 0 : detailItem.tinsamt,
    //                    TransactionStatus = string.IsNullOrWhiteSpace(detailItem?.ttrnsts) ? null : detailItem.ttrnsts.Trim(),
    //                });
    //            }
    //            #endregion

    //            await _dbContext.BulkInsertAsync(installmentDetail);
    //            #endregion
    //        }
    //        return 0;
    //    }

    //    public async Task<int> UpdateCommission_Table(string TranYear)
    //    {
    //        if (IsJobRunning("UpdateCommission_Table")) return 0;

    //        if (!await HeaderTableStabilityCheck()) return 0;
    //        if (!await DetailTableStabilityCheck()) return 0;

    //        #region QueryFactoryArea
    //        var Old_Commission_Detail = _dbContextOld.Comtran
    //                                              .Where(x => x.ttrndat.Value.Date >= _FinancialYear.GetStartingDate(TranYear).Date &&
    //                                                          x.ttrndat.Value.Date <= _FinancialYear.GetEndingDate(TranYear).Date);

    //        var Old_Commission_Header = _dbContextOld.Comkey
    //                                             .Where(x => x.ttrndat.Value.Date >= _FinancialYear.GetStartingDate(TranYear).Date &&
    //                                                         x.ttrndat.Value.Date <= _FinancialYear.GetEndingDate(TranYear).Date);

    //        var Commission_HeadersQuery = _dbContext.CommissionHeaders;
    //        var Commission_DetailQuery = _dbContext.CommissionDetails;
    //        #endregion

    //        var newComHeadersCount = await Commission_HeadersQuery.CountAsync();
    //        var _oldComHeaderCount = await Old_Commission_Header.CountAsync();

    //        if ((newComHeadersCount != _oldComHeaderCount && _oldComHeaderCount != 0))
    //        {
    //            var _OldComHeaderList = await Old_Commission_Header
    //                                    .AsNoTracking()
    //                                    .ToListAsync();

    //            _dbContext.CommissionDetails.RemoveRange(Commission_DetailQuery);
    //            var count = await _dbContext.SaveChangesAsync();

    //            _dbContext.CommissionHeaders.RemoveRange(Commission_HeadersQuery);
    //            count = await _dbContext.SaveChangesAsync();

    //            #region Insert Header Data

    //            List<CommissionHeader> list = new List<CommissionHeader>();
    //            foreach (var item in _OldComHeaderList)
    //            {
    //                DateTime dateTime = (DateTime)item?.ttrndat;

    //                if (!string.IsNullOrWhiteSpace(item.ttrntim?.Trim()))
    //                {
    //                    var time = TimeSpan.Parse(item?.ttrntim);
    //                    dateTime = dateTime.Add(time);
    //                }

    //                CommissionHeader commission_header = new CommissionHeader
    //                {
    //                    Remarks = item.ttrnrem.Trim(),
    //                    TransactionYear = TranYear,
    //                    TransactionNumber = item.ttrnnum?.Trim(),
    //                    TransactionDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                    Type = item.ttrntyp,
    //                    Status = (int)Status.Active,
    //                    CreationDate = dateTime.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours),
    //                };
    //                list.Add(commission_header);
    //            }
    //            await _dbContext.BulkInsertAsync(list);
    //            _OldComHeaderList.Clear();

    //            #endregion

    //            #region Insert Details Data
    //            var _comHeadersList = await Commission_HeadersQuery
    //                                     .AsNoTracking()
    //                                     .ToListAsync();

    //            var _oldComDetailList = await Old_Commission_Detail
    //                                       .AsNoTracking()
    //                                       .ToListAsync();

    //            var _oldComDetailDictionary = _oldComDetailList
    //                                     .GroupBy(item => new
    //                                     {
    //                                         TrnNum = item.ttrnnum,
    //                                         TrnType = item.ttrntyp
    //                                     })
    //                                     .ToDictionary(group => group.Key, group => group.ToList());

    //            List<CommissionDetail> commissionDetail = new();
    //            var _itemList = await _dbContext.Items.ToDictionaryAsync(x => x.ItemCode);

    //            #region Other Data
    //            foreach (var item in _comHeadersList)
    //            {
    //                var key = new
    //                {
    //                    TrnNum = item.TransactionNumber,
    //                    TrnType = item.Type
    //                };


    //                if (_oldComDetailDictionary.TryGetValue(key, out var _detailList))
    //                {
    //                    foreach (var detailItem in _detailList)
    //                    {
    //                        if (!string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) && !_itemList.ContainsKey(detailItem.titmcod.Trim()))
    //                        {
    //                            var _itemCode = _itemList.Where(x => x.Value.ItemCode.ToUpper() == detailItem.titmcod.Trim().ToUpper()).FirstOrDefault().Value?.ItemCode.Trim();
    //                            if (!string.IsNullOrEmpty(_itemCode))
    //                            {
    //                                detailItem.titmcod = _itemCode;
    //                            }
    //                            else
    //                            {
    //                                //DATA_MIGRATION_STATUS.IS_ERROR_OCCURED = true;
    //                                //throw new Exception("Item Not Exist: " + detailItem.titmcod);
    //                                detailItem.titmcod = null;
    //                            }
    //                        }

    //                        commissionDetail.Add(new CommissionDetail
    //                        {
    //                            CommissionHeaderId = item.Id,
    //                            Status = (int)Common.Status.Active,
    //                            TransactionDate = (DateTime)detailItem.ttrndat,
    //                            CreationDate = (DateTime)detailItem.ttrndat,
    //                            Amount = (double)detailItem.tcomamt,
    //                            Type = detailItem.ttrntyp,
    //                            TransactionNumber = string.IsNullOrWhiteSpace(detailItem.ttrnnum.Trim()) ? null : detailItem.ttrnnum.Trim(),
    //                            ItemCode = detailItem.titmcod != null ? string.IsNullOrWhiteSpace(detailItem.titmcod.Trim()) ? null : detailItem.titmcod.Trim() : null,
    //                        });
    //                    }
    //                }
    //            }
    //            #endregion

    //            await _dbContext.BulkInsertAsync(commissionDetail);
    //            #endregion
    //        }
    //        return 0;
    //    }

    //    public async Task<int> DatabaseBackupTask(DatabaseBackupVM backupVM)
    //    {
    //        if (IsJobRunning("DatabaseBackupTask")) return 0;

    //        DateTime currentTime = _DateTime.Now();

    //        // Create folder hierarchy
    //        string yearFolder = Path.Combine(backupVM.BackupBasePath, currentTime.ToString("yyyy"));
    //        string monthFolder = Path.Combine(yearFolder, currentTime.ToString("MM-MMM"));
    //        string dayFolder = Path.Combine(monthFolder, currentTime.ToString("dd"));

    //        if (!Directory.Exists(dayFolder))
    //        {
    //            Directory.CreateDirectory(dayFolder);
    //        }

    //        string pgDumpPath = @"C:\Program Files\PostgreSQL\17\bin\pg_dump.exe";
    //        string backupFilePath = Path.Combine(dayFolder, $"{currentTime.ToString("dd_MM_yyyy_HH_mm")}_{backupVM.DatabaseName}");

    //        //if (!Directory.Exists(backupVM.BackupBasePath))
    //        //{
    //        //    Directory.CreateDirectory(backupVM.BackupBasePath);
    //        //}
    //        ////string pgDumpPath = @"C:\Program Files\pgAdmin 4\v7\runtime\pg_dump.exe";
    //        //string pgDumpPath = @"C:\Program Files\PostgreSQL\16\bin\pg_dump.exe";
    //        //string backupFilePath = backupVM.BackupBasePath + "\\" + backupVM.DatabaseName + "_" + _DateTime.Now().ToString("dd_M_yyyy_HHmm");

    //        // Build the pg_dump command string
    //        string arguments = $"--dbname=postgresql://{backupVM.Username}:{backupVM.Password}@{backupVM.Server}/{backupVM.DatabaseName} -Fc --file={backupFilePath}";

    //        // Execute pg_dump command
    //        var processStartInfo = new ProcessStartInfo
    //        {
    //            FileName = pgDumpPath,
    //            Arguments = arguments,
    //            RedirectStandardOutput = true,
    //            RedirectStandardError = true,
    //            RedirectStandardInput = true, // Redirect standard input
    //            CreateNoWindow = true,
    //            UseShellExecute = false
    //        };

    //        using (var process = new Process { StartInfo = processStartInfo })
    //        {
    //            process.Start();
    //            process.WaitForExit();

    //            // Check if the process exited successfully
    //            if (process.ExitCode == 0)
    //            {
    //                return 0;
    //            }
    //            else
    //            {
    //                throw new Exception(process.StandardError.ReadToEnd());
    //            }
    //        }
    //    }

    //    public async Task<int> RandomMethod()
    //    {
    //        //var allCategoriesData = await _dbContext.Categories.Where(x => !string.IsNullOrEmpty(x.TypeCode)).ToDictionaryAsync(x => x.Code);

    //        //var allItemsData = await _dbContext.Items.Where(x => !string.IsNullOrEmpty(x.ItemCode)).ToListAsync();

    //        //var changes = 0;

    //        //foreach (var item in allItemsData)
    //        //{
    //        //    if(!string.IsNullOrEmpty(item.CategoryCode) && allCategoriesData.ContainsKey(item.CategoryCode))
    //        //    {
    //        //        if(item.TypeCode != allCategoriesData[item.CategoryCode].TypeCode)
    //        //        {
    //        //            item.TypeCode = allCategoriesData[item.CategoryCode].TypeCode;
    //        //            changes++;
    //        //        }
    //        //    }
    //        //}

    //        //var _result = await _dbContext.SaveChangesAsync();

    //        //return _result;

    //        #region Update Rates in Item Issues
    //        //Background: While Working on Cost Sheet, We've comment out some code which is used to set rates in Demands
    //        //So now We need to add rates on that Item Issue

    //        var itemIssueData = await _dbContext.Transactions.Where(x => x.Type == TransactionType.ISS && x.CompanyCode == Constants.HEADOFFICE && x.ActualRate == null).ToListAsync();

    //        var itemData = await _dbContext.Items.ToDictionaryAsync(x => x.ItemCode);

    //        var rateDifferentProducts = 0;

    //        foreach (var ItemIssue in itemIssueData)
    //        {
    //            ItemIssue.PurchaseRate = itemData[ItemIssue.ItemCode].PurchaseRate ?? 0;
    //            ItemIssue.SaleRate = itemData[ItemIssue.ItemCode].RetailRate;
    //            ItemIssue.ActualRate = itemData[ItemIssue.ItemCode].ActualRate;
    //            ItemIssue.FixRate = itemData[ItemIssue.ItemCode].FixRate;

    //        }

    //        var _result = await _dbContext.SaveChangesAsync();

    //        var _rateDifferentProducts = 0;

    //        return 0;
    //        #endregion
    //    }
    //}

}
