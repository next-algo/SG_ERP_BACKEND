using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Data;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class EmployeeRepo : IEmployeeRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;
        private readonly IMapper _mapper;

        public EmployeeRepo(DbContext dbContext, IMapper mapper/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            _mapper = mapper;
            //_testingDbContext = testingDbContext;
        }

        public async Task<List<Employee>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Employee> _allData = _dbContext.Employees
                                                      .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA, x => queryParameters.ReportType.Contains(x.BranchCode))
                                                      .WhereIf(queryParameters.FilterDescription == "1", x => x.Status == (int)Status.Active)
                                                      .WhereIf(queryParameters.FilterDescription == "2", x => x.Status == (int)Status.NotActive);

            if (queryParameters.OrderBy != "null")
            {
                // Emp No (U.Code) is not a column on Employees — sort by the linked master's Emp No.
                if (string.Equals(queryParameters.OrderBy, "masterEmpNo", StringComparison.OrdinalIgnoreCase))
                    queryParameters.OrderBy = "MasterEmployees.EmpNo";

                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allData = _allData.Where(x =>
                x.Code.Contains(queryParameters.Search) ||
                x.Name.ToUpper().Contains(queryParameters.Search.ToUpper())
                );
            }

            GlobalVariables.TotalCount = await _allData.CountAsync();

            var _list = await _allData
                .Include(x => x.Branch)
                .Include(x => x.Department)
                .Include(x => x.Designation)
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            await FillMasterEmpNo(_list);
            return _list;
        }

        /// <summary>
        /// Stamps the linked master's Emp No on each employee. The screen shows and takes Emp No,
        /// while MasterEmployeeId stores the master's Id — showing the Id there made users link
        /// accounts to the wrong person.
        /// </summary>
        private async Task FillMasterEmpNo(IEnumerable<Employee?> employees)
        {
            var _list = employees.Where(x => x != null && x.MasterEmployeeId.HasValue).ToList();
            if (_list.Count == 0)
                return;

            var _ids = _list.Select(x => x!.MasterEmployeeId!.Value).Distinct().ToList();
            var _empNos = await _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => _ids.Contains(x.Id))
                .Select(x => new { x.Id, x.EmpNo })
                .ToDictionaryAsync(x => x.Id, x => x.EmpNo);

            foreach (var e in _list)
                e!.MasterEmpNo = _empNos.TryGetValue(e.MasterEmployeeId!.Value, out var _no) ? _no : null;
        }

        public async Task<List<Dictionary<string, int>>> GetEmployeeCounts(string? BranchCode)
        {
            IQueryable<Employee> _query = _dbContext.Employees
                .WhereIf(BranchCode?.ToUpper() != Constants.ALLDATA, x => BranchCode.Contains(x.BranchCode!)).AsNoTracking();

            var all = await _query.CountAsync();
            var active = await _query.CountAsync(x => x.Status == (int)Status.Active);
            var notActive = await _query.CountAsync(x => x.Status == (int)Status.NotActive);

            var result = new List<Dictionary<string, int>>
            {
                new Dictionary<string, int> { { "All", all } },
                new Dictionary<string, int> { { "Active", active } },
                new Dictionary<string, int> { { "NotActive", notActive } }
            };

            return result;
        }
        public async Task<Employee> GetEmployeeDetail(GetEmployeeDetailParameters queryParameters)
        {
            var employeeCode = "";
            var maxEmployeeCode = "";
            Employee? _employee = null;

            maxEmployeeCode = await _dbContext.Employees
                                                   .Where(x => x.BranchCode == queryParameters.BranchCode)
                                                   .MaxAsync(x => x.Code);

            if (maxEmployeeCode == null)
                return null;

            if (string.IsNullOrEmpty(queryParameters.EmployeeCode))
            {
                employeeCode = maxEmployeeCode;

                _employee = await _dbContext.Employees
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .FirstOrDefaultAsync(x => x.Code == employeeCode);

                if (_employee == null)
                    return null;
            }
            else
            {
                employeeCode = queryParameters.EmployeeCode;

                var employeeCodeInInteger = int.Parse(employeeCode);

                if (employeeCode == Constants.DEFAULT_EMPLOYEE_CODE && queryParameters.UpOrDown < 0)
                    return new Employee { Code = employeeCode };

                if (employeeCode == maxEmployeeCode && queryParameters.UpOrDown > 0)
                    return new Employee { Code = employeeCode };

                if (employeeCodeInInteger > int.Parse(maxEmployeeCode))
                {
                    _employee = await _dbContext.Employees
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .FirstOrDefaultAsync(x => x.Code == maxEmployeeCode);
                }

                if (employeeCodeInInteger < int.Parse(Constants.DEFAULT_EMPLOYEE_CODE))
                {
                    _employee = await _dbContext.Employees
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .FirstOrDefaultAsync(x => x.Code == Constants.DEFAULT_EMPLOYEE_CODE);
                }

                if (queryParameters.UpOrDown > 0)
                {
                    employeeCode = await _dbContext.Employees
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => x.Code.CompareTo(employeeCode) > 0)
                                              .MinAsync(x => x.Code);
                }
                else if (queryParameters.UpOrDown < 0)
                {
                    employeeCode = await _dbContext.Employees
                                              .Where(x => x.BranchCode == queryParameters.BranchCode)
                                              .Where(x => x.Code.CompareTo(employeeCode) < 0)
                                              .MaxAsync(x => x.Code);
                }

                _employee = await _dbContext.Employees
                                          .Where(x => x.BranchCode == queryParameters.BranchCode)
                                          .FirstOrDefaultAsync(x => x.Code == employeeCode);


                if (_employee == null)
                    return null;
            }

            await FillMasterEmpNo(new[] { _employee });
            return _employee;
        }

        public async Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode)
        {
            string EmpCodeFrom = "ALL";
            string EmpCodeTo = "ALL";

            try
            {
                var branchCodeAndRange = branchCode.Split('@');
                if (branchCodeAndRange.Length == 1)
                    branchCode = branchCodeAndRange[0];
                else
                {
                    branchCode = branchCodeAndRange[0];
                    var Ranges = branchCodeAndRange[1].Split("-");
                    EmpCodeFrom = Ranges[0];
                    EmpCodeTo = Ranges[1];
                }
            }
            catch (Exception)
            {
                throw new Exception("Invalid Format!");
            }

            var _allItems = _dbContext.Employees
                .Where(x => x.Status != (int)Common.Status.Deleted && x.Status != (int)Common.Status.NotActive)
                .Where(x => zoneCode.ToUpper() == Common.Constants.ALLDATA || zoneCode.Contains(x.Branch.ZoneCode))
                .Where(x => zoneCode.ToUpper() == Common.Constants.ALLDATA || branchCode.Contains(x.BranchCode))
                //For Employee Code Range
                .WhereIf(EmpCodeTo != Constants.ALLDATA && EmpCodeFrom != Constants.ALLDATA, x => EmpCodeFrom.CompareTo(x.Code) <= 0 && EmpCodeTo.CompareTo(x.Code) >= 0);

            return await _allItems
                .Select(x => new
                {
                    code = x.Code.Trim(),
                    name = x.Code.Trim() + " | " + x.Name.Trim(),
                    empName = x.Name.Trim(),
                    branchCode = x.BranchCode.Trim(),
                    branchName = x.Branch.Name.Trim(),
                    fullName = x.Code.Trim() + " | " + x.Name.Trim(),
                })
                .AsNoTracking()
                .OrderBy(x => x.name)
                .ToDynamicListAsync();
        }
        public async Task<List<dynamic>> GetEmployeeOfBranch(string zoneCode, string branchCode, string employeeStatus)
        {
            string EmpCodeFrom = "ALL";
            string EmpCodeTo = "ALL";

            try
            {
                var branchCodeAndRange = branchCode.Split('@');
                if (branchCodeAndRange.Length == 1)
                    branchCode = branchCodeAndRange[0];
                else
                {
                    branchCode = branchCodeAndRange[0];
                    var Ranges = branchCodeAndRange[1].Split("-");
                    EmpCodeFrom = Ranges[0];
                    EmpCodeTo = Ranges[1];
                }
            }
            catch (Exception)
            {
                throw new Exception("Invalid Format!");
            }

            var _allItems = _dbContext.Employees
                .WhereIf(employeeStatus == "1", x => x.Status == (int)Common.Status.Active)
                .WhereIf(employeeStatus == "2", x => x.Status == (int)Common.Status.NotActive)
                .Where(x => zoneCode.ToUpper() == Common.Constants.ALLDATA || zoneCode.Contains(x.Branch.ZoneCode))
                .Where(x => zoneCode.ToUpper() == Common.Constants.ALLDATA || branchCode.Contains(x.BranchCode))
                //For Employee Code Range
                .WhereIf(EmpCodeTo != Constants.ALLDATA && EmpCodeFrom != Constants.ALLDATA, x => EmpCodeFrom.CompareTo(x.Code) <= 0 && EmpCodeTo.CompareTo(x.Code) >= 0);

            return await _allItems
                .Select(x => new
                {
                    code = x.Code.Trim(),
                    name = x.Code.Trim() + " | " + x.Name.Trim(),
                    empName = x.Name.Trim(),
                    branchCode = x.BranchCode.Trim(),
                    branchName = x.Branch.Name.Trim(),
                    fullName = x.Code.Trim() + " | " + x.Name.Trim(),
                })
                .AsNoTracking()
                .OrderBy(x => x.name)
                .ToDynamicListAsync();
        }

        public async Task<List<dynamic>> GetSalemanOfBranch(string branchCode)
        {
            var _allItems = _dbContext.Employees
                .Where(x => x.Status != (int)Common.Status.Deleted && x.Status != (int)Common.Status.NotActive && x.SalemanStatus == "Y" && x.BranchCode == branchCode);

            return await _allItems
                .Select(x => new
                {
                    code = x.Code.Trim(),
                    name = x.Code.Trim() + " | " + x.Name.Trim(),
                    empName = x.Name.Trim(),
                    branchCode = x.BranchCode.Trim(),
                    branchName = x.Branch.Name.Trim(),
                    fullName = x.Code.Trim() + " | " + x.Name.Trim(),
                })
                .AsNoTracking()
                .OrderBy(x => x.code)
                .ToDynamicListAsync();
        }

        public async Task<Dictionary<string, Employee>> GetEmployeeOfBranch_Dictionary(string branchCode)
        {
            var _allItems = _dbContext.Employees
                .Where(x => x.BranchCode == branchCode);

            return await _allItems
                .AsNoTracking()
                .OrderBy(x => x.Code)
                .ToDictionaryAsync(x => x.Code);
        }

        ////Old Tax Formula (Before 01-07-2025)
        //public double CalculateTaxOnGrossAmount(double GrossAmount)
        //{
        //    double value = GrossAmount / 1.1;

        //    if (value <= 600000)
        //    {
        //        return 0;
        //    }
        //    else if (value <= 1200000)
        //    {
        //        return (value - 600000) * 0.05;
        //    }
        //    else if (value <= 2200000)
        //    {
        //        return (value - 1200000) * 0.15 + 30000;
        //    }
        //    else if (value <= 3200000)
        //    {
        //        return (value - 2200000) * 0.25 + 180000;
        //    }
        //    else if (value <= 4100000)
        //    {
        //        return (value - 3200000) * 0.3 + 430000;
        //    }
        //    else if (value <= 40000000)
        //    {
        //        return (value - 4100000) * 0.35 + 700000;
        //    }

        //    return 0; // Default return if no conditions are met
        //}

        // Salary income-tax slabs change at the financial-year boundary (1 July). A salary is
        // taxed on the rates of ITS OWN financial year, selected by the FY start year:
        //   June 2026 belongs to FY 2025-26 (fyStartYear 2025) → old rates,
        //   July 2026 onward is FY 2026-27 (fyStartYear 2026)  → new government rates.
        public double CalculateTaxOnGrossAmount(double GrossAmount, int fyStartYear)
        {
            // FY 2026-27 and onward (July 2026+) → new government rates.
            if (fyStartYear >= 2026)
                return CalculateTax_FY2026_27(GrossAmount);

            // FY 2025-26 and earlier (includes June 2026) → previous rates.
            return CalculateTax_FY2025_26(GrossAmount);
        }

        //Tax Formula FY 2025-26 (01-07-2025 to 30-06-2026 — includes June 2026)
        private double CalculateTax_FY2025_26(double GrossAmount)
        {
            double value = GrossAmount / 1.1;

            if (value <= 600000)
            {
                return 0;
            }
            else if (value <= 1200000)
            {
                return (value - 600000) * 0.01;
            }
            else if (value <= 2200000)
            {
                return (value - 1200000) * 0.11 + 6000;
            }
            else if (value <= 3200000)
            {
                return (value - 2200000) * 0.23 + 116000;
            }
            else if (value <= 4100000)
            {
                return (value - 3200000) * 0.3 + 346000;
            }
            else if (value <= 40000000)
            {
                return (value - 4100000) * 0.35 + 616000;
            }

            return 0; // Default return if no conditions are met
        }

        //Tax Formula FY 2026-27 (After 01-07-2026 — new government rates)
        private double CalculateTax_FY2026_27(double GrossAmount)
        {
            double value = GrossAmount / 1.1;

            if (value <= 600000)
            {
                return 0;
            }
            else if (value <= 1200000)
            {
                return (value - 600000) * 0.01;
            }
            else if (value <= 2200000)
            {
                return (value - 1200000) * 0.11 + 6000;
            }
            else if (value <= 3200000)
            {
                return (value - 2200000) * 0.20 + 116000;
            }
            else if (value <= 4100000)
            {
                return (value - 3200000) * 0.25 + 316000;
            }
            else if (value <= 5600000)
            {
                return (value - 4100000) * 0.29 + 541000;
            }
            else if (value <= 7000000)
            {
                return (value - 5600000) * 0.32 + 976000;
            }
            else
            {
                return (value - 7000000) * 0.35 + 1424000;
            }
        }

        public async Task<double> CalculateCurrentMonthTax(string branchCode, string employeeCode, string financialYear, int currentMonth, double grossAmount, int? salaryId)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var employee = await _dbContext.Employees.FirstOrDefaultAsync(x => x.BranchCode == branchCode && x.Code == employeeCode);

            if (employee.AutoTaxAmountStatus == 'N' || employee.AutoTaxAmountStatus == null)
            {
                return employee.TaxAmount ?? 0;
            }

            #region Current Month Year
            // The financial year starts in July and ends in June
            int startYear = int.Parse(financialYear.Split('-')[0]); // The financial year represents the year it starts in (e.g., 2024 for 2024-2025)
            // If the given month is between July (7) and December(12), it belongs to the same financial year
            // Otherwise, it belongs to the next calendar year
            int year = (currentMonth >= 7) ? startYear : startYear + 1;

            var currentMonthDate = new DateTime(year, currentMonth, 1, 0, 0, 0);
            var LastDateOfCurrentMonth = _DateTime.GetLastDateOfMonth(currentMonth, year);
            #endregion

            // Financial year starts in July (month 7) and ends in June (month 6)
            int monthsInYear = 12;
            int startOfFinancialYear = 7;

            int monthOffset = (currentMonth - startOfFinancialYear + monthsInYear) % monthsInYear;
            var remainingMonths = (monthsInYear - monthOffset) % monthsInYear;

            if (remainingMonths == 0)
                remainingMonths = 12;

            var remainingMonthSalary = grossAmount * remainingMonths;
            var paidSalary = await _dbContext.Details
                                        .WhereIf(salaryId != null && salaryId != 0, x => x.HeaderId != salaryId)
                                        .Where(x => x.Header.SalaryType == SalaryType.SLY)
                                        .Where(x => x.EmployeeCode == employeeCode &&
                                        x.BranchCode == branchCode &&
                                        x.TransactionYear == _FinancialYear.GetCurrentFinancialYearFromDate(currentMonthDate) &&
                                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= LastDateOfCurrentMonth)
                                        .SumAsync(x => x.GrossAmount);

            var annualGross = paidSalary + remainingMonthSalary;
            var totalTax = CalculateTaxOnGrossAmount(annualGross ?? 0, startYear);
            var paidTax = await _dbContext.Details
                                        .WhereIf(salaryId != null && salaryId != 0, x => x.HeaderId != salaryId)
                                        .Where(x => x.Header.SalaryType == SalaryType.SLY)
                                        .Where(x => x.EmployeeCode == employeeCode &&
                                        x.BranchCode == branchCode &&
                                        x.TransactionYear == _FinancialYear.GetCurrentFinancialYearFromDate(currentMonthDate) &&
                                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= LastDateOfCurrentMonth)
                                        .SumAsync(x => x.TaxAmount);

            var tax = Math.Round((totalTax - paidTax) / remainingMonths);

            return tax > 0 ? tax : 0;
        }

        public async Task<bool> IsTaxCalculationCorrect(string branchCode, List<SalaryTaxVM> employeeList, string financialYear, int currentMonth, int? salaryId)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            Dictionary<string, double> employeeTaxList = new();

            var employeeCodeList = employeeList.Select(x => x.EmployeeCode).ToList();

            #region Current Month Year
            // The financial year starts in July and ends in June
            int startYear = int.Parse(financialYear.Split('-')[0]); // The financial year represents the year it starts in (e.g., 2024 for 2024-2025)
            // If the given month is between July (7) and December(12), it belongs to the same financial year
            // Otherwise, it belongs to the next calendar year
            int year = (currentMonth >= 7) ? startYear : startYear + 1;

            var currentMonthDate = new DateTime(year, currentMonth, 1, 0, 0, 0);
            var LastDateOfCurrentMonth = _DateTime.GetLastDateOfMonth(currentMonth, year);
            #endregion

            // Financial year starts in July (month 7) and ends in June (month 6)
            int monthsInYear = 12;
            int startOfFinancialYear = 7;

            int monthOffset = (currentMonth - startOfFinancialYear + monthsInYear) % monthsInYear;
            var remainingMonths = (monthsInYear - monthOffset) % monthsInYear;

            if (remainingMonths == 0)
                remainingMonths = 12;

            var _detailsTableData = await _dbContext.Details
                                        .WhereIf(salaryId != null && salaryId != 0, x => x.HeaderId != salaryId)
                                        .Where(x => x.Header.SalaryType == SalaryType.SLY)
                                        .Where(x => employeeCodeList.Contains(x.EmployeeCode) &&
                                        x.BranchCode == branchCode &&
                                        x.TransactionYear == _FinancialYear.GetCurrentFinancialYearFromDate(currentMonthDate) &&
                                        x.TransactionDate.AddHours(_utcTimeOffset).Date <= LastDateOfCurrentMonth)
                                        .ToListAsync();

            var _employeeListOfBranch = await _dbContext.Employees.Where(x => x.BranchCode == branchCode).ToDictionaryAsync(x => x.BranchCode + x.Code);

            foreach (var employee in employeeList)
            {
                if (_employeeListOfBranch[branchCode + employee.EmployeeCode].AutoTaxAmountStatus == 'N' || _employeeListOfBranch[branchCode + employee.EmployeeCode].AutoTaxAmountStatus == null)
                {
                    if (employee.TaxAmount != _employeeListOfBranch[branchCode + employee.EmployeeCode].TaxAmount)
                    {
                        throw new Exception($"Incorrect Tax of Employee {employee.EmployeeCode}. Tax should be {_employeeListOfBranch[branchCode + employee.EmployeeCode].TaxAmount}");
                    }

                    continue;
                }

                var remainingMonthSalary = employee.GrossAmount * remainingMonths;
                var paidSalary = _detailsTableData
                                 .Where(x => x.EmployeeCode == employee.EmployeeCode &&
                                             x.BranchCode == branchCode)
                                 .Sum(x => x.GrossAmount);

                var annualGross = paidSalary + remainingMonthSalary;
                var totalTax = CalculateTaxOnGrossAmount(annualGross ?? 0, startYear);
                var paidTax = _detailsTableData
                                .Where(x => x.EmployeeCode == employee.EmployeeCode &&
                                            x.BranchCode == branchCode)
                                .Sum(x => x.TaxAmount);

                var currentMonthTax = Math.Round((totalTax - paidTax) / remainingMonths);

                var _tax = currentMonthTax > 0 ? currentMonthTax : 0;

                if (employee.TaxAmount != _tax)
                    throw new Exception($"Incorrect Tax of Employee {employee.EmployeeCode}. Tax should be {currentMonthTax}");
            }

            return true;
        }

        /// <summary>
        /// Whether the employee's incentive is read from his incentive account instead of the fixed
        /// amount on the master. Head office reads it for every employee; branches keep it to the
        /// 200-299 salesman range. The placeholder account is never read as a real one.
        /// </summary>
        private static bool IsIncentiveReadFromLedger(string branchCode, string employeeCode, string? incentiveCode)
        {
            if (string.IsNullOrWhiteSpace(incentiveCode) || incentiveCode.Trim() == Constants.DUMMY_ACCOUNT)
                return false;

            if (branchCode == Constants.HEADOFFICE)
                return true;

            return int.TryParse(employeeCode, out var _code) && _code >= 200 && _code <= 299;
        }

        public async Task<dynamic> GetEmployeeByCode(string branchCode, string employeeCode, int? salaryId)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _employeeDetail = await _dbContext.Employees.FirstOrDefaultAsync(x => x.BranchCode == branchCode && x.Code == employeeCode && x.Status == (int)Status.Active);

            if (_employeeDetail == null)
                throw new Exception($"Employee {employeeCode} Not Found!");


            var totalAdvance = await _dbContext.Ledgers
                            .FromDate(_FinancialYear.GetCurrentFinancialYear())
                            .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= _DateTime.Now().Date && x.CompanyCode == branchCode && x.AccountCode == _employeeDetail.AdvanceCode)
                            .SumAsync(x => x.DebitAmount - x.CreditAmount);

            var loanDeduction = await _dbContext.Ledgers
                            .FromDate(_FinancialYear.GetCurrentFinancialYear())
                            .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= _DateTime.Now().Date && x.CompanyCode == branchCode && x.AccountCode == _employeeDetail.LoanCode)
                            .SumAsync(x => x.DebitAmount - x.CreditAmount);

            double? incentiveAmount = 0;
            double? incentiveHoldAmount = 0;

            if (IsIncentiveReadFromLedger(branchCode, employeeCode, _employeeDetail.IncentiveCode))
            {
                incentiveAmount = (-1) * await _dbContext.Ledgers
                         .FromDate(_FinancialYear.GetCurrentFinancialYear())
                         .WhereIf(salaryId != null && salaryId != 0, x => x.HeaderId != salaryId)
                         .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= _DateTime.Now() && x.CompanyCode == branchCode && x.AccountCode == _employeeDetail.IncentiveCode)
                         .SumAsync(x => x.DebitAmount - x.CreditAmount);

                //A debit balance is money the employee owes, not an incentive. Carrying it in as a
                //negative lowers the gross while the posting side (IncentiveAmount > 0) writes no
                //entry against it, so the account never clears.
                if (incentiveAmount < 0)
                    incentiveAmount = 0;

                //Hold commission is a branch arrangement only.
                if (branchCode != Constants.HEADOFFICE)
                    incentiveHoldAmount = incentiveAmount * (_employeeDetail.HoldCommissionPercentage / 100);
            }
            else if (branchCode == Constants.HEADOFFICE)
            {
                //No usable incentive account - head office falls back to the fixed amount, as before.
                incentiveAmount = _employeeDetail.IncentiveAmount;
            }

            double? advanceDeduction = 0;

            if (totalAdvance > 0)
            {
                //10 Percent (Salary + Incentive) Deduction
                advanceDeduction = (_employeeDetail.Salary + _employeeDetail.IncentiveAmount) * 0.1;

                if (advanceDeduction > totalAdvance)
                    advanceDeduction = totalAdvance;
            }

            return new
            {
                Code = _employeeDetail.Code,
                Name = _employeeDetail.Name,
                Monthly = _employeeDetail.Salary,
                Incentive = _employeeDetail.AutoIncentiveStatus == 'Y' ? Math.Round((incentiveAmount - incentiveHoldAmount) ?? 0) : _employeeDetail.IncentiveAmount,
                TaxDeduction = 0,
                TotalAdvance = totalAdvance,
                AdvanceDeduction = Math.Round(advanceDeduction ?? 0),
                LoanDeduction = loanDeduction > 0 ? _employeeDetail.LoanDeduction : 0,
                EOBAmount = _employeeDetail.EOBAmount,
                CreditCardCode = _employeeDetail.CreditCardCode,
                InsuranceAmount = _employeeDetail.InsuranceAmount ?? 0,
            };
        }

        public async Task<dynamic> GetEmployeeByCode_ForSalary(string branchCode, string employeeCode, string financialYear, int currentMonth, int? salaryId)
        {
            var _utcTimeOffset = _DateTime.GetUTCOffset();

            var _employeeDetail = await _dbContext.Employees.FirstOrDefaultAsync(x => x.BranchCode == branchCode && x.Code == employeeCode && x.Status == (int)Status.Active);

            if (_employeeDetail == null)
                throw new Exception($"Employee {employeeCode} Not Found!");

            #region Current Month Year
            // The financial year starts in July and ends in June
            int startYear = int.Parse(financialYear.Split('-')[0]); // The financial year represents the year it starts in (e.g., 2024 for 2024-2025)
            // If the given month is between July (7) and December(12), it belongs to the same financial year
            // Otherwise, it belongs to the next calendar year
            int year = (currentMonth >= 7) ? startYear : startYear + 1;

            var currentMonthDate = new DateTime(year, currentMonth, 1, 0, 0, 0);

            var totalDaysInMonth = DateTime.DaysInMonth(currentMonthDate.Year, currentMonth);
            #endregion

            var totalAdvance = await _dbContext.Ledgers
                            .FromDate(financialYear)
                            .WhereIf(salaryId != null && salaryId != 0, x => x.HeaderId != salaryId)
                            .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= currentMonthDate.Date.AddDays(totalDaysInMonth) && x.CompanyCode == branchCode && x.AccountCode == _employeeDetail.AdvanceCode)
                            .SumAsync(x => x.DebitAmount - x.CreditAmount);

            var loanDeduction = await _dbContext.Ledgers
                            .FromDate(financialYear)
                            .WhereIf(salaryId != null && salaryId != 0, x => x.HeaderId != salaryId)
                            .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= currentMonthDate.Date.AddDays(totalDaysInMonth) && x.CompanyCode == branchCode && x.AccountCode == _employeeDetail.LoanCode)
                            .SumAsync(x => x.DebitAmount - x.CreditAmount);

            double? incentiveAmount = 0;
            double? incentiveHoldAmount = 0;

            //Same rule as GetEmployeeByCode - the sheet and this validation must agree, or a sheet
            //that shows one incentive gets rejected for another.
            if (IsIncentiveReadFromLedger(branchCode, employeeCode, _employeeDetail.IncentiveCode))
            {
                incentiveAmount = (-1) * await _dbContext.Ledgers
                         .FromDate(financialYear)
                         .WhereIf(salaryId != null && salaryId != 0, x => x.HeaderId != salaryId)
                         .Where(x => x.TransactionDate.AddHours(_utcTimeOffset).Date <= currentMonthDate.Date.AddDays(totalDaysInMonth) && x.CompanyCode == branchCode && x.AccountCode == _employeeDetail.IncentiveCode)
                         .SumAsync(x => x.DebitAmount - x.CreditAmount);

                //A debit balance is money the employee owes, not an incentive.
                if (incentiveAmount < 0)
                    incentiveAmount = 0;

                //Hold commission is a branch arrangement only.
                if (branchCode != Constants.HEADOFFICE)
                    incentiveHoldAmount = incentiveAmount * (_employeeDetail.HoldCommissionPercentage / 100);
            }
            else if (branchCode == Constants.HEADOFFICE)
            {
                //No usable incentive account - head office falls back to the fixed amount, as before.
                incentiveAmount = _employeeDetail.IncentiveAmount;
            }

            double? advanceDeduction = 0;

            if (totalAdvance > 0)
            {
                //10 Percent (Salary + Incentive) Deduction
                advanceDeduction = (_employeeDetail.Salary + _employeeDetail.IncentiveAmount) * 0.1;

                if (advanceDeduction > totalAdvance)
                    advanceDeduction = totalAdvance;
            }

            return new
            {
                Code = _employeeDetail.Code,
                Name = _employeeDetail.Name,
                Monthly = _employeeDetail.Salary,
                Incentive = _employeeDetail.AutoIncentiveStatus == 'Y' ? Math.Round((incentiveAmount - incentiveHoldAmount) ?? 0) : _employeeDetail.IncentiveAmount,
                TaxDeduction = 0,
                TotalAdvance = totalAdvance,
                AdvanceDeduction = Math.Round(advanceDeduction ?? 0),
                LoanDeduction = loanDeduction > 0 ? _employeeDetail.LoanDeduction : 0,
                EOBAmount = _employeeDetail.EOBAmount,
                CreditCardCode = _employeeDetail.CreditCardCode,
                InsuranceAmount = _employeeDetail.InsuranceAmount ?? 0,
            };
        }
        public async Task<dynamic> GetEmployeeHavingWelfare(string groupId)
        {
            List<Employee> _employeeDetail;

            // Head Office & Lahore Centre
            if (groupId == "1")
            {
                _employeeDetail = (await _dbContext.Employees
                                                  .Include(x => x.Branch)
                                                  .Where(x => (x.BranchCode == "001" || x.BranchCode == Constants.HEADOFFICE) &&
                                                               x.WelfareStatus == "Y" &&
                                                               x.Branch.Status == (int)Status.Active)
                                                  .ToListAsync())
                                                  .OrderBy(x => x.BranchCode)
                                                  .ThenBy(x => int.Parse(x.Code))
                                                  .ToList();
            }
            else // Other Branches
            {
                _employeeDetail = (await _dbContext.Employees
                                                 .Include(x => x.Branch)
                                                 .Where(x => (x.BranchCode != "001" && x.BranchCode != Constants.HEADOFFICE) &&
                                                              x.WelfareStatus == "Y" &&
                                                              x.Branch.Status == (int)Status.Active)
                                                 .ToListAsync())
                                                 .OrderBy(x => x.BranchCode)
                                                 .ThenBy(x => int.Parse(x.Code))
                                                 .ToList();
            }

            return _employeeDetail.Select(x =>
                                            new
                                            {
                                                branchName = x.Branch.Name.Trim(),
                                                branchCode = x.BranchCode,
                                                accountCode = x.BranchCode == Constants.HEADOFFICE ? Accounts.HEAD_OFFICE_STAFF_WELFARE : x.Branch.BranchAccount.Replace("13-50", "91-11"),
                                                employeeName = x.Name,
                                                employeeCode = x.Code,
                                                monthly = x.Salary > 100000 ? 100000 : x.Salary,
                                                bankAccount = x.BankAccount,
                                                bankAccountTitle = x.AccountTitle
                                            });
        }

        public async Task<dynamic> GetEmployeeHavingExtraWelfare(string branchCode)
        {
            List<Employee> _employeeDetail;

            _employeeDetail = (await _dbContext.Employees
                                                   .Include(x => x.Branch)
                                                   .WhereIf(branchCode.ToUpper() != Constants.ALLDATA, x => x.BranchCode == branchCode)
                                                   .Where(x => x.Branch.Status == (int)Status.Active && x.Status == (int)Status.Active && x.WelfareAmount > 0)
                                                   .ToListAsync())
                                                   .OrderBy(x => x.BranchCode)
                                                   .ThenBy(x => int.Parse(x.Code))
                                                   .ToList();

            return _employeeDetail.Select(x =>
                                            new
                                            {
                                                branchName = x.Branch.Name.Trim(),
                                                branchCode = x.BranchCode,
                                                accountCode = "",
                                                employeeName = x.Name,
                                                employeeCode = x.Code,
                                                monthly = x.Salary,
                                                gross = x.WelfareAmount,
                                                bankAccount = x.BankAccount,
                                                bankAccountTitle = x.AccountTitle
                                            });
        }

        public async Task<dynamic?> GetEmployeeHavingExtraWelfare(string branchCode, string employeeCode)
        {
            var _result = await _dbContext.Employees
                                   .Include(x => x.Branch)
                                   .WhereIf(branchCode.ToUpper() != Constants.ALLDATA, x => x.BranchCode == branchCode && x.Code == employeeCode)
                                   .Where(x => x.Branch.Status == (int)Status.Active && x.Status == (int)Status.Active)
                                   .FirstOrDefaultAsync();
            if (_result == null)
                throw new Exception($"No Employee {employeeCode} found!");

            return new
            {
                branchName = _result.Branch.Name.Trim(),
                branchCode = _result.BranchCode,
                accountCode = "",
                employeeName = _result.Name,
                employeeCode = _result.Code,
                monthly = _result.Salary,
                gross = _result.WelfareAmount,
                bankAccount = _result.BankAccount,
                bankAccountTitle = _result.AccountTitle
            };
        }

        public async Task<int> GetMaxCode(string BranchCode)
        {
            var code = await _dbContext.Employees.Where(x => x.BranchCode == BranchCode).MaxAsync(x => x.Code);
            if (code != null)
            {
                return int.Parse(code);
            }

            // In Case if there is not record available
            return 0;
        }
        public async Task<Employee> Insert(Employee Entity)
        {
            var _existEntity = await _dbContext
                               .Employees
                               .FirstOrDefaultAsync(x =>
                                                       x.BranchCode == Entity.BranchCode &&
                                                       x.Code == Entity.Code);
            if (_existEntity != null)
                throw new Exception($"Code {Entity.Code} Already Exist!");

            
            if (Entity.MasterEmployeeId.HasValue)
            {
                var _alreadyAssignedToSameBranch = await _dbContext.Employees
                    .AnyAsync(x => x.MasterEmployeeId == Entity.MasterEmployeeId
                                && x.BranchCode == Entity.BranchCode);

                if (_alreadyAssignedToSameBranch)
                    throw new Exception("This employee is already assigned to this branch.");
            }

            Entity.Branch = null;
            Entity.Department = null;
            Entity.Designation = null;
            Entity.MasterEmployees = null;

            Entity.CreationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.CreatedBy))
                Entity.CreatedBy = UserSession.CUser();

            _dbContext.Employees.Add(Entity);
            await _dbContext.SaveChangesAsync();
            await FillMasterEmpNo(new[] { Entity });
            return Entity;
        }
        public async Task<Employee?> Update(Employee Entity)
        {
            //All ChangeLog Object
            List<ChangeLogDetail> ChangeLogInHeader = new();

            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.Employees.FirstOrDefaultAsync(x => x.Id == Entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            //if (Entity.MasterEmployeeId.HasValue)
            //{
            //    var _alreadyAssignedToSameBranch = await _dbContext.Employees
            //        .AnyAsync(x => x.MasterEmployeeId == Entity.MasterEmployeeId
            //                    && x.BranchCode == Entity.BranchCode);

            //    if (_alreadyAssignedToSameBranch)
            //        throw new Exception("This employee is already assigned to this branch.");
            //}

            _existingEntity.ModificationDate = DateTime.UtcNow;

            if (string.IsNullOrEmpty(Entity.ModifiedBy))
                _existingEntity.ModifiedBy = UserSession.UserID;
            else
                _existingEntity.ModifiedBy = Entity.ModifiedBy;

            _existingEntity.DepartmentCode = _ValueComparison.IsUpdatedValue(_existingEntity.DepartmentCode, _existingEntity.DepartmentCode, Entity.DepartmentCode, Entity.DepartmentCode, "DepartmentCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.DesignationCode = _ValueComparison.IsUpdatedValue(_existingEntity.DesignationCode, _existingEntity.DesignationCode, Entity.DesignationCode, Entity.DesignationCode, "DesignationCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.MasterEmployeeId = _ValueComparison.IsUpdatedValue(_existingEntity.MasterEmployeeId, _existingEntity.MasterEmployeeId, Entity.MasterEmployeeId, Entity.MasterEmployeeId, "MasterEmployeeId", ref headerChangeLog, "", "HEADER");

            _existingEntity.Name = _ValueComparison.IsUpdatedValue(_existingEntity.Name, _existingEntity.Name, Entity.Name, Entity.Name, "Name", ref headerChangeLog, "", "HEADER");
            _existingEntity.FatherName = _ValueComparison.IsUpdatedValue(_existingEntity.FatherName, _existingEntity.FatherName, Entity.FatherName, Entity.FatherName, "FatherName", ref headerChangeLog, "", "HEADER");
            _existingEntity.Address = _ValueComparison.IsUpdatedValue(_existingEntity.Address, _existingEntity.Address, Entity.Address, Entity.Address, "Address", ref headerChangeLog, "", "HEADER");
            _existingEntity.PhoneNumber = _ValueComparison.IsUpdatedValue(_existingEntity.PhoneNumber, _existingEntity.PhoneNumber, Entity.PhoneNumber, Entity.PhoneNumber, "PhoneNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.NICNumber = _ValueComparison.IsUpdatedValue(_existingEntity.NICNumber, _existingEntity.NICNumber, Entity.NICNumber, Entity.NICNumber, "NICNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.Abbreviation = _ValueComparison.IsUpdatedValue(_existingEntity.Abbreviation, _existingEntity.Abbreviation, Entity.Abbreviation, Entity.Abbreviation, "Abbreviation", ref headerChangeLog, "", "HEADER");

            _existingEntity.BankAccount = _ValueComparison.IsUpdatedValue(_existingEntity.BankAccount, _existingEntity.BankAccount, Entity.BankAccount, Entity.BankAccount, "BankAccount", ref headerChangeLog, "", "HEADER");
            _existingEntity.AccountTitle = _ValueComparison.IsUpdatedValue(_existingEntity.AccountTitle, _existingEntity.AccountTitle, Entity.AccountTitle, Entity.AccountTitle, "AccountTitle", ref headerChangeLog, "", "HEADER");

            _existingEntity.BankAccount2 = _ValueComparison.IsUpdatedValue(_existingEntity.BankAccount2, _existingEntity.BankAccount2, Entity.BankAccount2, Entity.BankAccount2, "BankAccount2", ref headerChangeLog, "", "HEADER");
            _existingEntity.AccountTitle2 = _ValueComparison.IsUpdatedValue(_existingEntity.AccountTitle2, _existingEntity.AccountTitle2, Entity.AccountTitle2, Entity.AccountTitle2, "AccountTitle2", ref headerChangeLog, "", "HEADER");

            _existingEntity.DOJ = _ValueComparison.IsUpdatedValue(_existingEntity.DOJ, _existingEntity.DOJ, Entity.DOJ, Entity.DOJ, "DOJ", ref headerChangeLog, "", "HEADER");
            _existingEntity.LeaveDate = _ValueComparison.IsUpdatedValue(_existingEntity.LeaveDate, _existingEntity.LeaveDate, Entity.LeaveDate, Entity.LeaveDate, "LeaveDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.LeaveRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.LeaveRemarks, _existingEntity.LeaveRemarks, Entity.LeaveRemarks, Entity.LeaveRemarks, "LeaveRemarks", ref headerChangeLog, "", "HEADER");

            _existingEntity.CreditCode = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCode, _existingEntity.CreditCode, Entity.CreditCode, Entity.CreditCode, "CreditCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.CreditLimit = _ValueComparison.IsUpdatedValue(_existingEntity.CreditLimit, _existingEntity.CreditLimit, Entity.CreditLimit, Entity.CreditLimit, "CreditLimit", ref headerChangeLog, "", "HEADER");

            _existingEntity.CashCommission = _ValueComparison.IsUpdatedValue(_existingEntity.CashCommission, _existingEntity.CashCommission, Entity.CashCommission, Entity.CashCommission, "CashCommission", ref headerChangeLog, "", "HEADER");
            _existingEntity.CreditCommission = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCommission, _existingEntity.CreditCommission, Entity.CreditCommission, Entity.CreditCommission, "CreditCommission", ref headerChangeLog, "", "HEADER");
            _existingEntity.InstallmentCommission = _ValueComparison.IsUpdatedValue(_existingEntity.InstallmentCommission, _existingEntity.InstallmentCommission, Entity.InstallmentCommission, Entity.InstallmentCommission, "InstallmentCommission", ref headerChangeLog, "", "HEADER");

            _existingEntity.Salary = _ValueComparison.IsUpdatedValue(_existingEntity.Salary, _existingEntity.Salary, Entity.Salary, Entity.Salary, "Salary", ref headerChangeLog, "", "HEADER");
            _existingEntity.IncentiveAmount = _ValueComparison.IsUpdatedValue(_existingEntity.IncentiveAmount, _existingEntity.IncentiveAmount, Entity.IncentiveAmount, Entity.IncentiveAmount, "IncentiveAmount", ref headerChangeLog, "", "HEADER");

            _existingEntity.AutoIncentiveStatus = _ValueComparison.IsUpdatedValue(_existingEntity.AutoIncentiveStatus, _existingEntity.AutoIncentiveStatus, Entity.AutoIncentiveStatus, Entity.AutoIncentiveStatus, "AutoIncentiveStatus", ref headerChangeLog, "", "HEADER");

            _existingEntity.LoanDeduction = _ValueComparison.IsUpdatedValue(_existingEntity.LoanDeduction, _existingEntity.LoanDeduction, Entity.LoanDeduction, Entity.LoanDeduction, "LoanDeduction", ref headerChangeLog, "", "HEADER");
            _existingEntity.TaxAmount = _ValueComparison.IsUpdatedValue(_existingEntity.TaxAmount, _existingEntity.TaxAmount, Entity.TaxAmount, Entity.TaxAmount, "TaxAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.AutoTaxAmountStatus = _ValueComparison.IsUpdatedValue(_existingEntity.AutoTaxAmountStatus, _existingEntity.AutoTaxAmountStatus, Entity.AutoTaxAmountStatus, Entity.AutoTaxAmountStatus, "AutoTaxAmountStatus", ref headerChangeLog, "", "HEADER");

            _existingEntity.EOBNumber = _ValueComparison.IsUpdatedValue(_existingEntity.EOBNumber, _existingEntity.EOBNumber, Entity.EOBNumber, Entity.EOBNumber, "EOBNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.EOBAmount = _ValueComparison.IsUpdatedValue(_existingEntity.EOBAmount, _existingEntity.EOBAmount, Entity.EOBAmount, Entity.EOBAmount, "EOBAmount", ref headerChangeLog, "", "HEADER");

            _existingEntity.InsuranceAmount = _ValueComparison.IsUpdatedValue(_existingEntity.InsuranceAmount, _existingEntity.InsuranceAmount, Entity.InsuranceAmount, Entity.InsuranceAmount, "InsuranceAmount", ref headerChangeLog, "", "HEADER");

            _existingEntity.WelfareAmount = _ValueComparison.IsUpdatedValue(_existingEntity.WelfareAmount, _existingEntity.WelfareAmount, Entity.WelfareAmount, Entity.WelfareAmount, "WelfareAmount", ref headerChangeLog, "", "HEADER");
            _existingEntity.WelfareStatus = _ValueComparison.IsUpdatedValue(_existingEntity.WelfareStatus, _existingEntity.WelfareStatus, Entity.WelfareStatus, Entity.WelfareStatus, "WelfareStatus", ref headerChangeLog, "", "HEADER");

            _existingEntity.SalemanStatus = _ValueComparison.IsUpdatedValue(_existingEntity.SalemanStatus, _existingEntity.SalemanStatus, Entity.SalemanStatus, Entity.SalemanStatus, "SalemanStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.SalesCommissionStatus = _ValueComparison.IsUpdatedValue(_existingEntity.SalesCommissionStatus, _existingEntity.SalesCommissionStatus, Entity.SalesCommissionStatus, Entity.SalesCommissionStatus, "SalesCommissionStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.InstallmentCommissionStatus = _ValueComparison.IsUpdatedValue(_existingEntity.InstallmentCommissionStatus, _existingEntity.InstallmentCommissionStatus, Entity.InstallmentCommissionStatus, Entity.InstallmentCommissionStatus, "InstallmentCommissionStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.TurnOverCommissionStatus = _ValueComparison.IsUpdatedValue(_existingEntity.TurnOverCommissionStatus, _existingEntity.TurnOverCommissionStatus, Entity.TurnOverCommissionStatus, Entity.TurnOverCommissionStatus, "TurnOverCommissionStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.FixCommissionStatus = _ValueComparison.IsUpdatedValue(_existingEntity.FixCommissionStatus, _existingEntity.FixCommissionStatus, Entity.FixCommissionStatus, Entity.FixCommissionStatus, "FixCommissionStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.CashHOCommissionStatus = _ValueComparison.IsUpdatedValue(_existingEntity.CashHOCommissionStatus, _existingEntity.CashHOCommissionStatus, Entity.CashHOCommissionStatus, Entity.CashHOCommissionStatus, "CashHOCommissionStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.GreaterThanFixStatus = _ValueComparison.IsUpdatedValue(_existingEntity.GreaterThanFixStatus, _existingEntity.GreaterThanFixStatus, Entity.GreaterThanFixStatus, Entity.GreaterThanFixStatus, "GreaterThanFixStatus", ref headerChangeLog, "", "HEADER");

            _existingEntity.AdvanceCode = _ValueComparison.IsUpdatedValue(_existingEntity.AdvanceCode, _existingEntity.AdvanceCode, Entity.AdvanceCode, Entity.AdvanceCode, "AdvanceCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.LoanCode = _ValueComparison.IsUpdatedValue(_existingEntity.LoanCode, _existingEntity.LoanCode, Entity.LoanCode, Entity.LoanCode, "LoanCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.IncentiveCode = _ValueComparison.IsUpdatedValue(_existingEntity.IncentiveCode, _existingEntity.IncentiveCode, Entity.IncentiveCode, Entity.IncentiveCode, "IncentiveCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.HoldCommissionPercentage = _ValueComparison.IsUpdatedValue(_existingEntity.HoldCommissionPercentage, _existingEntity.HoldCommissionPercentage, Entity.HoldCommissionPercentage, Entity.HoldCommissionPercentage, "HoldCommissionPercentage", ref headerChangeLog, "", "HEADER");
            _existingEntity.ExpenseCode = _ValueComparison.IsUpdatedValue(_existingEntity.ExpenseCode, _existingEntity.ExpenseCode, Entity.ExpenseCode, Entity.ExpenseCode, "ExpenseCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.OtherCode = _ValueComparison.IsUpdatedValue(_existingEntity.OtherCode, _existingEntity.OtherCode, Entity.OtherCode, Entity.OtherCode, "OtherCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.DiscountCode = _ValueComparison.IsUpdatedValue(_existingEntity.DiscountCode, _existingEntity.DiscountCode, Entity.DiscountCode, Entity.DiscountCode, "DiscountCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.ProfitCode = _ValueComparison.IsUpdatedValue(_existingEntity.ProfitCode, _existingEntity.ProfitCode, Entity.ProfitCode, Entity.ProfitCode, "ProfitCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.CreditCardCode = _ValueComparison.IsUpdatedValue(_existingEntity.CreditCardCode, _existingEntity.CreditCardCode, Entity.CreditCardCode, Entity.CreditCardCode, "CreditCardCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.DeliveryCode = _ValueComparison.IsUpdatedValue(_existingEntity.DeliveryCode, _existingEntity.DeliveryCode, Entity.DeliveryCode, Entity.DeliveryCode, "DeliveryCode", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, Entity.Status, Entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                _existingEntity.ChangeLogs.Add(headerChangeLog);

                ChangeLogInHeader.AddRange(headerChangeLog.Details);
                _dbContext.Employees.Update(_existingEntity);
            }

            var _result = await _dbContext.SaveChangesAsync();

            var _updated = await _dbContext.Employees
                                   .AsNoTracking()
                                   .Include(x=>x.Branch)
                                   .Include(x=>x.MasterEmployees)
                                   .FirstOrDefaultAsync(x => x.Id == Entity.Id);

            await FillMasterEmpNo(new[] { _updated });
            return _updated;
        }
        public async Task<int> InsertOrUpdate(Employee employee)
        {
            var _duplicateCheck = await _dbContext.Employees
                                          .Where(x => x.Code == employee.Code && x.BranchCode == employee.BranchCode)
                                          .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Name = employee.Name;
                _duplicateCheck.DepartmentCode = employee.DepartmentCode;
                _duplicateCheck.DesignationCode = employee.DesignationCode;
                _duplicateCheck.Abbreviation = employee.Abbreviation;
                _duplicateCheck.FatherName = employee.FatherName;
                _duplicateCheck.Address = employee.Address;
                _duplicateCheck.PhoneNumber = employee.PhoneNumber;
                _duplicateCheck.NICNumber = employee.NICNumber;
                _duplicateCheck.BankAccount = employee.BankAccount;
                _duplicateCheck.AccountTitle = employee.AccountTitle;
                _duplicateCheck.DOJ = employee.DOJ;
                _duplicateCheck.LeaveRemarks = employee.LeaveRemarks;
                _duplicateCheck.LeaveDate = employee.LeaveDate;
                _duplicateCheck.Salary = employee.Salary;
                _duplicateCheck.IncentiveAmount = employee.IncentiveAmount;
                _duplicateCheck.LoanDeduction = employee.LoanDeduction;
                _duplicateCheck.TaxAmount = employee.TaxAmount;
                _duplicateCheck.EOBNumber = employee.EOBNumber;
                _duplicateCheck.EOBAmount = employee.EOBAmount;
                _duplicateCheck.CreditCommission = employee.CreditCommission;
                _duplicateCheck.CashCommission = employee.CashCommission;
                _duplicateCheck.InstallmentCommission = employee.InstallmentCommission;
                _duplicateCheck.CreditCode = employee.CreditCode;
                _duplicateCheck.CreditLimit = employee.CreditLimit;
                _duplicateCheck.AdvanceCode = employee.AdvanceCode;
                _duplicateCheck.LoanCode = employee.LoanCode;
                _duplicateCheck.IncentiveCode = employee.IncentiveCode;
                _duplicateCheck.ExpenseCode = employee.ExpenseCode;
                _duplicateCheck.ProfitCode = employee.ProfitCode;
                _duplicateCheck.DeliveryCode = employee.DeliveryCode;
                _duplicateCheck.CreditCardCode = employee.CreditCardCode;
                _duplicateCheck.OtherCode = employee.OtherCode;
                _duplicateCheck.DiscountCode = employee.DiscountCode;
                _duplicateCheck.WelfareStatus = employee.WelfareStatus;
                _duplicateCheck.Status = employee.Status;

                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                employee.CreationDate = DateTime.UtcNow;
                _dbContext.Employees.Add(employee);
            }

            return await _dbContext.SaveChangesAsync();
        }
        public async Task<bool> CheckCodeAvailability(Employee Entity)
        {
            return (await _dbContext
                        .Employees
                        .FirstOrDefaultAsync(x =>
                                                x.BranchCode == Entity.BranchCode &&
                                                x.Code == Entity.Code)) == null ?
                    true : false;
        }
        public async Task<string?> GetNextCode(string branchCode)
        {
            var list = await _dbContext.Employees.Where(x => x.BranchCode == branchCode)
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            if (list.Count > 0)
            {
                var code = list.MaxBy(int.Parse);
                var maxNumber = int.Parse(code ?? "0");
                var nextCode = (maxNumber + 1).ToString().PadLeft(Constants.EMPLOYEE_LENGTH, '0');

                if (nextCode.Length > Constants.EMPLOYEE_LENGTH)
                    return null;

                return nextCode;
            }
            // In Case if there is not record available
            return (1).ToString().PadLeft(Constants.EMPLOYEE_LENGTH, '0');
        }
    }

    public class DepartmentRepo : IDepartmentRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public DepartmentRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }

        public async Task<int> GetMaxCode()
        {
            var code = await _dbContext.Departments.MaxAsync(x => x.Code);
            if (code != null)
            {
                return int.Parse(code);
            }

            // In Case if there is not record available
            return 0;
        }

        public async Task<int> Delete(string Id)
        {
            var _result = await _dbContext.Departments
                  .Where(x => x.Code == Id)
                  .FirstOrDefaultAsync();

            if (_result == null)
                throw new Exception("Not Found!");

            _result.Status = (int)Common.Status.Deleted;
            _result.ModificationDate = DateTime.UtcNow;
            _result.ModifiedBy = Common.UserSession.CUser();

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Department>> Get(string Query)
        {
            return await _dbContext.Departments
                .Where(x => x.Status == (int)Common.Status.Active)
                .Where(x => x.Code.Contains(Query.ToLower()))
                .Where(x => x.Description.ToLower().Contains(Query.ToLower()))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Department>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Department> _allData = _dbContext.Departments
                                                        .WhereIf(queryParameters.FilterDescription == "1", x => x.Status == (int)Status.Active)
                                                        .WhereIf(queryParameters.FilterDescription == "2", x => x.Status == (int)Status.NotActive);

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allData = _allData.Where(x =>
                    x.Description.ToLower().Contains(queryParameters.Search.ToLower())
                );
            }

            return (await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync())
                .OrderBy(x => int.Parse(x.Code));
        }

        public async Task<Department?> Insert(Department entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = UserSession.CUser();

            entity.Status = (int)Status.Active;

            _dbContext.Departments.Add(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Departments
               .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Department?> Update(Department entity)
        {
            var _entity = await _dbContext.Departments.FirstOrDefaultAsync(x => x.Code == entity.Code);

            if (_entity == null)
                throw new Exception("Not Found!");

            _entity.ModificationDate = DateTime.UtcNow;
            _entity.ModifiedBy = UserSession.CUser();

            _entity.Description = entity.Description;
            _entity.Status = entity.Status;

            await _dbContext.SaveChangesAsync();

            return await _dbContext.Departments
              .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<int> InsertOrUpdate(Department department)
        {
            var _duplicateCheck = await _dbContext.Departments
                                     .Where(x => x.Code == department.Code)
                                     .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Description = department.Description;
                _duplicateCheck.Status = department.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                department.CreationDate = DateTime.UtcNow;
                _dbContext.Departments.Add(department);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Departments
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.DEPARTMENT_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Departments
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }
    }

    public class DesignationRepo : IDesignationRepo
    {
        private DbContext _dbContext;
        //private TestingDbContext _testingDbContext;

        public DesignationRepo(DbContext dbContext/*, TestingDbContext testingDbContext*/)
        {
            _dbContext = dbContext;
            //_testingDbContext = testingDbContext;
        }
        public async Task<int> GetMaxCode()
        {
            var code = await _dbContext.Designations.MaxAsync(x => x.Code);
            if (code != null)
            {
                return int.Parse(code);
            }

            // In Case if there is not record available
            return 0;
        }
        public async Task<int> Delete(string Id)
        {
            var _result = await _dbContext.Designations
                  .Where(x => x.Code == Id)
                  .FirstOrDefaultAsync();

            if (_result == null)
                throw new Exception("Not Found!");

            _result.Status = (int)Common.Status.Deleted;
            _result.ModificationDate = DateTime.UtcNow;
            _result.ModifiedBy = Common.UserSession.CUser();

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<List<Designation>> Get(string Query)
        {
            return await _dbContext.Designations
                .Where(x => x.Status == (int)Common.Status.Active)
                .Where(x => x.Code.Contains(Query.ToLower()))
                .Where(x => x.Description.ToLower().Contains(Query.ToLower()))
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<IEnumerable<Designation>> GetAll(QueryParameters queryParameters)
        {
            IQueryable<Designation> _allData = _dbContext.Designations
                                                         .WhereIf(queryParameters.FilterDescription == "1", x => x.Status == (int)Status.Active)
                                                         .WhereIf(queryParameters.FilterDescription == "2", x => x.Status == (int)Status.NotActive);

            if (queryParameters.OrderBy != "null")
            {
                _allData = _allData
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                _allData = _allData.Where(x =>
                    x.Description.ToLower().Contains(queryParameters.Search.ToLower())
                );
            }

            return (await _allData
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync())
                .OrderBy(x => int.Parse(x.Code));
        }

        public async Task<Designation?> Insert(Designation entity)
        {
            if (!await CheckCodeAvailability(entity.Code))
            {
                throw new Exception("Code Already Exist!");
            }

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = UserSession.CUser();

            entity.Status = (int)Status.Active;

            _dbContext.Designations.Add(entity);
            await _dbContext.SaveChangesAsync();

            return await _dbContext.Designations
               .FirstOrDefaultAsync(x => x.Code == entity.Code);
        }

        public async Task<Designation?> Update(Designation Entity)
        {
            var _entity = await _dbContext.Designations.FirstOrDefaultAsync(x => x.Code == Entity.Code);

            if (_entity == null)
                throw new Exception("Not Found!");

            _entity.ModificationDate = DateTime.UtcNow;
            _entity.ModifiedBy = UserSession.CUser();

            _entity.Description = Entity.Description;

            _entity.Status = Entity.Status;

            await _dbContext.SaveChangesAsync();
            return Entity;
        }

        public async Task<int> InsertOrUpdate(Designation designation)
        {
            var _duplicateCheck = await _dbContext.Designations
                                            .Where(x => x.Code == designation.Code)
                                            .FirstOrDefaultAsync();

            if (_duplicateCheck != null)
            {
                _duplicateCheck.Description = designation.Description;
                _duplicateCheck.Status = designation.Status;
                _duplicateCheck.ModificationDate = DateTime.UtcNow;
            }
            else
            {
                designation.CreationDate = DateTime.UtcNow;
                _dbContext.Designations.Add(designation);
            }

            return await _dbContext.SaveChangesAsync();
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.Designations
                                       .IgnoreQueryFilters()
                                       .Select(x => x.Code)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.DESIGNATION_LENGTH);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return (await _dbContext.Designations
                                    .IgnoreQueryFilters()
                                    .FirstOrDefaultAsync(x => x.Code == code)) == null ? true : false;
        }
    }
}
