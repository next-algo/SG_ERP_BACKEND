using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.Report;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class MasterRepo : IMasterRepo
    {
        private const string FIRST_LEVEL_SUFFIX = "-00-000";
        private const string SECOND_LEVEL_SUFFIX = "-000";

        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public MasterRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<IQueryable<Master>> Get()
        {
            return _dbContext.Masters;
        }

        public async Task CheckChartOfAccountExist(IEnumerable<string?>? ChartOfAccount, string BranchCode)
        {
            var chartOfAccountCount = await _dbContext.Masters
                                       .Where(x => ChartOfAccount.Contains(x.AccountCode) && x.BranchCode == BranchCode)
                                       .ToDictionaryAsync(x => x.AccountCode);

            if (chartOfAccountCount.Count == ChartOfAccount.Count())
                return;

            foreach (var account in ChartOfAccount)
            {
                if (!chartOfAccountCount.ContainsKey(account))
                {
                    throw new Exception($"Account {account} Not Found!");
                }
            }
        }

        public async Task<List<dynamic>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Master> _allItems = _dbContext.Masters;

            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            var _accountLevel = Constants.ALLDATA;
            var _branch = Constants.ALLDATA;
            var _search = Constants.ALLDATA;
            var _startWith = Constants.ALLDATA;
            string? _getReqFields = null;
            string? _accStart = null;
            string? _accEnd = null;

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                _accountLevel = _query[0];
                _branch = _query[1];
                _search = _query[2];

                if (_query.Count() == 4)
                    _startWith = _query[3];

                if (_query.Count() == 5)
                    _getReqFields = _query[4];

                if (_query.Count() == 6)
                {
                    _startWith = _query[3];
                    _getReqFields = _query[4];

                    var ranges = _query[5].Split('_');
                    _accStart = ranges[0];
                    _accEnd = ranges[1];
                }
            }

            return await _allItems
                .WhereIf(_accountLevel.ToUpper() != Constants.ALLDATA && _accountLevel == Constants.FIRSTLEVEL, x => x.AccountCode.EndsWith("-00-000") && x.AccountCode.EndsWith("000"))
                .WhereIf(_accountLevel.ToUpper() != Constants.ALLDATA && _accountLevel == Constants.SECONDLEVEL, x => !x.AccountCode.Contains("-00-") && x.AccountCode.EndsWith("000"))
                .WhereIf(_accountLevel.ToUpper() != Constants.ALLDATA && _accountLevel == Constants.THIRDLEVEL, x => !x.AccountCode.EndsWith("000") && !x.AccountCode.EndsWith("-00-000"))
                .WhereIf(_branch.ToUpper() != Constants.ALLDATA, x => _branch.Contains(x.BranchCode))
                .WhereIf(_search.ToUpper() != Constants.ALLDATA, x => x.AccountCode.ToUpper().StartsWith(_search.ToUpper()) || x.AccountDescription.ToUpper().Contains(_search.ToUpper()))
                .WhereIf(_startWith.ToUpper() != Constants.ALLDATA, x => x.AccountCode.StartsWith(_startWith))
                .WhereIf(queryParameters.FilterDescription == "1", x => x.Status == (int)Status.Active)
                .WhereIf(queryParameters.FilterDescription == "0", x => x.Status == (int)Status.NotActive)
                .WhereIf(_accStart != null && _accEnd != null, x => _accStart.CompareTo(x.AccountCode) <= 0 && _accEnd.CompareTo(x.AccountCode) >= 0)
                .WhereIfSelect(_getReqFields)
                .AsNoTracking()
                .ToDynamicListAsync();
        }

        public async Task<List<dynamic>> GetAllByAdvancedFilters(AccountCodeFilterVM queryParameters)
        {
            IQueryable<Master> _allItems = _dbContext.Masters;

            string? _accountCodeFrom = null;
            string? _accountCodeTo = null;

            string[]? _accountsIncludeL1 = null;
            string[]? _accountsIncludeL2 = null;
            string[]? _accountsIncludeL3 = null;

            string[]? _accountsExcludeL1 = null;
            string[]? _accountsExcludeL2 = null;
            string[]? _accountsExcludeL3 = null;

            if (queryParameters.AccountCodeRange.ToUpper() != Constants.NONE)
            {
                var _ranges = queryParameters.AccountCodeRange.Split("_");
                _accountCodeFrom = _ranges[0];
                _accountCodeTo = _ranges[1];
            }

            if (queryParameters.AccountCodeIncludeL1.ToUpper() != Constants.NONE)
            {
                _accountsIncludeL1 = queryParameters.AccountCodeIncludeL1.Split(",");
            }

            if (queryParameters.AccountCodeIncludeL2.ToUpper() != Constants.NONE)
            {
                _accountsIncludeL2 = queryParameters.AccountCodeIncludeL2.Split(",");
            }

            if (queryParameters.AccountCodeIncludeL3.ToUpper() != Constants.NONE)
            {
                _accountsIncludeL3 = queryParameters.AccountCodeIncludeL3.Split(",");
            }


            if (queryParameters.AccountCodeExcludeL1.ToUpper() != Constants.NONE)
            {
                _accountsExcludeL1 = queryParameters.AccountCodeExcludeL1.Split(",");
            }

            if (queryParameters.AccountCodeExcludeL2.ToUpper() != Constants.NONE)
            {
                _accountsExcludeL2 = queryParameters.AccountCodeExcludeL2.Split(",");
            }

            if (queryParameters.AccountCodeExcludeL3.ToUpper() != Constants.NONE)
            {
                _accountsExcludeL3 = queryParameters.AccountCodeExcludeL3.Split(",");
            }

            var _Result = await _allItems
                .WhereIf(queryParameters.Level.ToUpper() != Constants.ALLDATA && queryParameters.Level == Constants.FIRSTLEVEL, x => x.AccountCode.EndsWith("-00-000") && x.AccountCode.EndsWith("000"))
                .WhereIf(queryParameters.Level.ToUpper() != Constants.ALLDATA && queryParameters.Level == Constants.SECONDLEVEL, x => !x.AccountCode.Contains("-00-") && x.AccountCode.EndsWith("000"))
                .WhereIf(queryParameters.Level.ToUpper() != Constants.ALLDATA && queryParameters.Level == Constants.THIRDLEVEL, x => !x.AccountCode.EndsWith("000") && !x.AccountCode.EndsWith("-00-000"))
                .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA, x => queryParameters.BranchCode.Contains(x.BranchCode))
                .WhereIf(queryParameters.Search.ToUpper() != Constants.ALLDATA, x => x.AccountCode.ToUpper().Contains(queryParameters.Search.ToUpper()) || x.AccountDescription.ToUpper().Contains(queryParameters.Search.ToUpper()))
                .WhereIf(queryParameters.StartWith.ToUpper() != Constants.ALLDATA, x => x.AccountCode.StartsWith(queryParameters.StartWith))
                .WhereIf(queryParameters.Status == "1", x => x.Status == (int)Status.Active)
                .WhereIf(queryParameters.Status == "0", x => x.Status == (int)Status.NotActive)
                .WhereIf(_accountsIncludeL1 != null, x => _accountsIncludeL1.Contains(x.AccountCode.Substring(0, 2)))
                .WhereIf(_accountsIncludeL2 != null, x => _accountsIncludeL2.Contains(x.AccountCode.Substring(0, 5)))
                .WhereIf(_accountsIncludeL3 != null, x => _accountsIncludeL3.Contains(x.AccountCode))

                .WhereIf(_accountsExcludeL1 != null, x => !_accountsExcludeL1.Contains(x.AccountCode.Substring(0, 2)))
                .WhereIf(_accountsExcludeL2 != null, x => !_accountsExcludeL2.Contains(x.AccountCode.Substring(0, 5)))
                .WhereIf(_accountsExcludeL3 != null, x => !_accountsExcludeL3.Contains(x.AccountCode))

                .WhereIf(_accountCodeFrom != null && _accountCodeTo != null, x => _accountCodeFrom.CompareTo(x.AccountCode) <= 0 && _accountCodeTo.CompareTo(x.AccountCode) >= 0)
                .OrderBy(x => x.AccountCode)
                .Select(x => new
                {
                    AccountCode = (queryParameters.Level == Constants.FIRSTLEVEL) ? x.AccountCode.Substring(0, 2) :
                    ((queryParameters.Level == Constants.SECONDLEVEL) ? x.AccountCode.Substring(0, 5) : x.AccountCode),
                    AccountDescription = x.AccountCode + " - " + x.AccountDescription,
                    CreditDays = x.CreditDays,
                    CreditLimit = x.CreditLimit,
                })
                .AsNoTracking()
                .ToDynamicListAsync();

            return _Result;
        }


        public async Task<Master> Insert(Master entity)
        {
            var _existAccount = await _dbContext
                                .Masters
                                .FirstOrDefaultAsync(x =>
                                                        x.BranchCode == entity.BranchCode &&
                                                        x.AccountCode == entity.AccountCode);

            if (_existAccount != null)
                throw new Exception($"Account {entity.AccountCode} Already Exist!");

            if (entity.AccountCode.StartsWith(SaleCode.Installment) && !entity.AccountCode.EndsWith("-00-000") && !entity.AccountCode.EndsWith("-000"))
                throw new Exception("Please Open Installment Account From Customer Maintenance!");

            var _result = await CheckCodeAvailability(entity);

            entity.CreationDate = DateTime.UtcNow;
            entity.TransactionYear = _FinancialYear.GetCurrentFinancialYear();

            entity.Company = null;
            entity.Control = null;

            await _dbContext.Masters.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<Master> Update(Master entity)
        {
            entity.Company = null;
            entity.Control = null;

            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext
                                .Masters
                                .FirstOrDefaultAsync(x =>
                                                        x.BranchCode == entity.BranchCode &&
                                                        x.AccountCode == entity.AccountCode);
            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.UserID;
            else
                _existingEntity.ModifiedBy = entity.ModifiedBy;

            _existingEntity.AccountDescription = _ValueComparison.IsUpdatedValue(_existingEntity.AccountDescription, _existingEntity.AccountDescription, entity.AccountDescription, entity.AccountDescription, "AccountDescription", ref headerChangeLog, "", "HEADER");

            _existingEntity.CreditAmount = _ValueComparison.IsUpdatedValue(_existingEntity.CreditAmount, _existingEntity.CreditAmount, entity.CreditAmount, entity.CreditAmount, "CreditAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.DebitAmount = _ValueComparison.IsUpdatedValue(_existingEntity.DebitAmount, _existingEntity.DebitAmount, entity.DebitAmount, entity.DebitAmount, "DebitAmount", ref headerChangeLog, "", "HEADER");

            _existingEntity.CardPercentage = _ValueComparison.IsUpdatedValue(_existingEntity.CardPercentage, _existingEntity.CardPercentage, entity.CardPercentage, entity.CardPercentage, "CardPercentage", ref headerChangeLog, "", "HEADER");
            _existingEntity.CreditLimit = _ValueComparison.IsUpdatedValue(_existingEntity.CreditLimit, _existingEntity.CreditLimit, entity.CreditLimit, entity.CreditLimit, "CreditLimit", ref headerChangeLog, "", "HEADER");
            _existingEntity.CreditDays = _ValueComparison.IsUpdatedValue(_existingEntity.CreditDays, _existingEntity.CreditDays, entity.CreditDays, entity.CreditDays, "CreditDays", ref headerChangeLog, "", "HEADER");

            _existingEntity.TaxPercentage = _ValueComparison.IsUpdatedValue(_existingEntity.TaxPercentage, _existingEntity.TaxPercentage, entity.TaxPercentage, entity.TaxPercentage, "TaxPercentage", ref headerChangeLog, "", "HEADER");

            _existingEntity.ControlCode = _ValueComparison.IsUpdatedValue(_existingEntity.ControlCode, _existingEntity.ControlCode, entity.ControlCode, entity.ControlCode, "ControlCode", ref headerChangeLog, "", "HEADER");

            _existingEntity.CompanyCode = _ValueComparison.IsUpdatedValue(_existingEntity.CompanyCode, _existingEntity.CompanyCode, entity.CompanyCode, entity.CompanyCode, "CompanyCode", ref headerChangeLog, "", "HEADER");

            _existingEntity.NTNNumber = _ValueComparison.IsUpdatedValue(_existingEntity.NTNNumber, _existingEntity.NTNNumber, entity.NTNNumber, entity.NTNNumber, "NTNNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.STRNNumber = _ValueComparison.IsUpdatedValue(_existingEntity.STRNNumber, _existingEntity.STRNNumber, entity.STRNNumber, entity.STRNNumber, "STRNNumber", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");


            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = entity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.Masters.Update(_existingEntity);
            }

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Masters
                                   .Include(x => x.Company)
                                   .Include(x => x.Control)
                                   .FirstOrDefaultAsync(x => x.Id == entity.Id);
        }

        public async Task<bool> CheckCodeAvailability(Master Entity)
        {
            if (Entity.AccountCode.StartsWith(SaleCode.Installment) && !Entity.AccountCode.EndsWith("-00-000") && !Entity.AccountCode.EndsWith("-000"))
                throw new Exception("Please Open Installment Account From Customer Maintenance!");

            var chartOfAccountLevels = Entity.AccountCode.Split("-");

            if (chartOfAccountLevels[0] == "00" || //First Level Check
              (chartOfAccountLevels[0] != "00" && chartOfAccountLevels[1] == "00" && chartOfAccountLevels[2] != "000") // Third Level Check
               )
                throw new Exception("Invalid Code!");

            //Thirst Level Checking
            if (chartOfAccountLevels[0] != "00" && chartOfAccountLevels[1] != "00" && chartOfAccountLevels[2] != "000")
            {
                var _firstLevelExist = (await _dbContext
                                                        .Masters
                                                        .FirstOrDefaultAsync(x =>
                                                                                x.BranchCode == Entity.BranchCode &&
                                                                                x.AccountCode == chartOfAccountLevels[0] + "-00-000")) == null ?
                                                                                                                                true : false;
                if (_firstLevelExist)
                    throw new Exception("First Level is not created. Please create first level !");

                var _secondLevelExist = (await _dbContext
                                                        .Masters
                                                        .FirstOrDefaultAsync(x =>
                                                                                x.BranchCode == Entity.BranchCode &&
                                                                                x.AccountCode == chartOfAccountLevels[0] + "-" + chartOfAccountLevels[1] + "-000")) == null ?
                                                                                                                                true : false;

                if (_secondLevelExist)
                    throw new Exception("Second Level is not created. Please create second level !");


            }
            else if (chartOfAccountLevels[0] != "00" && chartOfAccountLevels[1] != "00" && chartOfAccountLevels[2] == "000")  //2nd Level Checking
            {
                var _firstLevelExist = (await _dbContext
                                                        .Masters
                                                        .FirstOrDefaultAsync(x =>
                                                                                x.BranchCode == Entity.BranchCode &&
                                                                                x.AccountCode == chartOfAccountLevels[0] + "-00-000")) == null ?
                                                                                                                                true : false;
                if (_firstLevelExist)
                    throw new Exception("First Level is not created. Please create first level !");
            }

            return (await _dbContext
                        .Masters
                        .FirstOrDefaultAsync(x =>
                                                x.BranchCode == Entity.BranchCode &&
                                                x.AccountCode == Entity.AccountCode)) == null ?
                    true : false;
        }

        public async Task<List<Master>> GetAllData(QueryParameters queryParameters)
        {
            IQueryable<Master> _allItems = _dbContext.Masters
                                                     .Include(x => x.Company)
                                                     .Include(x => x.Control);

            if (queryParameters.OrderBy != "null")
            {
                _allItems = _allItems
                .OrderBy(queryParameters.FindSortOrder());
            }

            var _accountLevel = Constants.ALLDATA;
            var _branch = Constants.ALLDATA;
            var _search = Constants.ALLDATA;
            var _startWith = Constants.ALLDATA;
            string? _getReqFields = null;
            string? _accStart = null;
            string? _accEnd = null;

            if (queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                _accountLevel = _query[0];
                _branch = _query[1];
                _search = _query[2];

                if (_query.Count() == 4)
                    _startWith = _query[3];

                if (_query.Count() == 5)
                    _getReqFields = _query[4];

                if (_query.Count() == 6)
                {
                    _startWith = _query[3];
                    _getReqFields = _query[4];

                    var ranges = _query[5].Split('_');
                    _accStart = ranges[0];
                    _accEnd = ranges[1];
                }
            }

            return await _allItems
                .WhereIf(_accountLevel.ToUpper() != Constants.ALLDATA && _accountLevel == Constants.FIRSTLEVEL, x => x.AccountCode.EndsWith("-00-000") && x.AccountCode.EndsWith("000"))
                .WhereIf(_accountLevel.ToUpper() != Constants.ALLDATA && _accountLevel == Constants.SECONDLEVEL, x => !x.AccountCode.Contains("-00-") && x.AccountCode.EndsWith("000"))
                .WhereIf(_accountLevel.ToUpper() != Constants.ALLDATA && _accountLevel == Constants.THIRDLEVEL, x => !x.AccountCode.EndsWith("000") && !x.AccountCode.EndsWith("-00-000"))
                .WhereIf(_branch.ToUpper() != Constants.ALLDATA, x => _branch.Contains(x.BranchCode))
                .WhereIf(_search.ToUpper() != Constants.ALLDATA, x => x.AccountCode.ToUpper().StartsWith(_search.ToUpper()) || x.AccountDescription.ToUpper().Contains(_search.ToUpper()))
                .WhereIf(_startWith.ToUpper() != Constants.ALLDATA, x => x.AccountCode.StartsWith(_startWith))
                .WhereIf(queryParameters.FilterDescription == "1", x => x.Status == (int)Status.Active)
                .WhereIf(queryParameters.FilterDescription == "0", x => x.Status == (int)Status.NotActive)
                .WhereIf(_accStart != null && _accEnd != null, x => _accStart.CompareTo(x.AccountCode) <= 0 && _accEnd.CompareTo(x.AccountCode) >= 0)
                .WhereIf(queryParameters.ControlCode.ToUpper() != Constants.ALLDATA, x => x.ControlCode.Contains(queryParameters.ControlCode))
                .WhereIf(queryParameters.CompanyCode.ToUpper() != Constants.ALLDATA, x => x.CompanyCode.Contains(queryParameters.CompanyCode))
                .WhereIf(_branch.ToUpper() != Constants.ALLDATA, x => _branch.Contains(x.BranchCode))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<int> InsertOrUpdate(Master master)
        {
            var _duplicateCheck = await _dbContext.Masters
                                          .Where(x => x.AccountCode == master.AccountCode && x.BranchCode == master.BranchCode)
                                          .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.AccountDescription = master.AccountDescription;
                _duplicateCheck.DebitAmount = master.DebitAmount;
                _duplicateCheck.CreditAmount = master.CreditAmount;
                _duplicateCheck.CardPercentage = master.CardPercentage;
                _duplicateCheck.CreditLimit = master.CreditLimit;
                _duplicateCheck.CreditDays = master.CreditDays;
                _duplicateCheck.TaxPercentage = master.TaxPercentage;
                _duplicateCheck.ControlCode = master.ControlCode;
                _duplicateCheck.NTNNumber = master.NTNNumber;
                _duplicateCheck.STRNNumber = master.STRNNumber;
                _duplicateCheck.Status = master.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                master.CreationDate = DateTime.UtcNow;
                _dbContext.Masters.Add(master);
            }

            return await _dbContext.SaveChangesAsync();
        }
        public async Task<List<ChartOfAccountVM>> GetAllChartOfAccounts(QueryParameters queryParameters)
        {
            var _accountLevel = Constants.ALLDATA;
            var _branch = Constants.ALLDATA;
            var _search = Constants.ALLDATA;
            var _startWith = Constants.ALLDATA;

            string? _accStart = null;
            string? _accEnd = null;

            // Search: AccountLevel,BranchCode,Search,StartWith,AccountCodeFrom_AccountCodeTo
            if (!string.IsNullOrEmpty(queryParameters.Search) && queryParameters.HasQuery())
            {
                var _query = queryParameters.Search.Split(',');

                _accountLevel = _query[0].ToUpper();
                _branch = _query[1];
                _search = _query[2].ToUpper();

                if (_query.Length >= 4)
                    _startWith = _query[3];

                if (_query.Length >= 5)
                {
                    var ranges = _query[4].Split('_');
                    _accStart = ranges[0];
                    _accEnd = ranges[1];
                }
            }

            if (_accountLevel != Constants.ALLDATA &&
                _accountLevel != AccountLevel.LEVEL1 &&
                _accountLevel != AccountLevel.LEVEL2 &&
                _accountLevel != AccountLevel.LEVEL3)
                throw new Exception("Invalid Account Level! Only LEVEL1, LEVEL2 and LEVEL3 are available.");

            var _accounts = await _dbContext.Masters
                .Where(x => x.Status != (int)Status.Deleted)
                .WhereIf(_accountLevel == AccountLevel.LEVEL1, x => x.AccountCode.EndsWith(FIRST_LEVEL_SUFFIX))
                .WhereIf(_accountLevel == AccountLevel.LEVEL2, x => x.AccountCode.EndsWith(SECOND_LEVEL_SUFFIX) && !x.AccountCode.EndsWith(FIRST_LEVEL_SUFFIX))
                .WhereIf(_accountLevel == AccountLevel.LEVEL3, x => !x.AccountCode.EndsWith(SECOND_LEVEL_SUFFIX))
                .WhereIf(_branch.ToUpper() != Constants.ALLDATA, x => _branch.Contains(x.BranchCode))
                .WhereIf(_search != Constants.ALLDATA, x => x.AccountCode.ToUpper().StartsWith(_search) || x.AccountDescription.ToUpper().Contains(_search))
                .WhereIf(_startWith.ToUpper() != Constants.ALLDATA, x => x.AccountCode.StartsWith(_startWith))
                .WhereIf(_accStart != null && _accEnd != null, x => _accStart.CompareTo(x.AccountCode) <= 0 && _accEnd.CompareTo(x.AccountCode) >= 0)
                .Select(x => new
                {
                    x.Id,
                    x.AccountCode,
                    x.AccountLevel,
                    x.AccountDescription,
                    x.BranchCode,
                    x.DebitAmount,
                    x.CreditAmount,
                    x.Status,
                    x.ControlCode,
                    ControlName = x.Control != null ? x.Control.Name : null,
                })
                .AsNoTracking()
                .ToListAsync();

            // Level 1 & Level 2 parents of the fetched accounts (for Level1Name / Level2Name)
            var _parentCodes = _accounts.SelectMany(x => GetParentCodes(x.AccountCode)).Distinct().ToList();
            var _branches = _accounts.Select(x => x.BranchCode).Distinct().ToList();

            var _parents = (await _dbContext.Masters
                .Where(x => _parentCodes.Contains(x.AccountCode) && _branches.Contains(x.BranchCode))
                .Select(x => new { x.Id, x.AccountCode, x.AccountDescription, x.BranchCode })
                .AsNoTracking()
                .ToListAsync())
                .GroupBy(x => x.BranchCode + "|" + x.AccountCode)
                .ToDictionary(x => x.Key, x => x.First());

            var _result = _accounts.Select(x =>
            {
                var _level = GetLevel(x.AccountCode);
                var _segments = x.AccountCode.Split('-');

                var _account = new ChartOfAccountVM
                {
                    Id = x.Id,
                    Level = _level,
                    AccountCode = GetShortCode(x.AccountCode, _level),
                    FullAccountCode = x.AccountCode,
                    AccountName = x.AccountDescription,
                    AccountDescription = x.AccountDescription,
                    BranchCode = x.BranchCode,
                    DebitAmount = x.DebitAmount,
                    CreditAmount = x.CreditAmount,
                    Status = x.Status,
                    AccountTypeCode = x.ControlCode,
                    AccountLevel = x.AccountLevel,
                    AccountTypeName = x.ControlName,
                };

                if (_segments.Length == 3 && _level != AccountLevel.LEVEL1 &&
                    _parents.TryGetValue(x.BranchCode + "|" + _segments[0] + FIRST_LEVEL_SUFFIX, out var _level1))
                {
                    _account.Level1Id = _level1.Id;
                    _account.Level1Name = _level1.AccountDescription;
                }

                if (_segments.Length == 3 && _level == AccountLevel.LEVEL3 &&
                    _parents.TryGetValue(x.BranchCode + "|" + _segments[0] + "-" + _segments[1] + SECOND_LEVEL_SUFFIX, out var _level2))
                {
                    _account.Level2Id = _level2.Id;
                    _account.Level2Name = _level2.AccountDescription;
                }

                return _account;
            }).ToList();

            if (!string.IsNullOrEmpty(queryParameters.OrderBy) && queryParameters.OrderBy != "null")
            {
                _result = _result
                    .AsQueryable()
                    .OrderBy(queryParameters.FindSortOrder())
                    .ToList();
            }

            return _result;
        }

        public async Task<string> GetMaxNumber(string BranchCode, string? AccountCode, string Level)
        {
            var _level = Level?.ToUpper();

            // Parent code can come as 11-02- (LDC), 11-02 or 11-02-000
            var _parent = (AccountCode ?? string.Empty).Trim().Split('-', StringSplitOptions.RemoveEmptyEntries);

            IQueryable<Master> _accounts = _dbContext.Masters.Where(x => x.BranchCode == BranchCode);

            int _segmentIndex;
            int _segmentLength;

            if (_level == AccountLevel.LEVEL1)
            {
                _accounts = _accounts.Where(x => x.AccountCode.EndsWith(FIRST_LEVEL_SUFFIX));
                _segmentIndex = 0;
                _segmentLength = 2;
            }
            else if (_level == AccountLevel.LEVEL2)
            {
                if (_parent.Length < 1 || _parent[0] == "00")
                    throw new Exception("Incorrect Information!");

                var _prefix = _parent[0] + "-";

                _accounts = _accounts.Where(x => x.AccountCode.StartsWith(_prefix) &&
                                                 x.AccountCode.EndsWith(SECOND_LEVEL_SUFFIX) &&
                                                 !x.AccountCode.EndsWith(FIRST_LEVEL_SUFFIX));
                _segmentIndex = 1;
                _segmentLength = 2;
            }
            else if (_level == AccountLevel.LEVEL3)
            {
                if (_parent.Length < 2 || _parent[0] == "00" || _parent[1] == "00")
                    throw new Exception("Incorrect Information!");

                var _prefix = _parent[0] + "-" + _parent[1] + "-";

                _accounts = _accounts.Where(x => x.AccountCode.StartsWith(_prefix) &&
                                                 !x.AccountCode.EndsWith(SECOND_LEVEL_SUFFIX));
                _segmentIndex = 2;
                _segmentLength = 3;
            }
            else
                throw new Exception("Invalid Account Level! Only LEVEL1, LEVEL2 and LEVEL3 are available.");

            // Includes inactive / deleted accounts so a used code is never given again
            var _codes = await _accounts.Select(x => x.AccountCode).ToListAsync();

            var _maxNumber = _codes
                .Select(x => x.Split('-'))
                .Where(x => x.Length == 3 && int.TryParse(x[_segmentIndex], out _))
                .Select(x => int.Parse(x[_segmentIndex]))
                .DefaultIfEmpty(0)
                .Max();

            var _nextNumber = (_maxNumber + 1).ToString().PadLeft(_segmentLength, '0');

            if (_nextNumber.Length > _segmentLength)
                throw new Exception("No more Account Codes available on this level!");

            return _nextNumber;
        }

        // Same as LDC: true = code is available, false = code already exists (any status / branch)
        public async Task<bool> AccountDuplicateChecker(string AccountCode)
        {
            var _accountCode = GetFullCode(AccountCode);

            return (await _dbContext.Masters
                                    .FirstOrDefaultAsync(x => x.AccountCode == _accountCode)) == null ? true : false;
        }

        // 11 => 11-00-000, 11-02 => 11-02-000, 11-02-010 => 11-02-010
        private static string GetFullCode(string accountCode)
        {
            var _segments = (accountCode ?? string.Empty).Trim().Split('-', StringSplitOptions.RemoveEmptyEntries);

            if (_segments.Length == 1)
                return _segments[0] + FIRST_LEVEL_SUFFIX;

            if (_segments.Length == 2)
                return _segments[0] + "-" + _segments[1] + SECOND_LEVEL_SUFFIX;

            return string.Join("-", _segments);
        }

        private static string GetLevel(string accountCode)
        {
            if (accountCode.EndsWith(FIRST_LEVEL_SUFFIX))
                return AccountLevel.LEVEL1;

            if (accountCode.EndsWith(SECOND_LEVEL_SUFFIX))
                return AccountLevel.LEVEL2;

            return AccountLevel.LEVEL3;
        }

        // 11-00-000 => 11, 11-02-000 => 11-02, 11-02-010 => 11-02-010
        private static string GetShortCode(string accountCode, string level)
        {
            var _segments = accountCode.Split('-');

            if (_segments.Length != 3)
                return accountCode;

            if (level == AccountLevel.LEVEL1)
                return _segments[0];

            if (level == AccountLevel.LEVEL2)
                return _segments[0] + "-" + _segments[1];

            return accountCode;
        }

        private static IEnumerable<string> GetParentCodes(string accountCode)
        {
            var _segments = accountCode.Split('-');

            if (_segments.Length != 3)
                yield break;

            var _level = GetLevel(accountCode);

            if (_level != AccountLevel.LEVEL1)
                yield return _segments[0] + FIRST_LEVEL_SUFFIX;

            if (_level == AccountLevel.LEVEL3)
                yield return _segments[0] + "-" + _segments[1] + SECOND_LEVEL_SUFFIX;
        }
    }
}
