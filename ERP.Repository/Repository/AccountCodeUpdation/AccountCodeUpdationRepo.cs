using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace ERP.Repository.Repository
{
    /// <summary>
    /// A/C Code Updation - moves every ledger entry of one account onto another account.
    /// Only the Ledgers table is rewritten (AccountCode and ReferenceCode); master setup and the
    /// Transactions/Details/Installment mirrors are deliberately left alone, so accounts those
    /// depend on are refused outright rather than half moved.
    /// </summary>
    public class AccountCodeUpdationRepo : IAccountCodeUpdationRepo
    {
        private readonly DbContext _dbContext;
        private readonly IExternalSystemRepo _externalSystemRepo;

        /// <summary>
        /// Accounts the application itself writes to by a code baked into C#. Moving one succeeds in
        /// the database while the code keeps posting to the old code - no error, wrong account. Kept
        /// in sync with the literals in Constants/Accounts; GlobalVariables can extend it at runtime.
        /// </summary>
        private static readonly string[] _defaultProtectedAccounts =
        [
            "31-01-001", "31-01-002",
            "22-04-004", "22-04-005", "22-04-006", "22-04-007", "22-04-008",
            "71-01-001", "71-01-002", "71-21-001", "71-21-002",
            "12-01-001", "12-03-001",
            "15-01-001", "25-01-001",
            "22-01-001", "41-01-001",
            "92-01-001", "92-01-002",
            "91-11-101", "10-00-000",
        ];

        /// <summary>Rows above this get an extra confirmation - a slip here is expensive to unpick.</summary>
        private const int LARGE_RUN_ROWS = 5000;

        public AccountCodeUpdationRepo(DbContext dbContext, IExternalSystemRepo externalSystemRepo)
        {
            _dbContext = dbContext;
            _externalSystemRepo = externalSystemRepo;
        }

        #region READ

        public async Task<List<AccountCodeOptionVM>> SearchAccounts(string? branchCode, string? search, int limit)
        {
            var _search = search?.Trim() ?? "";

            var _accounts = await _dbContext.Masters
                                  .Where(x => x.Status == (int)Status.Active)
                                  //Third level only - first and second level are headings, entries post to the third.
                                  .Where(x => !x.AccountCode.EndsWith("000") && !x.AccountCode.EndsWith("-00-000"))
                                  .WhereIf(!string.IsNullOrWhiteSpace(branchCode) && branchCode!.ToUpper() != Constants.ALLDATA,
                                           x => x.BranchCode == branchCode)
                                  .WhereIf(_search != "", x => x.AccountCode!.Contains(_search) ||
                                                               x.AccountDescription!.ToUpper().Contains(_search.ToUpper()))
                                  .OrderBy(x => x.AccountCode)
                                  .Take(limit <= 0 ? 25 : limit)
                                  .Select(x => new AccountCodeOptionVM
                                  {
                                      AccountCode = x.AccountCode ?? "",
                                      AccountDescription = x.AccountDescription ?? "",
                                      BranchCode = x.BranchCode ?? "",
                                  })
                                  .ToListAsync();

            var _branches = await GetBranchNames();

            foreach (var _account in _accounts)
                _account.BranchName = _branches.TryGetValue(_account.BranchCode, out var _name) ? _name : _account.BranchCode;

            return _accounts;
        }

        /// <summary>
        /// The account card. Total and entry count cover the same branch and period the move will use,
        /// so the card and the review always agree - and a single year matches the General Ledger report.
        /// </summary>
        public async Task<AccountCodeDetailVM> GetAccountDetail(string accountCode, AccountCodeUpdationQueryVM scope)
        {
            var _branchCode = scope.BranchCode ?? "";

            var _master = await _dbContext.Masters
                                .FirstOrDefaultAsync(x => x.BranchCode == _branchCode && x.AccountCode == accountCode);

            if (_master == null)
                throw new Exception($"Account {accountCode} does not exist in this branch.");

            var _branches = await GetBranchNames();

            var _detail = new AccountCodeDetailVM
            {
                AccountCode = _master.AccountCode ?? "",
                AccountDescription = _master.AccountDescription ?? "",
                BranchCode = _master.BranchCode ?? "",
                BranchName = _branches.TryGetValue(_master.BranchCode ?? "", out var _name) ? _name : (_master.BranchCode ?? ""),
                IsActive = _master.Status == (int)Status.Active,
            };

            _detail.Balance = await TotalQuery(scope, accountCode).SumAsync(x => x.DebitAmount - x.CreditAmount);

            _detail.LedgerEntries = await BuildScopedQuery(scope, accountCode).CountAsync();

            _detail.BlockedReason = await GetBlockedReason(_branchCode, accountCode);

            return _detail;
        }

        public async Task<List<AccountCodeUpdationLogVM>> GetLogs(int limit)
        {
            var _logs = await _dbContext.AccountCodeUpdationLogs
                              .OrderByDescending(x => x.Id)
                              .Take(limit <= 0 ? 50 : limit)
                              .ToListAsync();

            if (_logs.Count == 0)
                return [];

            var _branches = await GetBranchNames();

            //Descriptions come from whichever branch row exists - the code is the same everywhere.
            var _codes = _logs.SelectMany(x => new[] { x.OldAccountCode, x.NewAccountCode })
                              .Where(x => x != null)
                              .Distinct()
                              .ToList();

            var _descriptions = await _dbContext.Masters
                                      .Where(x => _codes.Contains(x.AccountCode))
                                      .GroupBy(x => x.AccountCode)
                                      .Select(x => new { Code = x.Key, Description = x.Min(y => y.AccountDescription) })
                                      .ToDictionaryAsync(x => x.Code!, x => x.Description ?? "");

            var _result = new List<AccountCodeUpdationLogVM>();

            foreach (var _log in _logs)
            {
                _result.Add(new AccountCodeUpdationLogVM
                {
                    RunId = _log.Id,
                    OldAccountCode = _log.OldAccountCode,
                    OldAccountDescription = _descriptions.TryGetValue(_log.OldAccountCode ?? "", out var _oldName) ? _oldName : null,
                    NewAccountCode = _log.NewAccountCode,
                    NewAccountDescription = _descriptions.TryGetValue(_log.NewAccountCode ?? "", out var _newName) ? _newName : null,
                    BranchCode = _log.BranchCode,
                    BranchName = _log.BranchCode == null
                                    ? "All branches"
                                    : (_branches.TryGetValue(_log.BranchCode, out var _brName) ? _brName : _log.BranchCode),
                    FinancialYear = _log.FinancialYear,
                    RowsMoved = _log.AccountCodeRows + _log.ReferenceCodeRows,
                    RunBy = _log.CreatedBy,
                    RunAt = _log.CreationDate,
                    IsUndone = _log.IsUndone,
                    UndoneAt = _log.UndoneDate,
                    UndoneBy = _log.UndoneBy,
                    CanUndo = !_log.IsUndone && !await IsSupersededByLaterRun(_log),
                });
            }

            return _result;
        }

        #endregion

        #region PREVIEW

        public async Task<AccountCodeUpdationPreviewVM> Preview(AccountCodeUpdationQueryVM query)
        {
            var _preview = new AccountCodeUpdationPreviewVM();

            var _oldCode = query.OldAccountCode?.Trim() ?? "";
            var _newCode = query.NewAccountCode?.Trim() ?? "";

            if (_oldCode == "" || _newCode == "")
                throw new Exception("Pick the account to move from and the account to move into.");

            if (_oldCode == _newCode)
            {
                _preview.Blocks.Add("Both codes are the same. Pick a different account to move into.");
                return _preview;
            }

            //One branch per run - a third-level code is a different account in each branch, so a run across
            //every branch would merge unrelated accounts. Execute goes through here, so this guards it too.
            if (string.IsNullOrWhiteSpace(query.BranchCode) || query.BranchCode.ToUpper() == Constants.ALLDATA)
                throw new Exception("Pick one branch. Entries are moved one branch at a time.");

            var _cardBranch = query.BranchCode;

            _preview.OldAccount = await GetAccountDetailOrNull(_oldCode, query);
            _preview.NewAccount = await GetAccountDetailOrNull(_newCode, query);

            var _oldBlocked = await GetBlockedReason(_cardBranch, _oldCode);
            if (_oldBlocked != null)
                _preview.Blocks.Add(_oldBlocked);

            //Only structural checks apply to the destination - it is being written into, not emptied.
            if (_preview.NewAccount == null)
                _preview.Blocks.Add($"Account {_newCode} does not exist. Create it first.");
            else if (!_preview.NewAccount.IsActive)
                _preview.Blocks.Add($"Account {_newCode} is inactive. Activate it first.");

            if (!IsThirdLevel(_newCode))
                _preview.Blocks.Add($"{_newCode} is a first or second level account. Entries can only be moved into a third level account.");

            var _query = BuildScopedQuery(query, _oldCode);

            var _matches = await _query
                                 .Select(x => new
                                 {
                                     x.Id,
                                     x.CompanyCode,
                                     x.TransactionYear,
                                     x.Type,
                                     x.TransactionDate,
                                     x.DebitAmount,
                                     x.CreditAmount,
                                     IsAccount = x.AccountCode == _oldCode,
                                     IsReference = x.ReferenceCode == _oldCode,
                                 })
                                 .ToListAsync();

            _preview.AccountCodeRows = _matches.Count(x => x.IsAccount);
            _preview.ReferenceCodeRows = _matches.Count(x => x.IsReference);

            if (_matches.Count == 0)
            {
                _preview.Warnings.Add($"Account {_oldCode} has no entries in this selection. Nothing to move.");
                return _preview;
            }

            var _branches = await GetBranchNames();

            _preview.BranchWise = _matches.GroupBy(x => x.CompanyCode ?? "")
                                          .Select(x => new CountByKeyVM
                                          {
                                              Key = x.Key,
                                              Label = _branches.TryGetValue(x.Key, out var _n) ? _n : x.Key,
                                              Rows = x.Count(),
                                          })
                                          .OrderByDescending(x => x.Rows).ToList();

            _preview.YearWise = _matches.GroupBy(x => x.TransactionYear ?? "")
                                        .Select(x => new CountByKeyVM { Key = x.Key, Label = x.Key, Rows = x.Count() })
                                        .OrderByDescending(x => x.Key).ToList();

            _preview.TypeWise = _matches.GroupBy(x => x.Type ?? "")
                                        .Select(x => new CountByKeyVM { Key = x.Key, Label = x.Key, Rows = x.Count() })
                                        .OrderByDescending(x => x.Rows).ToList();

            _preview.FirstEntryDate = _matches.Min(x => x.TransactionDate);
            _preview.LastEntryDate = _matches.Max(x => x.TransactionDate);

            //The card totals are for the chosen period, so the amount leaving is measured the same way -
            //the "after" figures are then what each account holds for that period once the move is done.
            var _movedAmount = await TotalQuery(query, _oldCode).SumAsync(x => x.DebitAmount - x.CreditAmount);

            if (_preview.OldAccount != null)
                _preview.OldBalanceAfter = _preview.OldAccount.Balance - _movedAmount;

            if (_preview.NewAccount != null)
                _preview.NewBalanceAfter = _preview.NewAccount.Balance + _movedAmount;

            await AddOpeningEntryInfo(_preview, query, _oldCode);
            await AddDestinationBranchBlocks(_preview, _newCode);
            AddWarnings(_preview, _oldCode, _newCode);

            _preview.SampleEntries = await GetSampleEntries(query, _oldCode);

            return _preview;
        }

        #endregion

        #region EXECUTE / UNDO

        public async Task<AccountCodeUpdationResultVM> Execute(AccountCodeUpdationQueryVM query, string userName)
        {
            var _preview = await Preview(query);

            if (_preview.Blocks.Count > 0)
                throw new Exception(_preview.Blocks[0]);

            if (_preview.TotalRows == 0)
                throw new Exception($"Account {query.OldAccountCode} has no entries in this selection. Nothing to move.");

            if (_preview.Warnings.Count > 0 && !query.WarningsAcknowledged)
                throw new Exception("Read and accept the warnings on the review step before moving these entries.");

            var _oldCode = query.OldAccountCode.Trim();
            var _newCode = query.NewAccountCode.Trim();

            var _scoped = BuildScopedQuery(query, _oldCode);

            //Captured before the rewrite - this list is the only way back.
            var _accountIds = await _scoped.Where(x => x.AccountCode == _oldCode).Select(x => x.Id).ToListAsync();
            var _referenceIds = await _scoped.Where(x => x.ReferenceCode == _oldCode).Select(x => x.Id).ToListAsync();

            using var _transaction = await _dbContext.Database.BeginTransactionAsync();

            await _dbContext.Ledgers.Where(x => _accountIds.Contains(x.Id))
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.AccountCode, _newCode));

            await _dbContext.Ledgers.Where(x => _referenceIds.Contains(x.Id))
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.ReferenceCode, _newCode));

            var _log = new AccountCodeUpdationLog
            {
                OldAccountCode = _oldCode,
                NewAccountCode = _newCode,
                BranchCode = query.BranchCode,
                FinancialYear = query.FinancialYear,
                FromDate = query.FromDate,
                ToDate = query.ToDate,
                AccountCodeRows = _accountIds.Count,
                ReferenceCodeRows = _referenceIds.Count,
                AccountCodeLedgerIds = JsonSerializer.Serialize(_accountIds),
                ReferenceCodeLedgerIds = JsonSerializer.Serialize(_referenceIds),
                IsUndone = false,
                CreationDate = DateTime.UtcNow,
                CreatedBy = userName,
                Status = (int)Status.Active,
            };

            await _dbContext.AccountCodeUpdationLogs.AddAsync(_log);
            await _dbContext.SaveChangesAsync();

            await _transaction.CommitAsync();

            return new AccountCodeUpdationResultVM
            {
                RunId = _log.Id,
                RowsMoved = _accountIds.Count + _referenceIds.Count,
                OldBalanceAfter = _preview.OldBalanceAfter,
                NewBalanceAfter = _preview.NewBalanceAfter,
            };
        }

        public async Task<int> Undo(int runId, string userName)
        {
            var _log = await _dbContext.AccountCodeUpdationLogs.FirstOrDefaultAsync(x => x.Id == runId)
                       ?? throw new Exception("That run was not found.");

            if (_log.IsUndone)
                throw new Exception("This run has already been undone.");

            if (await IsSupersededByLaterRun(_log))
                throw new Exception("A later run has already moved some of these entries. Undo that run first.");

            var _accountIds = Deserialize(_log.AccountCodeLedgerIds);
            var _referenceIds = Deserialize(_log.ReferenceCodeLedgerIds);

            var _oldCode = _log.OldAccountCode;

            using var _transaction = await _dbContext.Database.BeginTransactionAsync();

            await _dbContext.Ledgers.Where(x => _accountIds.Contains(x.Id))
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.AccountCode, _oldCode));

            await _dbContext.Ledgers.Where(x => _referenceIds.Contains(x.Id))
                            .ExecuteUpdateAsync(x => x.SetProperty(p => p.ReferenceCode, _oldCode));

            _log.IsUndone = true;
            _log.UndoneDate = DateTime.UtcNow;
            _log.UndoneBy = userName;
            _log.ModificationDate = DateTime.UtcNow;
            _log.ModifiedBy = userName;

            await _dbContext.SaveChangesAsync();
            await _transaction.CommitAsync();

            return _accountIds.Count + _referenceIds.Count;
        }

        #endregion

        #region HELPERS

        /// <summary>
        /// Ledger rows the run covers: the old code in either column, narrowed by whatever branch,
        /// year and date filters the user chose.
        /// </summary>
        private IQueryable<Ledger> BuildScopedQuery(AccountCodeUpdationQueryVM query, string oldCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _query = _dbContext.Ledgers
                              .Where(x => x.AccountCode == oldCode || x.ReferenceCode == oldCode)
                              .WhereIf(!string.IsNullOrWhiteSpace(query.BranchCode), x => x.CompanyCode == query.BranchCode)
                              .WhereIf(!string.IsNullOrWhiteSpace(query.FinancialYear), x => x.TransactionYear == query.FinancialYear)
                              .WhereIf(query.FromDate != null, x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= query.FromDate!.Value.Date)
                              .WhereIf(query.ToDate != null, x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= query.ToDate!.Value.Date);

            //Opening entries written by the FY-closing job always move with the rest - leaving one
            //behind strands the balance it carries on the old account.
            return _query;
        }

        /// <summary>
        /// Rows behind the account's total for the chosen period: the code as account only (a reference
        /// posts no amount to it). With no year or date filter the opening entries are left out - each
        /// one repeats the previous year's balance, so summing them with all the years counts it twice.
        /// </summary>
        private IQueryable<Ledger> TotalQuery(AccountCodeUpdationQueryVM scope, string accountCode)
        {
            var _query = BuildScopedQuery(scope, accountCode).Where(x => x.AccountCode == accountCode);

            var _allTime = string.IsNullOrWhiteSpace(scope.FinancialYear) && scope.FromDate == null && scope.ToDate == null;

            if (_allTime)
                _query = _query.Where(x => x.CreatedBy != Constants.SYSTEM_FY_CLOSING);

            return _query;
        }

        /// <summary>
        /// Same rule as MasterRepo's THIRDLEVEL filter: xx-00-000 is first level, xx-xx-000 second.
        /// </summary>
        private static bool IsThirdLevel(string accountCode)
        {
            return !accountCode.EndsWith("000") && !accountCode.EndsWith("-00-000");
        }

        /// <summary>
        /// Why this account may not be moved, or null when it may. Ordered most specific first so
        /// the message names the real obstacle.
        /// </summary>
        private async Task<string?> GetBlockedReason(string? branchCode, string accountCode)
        {
            if (!IsThirdLevel(accountCode))
                return $"{accountCode} is a first or second level account. Only third level accounts can be moved.";

            if (accountCode.StartsWith(SaleCode.Installment))
                return $"{accountCode} is an installment account. Those are linked to the installment ledger and cannot be moved here.";

            var _protected = await GetProtectedAccounts();

            if (_protected.Contains(accountCode))
                return $"{accountCode} is used internally by the system and cannot be moved.";

            if (accountCode.StartsWith(SaleCode.Cash))
                return $"{accountCode} is a cash or bank account. Those are tied to payment setup and cannot be moved here.";

            if (accountCode.StartsWith(Constants.BRANCH_ACCOUNTS_IN_HEADOFFICE))
                return $"{accountCode} is a branch account. Those are used for inter-branch matching and cannot be moved.";

            var _childCount = await _dbContext.Masters.CountAsync(x => x.ControlCode == accountCode);
            if (_childCount > 0)
                return $"{accountCode} is a control account with {_childCount} accounts under it. Move those instead.";

            var _usedBy = await GetMasterSetupUsage(accountCode);
            if (_usedBy != null)
                return _usedBy;

            return null;
        }

        /// <summary>
        /// Master setup points at accounts by code. This utility does not rewrite those tables, so an
        /// account any of them rely on has to be changed there first or the setup silently breaks.
        /// </summary>
        private async Task<string?> GetMasterSetupUsage(string accountCode)
        {
            var _employees = await _dbContext.Employees
                                   .Where(x => x.Status == (int)Status.Active)
                                   .CountAsync(x => x.IncentiveCode == accountCode ||
                                                    x.AdvanceCode == accountCode ||
                                                    x.LoanCode == accountCode ||
                                                    x.CreditCardCode == accountCode);

            if (_employees > 0)
                return $"{accountCode} is set on {_employees} employee(s) in Employee Maintenance. Change it there first.";

            var _companies = await _dbContext.Companies
                                   .CountAsync(x => x.IncentiveDebitCode == accountCode ||
                                                    x.IncentiveCreditCode == accountCode ||
                                                    x.ControlCode == accountCode);

            if (_companies > 0)
                return $"{accountCode} is set on {_companies} company(s) in Company Maintenance. Change it there first.";

            return null;
        }

        private async Task<HashSet<string>> GetProtectedAccounts()
        {
            var _configured = await _externalSystemRepo.GetKeyValue(Constants.PROTECTED_ACCOUNT_CODES);

            var _codes = new HashSet<string>(_defaultProtectedAccounts, StringComparer.OrdinalIgnoreCase);

            if (!string.IsNullOrWhiteSpace(_configured))
            {
                foreach (var _code in _configured.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                    _codes.Add(_code);
            }

            return _codes;
        }

        /// <summary>
        /// When the run covers every branch, the destination has to exist in each branch that holds
        /// entries - otherwise those entries land on a code that branch has never heard of.
        /// </summary>
        private async Task AddDestinationBranchBlocks(AccountCodeUpdationPreviewVM preview, string newCode)
        {
            var _branchesInScope = preview.BranchWise.Select(x => x.Key).ToList();

            if (_branchesInScope.Count == 0)
                return;

            var _branchesHavingNewCode = await _dbContext.Masters
                                               .Where(x => x.AccountCode == newCode && x.Status == (int)Status.Active)
                                               .Select(x => x.BranchCode!)
                                               .ToListAsync();

            var _missing = _branchesInScope.Except(_branchesHavingNewCode).ToList();

            if (_missing.Count == 0)
                return;

            var _branches = await GetBranchNames();
            var _names = _missing.Select(x => _branches.TryGetValue(x, out var _n) ? _n : x);

            preview.Blocks.Add($"Account {newCode} does not exist in: {string.Join(", ", _names)}. Create it there, or run one branch at a time.");
        }

        private async Task AddOpeningEntryInfo(AccountCodeUpdationPreviewVM preview, AccountCodeUpdationQueryVM query, string oldCode)
        {
            var _opening = await BuildScopedQuery(query, oldCode)
                                 .Where(x => x.CreatedBy == Constants.SYSTEM_FY_CLOSING)
                                 .Select(x => new { x.DebitAmount, x.CreditAmount })
                                 .ToListAsync();

            preview.OpeningEntryRows = _opening.Count;
            preview.OpeningEntryAmount = _opening.Sum(x => x.DebitAmount - x.CreditAmount);
        }

        private void AddWarnings(AccountCodeUpdationPreviewVM preview, string oldCode, string newCode)
        {
            var _currentYear = _FinancialYear.GetCurrentFinancialYear();

            var _closedYears = preview.YearWise.Where(x => x.Key != _currentYear && x.Key != "").ToList();

            if (_closedYears.Count > 0)
            {
                var _rows = _closedYears.Sum(x => x.Rows);
                preview.Warnings.Add($"{_rows} entries belong to a closed financial year ({string.Join(", ", _closedYears.Select(x => x.Key))}). " +
                                     "Moving them changes that year's closing balances.");
            }

            if (preview.OpeningEntryRows > 0)
                preview.Warnings.Add($"{preview.OpeningEntryRows} opening entry(s) written by the year-end job are included.");

            if (IsSupplierRange(oldCode) != IsSupplierRange(newCode))
                preview.Warnings.Add("One of these accounts is a supplier account and the other is not. " +
                                     "Incentive reports and cost sheets read suppliers by code range, so the entries will change how they report.");

            if (TopLevel(oldCode) != TopLevel(newCode))
                preview.Warnings.Add($"These accounts are in different classes ({TopLevel(oldCode)} and {TopLevel(newCode)}). " +
                                     "Check this is intended - it moves the amount between the Balance Sheet and the Profit & Loss.");

            if (preview.TotalRows >= LARGE_RUN_ROWS)
                preview.Warnings.Add($"This moves {preview.TotalRows:N0} entries in one go.");
        }

        private async Task<List<LedgerEntryPreviewVM>> GetSampleEntries(AccountCodeUpdationQueryVM query, string oldCode)
        {
            var _entries = await BuildScopedQuery(query, oldCode)
                                 .OrderByDescending(x => x.TransactionDate).ThenByDescending(x => x.Id)
                                 .Take(10)
                                 .Select(x => new LedgerEntryPreviewVM
                                 {
                                     Id = x.Id,
                                     TransactionDate = x.TransactionDate,
                                     TransactionNumber = x.TransactionNumber,
                                     Type = x.Type,
                                     Description = x.Description,
                                     DebitAmount = x.DebitAmount,
                                     CreditAmount = x.CreditAmount,
                                     BranchCode = x.CompanyCode,
                                     MatchedOn = x.AccountCode == oldCode && x.ReferenceCode == oldCode ? "BOTH"
                                               : x.AccountCode == oldCode ? "ACCOUNT" : "REFERENCE",
                                 })
                                 .ToListAsync();

            return _entries;
        }

        private async Task<AccountCodeDetailVM?> GetAccountDetailOrNull(string accountCode, AccountCodeUpdationQueryVM scope)
        {
            try
            {
                return await GetAccountDetail(accountCode, scope);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// True when a later run has moved any of the same ledger rows. Reversing this run then
        /// would drag that later work back with it.
        /// </summary>
        private async Task<bool> IsSupersededByLaterRun(AccountCodeUpdationLog log)
        {
            var _later = await _dbContext.AccountCodeUpdationLogs
                               .Where(x => x.Id > log.Id && !x.IsUndone)
                               .Select(x => new { x.AccountCodeLedgerIds, x.ReferenceCodeLedgerIds })
                               .ToListAsync();

            if (_later.Count == 0)
                return false;

            var _mine = new HashSet<int>(Deserialize(log.AccountCodeLedgerIds));
            _mine.UnionWith(Deserialize(log.ReferenceCodeLedgerIds));

            foreach (var _run in _later)
            {
                if (Deserialize(_run.AccountCodeLedgerIds).Any(_mine.Contains))
                    return true;

                if (Deserialize(_run.ReferenceCodeLedgerIds).Any(_mine.Contains))
                    return true;
            }

            return false;
        }

        private async Task<Dictionary<string, string>> GetBranchNames()
        {
            return await _dbContext.Branches
                         .Where(x => x.Code != null)
                         .Select(x => new { Code = x.Code!, Name = x.Name ?? x.Code! })
                         .ToDictionaryAsync(x => x.Code, x => x.Name);
        }

        private static List<int> Deserialize(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return [];

            return JsonSerializer.Deserialize<List<int>>(json) ?? [];
        }

        private static bool IsSupplierRange(string code)
        {
            return code.StartsWith(Constants.REGISTERED_SUPPLIERS_ACCOUNT_RANGE) ||
                   code.StartsWith(Constants.ASSOCIATES_SUPPLIERS_ACCOUNT_RANGE);
        }

        private static string TopLevel(string code)
        {
            return code.Length >= 2 ? code[..2] : code;
        }

        #endregion
    }
}
