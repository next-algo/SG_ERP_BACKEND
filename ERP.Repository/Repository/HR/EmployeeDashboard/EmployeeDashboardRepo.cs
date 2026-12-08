using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository
{
    // ════════════════════════════════════════════════════════════════════════
    // HR dashboards - Workforce Demographics and Employee Dashboard
    //
    // Four endpoints, one filter pipeline. Each dashboard is a pair: a counts call
    // that returns every card (label + count + %), and an employees call that returns
    // the rows behind a clicked slice. Both halves of a pair run through
    // BuildWorkforceQuery (and, for the Employee Dashboard, ApplyBucket), so a card's
    // numbers and its drill-down can never drift apart.
    //
    // Every filter follows the system convention - "ALL" (or blank / "null") means
    // the filter is not applied.
    // ════════════════════════════════════════════════════════════════════════

    public class EmployeeDashboardRepo(DbContext _dbContext) : IEmployeeDashboardRepo
    {
        private readonly DbContext dbContext = _dbContext;

        /// <summary>Code -> label. Anything not listed here lands in the card's "Not Set" slice.</summary>
        private static readonly List<KeyValuePair<string, string>> _ReligionLabels = new()
        {
            new(Common.Religion.Islam, "Islam"),
            new(Common.Religion.Christianity, "Christianity"),
            new(Common.Religion.Sikhism, "Sikhism"),
            new(Common.Religion.Hinduism, "Hinduism"),
            new(Common.Religion.Other, "Other")
        };

        private static readonly List<KeyValuePair<string, string>> _GenderLabels = new()
        {
            new(Common.Gender.Male, "Male"),
            new(Common.Gender.Female, "Female")
        };

        private static readonly List<KeyValuePair<string, string>> _MaritalStatusLabels = new()
        {
            new(Common.MaritalStatus.Married, "Married"),
            new(Common.MaritalStatus.Single, "Single"),
            new(Common.MaritalStatus.Divorce, "Divorced")
        };

        private static readonly List<KeyValuePair<string, string>> _EmployeeStatusLabels = new()
        {
            new(EmployeeStatus.Permanent, "Permanent"),
            new(EmployeeStatus.Probation, "Probation"),
            new(EmployeeStatus.Contract, "Contract"),
            new(EmployeeStatus.Intern, "Intern"),
            new(EmployeeStatus.Trainee, "Trainee"),
            new(EmployeeStatus.PartTime, "Part-time"),
            new(EmployeeStatus.Temporary, "Temporary"),
            new(EmployeeStatus.Freelancer, "Freelancer"),
            new(EmployeeStatus.DailyWage, "Daily Wage"),
            new(EmployeeStatus.Remote, "Remote"),
            new(EmployeeStatus.Outsourced, "Outsourced"),
            new(EmployeeStatus.Suspended, "Suspended"),
            new(EmployeeStatus.OnLeave, "On Leave"),
            new(EmployeeStatus.Resigned, "Resigned"),
            new(EmployeeStatus.Terminated, "Terminated"),
            new(EmployeeStatus.Retired, "Retired")
        };

        /// <summary>
        /// Age buckets in years - [From, To). Counting and filtering are both derived from
        /// this one list, so a bar's height always equals the rows its drill-down returns.
        /// </summary>
        private static readonly (string Key, string Label, int From, int To)[] _AgeBands =
        {
            ("U25",   "Under 25", 0,  25),
            ("25-34", "25-34",    25, 35),
            ("35-44", "35-44",    35, 45),
            ("45-54", "45-54",    45, 55),
            ("55P",   "55+",      55, 200)
        };

        /// <summary>Tenure buckets in years - [From, To).</summary>
        private static readonly (string Key, string Label, int From, int To)[] _TenureBands =
        {
            ("LT1",  "< 1 year",   0,  1),
            ("1-3",  "1-3 years",  1,  3),
            ("3-5",  "3-5 years",  3,  5),
            ("5-10", "5-10 years", 5,  10),
            ("10P",  "10+ years",  10, 200)
        };

        /// <summary>Normalises a filter value - blank / "null" is read as "ALL" i.e. not filtered.</summary>
        private static string Clean(string? value) =>
            string.IsNullOrWhiteSpace(value) || value.Trim().ToUpper() == "NULL"
                ? Constants.ALLDATA
                : value.Trim().ToUpper();

        private IQueryable<MasterEmployee> BuildWorkforceQuery(WorkforceFilterParameters queryParameters, DateTime today)
        {
            IQueryable<MasterEmployee> query = dbContext.MasterEmployees.AsNoTracking();

            // ---------- Date range (same convention as GetEmpFormStatusCounts) ----------
            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                query = query.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            var _branchCode = Clean(queryParameters.BranchCode);
            var _religion = Clean(queryParameters.Religion);
            var _gender = Clean(queryParameters.Gender);
            var _maritalStatus = Clean(queryParameters.MaritalStatus);
            var _bloodGroup = Clean(queryParameters.BloodGroup);
            var _departmentCode = Clean(queryParameters.DepartmentCode);
            var _designationCode = Clean(queryParameters.DesignationCode);
            var _status = Clean(queryParameters.Status);

            // Multi-select filters arrive comma-joined, so they are matched with Contains
            // (same as GetEmployeesByBranchCode / GetAllMasterEmployees); the single-choice
            // codes are matched exactly. A row missing the value never matches a filter.
            query = query
                .WhereIf(_branchCode != Constants.ALLDATA,
                    x => x.Employees.Any(e => e.BranchCode != null && _branchCode.Contains(e.BranchCode.Trim())))
                .WhereIf(_religion != Constants.ALLDATA,
                    x => x.Religion != null && x.Religion.Trim().ToUpper() == _religion)
                .WhereIf(_gender != Constants.ALLDATA,
                    x => x.Gender != null && x.Gender.Trim().ToUpper() == _gender)
                .WhereIf(_maritalStatus != Constants.ALLDATA,
                    x => x.MaritalStatus != null && x.MaritalStatus.Trim().ToUpper() == _maritalStatus)
                .WhereIf(_bloodGroup != Constants.ALLDATA,
                    x => x.BloodGroup != null && x.BloodGroup.Trim().ToUpper() == _bloodGroup)
                .WhereIf(_departmentCode != Constants.ALLDATA,
                    x => x.DepartmentCode != null && _departmentCode.Contains(x.DepartmentCode.Trim()))
                .WhereIf(_designationCode != Constants.ALLDATA,
                    x => x.DesignationCode != null && _designationCode.Contains(x.DesignationCode.Trim()))
                .WhereIf(_status != Constants.ALLDATA,
                    x => x.ApplicationStatus != null && _status.Contains(x.ApplicationStatus.Trim().ToUpper()));

            // ---------- Age / Tenure buckets ----------
            // Age >= From  <=>  Dob <= today.AddYears(-From)
            // Age <  To    <=>  Dob >  today.AddYears(-To)
            var _ageBand = Clean(queryParameters.AgeBand);

            if (_ageBand != Constants.ALLDATA)
            {
                var _band = _AgeBands.Where(x => x.Key == _ageBand).Select(x => ((int From, int To)?)(x.From, x.To)).FirstOrDefault()
                    ?? throw new Exception($"Invalid Age Band '{queryParameters.AgeBand}'.");

                var _dobFrom = today.AddYears(-_band.To);
                var _dobTo = today.AddYears(-_band.From);

                query = query.Where(x => x.Dob != null && x.Dob > _dobFrom && x.Dob <= _dobTo);
            }

            var _tenureBand = Clean(queryParameters.TenureBand);

            if (_tenureBand != Constants.ALLDATA)
            {
                var _band = _TenureBands.Where(x => x.Key == _tenureBand).Select(x => ((int From, int To)?)(x.From, x.To)).FirstOrDefault()
                    ?? throw new Exception($"Invalid Tenure Band '{queryParameters.TenureBand}'.");

                var _joinFrom = today.AddYears(-_band.To);
                var _joinTo = today.AddYears(-_band.From);

                query = query.Where(x => x.JoinDate != null && x.JoinDate > _joinFrom && x.JoinDate <= _joinTo);
            }

            return query;
        }
        /// <summary>
        /// The employee grid behind a clicked demographics slice - the same filters, applied to
        /// rows instead of counts. Paged, searchable and sortable on top of the slice filter.
        /// </summary>
        public async Task<(IEnumerable<WorkforceEmployeeVM> List, int TotalCount)> GetWorkforceEmployees(WorkforceFilterParameters queryParameters)
        {
            var _today = _DateTime.Now().Date;

            return await GetEmployeeRows(BuildWorkforceQuery(queryParameters, _today), queryParameters);
        }

        /// <summary>
        /// The one grid both employee endpoints return: search, sort, page and project.
        /// Keeping it in one place is what makes every modal on both dashboards identical.
        /// </summary>
        private async Task<(IEnumerable<WorkforceEmployeeVM> List, int TotalCount)> GetEmployeeRows(
            IQueryable<MasterEmployee> query, WorkforceFilterParameters queryParameters)
        {
            // Leavers stay off the roster unless the caller explicitly asked for an exit
            // status (clicked a slice of the Exits card) or for everyone (IncludeExits: the HR
            // Dashboard loads the whole workforce and applies its own status filter).
            var _status = Clean(queryParameters.Status);

            if (!queryParameters.IncludeExits && !EmployeeStatus.Separated.Any(x => _status.Contains(x)))
                query = query.Where(x => x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus.Trim().ToUpper()));

            // The grid's own search box: name, CNIC, emp #, mobile, department, designation.
            if (queryParameters.HasQuery() && !string.IsNullOrWhiteSpace(queryParameters.Search))
            {
                var _search = queryParameters.Search.Trim().ToUpper();

                query = query.Where(x =>
                    (x.FullName != null && x.FullName.ToUpper().Contains(_search)) ||
                    (x.Cnic != null && x.Cnic.ToUpper().Contains(_search)) ||
                    (x.Mobile != null && x.Mobile.Contains(_search)) ||
                    (x.Department != null && x.Department.Description != null && x.Department.Description.ToUpper().Contains(_search)) ||
                    (x.Designation != null && x.Designation.Description != null && x.Designation.Description.ToUpper().Contains(_search)) ||
                    x.EmpNo.ToString().Contains(_search));
            }

            var _totalCount = await query.CountAsync();

            // OrderBy carries a column name; blank / "null" / a column index means "default".
            if (!string.IsNullOrWhiteSpace(queryParameters.OrderBy) &&
                queryParameters.OrderBy.Trim().ToUpper() != "NULL" &&
                !int.TryParse(queryParameters.OrderBy, out _))
                query = query.OrderBy(queryParameters.FindSortOrder());
            else
                query = query.OrderBy(x => x.EmpNo);

            // The modal opens with the whole slice loaded (it shows "n of n"), so an
            // unset PageCount means "no paging" rather than "no rows".
            var _pageCount = queryParameters.PageCount > 0 ? queryParameters.PageCount : _totalCount;

            // Exempt = the policy in force does not require attendance (same fallback rule as the
            // attendance engine: an unassigned / inactive assignment means the default policy).
            var _defaultExempt = await dbContext.HRPolicies.AsNoTracking()
                .Where(p => p.IsDefault).Select(p => !p.AttendanceRequired).FirstOrDefaultAsync();

            var _list = await query
                .Skip(queryParameters.Skip)
                .Take(_pageCount)
                .Select(x => new WorkforceEmployeeVM
                {
                    EmpNo = x.EmpNo,
                    Name = x.FullName,
                    Cnic = x.Cnic,
                    CnicExpiry = x.CnicExpiry,
                    Dob = x.Dob,
                    JoinDate = x.JoinDate,
                    Gender = x.Gender,
                    Religion = x.Religion,
                    MaritalStatus = x.MaritalStatus,
                    BloodGroup = x.BloodGroup,
                    Department = x.Department != null ? x.Department.Description : null,
                    Designation = x.Designation != null ? x.Designation.Description : null,
                    BranchCode = x.Employees.Select(e => e.BranchCode).FirstOrDefault(),
                    MobileNumber = x.Mobile,
                    ProbationMonths = x.Duration,
                    Status = x.ApplicationStatus,
                    IsExempt = x.Policy != null && x.Policy.IsActive ? !x.Policy.AttendanceRequired : _defaultExempt
                })
                .ToListAsync();

            // The grid prints these straight out, so send the labels the cards use and
            // fall back to the raw code whenever it is not one we know.
            foreach (var _row in _list)
            {
                _row.Gender = _GenderLabels.FirstOrDefault(x => x.Key == Clean(_row.Gender)).Value ?? _row.Gender;
                _row.Religion = _ReligionLabels.FirstOrDefault(x => x.Key == Clean(_row.Religion)).Value ?? _row.Religion;
                _row.MaritalStatus = _MaritalStatusLabels.FirstOrDefault(x => x.Key == Clean(_row.MaritalStatus)).Value ?? _row.MaritalStatus;
                _row.Status = _EmployeeStatusLabels.FirstOrDefault(x => x.Key == Clean(_row.Status)).Value ?? _row.Status;
            }

            return (_list, _totalCount);
        }

    }
}
