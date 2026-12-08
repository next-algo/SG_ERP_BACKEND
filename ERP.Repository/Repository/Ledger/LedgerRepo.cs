using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Common.ViewModel.ReceivableAgeing;
using ERP.Common.ViewModel.Report;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository.CashVoucher
{
    public class LedgerRepo : ILedgerRepo
    {
        private DbContext _dbContext;

        public LedgerRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int> CloseFinancialYear(string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var salesAccount = new string[] { "01-01-001", "30-99-999" };

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            #region REMOVE_PREVIOUS_OPENING BALANCE
            _dbContext.Ledgers.RemoveRange(_dbContext.Ledgers.Where(x => x.TransactionDate == lastDate_FinancialYear && x.TransactionYear == newFinancialYear));
            var _result = await _dbContext.SaveChangesAsync();
            #endregion

            var _openingBalances = await _dbContext.Ledgers
                                        .FromDate(FinancialYear)
                                        .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= lastDate_FinancialYear.Date)
                                        .Where(x => salesAccount[0].CompareTo(x.AccountCode) <= 0 && salesAccount[1].CompareTo(x.AccountCode) >= 0)
                                        .GroupBy(x => new { x.AccountCode, x.CompanyCode })
                                        .Select(x => new Ledger
                                        {
                                            CompanyCode = x.Key.CompanyCode,
                                            AccountCode = x.Key.AccountCode,
                                            DebitAmount = x.Sum(x => x.DebitAmount - x.CreditAmount) > 0 ? x.Sum(x => x.DebitAmount - x.CreditAmount) : 0,
                                            CreditAmount = x.Sum(x => x.DebitAmount - x.CreditAmount) < 0 ? -x.Sum(x => x.DebitAmount - x.CreditAmount) : 0,
                                            Description = Constants.OPENING_BALANCE,
                                            TransactionDate = lastDate_FinancialYear,
                                            CreationDate = DateTime.UtcNow,
                                            TransactionYear = newFinancialYear,
                                            Type = TransactionType.CRV,
                                            CreatedBy = Constants.SYSTEM_FY_CLOSING,
                                        })
                                        .Where(x => x.DebitAmount + x.CreditAmount != 0)
                                        .OrderBy(x => x.CompanyCode)
                                        .ThenBy(x => x.AccountCode)
                                        .ToListAsync();



            await _dbContext.Ledgers.AddRangeAsync(_openingBalances);
            _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<int> UPDATE_OPENING_ACCOUNTS_ENTRIES(string FinancialYear, List<AccountVM> StockValueBranchWise, List<string> ExcludeBranchList)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var salesAccount = new string[] { "01-01-001", "30-99-999" };

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            var _branchList = StockValueBranchWise.Select(x => x.BranchCode).ToList();

            #region REMOVE_PREVIOUS_OPENING BALANCE
            _dbContext.Ledgers.RemoveRange(_dbContext.Ledgers.Where(x => x.TransactionDate == lastDate_FinancialYear && x.TransactionYear == newFinancialYear && !ExcludeBranchList.Contains(x.CompanyCode)));
            var _result = await _dbContext.SaveChangesAsync();
            #endregion

            var _openingBalances = await _dbContext.Ledgers
                                        .FromDate(FinancialYear)
                                        .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= lastDate_FinancialYear.Date && !ExcludeBranchList.Contains(x.CompanyCode))
                                        .Where(x => salesAccount[0].CompareTo(x.AccountCode) <= 0 && salesAccount[1].CompareTo(x.AccountCode) >= 0)
                                        .GroupBy(x => new { x.AccountCode, x.CompanyCode })
                                        .Select(x => new Ledger
                                        {
                                            CompanyCode = x.Key.CompanyCode,
                                            AccountCode = x.Key.AccountCode,
                                            DebitAmount = x.Sum(x => x.DebitAmount - x.CreditAmount) > 0 ? x.Sum(x => x.DebitAmount - x.CreditAmount) : 0,
                                            CreditAmount = x.Sum(x => x.DebitAmount - x.CreditAmount) < 0 ? -x.Sum(x => x.DebitAmount - x.CreditAmount) : 0,
                                            Description = Constants.OPENING_BALANCE,
                                            TransactionDate = lastDate_FinancialYear,
                                            CreationDate = DateTime.UtcNow,
                                            TransactionYear = newFinancialYear,
                                            Type = TransactionType.CRV,
                                            CreatedBy = Constants.SYSTEM_FY_CLOSING,
                                        })
                                        .Where(x => x.DebitAmount + x.CreditAmount != 0)
                                        .OrderBy(x => x.CompanyCode)
                                        .ThenBy(x => x.AccountCode)
                                        .ToListAsync();

            var _allBranchList = _dbContext.Branches.Where(x => !ExcludeBranchList.Contains(x.Code)).Select(x => x.Code).ToList();

            foreach (var branch in _allBranchList)
            {
                var stockValueEntry = StockValueBranchWise.Where(x => x.BranchCode == branch).FirstOrDefault();
                var stockValue = (stockValueEntry != null)
                                                            ? stockValueEntry.OpeningAmount
                                                            : 0;
                var index = _openingBalances.FindIndex(x => x.CompanyCode == branch && x.AccountCode == Constants.STOCK_IN_HAND);
                if (index == -1)
                {
                    if (stockValue != 0)
                    {
                        _openingBalances.Add(new Ledger
                        {
                            CompanyCode = branch,
                            AccountCode = Constants.STOCK_IN_HAND,
                            DebitAmount = stockValue > 0 ? stockValue : 0,
                            CreditAmount = stockValue < 0 ? ((-1) * stockValue) : 0,
                            Description = Constants.OPENING_BALANCE,
                            TransactionDate = lastDate_FinancialYear,
                            CreationDate = DateTime.UtcNow,
                            TransactionYear = newFinancialYear,
                            Type = TransactionType.CRV,
                            CreatedBy = Constants.SYSTEM_FY_CLOSING,
                        });
                    }
                }
                else
                {
                    _openingBalances[index].DebitAmount = stockValue > 0 ? stockValue : 0;
                    _openingBalances[index].CreditAmount = stockValue < 0 ? ((-1) * stockValue) : 0;
                }
            }

            //Creating Trial Difference Entry In All Branches
            foreach (var branch in _allBranchList)
            {
                if (branch == Constants.HEADOFFICE) continue;

                var Difference = (-1) * _openingBalances.Where(x => x.CompanyCode == branch && x.AccountCode != Constants.STOCK_DIFF).Sum(x => x.DebitAmount - x.CreditAmount);
                var index = _openingBalances.FindIndex(x => x.CompanyCode == branch && x.AccountCode == Constants.STOCK_DIFF);

                if (index == -1)
                {
                    _openingBalances.Add(new Ledger
                    {
                        CompanyCode = branch,
                        AccountCode = Constants.STOCK_DIFF,
                        DebitAmount = Difference > 0 ? Difference : 0,
                        CreditAmount = Difference < 0 ? ((-1) * Difference) : 0,
                        Description = Constants.OPENING_BALANCE,
                        TransactionDate = lastDate_FinancialYear,
                        CreationDate = DateTime.UtcNow,
                        TransactionYear = newFinancialYear,
                        Type = TransactionType.CRV,
                        CreatedBy = Constants.SYSTEM_FY_CLOSING,
                    });
                }
                else
                {
                    _openingBalances[index].DebitAmount = Difference > 0 ? Difference : 0;
                    _openingBalances[index].CreditAmount = Difference < 0 ? ((-1) * Difference) : 0;
                }
            }



            await _dbContext.Ledgers.AddRangeAsync(_openingBalances);
            _result = await _dbContext.SaveChangesAsync();

            return _result;
        }
        public async Task<int> UPDATE_OPENING_ACCOUNTS_ENTRIES_FOR_SPECIFIC_BRANCH(string FinancialYear, List<AccountVM> StockValueBranchWise, List<string> BranchList)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var salesAccount = new string[] { "01-01-001", "30-99-999" };

            var lastDate_FinancialYear = _FinancialYear.GetEndingDate(FinancialYear);

            var newFinancialYear = _FinancialYear.GetCurrentFinancialYearFromDate(lastDate_FinancialYear.AddDays(1));

            #region REMOVE_PREVIOUS_OPENING BALANCE
            _dbContext.Ledgers.RemoveRange(_dbContext.Ledgers.Where(x => x.TransactionDate == lastDate_FinancialYear && x.TransactionYear == newFinancialYear && BranchList.Contains(x.CompanyCode)));
            var _result = await _dbContext.SaveChangesAsync();
            #endregion

            var _openingBalances = await _dbContext.Ledgers
                                        .FromDate(FinancialYear)
                                        .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= lastDate_FinancialYear.Date && BranchList.Contains(x.CompanyCode))
                                        .Where(x => salesAccount[0].CompareTo(x.AccountCode) <= 0 && salesAccount[1].CompareTo(x.AccountCode) >= 0)
                                        .GroupBy(x => new { x.AccountCode, x.CompanyCode })
                                        .Select(x => new Ledger
                                        {
                                            CompanyCode = x.Key.CompanyCode,
                                            AccountCode = x.Key.AccountCode,
                                            DebitAmount = x.Sum(x => x.DebitAmount - x.CreditAmount) > 0 ? x.Sum(x => x.DebitAmount - x.CreditAmount) : 0,
                                            CreditAmount = x.Sum(x => x.DebitAmount - x.CreditAmount) < 0 ? -x.Sum(x => x.DebitAmount - x.CreditAmount) : 0,
                                            Description = Constants.OPENING_BALANCE,
                                            TransactionDate = lastDate_FinancialYear,
                                            CreationDate = DateTime.UtcNow,
                                            TransactionYear = newFinancialYear,
                                            Type = TransactionType.CRV,
                                            CreatedBy = Constants.SYSTEM_FY_CLOSING,
                                        })
                                        .Where(x => x.DebitAmount + x.CreditAmount != 0)
                                        .OrderBy(x => x.CompanyCode)
                                        .ThenBy(x => x.AccountCode)
                                        .ToListAsync();

            foreach (var branch in BranchList)
            {
                var stockValueEntry = StockValueBranchWise.Where(x => x.BranchCode == branch).FirstOrDefault();
                var stockValue = (stockValueEntry != null)
                                                            ? stockValueEntry.OpeningAmount
                                                            : 0;
                var index = _openingBalances.FindIndex(x => x.CompanyCode == branch && x.AccountCode == Constants.STOCK_IN_HAND);
                if (index == -1)
                {
                    if (stockValue != 0)
                    {
                        _openingBalances.Add(new Ledger
                        {
                            CompanyCode = branch,
                            AccountCode = Constants.STOCK_IN_HAND,
                            DebitAmount = stockValue > 0 ? stockValue : 0,
                            CreditAmount = stockValue < 0 ? ((-1) * stockValue) : 0,
                            Description = Constants.OPENING_BALANCE,
                            TransactionDate = lastDate_FinancialYear,
                            CreationDate = DateTime.UtcNow,
                            TransactionYear = newFinancialYear,
                            Type = TransactionType.CRV,
                            CreatedBy = Constants.SYSTEM_FY_CLOSING,
                        });
                    }
                }
                else
                {
                    _openingBalances[index].DebitAmount = stockValue > 0 ? stockValue : 0;
                    _openingBalances[index].CreditAmount = stockValue < 0 ? ((-1) * stockValue) : 0;
                }
            }

            //Creating Trial Difference Entry
            foreach (var branch in BranchList)
            {
                if (branch == Constants.HEADOFFICE) continue;

                var Difference = (-1) * _openingBalances.Where(x => x.CompanyCode == branch && x.AccountCode != Constants.STOCK_DIFF).Sum(x => x.DebitAmount - x.CreditAmount);
                var index = _openingBalances.FindIndex(x => x.CompanyCode == branch && x.AccountCode == Constants.STOCK_DIFF);

                if (index == -1)
                {
                    _openingBalances.Add(new Ledger
                    {
                        CompanyCode = branch,
                        AccountCode = Constants.STOCK_DIFF,
                        DebitAmount = Difference > 0 ? Difference : 0,
                        CreditAmount = Difference < 0 ? ((-1) * Difference) : 0,
                        Description = Constants.OPENING_BALANCE,
                        TransactionDate = lastDate_FinancialYear,
                        CreationDate = DateTime.UtcNow,
                        TransactionYear = newFinancialYear,
                        Type = TransactionType.CRV,
                        CreatedBy = Constants.SYSTEM_FY_CLOSING,
                    });
                }
                else
                {
                    _openingBalances[index].DebitAmount = Difference > 0 ? Difference : 0;
                    _openingBalances[index].CreditAmount = Difference < 0 ? ((-1) * Difference) : 0;
                }
            }

            await _dbContext.Ledgers.AddRangeAsync(_openingBalances);
            _result = await _dbContext.SaveChangesAsync();

            return _result;
        }

        public async Task<double> CalculateOpeningBalance(DateTime To, string BranchCode, string AccountCode, string FinancialYear)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.Ledgers
                            .FromDate(financialYear: FinancialYear)
                            .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date < To.Date && x.CompanyCode == BranchCode && x.AccountCode == AccountCode)
                            .SumAsync(x => x.DebitAmount - x.CreditAmount);

        }
        public async Task<double> GetAccountBalance(string BranchCode, string AccountCode, string FinancialYear)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            return await _dbContext.Ledgers
                                   .FromDate(financialYear: FinancialYear)
                                   .Where(x => x.CompanyCode == BranchCode && x.AccountCode == AccountCode)
                                   .SumAsync(x => x.DebitAmount - x.CreditAmount);

        }
        public async Task<double> GetTotalAmountOfAccount(DateTime From, DateTime To, string BranchCode, string AccountCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            return await _dbContext.Ledgers
                            .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode && x.AccountCode == AccountCode && x.Description != Constants.OPENING_BALANCE)
                            .SumAsync(x => x.DebitAmount - x.CreditAmount);

        }
        /// <summary>
        /// Balance of every account under the given control codes before the From day (Control Ledger and
        /// Control Group Ledger). The day boundary is turned into a UTC instant once, so the date column is
        /// compared bare and its index can be used.
        /// </summary>
        public async Task<double> CalculateOpeningBalanceUsingControlCode(DateTime To, string BranchCode, string[] ControlCodes, string FinancialYear)
        {
            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var _beforeUtc = To.Date.AddHours(-_DateTime.GetUTCOffset());

            return await _dbContext.Ledgers
                            .FromDate(financialYear: FinancialYear)
                            .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                            .Where(x => x.Ledger.TransactionDate < _beforeUtc && x.Ledger.CompanyCode == BranchCode && ControlCodes.Contains(x.Master.ControlCode))
                            .SumAsync(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount);
        }


        public async Task<List<LedgerVM>> GetLedgers(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            return await _dbContext.Ledgers
                            .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode && x.AccountCode == AccountCode && x.TransactionYear == FinancialYear)
                            .OrderBy(x => x.TransactionDate.Date)
                            .ThenBy(x => x.Type)
                            .ThenBy(x => x.TransactionNumber)
                            //.OrderBy(x => x.TransactionDate)
                            //.ThenBy(x => x.TransactionNumber)
                            .Select(x => new LedgerVM
                            {
                                DateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                                Reference = x.TransactionNumber + _Converter.TypeConverter(x.Type),
                                TransactionNumber = x.TransactionNumber,
                                Type = x.Type,
                                Description = x.Description,
                                Debit = x.DebitAmount,
                                Credit = x.CreditAmount,
                                TaxAmount = x.TaxAmount,
                                TaxPercentage = x.TaxPercentage,
                                Balance = 0
                            })
                            .Where(x => !(x.Debit == 0 && x.Credit == 0))
                            .ToListAsync();
        }

        public async Task<List<ItemHistoryBySerialNumberVM>> GetItemHistoryBySerialNumber(DateTime? From, DateTime? To, string BranchCode, string StoreCode, string SerialNumber, string SearchType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From?.Date.AddHours(-_utcTimeOffset);
            var toDate = To?.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _result = await _dbContext.ItemSerialNumberHistories
                            .WhereIf(From != null && To != null, x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                            .WhereIf(StoreCode.ToUpper() != Constants.ALLDATA, x => x.StoreCode == StoreCode)
                            .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => x.BranchCode == BranchCode)
                            .WhereIf(SearchType.ToUpper() == Constants.SEARCH_TYPE_CONTAIN, x => x.SerialNumber.ToLower().Contains(SerialNumber.ToLower()))
                            .WhereIf(SearchType.ToUpper() == Constants.SEARCH_TYPE_EQUAL, x => x.SerialNumber.ToLower() == SerialNumber.ToLower())
                            .Where(x => x.Transaction.TransactionStatus != TransactionStatus.PENDING && x.Transaction.StoreCode != Constants.STOCK_IN_TRANSIT_STORE)
                            /* Hide the year-end carry-forward openings. The closing job writes one
                               opening row per serial still in stock, which just restates the position
                               the earlier rows already show - listing it would double the running
                               Balance. Manually scanned opening stock is NOT written by the job, so it
                               stays visible (it is the only "in" row those serials have). */
                            //NOTE the null check: 23,699 older/manually scanned opening rows have a
                            //NULL CreatedBy, and in SQL "NULL != 'SYSTEM-FY-CLOSING'" is NULL, not
                            //true - without this they would all be filtered out too.
                            .Where(x => x.CreatedBy == null || x.CreatedBy != Constants.SYSTEM_FY_CLOSING)
                            .Select(x => new ItemHistoryBySerialNumberVM
                            {
                                Id = x.Id,
                                //+1 = came IN, -1 = went OUT (same rule the stock engine uses)
                                Quantity = (x.Type == TransactionType.INV ||
                                            x.Type == TransactionType.PRN ||
                                            x.Type == TransactionType.ISS)
                                           ? -x.Quantity
                                           : x.Quantity,
                                TransactionDateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                                CreationDateTime = x.CreationDate.AddHours(_utcTimeOffset),
                                TransactionNumber = x.TransactionNumber,
                                Type = x.Type,
                                BranchCode = x.BranchCode,
                                BranchName = x.Branch.Name.Trim(),
                                StoreCode = x.StoreCode,
                                StoreName = (x.Type == TransactionType.MOV) ? (x.Transaction.Quantity > 0 ? "REC - " + x.Store.Description : "ISS - " + x.Store.Description) : x.Store.Description,
                                ItemCode = x.ItemCode,
                                ItemDescription = x.Item.ItemDescription,
                                SerialNumber = x.SerialNumber,
                                CreatedBy = x.CreatedBy,
                                ModifiedBy = x.ModifiedBy
                            })
                            .OrderBy(x => x.CreationDateTime)
                            .ToListAsync();

            return _result;
        }

        public async Task<List<SalaryLedgerReportVM>> GetSalaryLedgers(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _salaryData = await _dbContext.Details
                                               .WhereIf(SalaryType.ToUpper() != Constants.ALLDATA, x => SalaryType.Contains(x.Header.SalaryType))
                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.BranchCode == BranchCode && x.EmployeeCode == EmployeeCode)
                                               .Join(_dbContext.Employees, Detail => new { ec = Detail.EmployeeCode, bc = Detail.BranchCode }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Detail, Employee) => new { Detail, Employee })
                                               .Select(x => new SalaryLedgerReportVM
                                               {
                                                   DateTime = x.Detail.TransactionDate.AddHours(_utcTimeOffset),
                                                   TransactionNumber = x.Detail.TransactionNumber,
                                                   Type = x.Detail.Header.SalaryType,
                                                   EmployeeDay = x.Detail.EmployeeDay,
                                                   MonthlySalary = x.Employee.Salary,
                                                   SalaryAmount = x.Detail.SalaryAmount,
                                                   IncentiveAmount = x.Detail.IncentiveAmount,
                                                   OverTime = x.Detail.OverTime,
                                                   GrossAmount = x.Detail.GrossAmount,
                                                   TaxAmount = x.Detail.TaxAmount,
                                                   EOBAmount = x.Detail.EOBAmount,
                                                   InsuranceAmount = x.Detail.InsuranceAmount ?? 0,
                                                   AdvanceAmount = x.Detail.AdvanceAmount,
                                                   LoanDeduction = x.Detail.LoanDeduction,
                                                   NetAmount = x.Detail.NetAmount
                                               })
                                                .ToListAsync();
            //Welfare and Extra Welfare Data
            _salaryData.AddRange(await _dbContext.Ledgers
                       .WhereIf(SalaryType.ToUpper() != Constants.ALLDATA, x => SalaryType.Contains(x.Header.SalaryType))
                       .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.BranchCode1 == BranchCode && x.EmployeeCode == EmployeeCode)
                       .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
                       .Select(x => new SalaryLedgerReportVM
                       {
                           DateTime = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),
                           TransactionNumber = x.Ledger.TransactionNumber,
                           MonthlySalary = x.Employee.Salary,
                           Type = x.Ledger.Header.SalaryType,
                           SalaryAmount = x.Ledger.SalaryAmount,
                           GrossAmount = x.Ledger.GrossAmount,
                           TaxAmount = x.Ledger.TaxAmount,
                           NetAmount = x.Ledger.NetAmount
                       })
                       .ToListAsync());

            return _salaryData
                .OrderBy(x => x.DateTime)
                .ToList();

        }

        public async Task<List<SalaryLedgerReportVM>> GetSalarySummary(DateTime From, DateTime To, string BranchCode, string EmployeeCode, string SalaryType, string EmployeeType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _salaryData = await _dbContext.Details
                                               .WhereIf(SalaryType.ToUpper() != Constants.ALLDATA, x => x.Header.SalaryType == SalaryType)
                                               .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode))
                                               .WhereIf(EmployeeCode.ToUpper() != Constants.ALLDATA, x => EmployeeCode.Contains(x.EmployeeCode))
                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                               .Join(_dbContext.Employees, Detail => new { ec = Detail.EmployeeCode, bc = Detail.BranchCode }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Detail, Employee) => new { Detail, Employee })
                                               .WhereIf(EmployeeType == "1", x => x.Employee.Status == (int)Status.Active)
                                               .WhereIf(EmployeeType == "2", x => x.Employee.Status == (int)Status.NotActive)
                                               .Select(x => new SalaryLedgerReportVM
                                               {
                                                   CNIC = x.Employee.NICNumber,
                                                   BankAccountNumber = x.Employee.BankAccount,
                                                   AccountTitle = x.Employee.AccountTitle,

                                                   BranchCode = x.Detail.BranchCode,
                                                   EmployeeCode = x.Detail.EmployeeCode,
                                                   EmployeeName = x.Employee.Name,
                                                   DateTime = x.Detail.TransactionDate.AddHours(_utcTimeOffset),
                                                   TransactionNumber = x.Detail.TransactionNumber,
                                                   Type = x.Detail.Header.SalaryType,
                                                   EmployeeDay = x.Detail.EmployeeDay,
                                                   MonthlySalary = x.Employee.Salary,
                                                   SalaryAmount = x.Detail.SalaryAmount,

                                                   //IncentiveAmount = x.Detail.IncentiveAmount,
                                                   IncentiveAmount = x.Employee.IncentiveAmount,

                                                   OverTime = x.Detail.OverTime,
                                                   GrossAmount = x.Detail.GrossAmount,
                                                   TaxAmount = x.Detail.TaxAmount,
                                                   EOBAmount = x.Detail.EOBAmount,
                                                   InsuranceAmount = x.Detail.InsuranceAmount ?? 0,
                                                   AdvanceAmount = x.Detail.AdvanceAmount,
                                                   LoanDeduction = x.Detail.LoanDeduction,
                                                   NetAmount = x.Detail.NetAmount
                                               })
                                               .ToListAsync();
            //Welfare and Extra Welfare Data
            _salaryData.AddRange(await _dbContext.Ledgers
                       .WhereIf(SalaryType.ToUpper() != Constants.ALLDATA, x => x.Header.SalaryType == SalaryType)
                       .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode1))
                       .WhereIf(EmployeeCode.ToUpper() != Constants.ALLDATA, x => EmployeeCode.Contains(x.EmployeeCode))
                       .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                       .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
                       .WhereIf(EmployeeType == "1", x => x.Employee.Status == (int)Status.Active)
                       .WhereIf(EmployeeType == "2", x => x.Employee.Status == (int)Status.NotActive)
                       .Select(x => new SalaryLedgerReportVM
                       {
                           CNIC = x.Employee.NICNumber,
                           BankAccountNumber = x.Employee.BankAccount,
                           AccountTitle = x.Employee.AccountTitle,

                           BranchCode = x.Ledger.BranchCode1,
                           EmployeeCode = x.Ledger.EmployeeCode,
                           EmployeeName = x.Employee.Name,
                           DateTime = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),
                           TransactionNumber = x.Ledger.TransactionNumber,
                           MonthlySalary = x.Employee.Salary,
                           Type = x.Ledger.Header.SalaryType,
                           SalaryAmount = x.Ledger.SalaryAmount,
                           GrossAmount = x.Ledger.GrossAmount,
                           TaxAmount = x.Ledger.TaxAmount,
                           NetAmount = x.Ledger.NetAmount
                       })
                       .ToListAsync());

            //Get Incentive data of employees
            var _employeeList = _dbContext.Employees
                                .Where(x => !string.IsNullOrEmpty(x.Code))
                                .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode))
                                .WhereIf(EmployeeCode.ToUpper() != Constants.ALLDATA, x => EmployeeCode.Contains(x.Code))
                                .Select(x => new
                                {
                                    x.Code,
                                    x.BranchCode,
                                    x.IncentiveAmount,
                                })
                                .ToDictionary(x => x.Code + x.BranchCode);

            var _result = _salaryData
                             .GroupBy(x => new { x.BranchCode, x.EmployeeCode, x.EmployeeName, x.BankAccountNumber, x.AccountTitle, x.CNIC, x.MonthlySalary })
                             .Select(x => new SalaryLedgerReportVM
                             {
                                 CNIC = x.Key.CNIC,
                                 BankAccountNumber = x.Key.BankAccountNumber,
                                 AccountTitle = x.Key.AccountTitle,

                                 BranchCode = x.Key.BranchCode,
                                 EmployeeCode = x.Key.EmployeeCode,
                                 EmployeeName = x.Key.EmployeeName,
                                 //SalaryAmount = x.Sum(x => x.SalaryAmount),
                                 SalaryAmount = x.Key.MonthlySalary,
                                 IncentiveAmount = 0,
                                 OverTime = x.Sum(x => x.OverTime),
                                 GrossAmount = x.Sum(x => x.GrossAmount),
                                 TaxAmount = x.Sum(x => x.TaxAmount),
                                 EOBAmount = x.Sum(x => x.EOBAmount),
                                 InsuranceAmount = x.Sum(x => x.InsuranceAmount),
                                 AdvanceAmount = x.Sum(x => x.AdvanceAmount),
                                 LoanDeduction = x.Sum(x => x.LoanDeduction),
                                 NetAmount = x.Sum(x => x.NetAmount)
                             })
                             .OrderBy(x => x.BranchCode)
                             .ThenBy(x => x.EmployeeCode)
                             .ToList();

            foreach (var employee in _result)
            {
                if (_employeeList.ContainsKey(employee.EmployeeCode + employee.BranchCode))
                {
                    employee.IncentiveAmount = _employeeList[employee.EmployeeCode + employee.BranchCode].IncentiveAmount;
                }
            }

            return _result;

        }

        public async Task<List<SalaryDetailLedgerSummaryVM>> GetSalarySummary_GroupByCNIC(DateTime From, DateTime To, string EmployeeName)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _salaryData = await _dbContext.Details
                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                               .Join(_dbContext.Employees, Detail => new { ec = Detail.EmployeeCode, bc = Detail.BranchCode }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Detail, Employee) => new { Detail, Employee })
                                               .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA, x => x.Employee.AccountTitle.Contains(EmployeeName) || x.Employee.Name.Contains(EmployeeName))
                                               .Select(x => new SalaryDetailLedgerSummaryVM
                                               {
                                                   EmployeeCode = x.Employee.Code,
                                                   BranchName = x.Employee.Branch.Name.Trim(),

                                                   CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
                                                   BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
                                                   AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

                                                   SalaryAmount = x.Detail.SalaryAmount,
                                                   IncentiveAmount = x.Detail.IncentiveAmount,
                                                   OverTime = x.Detail.OverTime,
                                                   //GrossAmount = x.Detail.GrossAmount,
                                                   TaxAmount = x.Detail.TaxAmount,
                                                   AdvanceAmount = x.Detail.AdvanceAmount,
                                                   LoanDeduction = x.Detail.LoanDeduction,
                                                   EOBAmount = x.Detail.EOBAmount,
                                                   InsuranceAmount = x.Detail.InsuranceAmount ?? 0,
                                                   OtherDeductionAmount = x.Detail.OtherDeduction ?? 0,
                                                   //NetAmount = x.Detail.NetAmount
                                               })
                                               .ToListAsync();
            //Welfare Data
            _salaryData.AddRange(await _dbContext.Ledgers
                       .Where(x => x.Header.SalaryType == SalaryType.WELFARE)
                       .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                       .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
                       .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA, x => x.Employee.AccountTitle.Contains(EmployeeName) || x.Employee.Name.Contains(EmployeeName))

                       .Select(x => new SalaryDetailLedgerSummaryVM
                       {
                           EmployeeCode = x.Employee.Code,
                           BranchName = x.Employee.Branch.Name.Trim(),

                           CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
                           BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
                           AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

                           SalaryAmount = 0,
                           Welfare = x.Ledger.GrossAmount,
                           TaxAmount = x.Ledger.TaxAmount,
                           //NetAmount = x.Ledger.NetAmount
                       })
                       .ToListAsync());

            //Extra Welfare Data
            _salaryData.AddRange(await _dbContext.Ledgers
                       .Where(x => x.Header.SalaryType == SalaryType.EXTRA_WELFARE)
                       .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                       .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
                       .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA, x => x.Employee.AccountTitle.Contains(EmployeeName) || x.Employee.Name.Contains(EmployeeName))
                       .Select(x => new SalaryDetailLedgerSummaryVM
                       {
                           EmployeeCode = x.Employee.Code,
                           BranchName = x.Employee.Branch.Name.Trim(),

                           CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
                           BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
                           AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

                           SalaryAmount = 0,
                           ExtraWelfare = x.Ledger.GrossAmount,
                           TaxAmount = x.Ledger.TaxAmount,
                           //NetAmount = x.Ledger.NetAmount
                       })
                       .ToListAsync());

            var _result = _salaryData
                             .GroupBy(x => new { x.BankAccountNumber, x.AccountTitle, x.CNIC })
                             .Select(x => new SalaryDetailLedgerSummaryVM
                             {
                                 CNIC = x.Key.CNIC != null ? x.Key.CNIC.Trim() : x.Key.CNIC,
                                 BankAccountNumber = x.Key.BankAccountNumber != null ? x.Key.BankAccountNumber.Trim() : x.Key.BankAccountNumber,
                                 AccountTitle = x.Key.AccountTitle != null ? x.Key.AccountTitle.Trim() : x.Key.AccountTitle,

                                 EmployeeCode = x.Max(x => x.EmployeeCode),
                                 BranchName = x.Max(x => x.BranchName),

                                 SalaryAmount = x.Sum(x => x.SalaryAmount),
                                 IncentiveAmount = x.Sum(x => x.IncentiveAmount),
                                 OverTime = x.Sum(x => x.OverTime),
                                 Welfare = x.Sum(x => x.Welfare),
                                 ExtraWelfare = x.Sum(x => x.ExtraWelfare),
                                 AdvanceAmount = x.Sum(x => x.AdvanceAmount),
                                 LoanDeduction = x.Sum(x => x.LoanDeduction),
                                 TaxAmount = x.Sum(x => x.TaxAmount),
                                 EOBAmount = x.Sum(x => x.EOBAmount),
                                 InsuranceAmount = x.Sum(x => x.InsuranceAmount),
                                 OtherDeductionAmount = x.Sum(x => x.OtherDeductionAmount),
                             })
                             .OrderBy(x => x.AccountTitle)
                             .ToList();
            return _result;
        }

        //public async Task<dynamic> GetSalarySummary_GroupByCNIC_ExcelData(DateTime From, DateTime To, string EmployeeName)
        //{
        //    var months = new List<(int Year, int Month, string MonthName)>();
        //    for (var dt = new DateTime(From.Year, From.Month, 1); dt <= To; dt = dt.AddMonths(1))
        //    {
        //        months.Add((dt.Year, dt.Month, $"{dt:MMMM yyyy}"));
        //    }

        //    var _utcTimeOffset = _DateTime.GetUTCOffset();

        //    var _salaryData = await _dbContext.Details
        //                                       .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
        //                                       .Join(_dbContext.Employees, Detail => new { ec = Detail.EmployeeCode, bc = Detail.BranchCode }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Detail, Employee) => new { Detail, Employee })
        //                                       .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA, x => x.Employee.AccountTitle.Contains(EmployeeName) || x.Employee.Name.Contains(EmployeeName))
        //                                       .Select(x => new SalaryDetailLedgerSummaryVM
        //                                       {
        //                                           CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
        //                                           BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
        //                                           AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

        //                                           TransactionDate = x.Detail.TransactionDate,

        //                                           SalaryAmount = x.Detail.SalaryAmount,
        //                                           Days = x.Detail.EmployeeDay,
        //                                           IncentiveAmount = x.Detail.IncentiveAmount,
        //                                           OverTime = x.Detail.OverTime,
        //                                           //GrossAmount = x.Detail.GrossAmount,
        //                                           TaxAmount = x.Detail.TaxAmount,
        //                                           AdvanceAmount = x.Detail.AdvanceAmount,
        //                                           LoanDeduction = x.Detail.LoanDeduction,
        //                                           EOBAmount = x.Detail.EOBAmount,
        //                                           InsuranceAmount = x.Detail.InsuranceAmount ?? 0,
        //                                           OtherDeductionAmount = x.Detail.OtherDeduction ?? 0,
        //                                           //NetAmount = x.Detail.NetAmount
        //                                       })
        //                                       .ToListAsync();
        //    //Welfare Data
        //    _salaryData.AddRange(await _dbContext.Ledgers
        //               .Where(x => x.Header.SalaryType == SalaryType.WELFARE)
        //               .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
        //               .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
        //               .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA, x => x.Employee.AccountTitle.Contains(EmployeeName) || x.Employee.Name.Contains(EmployeeName))

        //               .Select(x => new SalaryDetailLedgerSummaryVM
        //               {
        //                   CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
        //                   BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
        //                   AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

        //                   TransactionDate = x.Ledger.TransactionDate,

        //                   SalaryAmount = 0,
        //                   Days = 0,
        //                   IncentiveAmount = 0,
        //                   OverTime = 0,
        //                   TaxAmount = x.Ledger.TaxAmount,
        //                   Welfare = x.Ledger.GrossAmount,
        //                   AdvanceAmount = 0,
        //                   LoanDeduction = 0,
        //                   EOBAmount = 0,
        //                   InsuranceAmount = 0,
        //                   OtherDeductionAmount = 0,
        //                   //NetAmount = x.Ledger.NetAmount
        //               })
        //               .ToListAsync());

        //    //Extra Welfare Data
        //    _salaryData.AddRange(await _dbContext.Ledgers
        //               .Where(x => x.Header.SalaryType == SalaryType.EXTRA_WELFARE)
        //               .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date)
        //               .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
        //               .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA, x => x.Employee.AccountTitle.Contains(EmployeeName) || x.Employee.Name.Contains(EmployeeName))
        //               .Select(x => new SalaryDetailLedgerSummaryVM
        //               {
        //                   CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
        //                   BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
        //                   AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

        //                   TransactionDate = x.Ledger.TransactionDate,

        //                   SalaryAmount = 0,
        //                   Days = 0,
        //                   IncentiveAmount = 0,
        //                   OverTime = 0,
        //                   TaxAmount = x.Ledger.TaxAmount,
        //                   ExtraWelfare = x.Ledger.GrossAmount,
        //                   AdvanceAmount = 0,
        //                   LoanDeduction = 0,
        //                   EOBAmount = 0,
        //                   InsuranceAmount = 0,
        //                   OtherDeductionAmount = 0,
        //                   //NetAmount = x.Ledger.NetAmount
        //               })
        //               .ToListAsync());

        //    var _employeeKey = _salaryData
        //                    .GroupBy(x => new { x.CNIC, x.AccountTitle, x.BankAccountNumber })
        //                    .OrderBy(x=>x.Key.AccountTitle)
        //                    .ToList();

        //    var salaryDataList = new List<SalaryLedgerDataVM>();

        //    foreach (var emp in _employeeKey)
        //    {
        //        var empData = new SalaryLedgerDataVM
        //        {
        //            CNIC = emp.Key.CNIC,
        //            AccountTitle = emp.Key.AccountTitle,
        //            BankAccountNumber = emp.Key.BankAccountNumber,
        //            Detail = new List<SalaryDetail>()
        //        };

        //        foreach (var month in months)
        //        {
        //            var monthRecords = _salaryData
        //                .Where(r => r.TransactionDate.Value.AddHours(_utcTimeOffset).Year == month.Year && r.TransactionDate.Value.AddHours(_utcTimeOffset).Month == month.Month);

        //            var record = new SalaryDetail
        //            {
        //                SalaryAmount = monthRecords.Sum(r => r.SalaryAmount),
        //                Days = monthRecords.Sum(r => r.Days),
        //                IncentiveAmount = monthRecords.Sum(r => r.IncentiveAmount),
        //                OverTime = monthRecords.Sum(r => r.OverTime),
        //                Welfare = monthRecords.Sum(r => r.Welfare),
        //                ExtraWelfare = monthRecords.Sum(r => r.ExtraWelfare),
        //                TaxAmount = monthRecords.Sum(r => r.TaxAmount),
        //                AdvanceAmount = monthRecords.Sum(r => r.AdvanceAmount),
        //                LoanDeduction = monthRecords.Sum(r => r.LoanDeduction),
        //                EOBAmount = monthRecords.Sum(r => r.EOBAmount),
        //                InsuranceAmount = monthRecords.Sum(r => r.InsuranceAmount),
        //                OtherDeductionAmount = monthRecords.Sum(r => r.OtherDeductionAmount)
        //            };

        //            empData.Detail.Add(record);
        //        }

        //        salaryDataList.Add(empData);
        //    }

        //    var monthKey = months
        //        .Select((m, idx) => new { idx, m.MonthName })
        //        .ToDictionary(x => x.idx, x => x.MonthName);

        //    return new
        //    {
        //        salaryData = salaryDataList,
        //        monthKey
        //    };
        //}

        public async Task<dynamic> GetSalarySummary_GroupByCNIC_ExcelData(DateTime From, DateTime To, string EmployeeName)
        {
            var months = new List<(int Year, int Month, string MonthName)>();
            for (var dt = new DateTime(From.Year, From.Month, 1); dt <= To; dt = dt.AddMonths(1))
                months.Add((dt.Year, dt.Month, $"{dt:MMMM yyyy}"));

            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            // Collect salary + welfare + extra welfare into a single queryable
            var detailsQuery = _dbContext.Details
                                .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                .Join(_dbContext.Employees,
                                    d => new { ec = d.EmployeeCode, bc = d.BranchCode },
                                    e => new { ec = e.Code, bc = e.BranchCode },
                                    (d, e) => new { d, e })
                                .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA,
                                         x => x.e.AccountTitle.Contains(EmployeeName) || x.e.Name.Contains(EmployeeName))
                                .Select(x => new SalaryDetailLedgerSummaryVM
                                {
                                    EmployeeCode = x.e.Code,
                                    EmployeeStatus = x.e.Status == (int)Status.Active ? "Active" : "Not Active",
                                    BranchName = x.e.Branch.Name.Trim(),
                                    BranchCode = x.e.BranchCode,

                                    CNIC = x.e.NICNumber,
                                    BankAccountNumber = x.e.BankAccount != null ? x.e.BankAccount.Trim() : x.e.BankAccount,
                                    AccountTitle = x.e.AccountTitle != null ? x.e.AccountTitle.Trim() : x.e.AccountTitle,
                                    TransactionDate = x.d.TransactionDate,

                                    SalaryAmount = x.d.SalaryAmount ?? 0,
                                    Days = x.d.EmployeeDay ?? 0,
                                    IncentiveAmount = x.d.IncentiveAmount ?? 0,
                                    OverTime = x.d.OverTime ?? 0,
                                    Welfare = 0,
                                    ExtraWelfare = 0,
                                    TaxAmount = x.d.TaxAmount,
                                    AdvanceAmount = x.d.AdvanceAmount ?? 0,
                                    LoanDeduction = x.d.LoanDeduction ?? 0,
                                    EOBAmount = x.d.EOBAmount ?? 0,
                                    InsuranceAmount = x.d.InsuranceAmount ?? 0,
                                    OtherDeductionAmount = x.d.OtherDeduction ?? 0
                                });

            var welfareQuery = _dbContext.Ledgers
                .Where(x => x.Header.SalaryType == SalaryType.WELFARE)
                .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                .Join(_dbContext.Employees,
                    l => new { ec = l.EmployeeCode, bc = l.BranchCode1 },
                    e => new { ec = e.Code, bc = e.BranchCode },
                    (l, e) => new { l, e })
                .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA,
                         x => x.e.AccountTitle.Contains(EmployeeName) || x.e.Name.Contains(EmployeeName))
                .Select(x => new SalaryDetailLedgerSummaryVM
                {
                    EmployeeCode = x.e.Code,
                    EmployeeStatus = x.e.Status == (int)Status.Active ? "Active" : "Not Active",
                    BranchName = x.e.Branch.Name.Trim(),
                    BranchCode = x.e.BranchCode,

                    CNIC = x.e.NICNumber,
                    BankAccountNumber = x.e.BankAccount != null ? x.e.BankAccount.Trim() : x.e.BankAccount,
                    AccountTitle = x.e.AccountTitle != null ? x.e.AccountTitle.Trim() : x.e.AccountTitle,
                    TransactionDate = x.l.TransactionDate,

                    SalaryAmount = 0,
                    Days = 0,
                    IncentiveAmount = 0,
                    OverTime = 0,
                    Welfare = x.l.GrossAmount,
                    ExtraWelfare = 0,
                    TaxAmount = x.l.TaxAmount,
                    AdvanceAmount = 0,
                    LoanDeduction = 0,
                    EOBAmount = 0,
                    InsuranceAmount = 0,
                    OtherDeductionAmount = 0
                });

            var extraWelfareQuery = _dbContext.Ledgers
                .Where(x => x.Header.SalaryType == SalaryType.EXTRA_WELFARE)
                .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                .Join(_dbContext.Employees,
                    l => new { ec = l.EmployeeCode, bc = l.BranchCode1 },
                    e => new { ec = e.Code, bc = e.BranchCode },
                    (l, e) => new { l, e })
                .WhereIf(!string.IsNullOrEmpty(EmployeeName) && EmployeeName.ToUpper() != Constants.ALLDATA,
                         x => x.e.AccountTitle.Contains(EmployeeName) || x.e.Name.Contains(EmployeeName))
                .Select(x => new SalaryDetailLedgerSummaryVM
                {
                    EmployeeCode = x.e.Code,
                    EmployeeStatus = x.e.Status == (int)Status.Active ? "Active" : "Not Active",
                    BranchName = x.e.Branch.Name.Trim(),
                    BranchCode = x.e.BranchCode,

                    CNIC = x.e.NICNumber,
                    BankAccountNumber = x.e.BankAccount != null ? x.e.BankAccount.Trim() : x.e.BankAccount,
                    AccountTitle = x.e.AccountTitle != null ? x.e.AccountTitle.Trim() : x.e.AccountTitle,
                    TransactionDate = x.l.TransactionDate,

                    SalaryAmount = 0,
                    Days = 0,
                    IncentiveAmount = 0,
                    OverTime = 0,
                    Welfare = 0,
                    ExtraWelfare = x.l.GrossAmount,
                    TaxAmount = x.l.TaxAmount,
                    AdvanceAmount = 0,
                    LoanDeduction = 0,
                    EOBAmount = 0,
                    InsuranceAmount = 0,
                    OtherDeductionAmount = 0
                });

            // Union all data into one query
            var allDataQuery = detailsQuery.Union(welfareQuery).Union(extraWelfareQuery);

            // Do grouping in DB: group by employee + year+month
            var grouped = await allDataQuery
                .GroupBy(x => new
                {
                    CNIC = x.CNIC,
                    AccountTitle = x.AccountTitle,
                    BankAccount = x.BankAccountNumber,
                    Year = x.TransactionDate.Value.AddHours(_utcTimeOffset).Year,
                    Month = x.TransactionDate.Value.AddHours(_utcTimeOffset).Month
                })
                .Select(g => new
                {
                    g.Key.CNIC,
                    g.Key.AccountTitle,
                    g.Key.BankAccount,
                    g.Key.Year,
                    g.Key.Month,
                    EmployeeCode = g.Max(x => x.EmployeeCode),
                    EmployeeStatus = g.Max(x => x.EmployeeStatus),
                    BranchName = g.Max(x => x.BranchName),
                    BranchCode = g.Max(x => x.BranchCode),
                    SalaryAmount = g.Sum(r => r.SalaryAmount),
                    Days = g.Sum(r => r.Days),
                    IncentiveAmount = g.Sum(r => r.IncentiveAmount),
                    OverTime = g.Sum(r => r.OverTime),
                    Welfare = g.Sum(r => r.Welfare),
                    ExtraWelfare = g.Sum(r => r.ExtraWelfare),
                    TaxAmount = g.Sum(r => r.TaxAmount),
                    AdvanceAmount = g.Sum(r => r.AdvanceAmount),
                    LoanDeduction = g.Sum(r => r.LoanDeduction),
                    EOBAmount = g.Sum(r => r.EOBAmount),
                    InsuranceAmount = g.Sum(r => r.InsuranceAmount),
                    OtherDeductionAmount = g.Sum(r => r.OtherDeductionAmount)
                })
                .ToListAsync();

            // Now pivot the grouped results into employee data
            var salaryDataList = grouped
            .GroupBy(g => new { g.CNIC, g.AccountTitle, g.BankAccount })
            .Select(emp =>
            {
                // Get the latest record once (by Year, then Month)
                var latestRecord = emp
                    .OrderByDescending(x => x.Year)
                    .ThenByDescending(x => x.Month)
                    .FirstOrDefault();

                return new SalaryLedgerDataVM
                {
                    CNIC = emp.Key.CNIC,
                    AccountTitle = emp.Key.AccountTitle,
                    BankAccountNumber = emp.Key.BankAccount,

                    EmployeeCode = latestRecord?.EmployeeCode,
                    BranchName = latestRecord?.BranchName,
                    BranchCode = latestRecord?.BranchCode,
                    EmployeeStatus = latestRecord?.EmployeeStatus,

                    Detail = months.Select(m => new SalaryDetail
                    {
                        EmployeeCode = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Max(e => e.EmployeeCode),
                        BranchName = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Max(e => e.BranchName),
                        SalaryAmount = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.SalaryAmount),
                        Days = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.Days),
                        IncentiveAmount = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.IncentiveAmount),
                        OverTime = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.OverTime),
                        Welfare = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.Welfare),
                        ExtraWelfare = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.ExtraWelfare),
                        TaxAmount = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.TaxAmount),
                        AdvanceAmount = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.AdvanceAmount),
                        LoanDeduction = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.LoanDeduction),
                        EOBAmount = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.EOBAmount),
                        InsuranceAmount = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.InsuranceAmount),
                        OtherDeductionAmount = emp.Where(e => e.Year == m.Year && e.Month == m.Month).Sum(e => e.OtherDeductionAmount)
                    }).ToList()
                };
            })
            .OrderBy(x => x.BranchCode)
            .ThenBy(x => x.EmployeeCode)
            .ToList();


            var monthKey = months
                .Select((m, idx) => new { idx, m.MonthName })
                .ToDictionary(x => x.idx, x => x.MonthName);

            return new
            {
                salaryData = salaryDataList,
                monthKey
            };
        }


        public async Task<List<SalaryDetailLedgerSummaryVM>> GetSalaryDetail_ByCNIC(DateTime From, DateTime To, string employeeCNIC)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _salaryData = await _dbContext.Details
                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                               .Join(_dbContext.Employees, Detail => new { ec = Detail.EmployeeCode, bc = Detail.BranchCode }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Detail, Employee) => new { Detail, Employee })
                                               .Where(x => x.Employee.NICNumber != null && x.Employee.NICNumber.Trim() == employeeCNIC.Trim())
                                               .Select(x => new SalaryDetailLedgerSummaryVM
                                               {
                                                   BranchCode = x.Detail.BranchCode,
                                                   BranchName = x.Detail.Branch.Name.Trim(),
                                                   EmployeeCode = x.Detail.EmployeeCode,
                                                   EmployeeName = x.Employee.Name,

                                                   TransactionNumber = x.Detail.TransactionNumber,
                                                   TransactionType = x.Detail.Header.SalaryType,
                                                   TransactionDate = x.Detail.TransactionDate.AddHours(_utcTimeOffset),

                                                   CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
                                                   BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
                                                   AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

                                                   SalaryAmount = x.Detail.SalaryAmount,
                                                   IncentiveAmount = x.Detail.IncentiveAmount,
                                                   OverTime = x.Detail.OverTime,
                                                   //GrossAmount = x.Detail.GrossAmount,
                                                   TaxAmount = x.Detail.TaxAmount,
                                                   AdvanceAmount = x.Detail.AdvanceAmount,
                                                   LoanDeduction = x.Detail.LoanDeduction,
                                                   EOBAmount = x.Detail.EOBAmount,
                                                   InsuranceAmount = x.Detail.InsuranceAmount ?? 0,
                                                   OtherDeductionAmount = x.Detail.OtherDeduction ?? 0,
                                                   //NetAmount = x.Detail.NetAmount
                                               })
                                               .ToListAsync();
            //Welfare Data
            _salaryData.AddRange(await _dbContext.Ledgers
                       .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                       .Where(x => x.Header.SalaryType == SalaryType.WELFARE)
                       .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
                       .Where(x => x.Employee.NICNumber != null && x.Employee.NICNumber.Trim() == employeeCNIC.Trim())
                       .Select(x => new SalaryDetailLedgerSummaryVM
                       {
                           BranchCode = x.Ledger.CompanyCode,
                           BranchName = x.Ledger.Company.Name.Trim(),
                           EmployeeCode = x.Ledger.EmployeeCode,
                           EmployeeName = x.Employee.Name,

                           TransactionNumber = x.Ledger.TransactionNumber,
                           TransactionType = x.Ledger.Header.SalaryType,
                           TransactionDate = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),

                           CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
                           BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
                           AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

                           SalaryAmount = 0,
                           Welfare = x.Ledger.GrossAmount,
                           TaxAmount = x.Ledger.TaxAmount,
                           //NetAmount = x.Ledger.NetAmount
                       })
                       .ToListAsync());

            //Extra Welfare Data
            _salaryData.AddRange(await _dbContext.Ledgers
                       .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                       .Where(x => x.Header.SalaryType == SalaryType.EXTRA_WELFARE)
                       .Join(_dbContext.Employees, Ledger => new { ec = Ledger.EmployeeCode, bc = Ledger.BranchCode1 }, Employee => new { ec = Employee.Code, bc = Employee.BranchCode }, (Ledger, Employee) => new { Ledger, Employee })
                       .Where(x => x.Employee.NICNumber != null && x.Employee.NICNumber.Trim() == employeeCNIC.Trim())
                       .Select(x => new SalaryDetailLedgerSummaryVM
                       {
                           BranchCode = x.Ledger.CompanyCode,
                           BranchName = x.Ledger.Company.Name.Trim(),
                           EmployeeCode = x.Ledger.EmployeeCode,
                           EmployeeName = x.Employee.Name,

                           TransactionNumber = x.Ledger.TransactionNumber,
                           TransactionType = x.Ledger.Header.SalaryType,
                           TransactionDate = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),

                           CNIC = x.Employee.NICNumber != null ? x.Employee.NICNumber.Trim() : x.Employee.NICNumber,
                           BankAccountNumber = x.Employee.BankAccount != null ? x.Employee.BankAccount.Trim() : x.Employee.BankAccount,
                           AccountTitle = x.Employee.AccountTitle != null ? x.Employee.AccountTitle.Trim() : x.Employee.AccountTitle,

                           SalaryAmount = 0,
                           ExtraWelfare = x.Ledger.GrossAmount,
                           TaxAmount = x.Ledger.TaxAmount,
                           //NetAmount = x.Ledger.NetAmount
                       })
                       .ToListAsync());

            return _salaryData.OrderBy(x => x.TransactionDate).ToList();
        }

        public async Task<List<LedgerVM>> GetLedgersUsingControlCode(DateTime From, DateTime To, string BranchCode, string[] ControlCodes, string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            return await _dbContext.Ledgers
                            .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                            .Where(x => x.Ledger.TransactionDate >= fromDate && x.Ledger.TransactionDate < toDate && x.Ledger.CompanyCode == BranchCode && ControlCodes.Contains(x.Master.ControlCode) && x.Ledger.TransactionYear == FinancialYear)
                            .OrderBy(x => x.Ledger.TransactionDate)
                            .ThenBy(x => x.Ledger.TransactionNumber)
                            .Select(x => new LedgerVM
                            {
                                DateTime = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),
                                AccountCode = x.Ledger.AccountCode,
                                ControlCode = x.Master.ControlCode,
                                Reference = x.Ledger.TransactionNumber + _Converter.TypeConverter(x.Ledger.Type),
                                TransactionNumber = x.Ledger.TransactionNumber,
                                Type = x.Ledger.Type,
                                Description = x.Ledger.Description,
                                Debit = x.Ledger.DebitAmount,
                                Credit = x.Ledger.CreditAmount,
                                TaxAmount = x.Ledger.TaxAmount,
                                TaxPercentage = x.Ledger.TaxPercentage,
                                Balance = 0
                            })
                            .ToListAsync();
        }

        /// <summary>
        /// Item lines (Transactions) of documents posted to accounts under the given control codes, for the
        /// Control (Group) Detail Ledger. Same UTC window as GetLedgersUsingControlCode, so every ledger
        /// entry finds the item lines of its own document.
        /// </summary>
        public async Task<List<LedgerVM>> GetItemLinesUsingControlCode(DateTime From, DateTime To, string BranchCode, string[] ControlCodes)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            return await _dbContext.Transactions
                            .AsNoTracking()
                            .Join(_dbContext.Masters, Transaction => new { ac = Transaction.ReferenceCode, cc = Transaction.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Transaction, Master) => new { Transaction, Master })
                            .Where(x => x.Transaction.TransactionDate >= fromDate && x.Transaction.TransactionDate < toDate && x.Transaction.CompanyCode == BranchCode && ControlCodes.Contains(x.Master.ControlCode))
                            .Select(x => new LedgerVM
                            {
                                DateTime = x.Transaction.TransactionDate.AddHours(_utcTimeOffset),
                                AccountCode = x.Transaction.ReferenceCode,
                                ControlCode = x.Master.ControlCode,
                                Reference = x.Transaction.TransactionNumber + _Converter.TypeConverter(x.Transaction.Type),
                                TransactionNumber = x.Transaction.TransactionNumber,
                                Type = x.Transaction.Type,
                                Description = x.Transaction.Item.ItemDescription,
                                Debit = x.Transaction.DebitAmount,
                                Credit = x.Transaction.CreditAmount,
                                Balance = 0,
                                Quantity = x.Transaction.Quantity,
                                CategoryName = x.Transaction.Item.Category.Description.Trim(),
                                GstInvoiceNumber = x.Transaction.Header.GSTInv,
                                GstInvoiceDate = x.Transaction.Header.InvDate,
                                ReferenceOrDo = x.Transaction.Header.ReferenceDescription,
                            })
                            .ToListAsync();
        }

        public async Task<List<BankRegisterVM>> GetBankLedger(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            return await _dbContext.Ledgers
                            .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode && x.AccountCode == AccountCode && x.TransactionYear == FinancialYear)
                            .OrderBy(x => x.TransactionDate)
                            .ThenBy(x => x.TransactionNumber)
                            .Select(x => new BankRegisterVM
                            {
                                DateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                                Reference = x.TransactionNumber + _Converter.TypeConverter(x.Type),
                                TransactionNumber = x.TransactionNumber,
                                Type = x.Type,
                                Description = x.Description,
                                TransactionId = x.Header.TrnId,
                                AccountTitle = x.Header.AccountTitle,
                                FromBankName = x.Header.FromBankName,
                                ChequeDate = x.Header.ChequeDate == DateOnly.MinValue ? null : x.Header.ChequeDate,
                                ChequeNumber = x.Header.ChequeNumber,
                                Debit = x.DebitAmount,
                                Credit = x.CreditAmount,
                                Balance = 0
                            })
                            .ToListAsync();

        }

        public async Task<dynamic> TrialBalance(DateTime From, DateTime To, string BranchCode, string Level, string FinancialYear, string AccountCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            //Here we'll get all account names
            var _accDetails = await _dbContext.Masters
                                    .WhereIf(Level.ToUpper() != Constants.ALLDATA && Level == Constants.FIRSTLEVEL, x => x.AccountCode.EndsWith("-00-000") && x.AccountCode.EndsWith("000"))
                                    .WhereIf(Level.ToUpper() != Constants.ALLDATA && Level == Constants.SECONDLEVEL, x => !x.AccountCode.Contains("-00-") && x.AccountCode.EndsWith("000"))
                                    .WhereIf(Level.ToUpper() != Constants.ALLDATA && Level == Constants.THIRDLEVEL, x => !x.AccountCode.EndsWith("000") && !x.AccountCode.EndsWith("-00-000"))
                                    .WhereIf(BranchCode.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode))
                                    .WhereIf(AccountCode.ToUpper() != Constants.ALLDATA, x => x.AccountCode.Contains(AccountCode))
                                    .GroupBy(x => new { x.AccountCode, x.AccountDescription })
                                    .Select(x => new Master
                                    {
                                        AccountCode = x.Key.AccountCode,
                                        AccountDescription = x.Key.AccountDescription,
                                    })
                                    .ToDictionaryAsync(x => x.AccountCode);

            var _curTransactions = await _dbContext.Ledgers
                                        .FromDate(FinancialYear)
                                        .WhereIf(true, x => !x.AccountCode.EndsWith("-00-000") && !x.AccountCode.EndsWith("000"))
                                        .WhereIf(AccountCode.ToUpper() != Constants.ALLDATA, x => x.AccountCode.Contains(AccountCode))
                                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode)
                                        .GroupBy(x => new { AccountCode = (Level == Constants.FIRSTLEVEL) ? x.AccountCode.Substring(0, 2) : (Level == Constants.SECONDLEVEL ? x.AccountCode.Substring(0, 5) : x.AccountCode) })
                                        .Select(x => new AccountVM
                                        {
                                            AccountCode = x.Key.AccountCode,
                                            DebitAmount = x.Sum(x => x.DebitAmount),
                                            CreditAmount = x.Sum(x => x.CreditAmount),
                                        })
                                        .ToListAsync();

            var _openingBalances = await _dbContext.Ledgers
                                        .FromDate(FinancialYear)
                                        .Where(x => x.TransactionDate < fromDate && x.CompanyCode == BranchCode)
                                        .WhereIf(AccountCode.ToUpper() != Constants.ALLDATA, x => x.AccountCode.Contains(AccountCode))
                                        .GroupBy(x => new { AccountCode = (Level == Constants.FIRSTLEVEL) ? x.AccountCode.Substring(0, 2) : (Level == Constants.SECONDLEVEL ? x.AccountCode.Substring(0, 5) : x.AccountCode) })
                                        .Select(x => new AccountVM
                                        {
                                            AccountCode = x.Key.AccountCode,
                                            OpeningAmount = x.Sum(x => x.DebitAmount - x.CreditAmount),
                                        })
                                        .Where(x => x.OpeningAmount != 0)
                                        .ToListAsync();

            var trialBalance = new Dictionary<string, AccountVM>();

            foreach (var item in _openingBalances)
            {
                item.AccountCode = (Level == Constants.FIRSTLEVEL) ?
                                    item.AccountCode + "-00-000" :
                                    ((Level == Constants.SECONDLEVEL) ?
                                                                    (item.AccountCode + "-000") :

                                                                    (item.AccountCode));
                if (_accDetails.ContainsKey(item.AccountCode))
                {
                    item.AccountName = _accDetails[item.AccountCode].AccountDescription;
                }
                else
                    item.AccountName = "";

                //item.AccountName = _accDetails[item.AccountCode].AccountDescription;
                trialBalance[item.AccountCode] = item;
            }

            foreach (var item in _curTransactions)
            {
                item.AccountCode = (Level == Constants.FIRSTLEVEL) ?
                                    item.AccountCode + "-00-000" :
                                    ((Level == Constants.SECONDLEVEL) ?
                                                                    (item.AccountCode + "-000") :
                                                                    (item.AccountCode));

                if (_accDetails.ContainsKey(item.AccountCode))
                {
                    item.AccountName = _accDetails[item.AccountCode].AccountDescription;
                }
                else
                    item.AccountName = "";

                //item.AccountName = _accDetails[item.AccountCode].AccountDescription;

                if (trialBalance.ContainsKey(item.AccountCode))
                {
                    trialBalance[item.AccountCode].DebitAmount += item.DebitAmount;
                    trialBalance[item.AccountCode].CreditAmount += item.CreditAmount;
                }
                else
                    trialBalance[item.AccountCode] = item;
            }
            return trialBalance.Values
                .OrderBy(x => x.AccountCode);
            //.Where(x => (x.OpeningAmount + x.DebitAmount + x.CreditAmount) != 0);
        }

        public async Task<dynamic> BalanceReport(BalanceReportVM balanceReportVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = balanceReportVM.From.Value.Date.AddHours(-_utcTimeOffset);
            var toDate = balanceReportVM.To.Value.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(balanceReportVM.FinancialYear)) throw new Exception("Invalid Financial Year");

            string? _accountCodeFrom = null;
            string? _accountCodeTo = null;

            string[]? _accountsIncludeL1 = null;
            string[]? _accountsIncludeL2 = null;
            string[]? _accountsIncludeL3 = null;

            string[]? _accountsExcludeL1 = null;
            string[]? _accountsExcludeL2 = null;
            string[]? _accountsExcludeL3 = null;

            if (balanceReportVM.AccountCodeRange.ToUpper() != Constants.NONE)
            {
                var _ranges = balanceReportVM.AccountCodeRange.Split("_");
                _accountCodeFrom = _ranges[0];
                _accountCodeTo = _ranges[1];
            }

            if (balanceReportVM.AccountCodeIncludeL1.ToUpper() != Constants.NONE)
            {
                _accountsIncludeL1 = balanceReportVM.AccountCodeIncludeL1.Split(",");
            }

            if (balanceReportVM.AccountCodeIncludeL2.ToUpper() != Constants.NONE)
            {
                _accountsIncludeL2 = balanceReportVM.AccountCodeIncludeL2.Split(",");
            }

            if (balanceReportVM.AccountCodeIncludeL3.ToUpper() != Constants.NONE)
            {
                _accountsIncludeL3 = balanceReportVM.AccountCodeIncludeL3.Split(",");
            }


            if (balanceReportVM.AccountCodeExcludeL1.ToUpper() != Constants.NONE)
            {
                _accountsExcludeL1 = balanceReportVM.AccountCodeExcludeL1.Split(",");
            }

            if (balanceReportVM.AccountCodeExcludeL2.ToUpper() != Constants.NONE)
            {
                _accountsExcludeL2 = balanceReportVM.AccountCodeExcludeL2.Split(",");
            }

            if (balanceReportVM.AccountCodeExcludeL3.ToUpper() != Constants.NONE)
            {
                _accountsExcludeL3 = balanceReportVM.AccountCodeExcludeL3.Split(",");
            }

            //Here we'll get all account names
            var _accDetails = await _dbContext.Masters
                                    .WhereIf(balanceReportVM.Level.ToUpper() != Constants.ALLDATA && balanceReportVM.Level == Constants.FIRSTLEVEL, x => x.AccountCode.EndsWith("-00-000") && x.AccountCode.EndsWith("000"))
                                    .WhereIf(balanceReportVM.Level.ToUpper() != Constants.ALLDATA && balanceReportVM.Level == Constants.SECONDLEVEL, x => !x.AccountCode.Contains("-00-") && x.AccountCode.EndsWith("000"))
                                    .WhereIf(balanceReportVM.Level.ToUpper() != Constants.ALLDATA && balanceReportVM.Level == Constants.THIRDLEVEL, x => !x.AccountCode.EndsWith("000") && !x.AccountCode.EndsWith("-00-000"))
                                    .WhereIf(balanceReportVM.BranchCode.ToUpper() != Constants.ALLDATA, x => balanceReportVM.BranchCode.Contains(x.BranchCode))

                                    .WhereIf(_accountCodeFrom != null && _accountCodeTo != null, x => _accountCodeFrom.CompareTo(x.AccountCode) <= 0 && _accountCodeTo.CompareTo(x.AccountCode) >= 0)

                                    .WhereIf(_accountsIncludeL1 != null, x => _accountsIncludeL1.Contains(x.AccountCode.Substring(0, 2)))
                                    .WhereIf(_accountsIncludeL2 != null, x => _accountsIncludeL2.Contains(x.AccountCode.Substring(0, 5)))
                                    .WhereIf(_accountsIncludeL3 != null, x => _accountsIncludeL3.Contains(x.AccountCode))

                                    .WhereIf(_accountsExcludeL1 != null, x => !_accountsExcludeL1.Contains(x.AccountCode.Substring(0, 2)))
                                    .WhereIf(_accountsExcludeL2 != null, x => !_accountsExcludeL2.Contains(x.AccountCode.Substring(0, 5)))
                                    .WhereIf(_accountsExcludeL3 != null, x => !_accountsExcludeL3.Contains(x.AccountCode))

                                    .GroupBy(x => new { x.AccountCode, x.AccountDescription, x.BranchCode, x.Branch.Abbreviation })
                                    .Select(x => new
                                    {
                                        AccountCode = x.Key.AccountCode,
                                        AccountDescription = x.Key.AccountDescription,
                                        BranchCode = x.Key.BranchCode,
                                        BranchName = x.Key.Abbreviation
                                    })
                                    .IgnoreQueryFilters()
                                    .ToDictionaryAsync(x => x.AccountCode + x.BranchCode);

            var _curTransactions = await _dbContext.Ledgers
                                        .FromDate(balanceReportVM.FinancialYear)
                                        .WhereIf(true, x => !x.AccountCode.EndsWith("-00-000") && !x.AccountCode.EndsWith("000"))

                                        .WhereIf(_accountCodeFrom != null && _accountCodeTo != null, x => _accountCodeFrom.CompareTo(x.AccountCode) <= 0 && _accountCodeTo.CompareTo(x.AccountCode) >= 0)

                                        .WhereIf(_accountsIncludeL1 != null, x => _accountsIncludeL1.Contains(x.AccountCode.Substring(0, 2)))
                                        .WhereIf(_accountsIncludeL2 != null, x => _accountsIncludeL2.Contains(x.AccountCode.Substring(0, 5)))
                                        .WhereIf(_accountsIncludeL3 != null, x => _accountsIncludeL3.Contains(x.AccountCode))

                                        .WhereIf(_accountsExcludeL1 != null, x => !_accountsExcludeL1.Contains(x.AccountCode.Substring(0, 2)))
                                        .WhereIf(_accountsExcludeL2 != null, x => !_accountsExcludeL2.Contains(x.AccountCode.Substring(0, 5)))
                                        .WhereIf(_accountsExcludeL3 != null, x => !_accountsExcludeL3.Contains(x.AccountCode))

                                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && balanceReportVM.BranchCode.Contains(x.CompanyCode))
                                        .GroupBy(x => new { AccountCode = (balanceReportVM.Level == Constants.FIRSTLEVEL) ? x.AccountCode.Substring(0, 2) : (balanceReportVM.Level == Constants.SECONDLEVEL ? x.AccountCode.Substring(0, 5) : x.AccountCode), x.CompanyCode })
                                        .Select(x => new AccountVM
                                        {
                                            AccountCode = x.Key.AccountCode,
                                            BranchCode = x.Key.CompanyCode,
                                            DebitAmount = x.Sum(x => x.DebitAmount),
                                            CreditAmount = x.Sum(x => x.CreditAmount),
                                        })
                                        .ToListAsync();

            var _openingBalances = await _dbContext.Ledgers
                                        .FromDate(balanceReportVM.FinancialYear)
                                        .Where(x => x.TransactionDate < fromDate && balanceReportVM.BranchCode.Contains(x.CompanyCode))

                                        .WhereIf(_accountCodeFrom != null && _accountCodeTo != null, x => _accountCodeFrom.CompareTo(x.AccountCode) <= 0 && _accountCodeTo.CompareTo(x.AccountCode) >= 0)

                                        .WhereIf(_accountsIncludeL1 != null, x => _accountsIncludeL1.Contains(x.AccountCode.Substring(0, 2)))
                                        .WhereIf(_accountsIncludeL2 != null, x => _accountsIncludeL2.Contains(x.AccountCode.Substring(0, 5)))
                                        .WhereIf(_accountsIncludeL3 != null, x => _accountsIncludeL3.Contains(x.AccountCode))

                                        .WhereIf(_accountsExcludeL1 != null, x => !_accountsExcludeL1.Contains(x.AccountCode.Substring(0, 2)))
                                        .WhereIf(_accountsExcludeL2 != null, x => !_accountsExcludeL2.Contains(x.AccountCode.Substring(0, 5)))
                                        .WhereIf(_accountsExcludeL3 != null, x => !_accountsExcludeL3.Contains(x.AccountCode))

                                        .GroupBy(x => new { AccountCode = (balanceReportVM.Level == Constants.FIRSTLEVEL) ? x.AccountCode.Substring(0, 2) : (balanceReportVM.Level == Constants.SECONDLEVEL ? x.AccountCode.Substring(0, 5) : x.AccountCode), x.CompanyCode })
                                        .Select(x => new AccountVM
                                        {
                                            AccountCode = x.Key.AccountCode,
                                            BranchCode = x.Key.CompanyCode,
                                            OpeningAmount = x.Sum(x => x.DebitAmount - x.CreditAmount),
                                        })
                                        .Where(x => x.OpeningAmount != 0)
                                        .ToListAsync();

            var trialBalance = new Dictionary<string, AccountVM>();

            foreach (var item in _openingBalances)
            {
                item.AccountCode = (balanceReportVM.Level == Constants.FIRSTLEVEL) ?
                                    item.AccountCode + "-00-000" :
                                    ((balanceReportVM.Level == Constants.SECONDLEVEL) ?
                                                                    (item.AccountCode + "-000") :
                                                                    (item.AccountCode));

                if (_accDetails.ContainsKey(item.AccountCode + item.BranchCode))
                {
                    item.AccountName = _accDetails[item.AccountCode + item.BranchCode].AccountDescription;

                    item.BranchName = _accDetails[item.AccountCode + item.BranchCode].BranchName;
                }
                else
                {
                    item.AccountName = "";
                    item.BranchName = "";
                }

                //item.AccountName = _accDetails[item.AccountCode + item.BranchCode].AccountDescription;

                //item.BranchName = _accDetails[item.AccountCode + item.BranchCode].BranchName;

                trialBalance[item.AccountCode + item.BranchCode] = item;
            }

            foreach (var item in _curTransactions)
            {
                item.AccountCode = (balanceReportVM.Level == Constants.FIRSTLEVEL) ?
                                    item.AccountCode + "-00-000" :
                                    ((balanceReportVM.Level == Constants.SECONDLEVEL) ?
                                                                    (item.AccountCode + "-000") :
                                                                    (item.AccountCode));


                if (_accDetails.ContainsKey(item.AccountCode + item.BranchCode))
                {
                    item.AccountName = _accDetails[item.AccountCode + item.BranchCode].AccountDescription;

                    item.BranchName = _accDetails[item.AccountCode + item.BranchCode].BranchName;
                }
                else
                {
                    item.AccountName = "";
                    item.BranchName = "";
                }

                //item.AccountName = _accDetails[item.AccountCode + item.BranchCode].AccountDescription;

                //item.BranchName = _accDetails[item.AccountCode + item.BranchCode].BranchName;


                if (trialBalance.ContainsKey(item.AccountCode + item.BranchCode))
                {
                    trialBalance[item.AccountCode + item.BranchCode].DebitAmount += item.DebitAmount;
                    trialBalance[item.AccountCode + item.BranchCode].CreditAmount += item.CreditAmount;
                }
                else
                    trialBalance[item.AccountCode + item.BranchCode] = item;
            }

            string? _currentDateOrBranch = null;
            AccountVM TotalResult = new AccountVM();
            var branchWiseBalanceReport = new Dictionary<string, AccountVM>();

            if (balanceReportVM.IsBranchWise == true)
            {
                var _sortedTrialBalance = trialBalance.Values.OrderBy(x => x.BranchCode).ThenBy(x => x.AccountCode);

                foreach (var item in _sortedTrialBalance)
                {
                    if (_currentDateOrBranch != null && item.BranchCode != _currentDateOrBranch)
                    {
                        TotalResult.AccountName = "TOTAL";
                        branchWiseBalanceReport[_currentDateOrBranch + "TOTAL"] = TotalResult;
                        TotalResult = new AccountVM();
                    }

                    _currentDateOrBranch = item.BranchCode;

                    branchWiseBalanceReport[item.AccountCode + item.BranchCode] = item;

                    TotalResult.OpeningAmount += item.OpeningAmount;
                    TotalResult.DebitAmount += item.DebitAmount;
                    TotalResult.CreditAmount += item.CreditAmount;
                    TotalResult.TotalBalance += item.TotalBalance;
                }

                if (_sortedTrialBalance.Count() > 0)
                {
                    TotalResult.AccountName = "TOTAL";
                    branchWiseBalanceReport[_currentDateOrBranch + "TOTAL"] = TotalResult;
                }

                //An account shows when any of its columns has a value. Adding them up instead hid accounts whose
                //negative opening cancels out the period's debit (e.g. -4,779,000 + 4,779,000 = 0) while the
                //TOTAL row above still counted that debit, so the visible rows did not add up to the total.
                return branchWiseBalanceReport.Values
                .Where(x => x.OpeningAmount != 0 || x.DebitAmount != 0 || x.CreditAmount != 0)
                .WhereIf(balanceReportVM.FilterData == "POSITIVE", x => x.Balance >= 0)
                .WhereIf(balanceReportVM.FilterData == "NEGATIVE", x => x.Balance < 0);

            }

            return trialBalance.Values
                .OrderBy(x => x.AccountCode)
                .Where(x => x.OpeningAmount != 0 || x.DebitAmount != 0 || x.CreditAmount != 0)
                .WhereIf(balanceReportVM.FilterData == "POSITIVE", x => x.Balance >= 0)
                .WhereIf(balanceReportVM.FilterData == "NEGATIVE", x => x.Balance < 0);
        }

        public async Task<dynamic> ShopBalanceComparisonReport(BalanceReportVM balanceReportVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var toDate = balanceReportVM.To.Value.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _stmBalances = await _dbContext.Ledgers
                                     .FromDate(balanceReportVM.FinancialYear)
                                     .Where(x => x.TransactionDate < toDate && x.CompanyCode == Constants.HEADOFFICE && x.AccountCode.StartsWith(Constants.BRANCH_ACCOUNTS_IN_HEADOFFICE))
                                     .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                                     .GroupBy(x => new { x.Master.AccountCode, x.Master.AccountDescription, x.Master.BranchCode })
                                     .Select(x => new ShopBalanceReportVM
                                     {
                                         AccountCode = x.Key.AccountCode,
                                         AccountName = x.Key.AccountDescription,
                                         STM_Balance = x.Sum(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount),
                                     })
                                     .Where(x => x.STM_Balance != 0)
                                     .OrderBy(x => x.AccountCode)
                                     .ToDictionaryAsync(x => x.AccountCode + "");

            var _branchBalances = await _dbContext.Ledgers
                                     .FromDate(balanceReportVM.FinancialYear)
                                     .Where(x => x.TransactionDate < toDate && x.CompanyCode != Constants.HEADOFFICE && x.AccountCode.StartsWith(Constants.HEADOFFICE_ACCOUNT_IN_BRANCHES))
                                     .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                                     .GroupBy(x => new { x.Master.AccountCode, x.Master.AccountDescription, x.Master.BranchCode })
                                     .Select(x => new AccountVM
                                     {
                                         BranchCode = x.Key.BranchCode,
                                         OpeningAmount = x.Sum(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount),
                                     })
                                     .Where(x => x.OpeningAmount != 0)
                                     .ToDictionaryAsync(x => x.BranchCode + "");

            var _key = await _dbContext.Branches
                                       .Where(x => x.Status == (int)Status.Active)
                                       .Select(x => new ShopBalanceReportVM
                                       {
                                           BranchCode = x.Code,
                                           AccountCode = x.BranchAccount,
                                       })
                                       .OrderBy(x => x.AccountCode)
                                       .ToDictionaryAsync(x => x.AccountCode + "");

            foreach (var item in _stmBalances.Values)
            {
                item.Branch_Balance = _key.ContainsKey(item.AccountCode) && _branchBalances.ContainsKey(_key[item.AccountCode].BranchCode) ? _branchBalances[_key[item.AccountCode].BranchCode].OpeningAmount : 0;
            }

            return _stmBalances.Values;
        }


        public async Task<dynamic> ControlCodeBalanceReport(ControlCodeBalanceReportVM balanceReportVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = balanceReportVM.From.Value.Date.AddHours(-_utcTimeOffset);
            var toDate = balanceReportVM.To.Value.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(balanceReportVM.FinancialYear)) throw new Exception("Invalid Financial Year");

            //Here we'll get all account names
            var _accDetails = await _dbContext.Masters
                                    .WhereIf(balanceReportVM.BranchCode.ToUpper() != Constants.ALLDATA, x => balanceReportVM.BranchCode.Contains(x.BranchCode))
                                    .WhereIf(balanceReportVM.ControlCode.ToUpper() != Constants.ALLDATA, x => balanceReportVM.ControlCode.Contains(x.ControlCode))
                                    .GroupBy(x => new { x.AccountCode, x.AccountDescription, x.BranchCode, x.Branch.Abbreviation })
                                    .Select(x => new
                                    {
                                        AccountCode = x.Key.AccountCode,
                                        AccountDescription = x.Key.AccountDescription,
                                        BranchCode = x.Key.BranchCode,
                                        BranchName = x.Key.Abbreviation.Trim()
                                    })
                                    .IgnoreQueryFilters()
                                    .ToDictionaryAsync(x => x.AccountCode + x.BranchCode);

            var _curTransactions = await _dbContext.Ledgers
                                        .FromDate(balanceReportVM.FinancialYear)
                                        .WhereIf(true, x => !x.AccountCode.EndsWith("-00-000") && !x.AccountCode.EndsWith("000"))
                                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && balanceReportVM.BranchCode.Contains(x.CompanyCode))
                                        .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                                        .WhereIf(balanceReportVM.ControlCode.ToUpper() != Constants.ALLDATA, x => balanceReportVM.ControlCode.Contains(x.Master.ControlCode))
                                        .GroupBy(x => new { x.Master.AccountCode, x.Master.BranchCode })
                                        .Select(x => new AccountVM
                                        {
                                            AccountCode = x.Key.AccountCode,
                                            BranchCode = x.Key.BranchCode,
                                            DebitAmount = x.Sum(x => x.Ledger.DebitAmount),
                                            CreditAmount = x.Sum(x => x.Ledger.CreditAmount),
                                        })
                                        .ToListAsync();

            var _openingBalances = await _dbContext.Ledgers
                                        .FromDate(balanceReportVM.FinancialYear)
                                        .Where(x => x.TransactionDate < fromDate && balanceReportVM.BranchCode.Contains(x.CompanyCode))
                                        .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                                        .WhereIf(balanceReportVM.ControlCode.ToUpper() != Constants.ALLDATA, x => balanceReportVM.ControlCode.Contains(x.Master.ControlCode))
                                        .GroupBy(x => new { x.Master.AccountCode, x.Master.BranchCode })
                                        .Select(x => new AccountVM
                                        {
                                            AccountCode = x.Key.AccountCode,
                                            BranchCode = x.Key.BranchCode,
                                            OpeningAmount = x.Sum(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount),
                                        })
                                        .Where(x => x.OpeningAmount != 0)
                                        .ToListAsync();

            var trialBalance = new Dictionary<string, AccountVM>();

            foreach (var item in _openingBalances)
            {
                if (_accDetails.ContainsKey(item.AccountCode + item.BranchCode))
                {
                    item.AccountName = _accDetails[item.AccountCode + item.BranchCode].AccountDescription;

                    item.BranchName = _accDetails[item.AccountCode + item.BranchCode].BranchName;
                }
                else
                {
                    item.AccountName = "";
                    item.BranchName = "";
                }
                trialBalance[item.AccountCode + item.BranchCode] = item;
            }

            foreach (var item in _curTransactions)
            {
                if (_accDetails.ContainsKey(item.AccountCode + item.BranchCode))
                {
                    item.AccountName = _accDetails[item.AccountCode + item.BranchCode].AccountDescription;

                    item.BranchName = _accDetails[item.AccountCode + item.BranchCode].BranchName;
                }
                else
                {
                    item.AccountName = "";
                    item.BranchName = "";
                }

                if (trialBalance.ContainsKey(item.AccountCode + item.BranchCode))
                {
                    trialBalance[item.AccountCode + item.BranchCode].DebitAmount += item.DebitAmount;
                    trialBalance[item.AccountCode + item.BranchCode].CreditAmount += item.CreditAmount;
                }
                else
                    trialBalance[item.AccountCode + item.BranchCode] = item;
            }

            return trialBalance.Values
                .OrderBy(x => x.AccountCode);
            //.Where(x => (x.OpeningAmount + x.DebitAmount + x.CreditAmount) != 0);
        }

        public async Task<List<dynamic>> ReceivableAgeing(DateTime ToDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            string? _accountCodeFrom = null;
            string? _accountCodeTo = null;

            var _ranges = AccountCode.Split("_");

            if (_ranges.Length == 2)
            {
                _accountCodeFrom = _ranges[0];
                _accountCodeTo = _ranges[1];
            }

            //Creating Dynamic Object To Store Report Data and Ageing Range List
            List<dynamic> ageingReportList = new List<dynamic>();


            // Ageing Report Model
            List<ReceivableAgeingReport> ageingReport = new();

            //Lets find account having due balance
            var _queryAccountsHavingBalances = _dbContext.Ledgers
                                     .FromDateTwoYear(FinancialYear)
                                     .WhereIf(_accountCodeFrom == null && _accountCodeTo == null, x => AccountCode.Contains(x.AccountCode.Substring(0, 5)))
                                     .WhereIf(_accountCodeFrom != null && _accountCodeTo != null, x => _accountCodeFrom.CompareTo(x.AccountCode) <= 0 && _accountCodeTo.CompareTo(x.AccountCode) >= 0)
                                     .Where(x => x.TransactionDate < toDate && BranchCode.Contains(x.CompanyCode))
                                     .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                                     .GroupBy(x => new { x.Master.AccountCode, x.Master.AccountDescription, x.Master.BranchCode, x.Master.Branch.Name })
                                     .Select(x => new BalanceAccount
                                     {
                                         BranchCode = x.Key.BranchCode,
                                         BranchName = x.Key.Name.Trim(),
                                         AccountCode = x.Key.AccountCode,
                                         AccountName = x.Key.AccountDescription,
                                         CreditAmount = x.Sum(x => x.Ledger.CreditAmount),
                                         BalanceAmount = x.Sum(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount),
                                     })
                                     .Where(x => x.BalanceAmount > 0)
                                     .OrderBy(x => x.AccountName);

            //Lets find transaction details of each account having due balance
            var _transactionsDetail = await _dbContext.Ledgers
                                                    .FromDateTwoYear(FinancialYear)
                                                    .Where(x => x.TransactionDate < toDate && x.DebitAmount != 0)
                                                    .Join(_queryAccountsHavingBalances, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, RequiredAccounts => new { ac = RequiredAccounts.AccountCode, cc = RequiredAccounts.BranchCode }, (Ledger, RequiredAccounts) => new { Ledger, RequiredAccounts })
                                                    .Select(x => new AccountLedger
                                                    {
                                                        AccountCode = x.Ledger.AccountCode,
                                                        BranchCode = x.Ledger.CompanyCode,
                                                        DebitAmount = x.Ledger.DebitAmount,
                                                        CreationDate = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),
                                                        ToDate = ToDate
                                                    })
                                                    .OrderBy(x => x.CreationDate)
                                                    .ToListAsync();

            var _accountsHavingBalances = await _queryAccountsHavingBalances.ToListAsync();

            //Arrange and add ledgers according to their accounts
            foreach (var account in _accountsHavingBalances)
                account.Ledgers = _transactionsDetail.Where(x => x.AccountCode == account.AccountCode && x.BranchCode == account.BranchCode).ToList();

            //Lets Find out the ageing of each account
            foreach (var account in _accountsHavingBalances)
            {
                //This is the Total Paid Amount
                var TotalPaidAmount = account.CreditAmount;

                //Now Iterate over each Entry and Find out which entries are not Collected yet
                foreach (var ledgerDetail in account.Ledgers)
                {

                    //Deduct Entry amount from total paid amount
                    TotalPaidAmount -= ledgerDetail.DebitAmount;

                    //If amount is less then 0, its mean the total paid amount is nil and now Due Amount Entries Started.
                    if (TotalPaidAmount < 0)
                    {
                        ledgerDetail.DebitAmount = TotalPaidAmount * (-1); //To make amount positive

                        break; //Because we've identified all collected entries.
                    }
                    else
                        ledgerDetail.IsCollected = true;
                }

                ageingReport.Add(new ReceivableAgeingReport
                {
                    AccountCode = account.AccountCode,
                    AccountName = account.AccountName,
                    BranchCode = account.BranchCode,
                    BranchName = account.BranchName,
                    BalanceAmount = account.BalanceAmount,
                    BalanceAgeing = _Converter.ConvertLedgerToAgeingIndex(account.Ledgers, DaysGap)
                });
            }

            ageingReportList.Add(ageingReport.OrderBy(x => x.AccountCode));
            ageingReportList.Add(_Converter.GenerateRanges(DaysGap, 6));

            return ageingReportList;
        }

        public async Task<List<dynamic>> PayableAgeing(DateTime ToDate, string BranchCode, string AccountCode, string FinancialYear, int DaysGap)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var toDate = ToDate.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            string? _accountCodeFrom = null;
            string? _accountCodeTo = null;

            var _ranges = AccountCode.Split("_");

            if (_ranges.Length == 2)
            {
                _accountCodeFrom = _ranges[0];
                _accountCodeTo = _ranges[1];
            }

            //Creating Dynamic Object To Store Report Data and Ageing Range List
            List<dynamic> ageingReportList = new List<dynamic>();


            // Ageing Report Model
            List<ReceivableAgeingReport> ageingReport = new();

            //Lets find account having due balance
            var _queryAccountsHavingBalances = _dbContext.Ledgers
                                     .FromDateTwoYear(FinancialYear)
                                     .WhereIf(_accountCodeFrom == null && _accountCodeTo == null, x => AccountCode.Contains(x.AccountCode.Substring(0, 5)))
                                     .WhereIf(_accountCodeFrom != null && _accountCodeTo != null, x => _accountCodeFrom.CompareTo(x.AccountCode) <= 0 && _accountCodeTo.CompareTo(x.AccountCode) >= 0)
                                     .Where(x => x.TransactionDate < toDate && BranchCode.Contains(x.CompanyCode))
                                     .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                                     .GroupBy(x => new { x.Master.AccountCode, x.Master.AccountDescription, x.Master.BranchCode, x.Master.Branch.Name })
                                     .Select(x => new BalanceAccount
                                     {
                                         BranchCode = x.Key.BranchCode,
                                         BranchName = x.Key.Name.Trim(),
                                         AccountCode = x.Key.AccountCode,
                                         AccountName = x.Key.AccountDescription,
                                         DebitAmount = x.Sum(x => x.Ledger.DebitAmount),
                                         BalanceAmount = x.Sum(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount),
                                     })
                                     .Where(x => x.BalanceAmount < 0)
                                     .OrderBy(x => x.AccountName);

            //Lets find transaction details of each account having due balance
            var _transactionsDetail = await _dbContext.Ledgers
                                                    .FromDateTwoYear(FinancialYear)
                                                    .Where(x => x.TransactionDate < toDate && x.CreditAmount != 0)
                                                    .Join(_queryAccountsHavingBalances, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, RequiredAccounts => new { ac = RequiredAccounts.AccountCode, cc = RequiredAccounts.BranchCode }, (Ledger, RequiredAccounts) => new { Ledger, RequiredAccounts })
                                                    .Select(x => new AccountLedger
                                                    {
                                                        AccountCode = x.Ledger.AccountCode,
                                                        BranchCode = x.Ledger.CompanyCode,
                                                        CreditAmount = x.Ledger.CreditAmount,
                                                        CreationDate = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),
                                                        ToDate = ToDate
                                                    })
                                                    .OrderBy(x => x.CreationDate)
                                                    .ToListAsync();

            var _accountsHavingBalances = await _queryAccountsHavingBalances.ToListAsync();

            //Arrange and add ledgers according to their accounts
            foreach (var account in _accountsHavingBalances)
                account.Ledgers = _transactionsDetail.Where(x => x.AccountCode == account.AccountCode && x.BranchCode == account.BranchCode).ToList();

            //Lets Find out the ageing of each account
            foreach (var account in _accountsHavingBalances)
            {
                //This is the Total Paid Amount
                var TotalPaidAmount = account.DebitAmount;

                //Now Iterate over each Entry and Find out which entries are not Collected yet
                foreach (var ledgerDetail in account.Ledgers)
                {

                    //Deduct Entry amount from total paid amount
                    TotalPaidAmount -= ledgerDetail.CreditAmount;

                    //If amount is less then 0, its mean the total paid amount is nil and now Due Amount Entries Started.
                    if (TotalPaidAmount < 0)
                    {
                        ledgerDetail.CreditAmount = TotalPaidAmount * (-1); //To make amount positive

                        break; //Because we've identified all collected entries.
                    }
                    else
                        ledgerDetail.IsCollected = true;
                }

                ageingReport.Add(new ReceivableAgeingReport
                {
                    AccountCode = account.AccountCode,
                    AccountName = account.AccountName,
                    BranchCode = account.BranchCode,
                    BranchName = account.BranchName,
                    BalanceAmount = account.BalanceAmount,
                    BalanceAgeing = _Converter.ConvertLedgerToPayableAgeingIndex(account.Ledgers, DaysGap)
                });
            }

            ageingReportList.Add(ageingReport.OrderBy(x => x.AccountCode));
            ageingReportList.Add(_Converter.GenerateRanges(DaysGap, 6));

            return ageingReportList;
        }

        #region Payment and Receipts

        //It will returns the Payment And Receipt Voucher Detail
        public async Task<dynamic> PaymentAndCollectionVoucherDetail(DateTime From, DateTime To, string BranchCode, string Type)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _query = _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode)
                        .WhereIf(Type == Constants.PAYMENT, x => (x.Type == TransactionType.CPV || x.Type == TransactionType.BPV) && x.DebitAmount > 0)
                        .WhereIf(Type == Constants.COLLECTION, x => (x.Type == TransactionType.CRV || x.Type == TransactionType.BRV) && x.CreditAmount > 0)
                        .Join(_dbContext.Masters, outer => new { ac = outer.AccountCode, cc = outer.CompanyCode }, inner => new { ac = inner.AccountCode, cc = inner.BranchCode }, (outer, inner) => new { outer, inner })
                        .Select(v => new
                        {
                            v.outer.TransactionDate.AddHours(_utcTimeOffset).Date,
                            v.outer.AccountCode,
                            v.inner.AccountDescription,
                            Amount = Type == Constants.PAYMENT ? v.outer.DebitAmount : v.outer.CreditAmount,
                            Total = 0,
                            VoucherDescription = v.outer.Description,
                            VoucherNumber = v.outer.TransactionNumber,
                            v.outer.Type,
                        })
                        .OrderBy(x => x.AccountCode)
                        .ThenBy(x => x.VoucherNumber)
                        .AsNoTracking();

            return await _query.ToDynamicListAsync();
        }

        //This query will return all required accounts with their balances
        public async Task<dynamic> PaymentAndCollectionGroupByCodeWithBalance(DateTime From, DateTime To, string BranchCode, string Type, string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");
            //First find the Required Accounts
            var _requiredAccounts = _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode)
                        .WhereIf(Type == Constants.PAYMENT, x => (x.Type == TransactionType.CPV || x.Type == TransactionType.BPV) && x.DebitAmount > 0)
                        .WhereIf(Type == Constants.COLLECTION, x => (x.Type == TransactionType.CRV || x.Type == TransactionType.BRV) && x.CreditAmount > 0)
                        .Join(_dbContext.Masters, outer => new { ac = outer.AccountCode, cc = outer.CompanyCode }, inner => new { ac = inner.AccountCode, cc = inner.BranchCode }, (outer, inner) => new { outer, inner })
                        .GroupBy(d => new { d.inner.AccountCode, d.inner.AccountDescription })
                        .Select(g => new
                        {
                            g.Key.AccountCode,
                            g.Key.AccountDescription,
                            Payment = Type == Constants.PAYMENT ? g.Sum(x => x.outer.DebitAmount) : g.Sum(x => x.outer.CreditAmount)
                        });

            //Find balances of Required Accounts
            var _query = _dbContext.Ledgers
                            .FromDate(FinancialYear)
                            .Where(x => x.TransactionDate < toDate && x.CompanyCode == BranchCode)
                            .Join(_requiredAccounts, Vouchers => new { ec = Vouchers.AccountCode }, RequiredAccounts => new { ec = RequiredAccounts.AccountCode }, (Vouchers, RequiredAccounts) => new { Vouchers, RequiredAccounts })
                            .GroupBy(v => new { v.RequiredAccounts.AccountCode, v.RequiredAccounts.AccountDescription, v.RequiredAccounts.Payment })
                            .Select(g => new
                            {
                                Code = g.Key.AccountCode,
                                Description = g.Key.AccountDescription,
                                Total = g.Key.Payment,
                                Balance = g.Sum(x => x.Vouchers.DebitAmount - x.Vouchers.CreditAmount),
                            })
                           .OrderBy(x => x.Code);

            return await _query.ToDynamicListAsync();
        }

        //This query will return all expenses of required branch
        public async Task<dynamic> BranchExpenseGroupByCode(DateTime From, DateTime To, string BranchCode, string Type, string SaleType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            //First find the Required Accounts
            return await _dbContext.Ledgers
                        .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date && x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date && x.AccountCode.StartsWith("7"))
                        .WhereIf(Type.ToUpper() != Constants.ALLDATA, x => x.AccountCode.StartsWith(Type))
                        .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
                        .WhereExpenseType(SaleType)
                        .Join(_dbContext.Masters, outer => new { ac = outer.AccountCode, cc = outer.CompanyCode }, inner => new { ac = inner.AccountCode, cc = inner.BranchCode }, (outer, inner) => new { outer, inner })
                        .GroupBy(d => new { d.inner.AccountCode, d.inner.AccountDescription, branchCode = d.inner.Branch.Code, branchName = d.inner.Branch.Name })
                        .Select(g => new
                        {
                            g.Key.AccountCode,
                            g.Key.AccountDescription,
                            g.Key.branchCode,
                            g.Key.branchName,
                            Payment = g.Sum(x => x.outer.DebitAmount - x.outer.CreditAmount),
                        })
                        .Where(x => x.Payment != 0)
                        .OrderBy(x => x.AccountCode)
                        .ToDynamicListAsync();
        }

        public async Task<dynamic> BranchExpense(DateTime From, DateTime To, string BranchCode, string Type, string SaleType)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            return await (await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.AccountCode.StartsWith("7"))
                        .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
                        .WhereExpenseType(SaleType)
                        .Join(_dbContext.Masters, outer => new { ac = outer.AccountCode, cc = outer.CompanyCode }, inner => new { ac = inner.AccountCode, cc = inner.BranchCode }, (outer, inner) => new { outer, inner })
                        .Select(g => new
                        {
                            branchCode = g.inner.Branch.Code,
                            branchName = g.inner.Branch.Name,
                            g.inner.AccountCode,
                            g.inner.AccountDescription,
                            g.outer.Description,
                            Payment = g.outer.DebitAmount - g.outer.CreditAmount,
                            g.outer.TransactionNumber,
                            g.outer.Type,
                            Date = g.outer.TransactionDate.AddHours(_utcTimeOffset),
                        })
                        .Where(x => x.Payment != 0)
                        .OrderBy(x => x.AccountCode)
                        .ToListAsync())
                        .ToDynamicListAsync();
        }

        public async Task<dynamic> BranchWiseExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType)
        {
            // Get the UTC offset to normalize transaction dates to local time
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var previousFromDate = PreviousFrom.Date.AddHours(-_utcTimeOffset);
            var previousToDate = PreviousTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var currentFromDate = CurrentFrom.Date.AddHours(-_utcTimeOffset);
            var currentToDate = CurrentTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            // Fetch previous period expenses grouped by branch,
            // filtered by date range, expense account prefix, branch code, and sale type
            var _previousDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate && x.AccountCode.StartsWith(Constants.EXPENSE))
                        .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
                        .WhereExpenseType(SaleType)
                        .GroupBy(d => new { branchCode = d.CompanyCode })
                        .Select(g => new
                        {
                            g.Key.branchCode,
                            // Net expense = total debits minus total credits
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        // Exclude branches with zero net expense
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.branchCode)
                        // Key by branch code for O(1) lookup during result mapping
                        .ToDictionaryAsync(x => x.branchCode + "");

            // Fetch current period expenses using the same grouping and filtering logic
            var _currentDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= currentFromDate && x.TransactionDate < currentToDate && x.AccountCode.StartsWith(Constants.EXPENSE))
                        .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => BranchCode.Contains(x.CompanyCode))
                        .WhereExpenseType(SaleType)
                        .GroupBy(d => new { branchCode = d.CompanyCode })
                        .Select(g => new
                        {
                            g.Key.branchCode,
                            // Net expense = total debits minus total credits
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        // Exclude branches with zero net expense
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.branchCode)
                        // Key by branch code for O(1) lookup during result mapping
                        .ToDictionaryAsync(x => x.branchCode + "");

            // Fetch all active branches matching the branch filter as the base result set
            var _result = await _dbContext.Branches
                        .Where(x => x.Status == (int)Status.Active)
                        .WhereIf(BranchCode.ToUpper() != Common.Constants.ALLDATA, x => BranchCode.Contains(x.Code))
                        .Select(x => new ShopExpenseComparisonVM
                        {
                            Code = x.Code,
                            Name = x.Name.Trim(),
                        })
                        .OrderBy(x => x.Code)
                        .ToListAsync();

            // Map previous and current period expenses onto each branch using dictionary lookups.
            // Branches with no expense activity in a period will retain the default value (0).
            foreach (var branch in _result)
            {
                if (_previousDateExpense.ContainsKey(branch.Code))
                    branch.PreviousExpense = _previousDateExpense[branch.Code].Expense;
                if (_currentDateExpense.ContainsKey(branch.Code))
                    branch.CurrentExpense = _currentDateExpense[branch.Code].Expense;
            }

            return _result
                        .Where(x => !(x.PreviousExpense == 0 && x.CurrentExpense == 0));
        }
        public async Task<dynamic> BranchWiseExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType)
        {
            // Get the UTC offset to normalize transaction dates to local time
            // Get the UTC offset to normalize transaction dates to local time
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var previousFromDate = PreviousFrom.Date.AddHours(-_utcTimeOffset);
            var previousToDate = PreviousTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var currentFromDate = CurrentFrom.Date.AddHours(-_utcTimeOffset);
            var currentToDate = CurrentTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            // Fetch previous period expenses grouped by branch,
            // filtered by date range, expense account prefix, branch code, and sale type
            var _previousDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate && x.AccountCode.StartsWith(Constants.EXPENSE) && x.CompanyCode == BranchCode)
                        .WhereExpenseType(SaleType)
                        .GroupBy(d => new { Code = d.AccountCode.Substring(0, 5) })
                        .Select(g => new
                        {
                            g.Key.Code,
                            // Net expense = total debits minus total credits
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        // Exclude branches with zero net expense
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        // Key by branch code for O(1) lookup during result mapping
                        .ToDictionaryAsync(x => x.Code!);

            // Fetch current period expenses using the same grouping and filtering logic
            var _currentDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= currentFromDate && x.TransactionDate < currentToDate && x.AccountCode.StartsWith(Constants.EXPENSE) && x.CompanyCode == BranchCode)
                        .WhereExpenseType(SaleType)
                        .GroupBy(d => new { Code = d.AccountCode.Substring(0, 5) })
                        .Select(g => new
                        {
                            g.Key.Code,
                            // Net expense = total debits minus total credits
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        // Exclude branches with zero net expense
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        // Key by branch code for O(1) lookup during result mapping
                        .ToDictionaryAsync(x => x.Code!);

            var _result = await _dbContext.Masters
                        .Where(x => x.BranchCode == BranchCode && x.AccountCode.StartsWith(Constants.EXPENSE) && !x.AccountCode.Contains("-00-") && x.AccountCode.EndsWith("-000"))
                        .Select(x => new ShopExpenseComparisonVM
                        {
                            Code = x.AccountCode.Substring(0, 5),
                            Name = x.AccountDescription,
                        })
                        .OrderBy(x => x.Code)
                        .ToListAsync();

            // Map previous and current period expenses onto each branch using dictionary lookups.
            // Branches with no expense activity in a period will retain the default value (0).
            foreach (var secondLevelAccount in _result)
            {
                if (_previousDateExpense.ContainsKey(secondLevelAccount.Code))
                    secondLevelAccount.PreviousExpense = _previousDateExpense[secondLevelAccount.Code].Expense;
                if (_currentDateExpense.ContainsKey(secondLevelAccount.Code))
                    secondLevelAccount.CurrentExpense = _currentDateExpense[secondLevelAccount.Code].Expense;
            }

            return _result
                .Where(x => !(x.PreviousExpense == 0 && x.CurrentExpense == 0));
        }
        public async Task<dynamic> BranchWiseExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string BranchCode, string SaleType, string SecondLevelAccount)
        {
            // Get the UTC offset to normalize transaction dates to local time
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var previousFromDate = PreviousFrom.Date.AddHours(-_utcTimeOffset);
            var previousToDate = PreviousTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var currentFromDate = CurrentFrom.Date.AddHours(-_utcTimeOffset);
            var currentToDate = CurrentTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            // Fetch previous period expenses grouped by branch,
            // filtered by date range, expense account prefix, branch code, and sale type
            var _previousDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == BranchCode &&
                        x.AccountCode.StartsWith(SecondLevelAccount))
                        .WhereExpenseType(SaleType)
                        .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                        .GroupBy(d => new { Code = d.Master.AccountCode, Name = d.Master.AccountDescription })
                        .Select(g => new
                        {
                            g.Key.Code,
                            g.Key.Name,
                            // Net expense = total debits minus total credits
                            Expense = g.Sum(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount),
                        })
                        // Exclude branches with zero net expense
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        // Key by branch code for O(1) lookup during result mapping
                        .ToDictionaryAsync(x => x.Code!);

            // Fetch current period expenses using the same grouping and filtering logic
            var _currentDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= currentFromDate && x.TransactionDate < currentToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == BranchCode &&
                        x.AccountCode.StartsWith(SecondLevelAccount))
                        .WhereExpenseType(SaleType)
                        .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                        .GroupBy(d => new { Code = d.Master.AccountCode, Name = d.Master.AccountDescription })
                        .Select(g => new
                        {
                            g.Key.Code,
                            g.Key.Name,
                            // Net expense = total debits minus total credits
                            Expense = g.Sum(x => x.Ledger.DebitAmount - x.Ledger.CreditAmount),
                        })
                        // Exclude branches with zero net expense
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        // Key by branch code for O(1) lookup during result mapping
                        .ToDictionaryAsync(x => x.Code!);

            var _result = await _dbContext.Masters
                      .Where(x => x.BranchCode == BranchCode && x.AccountCode.StartsWith(Constants.EXPENSE) && !x.AccountCode.EndsWith("-000") && !x.AccountCode.Contains("-00-"))
                      .Select(x => new ShopExpenseComparisonVM
                      {
                          Code = x.AccountCode,
                          Name = x.AccountDescription,
                      })
                      .OrderBy(x => x.Code)
                      .ToListAsync();

            // Map previous and current period expenses onto each branch using dictionary lookups.
            // Branches with no expense activity in a period will retain the default value (0).
            foreach (var thirdLevelAccount in _result)
            {
                if (_previousDateExpense.ContainsKey(thirdLevelAccount.Code))
                    thirdLevelAccount.PreviousExpense = _previousDateExpense[thirdLevelAccount.Code].Expense;
                if (_currentDateExpense.ContainsKey(thirdLevelAccount.Code))
                    thirdLevelAccount.CurrentExpense = _currentDateExpense[thirdLevelAccount.Code].Expense;
            }

            return _result
                .Where(x => !(x.PreviousExpense == 0 && x.CurrentExpense == 0));
        }

        /// <summary>
        /// First level of the HO Expense Yearly Comparison report.
        /// Every row is a fixed expense group covering a contiguous range of head office
        /// expense account codes (CASH and CREDIT 71-21-000 -> 71-38-999, LEASING 71-11-000 -> 71-20-999).
        /// </summary>
        public async Task<dynamic> HeadOfficeExpenseComparison(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string? BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var previousFromDate = PreviousFrom.Date.AddHours(-_utcTimeOffset);
            var previousToDate = PreviousTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var currentFromDate = CurrentFrom.Date.AddHours(-_utcTimeOffset);
            var currentToDate = CurrentTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _groups = new[]
            {
                new { Code = HeadOfficeExpenseGroup.CASH_CREDIT_FROM, Name = HeadOfficeExpenseGroup.CASH_CREDIT_NAME, Range = HeadOfficeExpenseGroup.CASH_CREDIT_RANGE, From = HeadOfficeExpenseGroup.CASH_CREDIT_FROM, To = HeadOfficeExpenseGroup.CASH_CREDIT_TO },
                new { Code = HeadOfficeExpenseGroup.LEASING_FROM,     Name = HeadOfficeExpenseGroup.LEASING_NAME,     Range = HeadOfficeExpenseGroup.LEASING_RANGE,     From = HeadOfficeExpenseGroup.LEASING_FROM,     To = HeadOfficeExpenseGroup.LEASING_TO },
            };

            var rangeFrom = _groups.Min(x => x.From);
            var rangeTo = _groups.Max(x => x.To);

            var _previousDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == Constants.HEADOFFICE || (string.IsNullOrEmpty(BranchCode) && BranchCode.Contains(x.CompanyCode!)))
                        .Where(x => rangeFrom.CompareTo(x.AccountCode) <= 0 && rangeTo.CompareTo(x.AccountCode) >= 0)
                        .GroupBy(d => new { Code = d.AccountCode })
                        .Select(g => new
                        {
                            g.Key.Code,
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        .Where(x => x.Expense != 0)
                        .ToListAsync();

            var _currentDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= currentFromDate && x.TransactionDate < currentToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == Constants.HEADOFFICE || (string.IsNullOrEmpty(BranchCode) && BranchCode.Contains(x.CompanyCode!)))
                        .Where(x => rangeFrom.CompareTo(x.AccountCode) <= 0 && rangeTo.CompareTo(x.AccountCode) >= 0)
                        .GroupBy(d => new { Code = d.AccountCode })
                        .Select(g => new
                        {
                            g.Key.Code,
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        .Where(x => x.Expense != 0)
                        .ToListAsync();

            var _result = _groups
                        .Select(group => new HeadOfficeExpenseComparisonVM
                        {
                            Code = group.Code,
                            Name = group.Name,
                            AccountRange = group.Range,
                            PreviousExpense = _previousDateExpense
                                        .Where(x => string.CompareOrdinal(group.From, x.Code) <= 0 && string.CompareOrdinal(group.To, x.Code) >= 0)
                                        .Sum(x => x.Expense),
                            CurrentExpense = _currentDateExpense
                                        .Where(x => string.CompareOrdinal(group.From, x.Code) <= 0 && string.CompareOrdinal(group.To, x.Code) >= 0)
                                        .Sum(x => x.Expense),
                        })
                        .ToList();

            return _result
                .Where(x => !(x.PreviousExpense == 0 && x.CurrentExpense == 0));
        }

        public async Task<dynamic> HeadOfficeExpenseComparison_SecondLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string FirstLevelAccount, string? BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var previousFromDate = PreviousFrom.Date.AddHours(-_utcTimeOffset);
            var previousToDate = PreviousTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var currentFromDate = CurrentFrom.Date.AddHours(-_utcTimeOffset);
            var currentToDate = CurrentTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _accountRange = GetHeadOfficeExpenseGroupRange(FirstLevelAccount);
            var rangeFrom = _accountRange[0];
            var rangeTo = _accountRange[1];

            var _previousDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == Constants.HEADOFFICE || (string.IsNullOrEmpty(BranchCode) && BranchCode.Contains(x.CompanyCode!)))
                        .Where(x => rangeFrom.CompareTo(x.AccountCode) <= 0 && rangeTo.CompareTo(x.AccountCode) >= 0)
                        .GroupBy(d => new { Code = d.AccountCode.Substring(0, 5) })
                        .Select(g => new
                        {
                            g.Key.Code,
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        .ToDictionaryAsync(x => x.Code!);

            var _currentDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= currentFromDate && x.TransactionDate < currentToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == Constants.HEADOFFICE || (string.IsNullOrEmpty(BranchCode) && BranchCode.Contains(x.CompanyCode!)))
                        .Where(x => rangeFrom.CompareTo(x.AccountCode) <= 0 && rangeTo.CompareTo(x.AccountCode) >= 0)
                        .GroupBy(d => new { Code = d.AccountCode.Substring(0, 5) })
                        .Select(g => new
                        {
                            g.Key.Code,
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        .ToDictionaryAsync(x => x.Code!);

            var _result = await _dbContext.Masters
                        .Where(x => x.BranchCode == Constants.HEADOFFICE && x.AccountCode.StartsWith(Constants.EXPENSE) && !x.AccountCode.Contains("-00-") && x.AccountCode.EndsWith("-000"))
                        .Where(x => rangeFrom.CompareTo(x.AccountCode) <= 0 && rangeTo.CompareTo(x.AccountCode) >= 0)
                        .Select(x => new HOExpenseComparisonVM
                        {
                            Code = x.AccountCode.Substring(0, 5),
                            Name = x.AccountDescription,
                        })
                        .OrderBy(x => x.Code)
                        .ToListAsync();

            foreach (var secondLevelAccount in _result)
            {
                if (_previousDateExpense.ContainsKey(secondLevelAccount.Code))
                    secondLevelAccount.PreviousExpense = _previousDateExpense[secondLevelAccount.Code].Expense;
                if (_currentDateExpense.ContainsKey(secondLevelAccount.Code))
                    secondLevelAccount.CurrentExpense = _currentDateExpense[secondLevelAccount.Code].Expense;
            }

            return _result
                .Where(x => !(x.PreviousExpense == 0 && x.CurrentExpense == 0));
        }

        public async Task<dynamic> HeadOfficeExpenseComparison_ThirdLevel(DateTime PreviousFrom, DateTime PreviousTo, DateTime CurrentFrom, DateTime CurrentTo, string SecondLevelAccount, string? BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var previousFromDate = PreviousFrom.Date.AddHours(-_utcTimeOffset);
            var previousToDate = PreviousTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var currentFromDate = CurrentFrom.Date.AddHours(-_utcTimeOffset);
            var currentToDate = CurrentTo.Date.AddDays(1).AddHours(-_utcTimeOffset);

            var _previousDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= previousFromDate && x.TransactionDate < previousToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == Constants.HEADOFFICE || (string.IsNullOrEmpty(BranchCode) && BranchCode.Contains(x.CompanyCode!)) &&
                        x.AccountCode.StartsWith(SecondLevelAccount))
                        .GroupBy(d => new { Code = d.AccountCode })
                        .Select(g => new
                        {
                            g.Key.Code,
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        .ToDictionaryAsync(x => x.Code!);

            var _currentDateExpense = await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= currentFromDate && x.TransactionDate < currentToDate && x.AccountCode.StartsWith(Constants.EXPENSE) &&
                        x.CompanyCode == Constants.HEADOFFICE || (string.IsNullOrEmpty(BranchCode) && BranchCode.Contains(x.CompanyCode!)) &&
                        x.AccountCode.StartsWith(SecondLevelAccount))
                        .GroupBy(d => new { Code = d.AccountCode })
                        .Select(g => new
                        {
                            g.Key.Code,
                            Expense = g.Sum(x => x.DebitAmount - x.CreditAmount),
                        })
                        .Where(x => x.Expense != 0)
                        .OrderBy(x => x.Code)
                        .ToDictionaryAsync(x => x.Code!);

            var _result = await _dbContext.Masters
                        .Where(x => x.BranchCode == Constants.HEADOFFICE && x.AccountCode.StartsWith(Constants.EXPENSE) && !x.AccountCode.EndsWith("-000") && !x.AccountCode.Contains("-00-") &&
                        x.AccountCode.StartsWith(SecondLevelAccount))
                        .Select(x => new HOExpenseComparisonVM
                        {
                            Code = x.AccountCode,
                            Name = x.AccountDescription,
                        })
                        .OrderBy(x => x.Code)
                        .ToListAsync();

            foreach (var thirdLevelAccount in _result)
            {
                if (_previousDateExpense.ContainsKey(thirdLevelAccount.Code))
                    thirdLevelAccount.PreviousExpense = _previousDateExpense[thirdLevelAccount.Code].Expense;
                if (_currentDateExpense.ContainsKey(thirdLevelAccount.Code))
                    thirdLevelAccount.CurrentExpense = _currentDateExpense[thirdLevelAccount.Code].Expense;
            }

            return _result
                .Where(x => !(x.PreviousExpense == 0 && x.CurrentExpense == 0));
        }

        private static string[] GetHeadOfficeExpenseGroupRange(string FirstLevelAccount)
        {
            return FirstLevelAccount switch
            {
                HeadOfficeExpenseGroup.CASH_CREDIT_FROM => new string[] { HeadOfficeExpenseGroup.CASH_CREDIT_FROM, HeadOfficeExpenseGroup.CASH_CREDIT_TO },
                HeadOfficeExpenseGroup.LEASING_FROM => new string[] { HeadOfficeExpenseGroup.LEASING_FROM, HeadOfficeExpenseGroup.LEASING_TO },
                _ => throw new Exception("Invalid Expense Group"),
            };
        }

        public async Task<dynamic> BranchOtherIncome(DateTime From, DateTime To, string BranchCode, string Type)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);


            return await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode && x.AccountCode.StartsWith(Common.Constants.OTHER_INCOME))
                        .WhereIf(Type.ToUpper() != Constants.ALLDATA, x => x.AccountCode.StartsWith(Type))
                        .Join(_dbContext.Masters, outer => new { ac = outer.AccountCode, cc = outer.CompanyCode }, inner => new { ac = inner.AccountCode, cc = inner.BranchCode }, (outer, inner) => new { outer, inner })
                        .GroupBy(d => new { d.inner.AccountCode, d.inner.AccountDescription, d.outer.Description })
                        .Select(g => new
                        {
                            g.Key.AccountCode,
                            g.Key.AccountDescription,
                            g.Key.Description,
                            Payment = g.Sum(x => x.outer.DebitAmount - x.outer.CreditAmount),
                        })
                        .Where(x => x.Payment != 0)
                        .AsNoTracking()
                        .OrderBy(x => x.AccountCode)
                        .ToDynamicListAsync();
        }

        public async Task<List<JournalVoucherVM>> JournalVoucher(DateTime From, DateTime To, string BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            return await _dbContext.Ledgers
                        .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == BranchCode && x.Type == Common.TransactionType.JVR)
                        .Join(_dbContext.Masters, outer => new { ac = outer.AccountCode, cc = outer.CompanyCode }, inner => new { ac = inner.AccountCode, cc = inner.BranchCode }, (outer, inner) => new { outer, inner })
                        .Select(g => new JournalVoucherVM
                        {
                            CreationDate = g.outer.TransactionDate.AddHours(_utcTimeOffset).ToString("dd/MM/yyyy"),
                            TransactionNumber = g.outer.TransactionNumber,
                            AccountCode = g.outer.AccountCode,
                            AccountDescription = g.inner.AccountDescription,
                            Description = g.outer.Description,
                            DebitAmount = g.outer.DebitAmount,
                            CreditAmount = g.outer.CreditAmount,
                        })
                        .ToListAsync();
        }
        #endregion


        public async Task<dynamic> TaxDeductionRegister(TaxDeductionRegisterQueryVM queryVM)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = queryVM.From.Date.AddHours(-_utcTimeOffset);
            var toDate = queryVM.To.Date.AddDays(1).AddHours(-_utcTimeOffset);


            return await _dbContext.Ledgers
                                   .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate && x.CompanyCode == Constants.HEADOFFICE && x.Type == TransactionType.BPV)
                                   .WhereIf(queryVM.TaxType == "0", x => x.TaxAmount == 0)
                                   .WhereIf(queryVM.TaxType == "1", x => x.TaxAmount != 0)
                                   .WhereIf(queryVM.BankCode.ToUpper() != Constants.ALLDATA, x => queryVM.BankCode.Contains(x.Header.ReferenceCode))
                                   .WhereIf(queryVM.AccountCode.ToUpper() != Constants.ALLDATA, x => queryVM.AccountCode.Contains(x.AccountCode))
                                   .WhereIf(queryVM.SearchAmount != 0, x => queryVM.SearchAmount == x.DebitAmount || queryVM.SearchAmount == x.TaxAmount || queryVM.SearchAmount == (x.DebitAmount - x.TaxAmount))
                                   .Join(_dbContext.Masters, Ledger => new { ac = Ledger.AccountCode, cc = Ledger.CompanyCode }, Master => new { ac = Master.AccountCode, cc = Master.BranchCode }, (Ledger, Master) => new { Ledger, Master })
                                   .Select(x => new TaxDeductionRegisterVM
                                   {
                                       DateTime = x.Ledger.TransactionDate.AddHours(_utcTimeOffset),
                                       TransactionNumber = x.Ledger.TransactionNumber,
                                       AccountCode = x.Ledger.AccountCode,
                                       AccountName = x.Master.AccountDescription.Trim(),
                                       Remarks = x.Ledger.Description,
                                       PaidAmount = x.Ledger.DebitAmount,
                                       TaxAmount = x.Ledger.TaxAmount,
                                       TaxPercentage = x.Ledger.TaxPercentage,
                                   })
                                   .OrderBy(x => x.TransactionNumber)
                                   .ToListAsync();
        }



        #region FINANCIAL REPORTS
        public async Task<IncomeStatementVM> HeadOfficeIncomeStatement(string FinancialYear, DateTime From, DateTime To)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var _startDate = _FinancialYear.GetStartingDate(FinancialYear).AddDays(1).Date;
            var _endDate = _FinancialYear.GetEndingDate(FinancialYear).Date;


            if (_FinancialYear.GetStartingDate(FinancialYear).AddDays(1).Date > From.Date ||
               _FinancialYear.GetEndingDate(FinancialYear).Date < To.Date)
            {
                throw new Exception("Invalid Financial Year");
            }


            IncomeStatementVM incomeStatementVM = new IncomeStatementVM();

            #region SALES
            var salesAccount = "31-01-001";

            incomeStatementVM.TotalSale = await _dbContext.Ledgers
                                                          .FromDate(FinancialYear)
                                                          .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                          .Where(x => x.CompanyCode == Constants.HEADOFFICE
                                                                   && x.AccountCode == salesAccount)
                                                          .SumAsync(x => x.CreditAmount - x.DebitAmount);
            #endregion

            #region PURCHASES
            var purchaseAccount = "41-01-001";

            incomeStatementVM.TotalPurchases = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == Constants.HEADOFFICE
                                                                        && x.AccountCode == purchaseAccount)
                                                               .SumAsync(x => x.DebitAmount - x.CreditAmount);
            #endregion

            #region EXPENSES
            var installmentExpenseAccountRange = new string[] { "71-11-000", "71-20-999" };
            var headOfficeExpenseAccountRange = new string[] { "71-21-000", "71-37-999" };

            incomeStatementVM.ShopExpense = 0;

            incomeStatementVM.InstallmentExpense = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                               .Where(x => installmentExpenseAccountRange[0].CompareTo(x.AccountCode) <= 0 && installmentExpenseAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                               .SumAsync(x => x.DebitAmount - x.CreditAmount);

            incomeStatementVM.HeadOfficeExpense = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                              .Where(x => headOfficeExpenseAccountRange[0].CompareTo(x.AccountCode) <= 0 && headOfficeExpenseAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.DebitAmount - x.CreditAmount);
            #endregion

            #region OTHER INCOME
            var incentiveIncomeAccountRange = new string[] { "91-01-000", "91-02-999" };
            var shopMixProfitAccountRange = new string[] { "91-03-000", "91-03-999" };
            var externalIncomeAccountRange = new string[] { "91-04-000", "91-07-999" };
            var welfareAccountRange = new string[] { "91-11-099", "91-11-999" };
            var h_zAccountRange = new string[] { "25-12-000", "25-12-003" };
            var investmentProfitAccountRange = new string[] { "92-01-000", "92-01-999" };

            incomeStatementVM.IncentiveIncome = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                               .Where(x => incentiveIncomeAccountRange[0].CompareTo(x.AccountCode) <= 0 && incentiveIncomeAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                               .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.ShopMixProfit = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                               .Where(x => shopMixProfitAccountRange[0].CompareTo(x.AccountCode) <= 0 && shopMixProfitAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                               .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.ExternalIncome = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                              .Where(x => externalIncomeAccountRange[0].CompareTo(x.AccountCode) <= 0 && externalIncomeAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.Welfare = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                              .Where(x => welfareAccountRange[0].CompareTo(x.AccountCode) <= 0 && welfareAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.H_ZAccount = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                              .Where(x => h_zAccountRange[0].CompareTo(x.AccountCode) <= 0 && h_zAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.InvestmentProfit = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == Constants.HEADOFFICE)
                                                              .Where(x => investmentProfitAccountRange[0].CompareTo(x.AccountCode) <= 0 && investmentProfitAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.CreditAmount - x.DebitAmount);
            #endregion

            return incomeStatementVM;
        }

        public async Task<IncomeStatementVM> BranchIncomeStatement(string FinancialYear, DateTime From, DateTime To, string BranchCode)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();
            var fromDate = From.Date.AddHours(-_utcTimeOffset);
            var toDate = To.Date.AddDays(1).AddHours(-_utcTimeOffset);

            if (string.IsNullOrEmpty(FinancialYear)) throw new Exception("Invalid Financial Year");

            var _startDate = _FinancialYear.GetStartingDate(FinancialYear).AddDays(1).Date;
            var _endDate = _FinancialYear.GetEndingDate(FinancialYear).Date;


            if (_FinancialYear.GetStartingDate(FinancialYear).AddDays(1).Date > From.Date ||
               _FinancialYear.GetEndingDate(FinancialYear).Date < To.Date)
            {
                throw new Exception("Invalid Financial Year");
            }


            IncomeStatementVM incomeStatementVM = new IncomeStatementVM();

            #region SALES
            var salesAccount = new string[] { "31-01-001", "31-01-002" };

            incomeStatementVM.TotalSale = await _dbContext.Ledgers
                                                          .FromDate(FinancialYear)
                                                          .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                          .Where(x => x.CompanyCode == BranchCode)
                                                          .Where(x => salesAccount[0].CompareTo(x.AccountCode) <= 0 && salesAccount[1].CompareTo(x.AccountCode) >= 0)
                                                          .SumAsync(x => x.CreditAmount - x.DebitAmount);
            #endregion

            #region PURCHASES
            var purchaseAccount = "41-01-001";

            incomeStatementVM.TotalPurchases = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == BranchCode
                                                                        && x.AccountCode == purchaseAccount)
                                                               .SumAsync(x => x.DebitAmount - x.CreditAmount);
            #endregion

            #region EXPENSES
            var shopExpenseAccountRange = new string[] { "71-01-000", "71-10-999" };
            var installmentExpenseAccountRange = new string[] { "71-11-000", "71-20-999" };
            var headOfficeExpenseAccountRange = new string[] { "71-21-000", "71-37-999" };

            incomeStatementVM.ShopExpense = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == BranchCode)
                                                               .Where(x => shopExpenseAccountRange[0].CompareTo(x.AccountCode) <= 0 && shopExpenseAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                               .SumAsync(x => x.DebitAmount - x.CreditAmount);

            incomeStatementVM.InstallmentExpense = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == BranchCode)
                                                               .Where(x => installmentExpenseAccountRange[0].CompareTo(x.AccountCode) <= 0 && installmentExpenseAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                               .SumAsync(x => x.DebitAmount - x.CreditAmount);

            incomeStatementVM.HeadOfficeExpense = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == BranchCode)
                                                              .Where(x => headOfficeExpenseAccountRange[0].CompareTo(x.AccountCode) <= 0 && headOfficeExpenseAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.DebitAmount - x.CreditAmount);
            #endregion

            #region OTHER INCOME
            var incentiveIncomeAccountRange = new string[] { "91-02-000", "91-02-999" };
            var shopMixProfitAccountRange = new string[] { "91-03-000", "91-03-999" };
            var externalIncomeAccountRange = new string[] { "91-04-000", "91-07-999" };
            var welfareAccountRange = new string[] { "91-11-000", "91-11-999" };
            var investmentProfitAccountRange = new string[] { "92-01-000", "92-01-999" };

            incomeStatementVM.IncentiveIncome = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == BranchCode)
                                                               .Where(x => incentiveIncomeAccountRange[0].CompareTo(x.AccountCode) <= 0 && incentiveIncomeAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                               .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.ShopMixProfit = await _dbContext.Ledgers
                                                               .FromDate(FinancialYear)
                                                               .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                               .Where(x => x.CompanyCode == BranchCode)
                                                               .Where(x => shopMixProfitAccountRange[0].CompareTo(x.AccountCode) <= 0 && shopMixProfitAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                               .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.ExternalIncome = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == BranchCode)
                                                              .Where(x => externalIncomeAccountRange[0].CompareTo(x.AccountCode) <= 0 && externalIncomeAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.Welfare = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == BranchCode)
                                                              .Where(x => welfareAccountRange[0].CompareTo(x.AccountCode) <= 0 && welfareAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.CreditAmount - x.DebitAmount);

            incomeStatementVM.InvestmentProfit = await _dbContext.Ledgers
                                                              .FromDate(FinancialYear)
                                                              .Where(x => x.TransactionDate >= fromDate && x.TransactionDate < toDate)
                                                              .Where(x => x.CompanyCode == BranchCode)
                                                              .Where(x => investmentProfitAccountRange[0].CompareTo(x.AccountCode) <= 0 && investmentProfitAccountRange[1].CompareTo(x.AccountCode) >= 0)
                                                              .SumAsync(x => x.CreditAmount - x.DebitAmount);
            #endregion

            return incomeStatementVM;
        }

        public async Task<List<LedgerVM>> GetLedgersForCashBook(DateTime From, DateTime To, string BranchCode, string AccountCode, string FinancialYear)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            return await _dbContext.Ledgers
                            .Where(x =>
                            x.TransactionDate.AddHours(_utcTimeOffset).Date >= From.Date &&
                            x.TransactionDate.AddHours(_utcTimeOffset).Date <= To.Date &&
                            x.CompanyCode == BranchCode &&
                            x.TransactionYear == FinancialYear &&
                            ((x.Type == TransactionType.CPV || x.Type == TransactionType.CRV || x.Type == TransactionType.BPV || x.Type == TransactionType.BRV) ? x.ReferenceCode == AccountCode : x.AccountCode == AccountCode))

                            .OrderBy(x => x.TransactionDate.Date)
                            .ThenBy(x => x.Type)
                            .ThenBy(x => x.TransactionNumber)
                            //.OrderBy(x => x.TransactionDate)
                            //.ThenBy(x => x.TransactionNumber)
                            .Select(x => new LedgerVM
                            {
                                DateTime = x.TransactionDate.AddHours(_utcTimeOffset),
                                Reference = x.TransactionNumber + _Converter.TypeConverter(x.Type),
                                TransactionNumber = x.TransactionNumber,
                                Type = x.Type,
                                Description = x.Description,
                                Debit = x.DebitAmount,
                                Credit = x.CreditAmount,
                                TaxAmount = x.TaxAmount,
                                TaxPercentage = x.TaxPercentage,
                                Balance = 0
                            })
                            .Where(x => !(x.Debit == 0 && x.Credit == 0))
                            .ToListAsync();
        }

        #endregion

    }
}
