using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class BranchRepo : IBranchRepo
    {
        private DbContext _dbContext;
        //private DbContextOld _dbContextOld;

        public BranchRepo(DbContext dbContext/*, DbContextOld dbContextOld*/)
        {
            _dbContext = dbContext;
            //_dbContextOld = dbContextOld;
        }

        public async Task<Branch> GetBranchByCode(string code)
        {
            return await _dbContext.Branches
                .Include(x => x.Zone)
                .Where(x => x.Code == code)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<Branch> GetBranchByName(string name)
        {
            return await _dbContext.Branches
                .Include(x => x.Zone)
                .Where(x => x.Name == name)
                .AsNoTracking()
                .FirstOrDefaultAsync();
        }

        public async Task<List<Branch>> GetBranchesByZoneCode(string code)
        {
            if (Common.Roles.SuperAdmin == Common.UserSession.UserRole)
            {
                return await _dbContext.Branches
                 .Where(x => x.ZoneCode == code)
                 .AsNoTracking()
                 .ToListAsync();
            }

            return await _dbContext.UserBranches
               .Where(x => x.UserId == Common.UserSession.UserID)
               .Where(x => x.Branch.Status != (int)Common.Status.NotActive)
               .Where(x => x.Branch.Zone.Status != (int)Common.Status.NotActive)
               .Where(x => x.Branch.Zone.Code == code)
               .Select(x => x.Branch)
               .AsNoTracking()
               .ToListAsync();
        }
        public async Task<List<BranchVM>> GetBranchListForAdmin()
        {
            //ChangeLogs is a value-converted JSON column, so it cannot be projected
            //inside the query. Read the raw column, then map it in memory.
            var _branches = await _dbContext.Branches
                .Include(x => x.Zone)
                .AsNoTracking()
                .OrderBy(x => x.Code)
                .Select(x => new
                {
                    x.Code,
                    x.Name,
                    x.Description,
                    Zone = x.Zone.Description,
                    x.ZoneCode,
                    x.Abbreviation,
                    x.BranchAccount,
                    x.POSId,
                    x.FBRToken,
                    x.NTN,
                    x.STRN,
                    x.BMTurnoverPercentage_Part2,
                    x.GroupCode,
                    x.ChangeLogs,
                    x.Status,
                })
                .ToListAsync();

            return _branches
                .Select(x => new BranchVM
                {
                    Code = x.Code,
                    Name = x.Name,
                    Description = x.Description,
                    Zone = x.Zone,
                    ZoneCode = x.ZoneCode,
                    Abbreviation = x.Abbreviation,
                    BranchAccount = x.BranchAccount,
                    POSId = x.POSId,
                    FBRToken = x.FBRToken,
                    NTN = x.NTN,
                    STRN = x.STRN,
                    BMTurnoverPercentage_Part2 = x.BMTurnoverPercentage_Part2,
                    GroupCode = x.GroupCode,
                    ChangeLogs = x.ChangeLogs?.Select(cl => new ChangeLogVM
                    {
                        DateTime = cl.DateTime,
                        UpdatedBy = cl.UpdatedBy,
                        Details = cl.Details.Select(d => new ChangeLogDetailVM
                        {
                            VariableName = d.VariableName,
                            OldValue = d.OldValue,
                            NewValue = d.NewValue,
                            Type = d.Type,
                            Reference = d.Reference,
                            EntryType = d.EntryType,
                            Info = d.Info,
                        }).ToList()
                    }).ToList() ?? new List<ChangeLogVM>(),
                    Status = x.Status,
                })
                .ToList();
        }

        public async Task<List<BranchVM>> GetBranchListForUser()
        {
            return await _dbContext.Branches
                .Include(x => x.Zone)
                .OrderBy(x => x.Name)
                .Where(x => x.Status != (int)Common.Status.NotActive)
                .AsNoTracking()
                .Select(x => new BranchVM
                {
                    Code = x.Code,
                    Name = x.Name,
                    Description = x.Description,
                    Zone = x.Zone.Description,
                    ZoneCode = x.ZoneCode,
                    Abbreviation = x.Abbreviation,
                    POSId = x.POSId,
                    GroupCode = x.GroupCode,
                    BMTurnoverPercentage_Part2 = x.BMTurnoverPercentage_Part2,
                    Status = x.Status,
                })
                .OrderBy(x => x.Code)
                .ToListAsync();
        }

        public async Task<List<BranchVM>> GetBranchListForUserWithUserCount()
        {
            var result = await _dbContext.Branches
                .GroupJoin(
                    _dbContext.UserBranches,
                    b => b.Code,
                    ub => ub.BranchCode,
                    (b, userGroup) => new BranchVM
                    {
                        Code = b.Code,
                        Name = b.Name,
                        Description = b.Description,
                        Zone = b.Zone.Description,
                        ZoneCode = b.ZoneCode,
                        Abbreviation = b.Abbreviation,
                        POSId = b.POSId,
                        GroupCode = b.GroupCode,
                        BMTurnoverPercentage_Part2 = b.BMTurnoverPercentage_Part2,
                        Status = b.Status,

                        // ✅ Efficient handling
                        UserCount = userGroup.Count(),

                        Users = userGroup
                                    .Select(u => u.User.UserName)
                                    .OrderBy(x => x)
                                    .ToList()
                    })
                .OrderBy(x => x.Code)
                .AsNoTracking()
                .ToListAsync();

            return result;
        }


        public async Task<List<dynamic>> UserDetailsWithBranch(string BranchCode)
        {
            var result = await _dbContext.UserBranches
                .Where(x => x.BranchCode == BranchCode)
                .Select(x => new
                {
                    x.UserId,
                    x.User!.UserName,
                    x.User.FirstName,
                    x.User.LastName,
                    x.User.IRole.Name,
                })
                .OrderBy(x => x.FirstName)
                .AsNoTracking()
                .ToListAsync();

            return result.Cast<dynamic>().ToList();
        }


        public async Task<int> GetMaxIdInBranch()
        {
            var code = await _dbContext.Branches.MaxAsync(x => x.Code);
            if (code != null)
            {
                return int.Parse(code);
            }

            // In Case if there is not record available
            return 0;
        }

        public async Task<Branch> InsertNewBranch(Branch branch)
        {
            var maxId = await GetMaxIdInBranch();
            branch.Code = (maxId + 1).ToString().PadLeft(3, '0');
            branch.CreationDate = _DateTime.Now();

            await _dbContext.Branches.AddAsync(branch);
            await _dbContext.SaveChangesAsync();
            return branch;
        }

        public async Task<int> UpdateBranch(Branch branch)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();


            var _existingBranch = await GetBranchByCode(branch.Code);
            _existingBranch.Abbreviation = _ValueComparison.IsUpdatedValue(_existingBranch.Abbreviation, _existingBranch.Abbreviation, branch.Abbreviation, branch.Abbreviation, "Abbreviation", ref headerChangeLog, "", "HEADER");
            _existingBranch.Description = _ValueComparison.IsUpdatedValue(_existingBranch.Description, _existingBranch.Description, branch.Description, branch.Description, "Description", ref headerChangeLog, "", "HEADER");
            _existingBranch.ZoneCode = _ValueComparison.IsUpdatedValue(_existingBranch.ZoneCode, _existingBranch.ZoneCode, branch.ZoneCode, branch.ZoneCode, "ZoneCode", ref headerChangeLog, "", "HEADER");
            _existingBranch.POSId = _ValueComparison.IsUpdatedValue(_existingBranch.POSId, _existingBranch.POSId, branch.POSId, branch.POSId, "POSId", ref headerChangeLog, "", "HEADER");
            _existingBranch.GroupCode = _ValueComparison.IsUpdatedValue(_existingBranch.GroupCode, _existingBranch.GroupCode, branch.GroupCode, branch.GroupCode, "GroupCode", ref headerChangeLog, "", "HEADER");
            _existingBranch.BranchAccount = _ValueComparison.IsUpdatedValue(_existingBranch.BranchAccount, _existingBranch.BranchAccount, branch.BranchAccount, branch.BranchAccount, "BranchAccount", ref headerChangeLog, "", "HEADER");
            _existingBranch.FBRToken = _ValueComparison.IsUpdatedValue(_existingBranch.FBRToken, _existingBranch.FBRToken, branch.FBRToken, branch.FBRToken, "FBRToken", ref headerChangeLog, "", "HEADER");
            _existingBranch.NTN = _ValueComparison.IsUpdatedValue(_existingBranch.NTN, _existingBranch.NTN, branch.NTN, branch.NTN, "NTN", ref headerChangeLog, "", "HEADER");
            _existingBranch.STRN = _ValueComparison.IsUpdatedValue(_existingBranch.STRN, _existingBranch.STRN, branch.STRN, branch.STRN, "STRN", ref headerChangeLog, "", "HEADER");

            _existingBranch.BMTurnoverPercentage_Part2 = _ValueComparison.IsUpdatedValue(_existingBranch.BMTurnoverPercentage_Part2, _existingBranch.BMTurnoverPercentage_Part2, branch.BMTurnoverPercentage_Part2, branch.BMTurnoverPercentage_Part2, "BMTurnoverPercentage_Part2", ref headerChangeLog, "", "HEADER");
            _existingBranch.Status = _ValueComparison.IsUpdatedValue(_existingBranch.Status, _existingBranch.Status, branch.Status, branch.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingBranch.ModifiedBy = branch.ModifiedBy;
            _existingBranch.ModificationDate = _DateTime.Now();

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingBranch.ChangeLogs == null)
                    _existingBranch.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = branch.ModifiedBy;
                _existingBranch.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _existingBranch.Zone = null;
                _dbContext.Branches.Update(_existingBranch);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<List<BranchVM>> GetAll(QueryParameters queryParameters)
        {

            IQueryable<Branch> _allItems = _dbContext.Branches
                                                     .Include(x => x.Zone);

            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allItems = _allItems.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Name.Contains(queryParameters.Search) ||
                x.Abbreviation.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search) ||
                x.Zone.Description.Contains(queryParameters.Search));
            }

            #region For Filters
            var _filters = queryParameters.ReportType.Split(",");
            if (_filters.Count() == 2)
            {
                _allItems = _allItems
                .WhereIf(_filters[0].ToUpper() != Constants.ALLDATA, x => x.ZoneCode == _filters[0])
                .WhereIf(_filters[1].ToUpper() == "1", x => x.Status == (int)Status.Active)
                .WhereIf(_filters[1].ToUpper() == "2", x => x.Status == (int)Status.NotActive);
            }
            #endregion

            return await _allItems
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .Select(x => new BranchVM
                {
                    Code = x.Code,
                    Name = x.Name.Trim(),
                    BranchAccount = x.BranchAccount,
                    Description = x.Description.Trim(),
                    Zone = x.Zone.Description.Trim(),
                    ZoneCode = x.ZoneCode,
                    POSId = x.POSId,
                    Abbreviation = x.Abbreviation.Trim(),
                    BMTurnoverPercentage_Part2 = x.BMTurnoverPercentage_Part2,
                    Status = x.Status,
                })
                .ToListAsync();
        }
        public async Task<int> Count(QueryParameters queryParameters)
        {
            IQueryable<Branch> _allRecord = _dbContext.Branches.Include(x => x.Zone).Where(x => x.Status == (int)Common.Status.Active);

            if (queryParameters.HasQuery())
            {
                _allRecord = _allRecord.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Name.Contains(queryParameters.Search) ||
                x.Abbreviation.Contains(queryParameters.Search) ||
                x.Description.Contains(queryParameters.Search) ||
                x.Zone.Description.Contains(queryParameters.Search)
                );
            }
            return await _allRecord.CountAsync();
        }

        //public void RandomOperations(DateTime From, DateTime To, string SaleType, string Branch, string Search)
        //{
        //    /*var _query = _dbContext.INVHeaders;
        //    var _query2 = _dbContext.INVHeaders
        //        .Where(x => x.Date >= From.Date && x.Date <= To.Date && x.CompanyCode == Branch)
        //        .Join(_query, x => x.MobileNumber, o => o.MobileNumber, (x, o) => new { x, o })
        //        .GroupBy(x=>x.o.MobileNumber);


        //    var all = from a in _dbContext.INVHeaders select new { MobileNumber = a.MobileNumber };*/

        //    /*var _q = from table1 in _dbContext.INVHeaders
        //             where table1.Date >= From.Date && table1.Date <= To.Date && table1.CompanyCode == Branch
        //             join table2 in (from a in _dbContext.INVHeaders
        //                             where a.Date < From.Date && a.Date > To.Date
        //                             select new { MobileNumber = a.MobileNumber })
        //             on table1.MobileNumber equals table2.MobileNumber
        //             group table1 by new { table1.MobileNumber, table1.TransactionNumber, table1.CustomerName, table1.Total, table1.Date } into result
        //             select new { Date = result.Key.Date, INV = result.Key.TransactionNumber, total = result.Count(), cus = result.Key.CustomerName };


        //    var list = _q.ToList();*/

        //    var _query = _dbContext.INVHeaders
        //            .Where(x => x.Date.Date >= From.Date && x.Date.Date <= To.Date && x.CompanyCode == Branch);
        //    if (Search != "null")
        //        _query = _query
        //               .Where(x => x.CustomerName.Contains(Search) ||
        //                           x.MobileNumber.Contains(Search));

        //    if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
        //        _query = _query
        //                .Where(x => x.RefrenceCode.StartsWith(SaleType));
        //    else if (SaleType == Common.SaleCode.Credit)
        //        _query = _query
        //                .Where(x => !x.RefrenceCode.StartsWith(Common.SaleCode.Cash) &&
        //                       !x.RefrenceCode.StartsWith(Common.SaleCode.Installment));

        //    _query = /*_query
        //           .Join(_dbContext.INVHeaders.Where(x=> !(x.Date.Date >= From.Date && x.Date.Date <= To.Date)), o => o.MobileNumber, i => i.MobileNumber, (o, i) => new { o, i })
        //           .GroupBy(x => new { x.o.MobileNumber, x.o.TransactionNumber, x.o.CustomerName, x.o.Total, x.o.Date })
        //           .Select(g => new INVHeader
        //           {
        //               Date = g.Key.Date,
        //               TransactionNumber = g.Key.TransactionNumber,
        //               CustomerName = g.Key.CustomerName,
        //               MobileNumber = g.Key.MobileNumber,
        //               Total = g.Count(),
        //           });*/
        //        _query
        //           .GroupJoin(_dbContext.INVHeaders
        //           .Where(x => !(x.Date.Date >= From.Date && x.Date.Date <= To.Date))
        //           .Select(x=>new {x.MobileNumber}), o => o.MobileNumber, i => i.MobileNumber, (o, i) => new { outer = o, inner = i })
        //           .SelectMany(x => x.inner.DefaultIfEmpty(), (x, y) => new { o = x.outer, i = y })
        //           .GroupBy(x => new { x.o.MobileNumber, x.o.TransactionNumber, x.o.CustomerName, x.o.Total, x.o.Date })
        //           .Select(g => new INVHeader
        //           {
        //               Date = g.Key.Date,
        //               TransactionNumber = g.Key.TransactionNumber,
        //               CustomerName = g.Key.CustomerName,
        //               MobileNumber = g.Key.MobileNumber,
        //               Total = g.Count(),
        //           });

        //    var list2 = _query.ToList();


        //}

        //public async Task<dynamic> RandomOperations(DateTime From, DateTime To, string SaleType, string Branch, string Search)

        //{
        //    var data = await _dbContextOld.Master.ToListAsync();

        //    return data;
        //    /*int Count = int.Parse(Branch);
        //    var _query = _dbContext.TempTables
        //                .Where(x => x.Date.Date >= From.Date && x.Date.Date <= To.Date);

        //    if (SaleType == Common.SaleCode.Cash || SaleType == Common.SaleCode.Installment)
        //        _query = _query
        //                .Where(x => x.RefrenceCode.StartsWith(SaleType));
        //    else if (SaleType == Common.SaleCode.Credit)
        //        _query = _query
        //                .Where(x => !x.RefrenceCode.StartsWith(Common.SaleCode.Cash) &&
        //                       !x.RefrenceCode.StartsWith(Common.SaleCode.Installment));

        //    var _finalQuery = _query
        //            .Join(_dbContext.Employees, o => new { ec = o.EmployeeCode, cc = o.CompanyCode }, i => new { ec = i.Code, cc = i.CompanyCode }, (o, i) => new { i, o })
        //            .GroupBy(v => new { v.o.EmployeeCode, v.o.CompanyCode, empName = v.i.Name, comName = v.o.Company.Abbreviation })
        //            .Select(g => new SaleVM
        //            {
        //                Code = g.Key.empName.Trim(),
        //                Total = g.Sum(x => x.o.Type == "INV" ? x.o.Total : -x.o.Total),
        //                Name = g.Key.comName.Trim(),
        //                Field1 = g.Key.EmployeeCode,
        //                Field2 = g.Key.CompanyCode,

        //            });

        //    if (Count > 0)
        //        _finalQuery = _finalQuery
        //                        .OrderByDescending(x => x.Total)
        //                        .Take(Count);
        //    else
        //        _finalQuery = _finalQuery
        //                        .OrderByDescending(x => x.Total);

        //    var result =  _finalQuery.ToList();*/

        //    //return _dbContext.TempTables.Take(10).ToList();

        //    /*var _query = _dbContext.TempTables.ToList();

        //    var saleDetails = new List<SaleDetail>();

        //    foreach (var item in _query)
        //    {
        //        var d = new SaleDetail();
        //        d.Status = (int)Common.Status.Active;
        //        d.CreationDate = item.Date;
        //        d.CompanyCode = item.CompanyCode.PadLeft(item.CompanyCode.Length + 1, '0');
        //        d.CreditAmount = item.CreditAmount;
        //        d.DebitAmount = item.DebitAmount;
        //        d.Description = item.Description;
        //        d.Type = item.Type;
        //        d.TransactionYear = item.TransactionYear;
        //        d.TransactionNumber = item.TransactionNumber;
        //        d.RefrenceCode = item.RefrenceCode;
        //        d.Quantity = item.Quantity;
        //        d.ItemCode = item.ItemCode;
        //        d.EmployeeCode = item.EmployeeCode;

        //        d.PurchaseRate = item.PurchaseRate;
        //        d.SalemanRate = item.SalemanRate;
        //        d.ActualRate = item.ActualRate;
        //        d.AverageRate = item.AverageRate;
        //        d.HalafRate = item.HalafRate;
        //        d.SaleRate = item.SaleRate;
        //        d.FixRate = item.FixRate;
        //        d.LockRate = item.LockRate;

        //        saleDetails.Add(d);
        //    }
        //    _dbContext.SaleDetails.AddRange(saleDetails);
        //    return _dbContext.SaveChanges();*/

        //}

    }
}
