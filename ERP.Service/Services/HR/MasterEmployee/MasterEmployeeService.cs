using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Model.Domain.HR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ERP.Service.Services.HR
{
    public class MasterEmployeeService(Repository.DbContext dbContext, IMapper _mapper, IMasterEmployeeRepo _employeeFormRepo, ILeaveLedgerRepo _leaveLedgerRepo) : IMasterEmployeeService
    {
        private readonly Repository.DbContext dbContext = dbContext;
        private readonly IMapper mapper = _mapper;
        private readonly IMasterEmployeeRepo employeeFormRepo = _employeeFormRepo;
        private readonly ILeaveLedgerRepo leaveLedgerRepo = _leaveLedgerRepo;

        public async Task<MasterEmployeeVM> Insert(MasterEmployeeVM entity)
        {
            var _Entity = mapper.Map<MasterEmployee>(entity);

            _Entity.CreatedBy = entity.UserName;

            var _saved = await employeeFormRepo.Insert(_Entity);

            // New-joiner hook: the leave-year allocation job can't have seen this employee —
            // credit their yearly leave quotas (pro-rata where configured) right away. The
            // leave year is worked out from the join date inside (Global Settings start month).
            if (_saved != null)
            {
                await leaveLedgerRepo.AllocateForEmployee(_saved.Id, entity.UserName);
            }

            return mapper.Map<MasterEmployeeVM>(_saved);
        }

        public async Task<MasterEmployeeVM> Update(MasterEmployeeVM entity)
        {
            var _Entity = mapper.Map<MasterEmployee>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return mapper.Map<MasterEmployeeVM>(await employeeFormRepo.Update(_Entity));
        }

        public async Task<(IEnumerable<MasterEmployeeBasicVM> List, int TotalCount)> GetAllMasterEmployees(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null)
        {
            return await employeeFormRepo.GetAllMasterEmployees(queryParameters, filter);
        }
        public async Task<List<MasterEmployeeExportVM>> GetMasterEmployeesForExport(QueryParameters queryParameters, MasterEmployeeFilterVM? filter)
        {
            return await employeeFormRepo.GetMasterEmployeesForExport(queryParameters, filter);
        }
        public async Task<bool> IsEmpNoExists(int? empNo)
        {
            var items = await employeeFormRepo.IsEmpNoExists(empNo);
            return items;
        }
        public async Task<int?> GetNextCode()
        {
            return await employeeFormRepo.GetNextCode();
        }
        public async Task<Dictionary<string, int>> GetEmpFormStatusCounts(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null)
        {
            return await employeeFormRepo.GetEmpFormStatusCounts(queryParameters, filter);
        }
        public async Task<List<EmployeeHierarchyVM>> GetEmployeeHierarchy()
        {
            return await employeeFormRepo.GetEmployeeHierarchy();
        }

        public async Task<MasterEmployeeVM?> GetDetails(GetDetailsParameters queryParameters)
        {
            var form = _mapper.Map<MasterEmployeeVM>(await employeeFormRepo.GetDetails(queryParameters));

            await PopulateMasterAccountNames(form);

            return form;
        }

        private async Task PopulateMasterAccountNames(MasterEmployeeVM? form)
        {
            if (form?.Employees == null || form.Employees.Count == 0)
                return;

            var accountCodes = new HashSet<string>();
            var branchCodes = new HashSet<string>();
            var designationCodes = new HashSet<string>();
            var departmentCodes = new HashSet<string>();

            foreach (var emp in form.Employees)
            {
                foreach (var code in new[]
                {
                    emp.CreditCode, emp.AdvanceCode, emp.LoanCode,
                    emp.IncentiveCode, emp.ExpenseCode, emp.ProfitCode,
                    emp.DeliveryCode, emp.CreditCardCode, emp.DiscountCode
                })
                {
                    if (!string.IsNullOrWhiteSpace(code))
                        accountCodes.Add(code.Trim());
                }

                if (!string.IsNullOrWhiteSpace(emp.BranchCode))
                {
                    foreach (var branch in emp.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                        branchCodes.Add(branch);
                }

                if (!string.IsNullOrWhiteSpace(emp.DesignationCode))
                    designationCodes.Add(emp.DesignationCode.Trim());

                if (!string.IsNullOrWhiteSpace(emp.DepartmentCode))
                    departmentCodes.Add(emp.DepartmentCode.Trim());
            }

            // ---------- Master accounts (against BranchCode) ----------
            var masters = await dbContext.Masters
                .AsNoTracking()
                .Where(x => accountCodes.Contains(x.AccountCode) &&
                            (branchCodes.Count == 0 || branchCodes.Contains(x.BranchCode)))
                .Select(x => new
                {
                    x.AccountCode,
                    x.BranchCode,
                    x.AccountDescription
                })
                .ToListAsync();

            // ---------- Branch / Designation / Department lookups ----------
            var branches = await dbContext.Branches
                .AsNoTracking()
                .Where(x => branchCodes.Contains(x.Code))
                .Select(x => new { x.Code, x.Name })
                .ToListAsync();

            var designations = await dbContext.Designations
                .AsNoTracking()
                .Where(x => designationCodes.Contains(x.Code))
                .Select(x => new { x.Code, x.Description })
                .ToListAsync();

            var departments = await dbContext.Departments
                .AsNoTracking()
                .Where(x => departmentCodes.Contains(x.Code))
                .Select(x => new { x.Code, x.Description })
                .ToListAsync();

            foreach (var emp in form.Employees)
            {
                var empBranchCodes = string.IsNullOrWhiteSpace(emp.BranchCode)
                    ? Array.Empty<string>()
                    : emp.BranchCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                string? GetName(string? accountCode)
                {
                    if (string.IsNullOrWhiteSpace(accountCode))
                        return null;

                    var code = accountCode.Trim();

                    return masters.FirstOrDefault(x =>
                        x.AccountCode == code &&
                        (empBranchCodes.Length == 0 || empBranchCodes.Contains(x.BranchCode)))?.AccountDescription;
                }

                // BranchName: comma joined names of every branch code
                var empBranchNames = empBranchCodes
                    .Select(code => branches.FirstOrDefault(x => x.Code == code)?.Name)
                    .Where(name => !string.IsNullOrWhiteSpace(name))
                    .ToList();

                emp.BranchName = empBranchNames.Count == 0 ? null : string.Join(", ", empBranchNames);

                emp.Designation = designations.FirstOrDefault(x => x.Code == emp.DesignationCode?.Trim())?.Description;
                emp.Department = departments.FirstOrDefault(x => x.Code == emp.DepartmentCode?.Trim())?.Description;

                emp.CreditCodeName = GetName(emp.CreditCode);
                emp.AdvanceCodeName = GetName(emp.AdvanceCode);
                emp.LoanCodeName = GetName(emp.LoanCode);
                emp.IncentiveCodeName = GetName(emp.IncentiveCode);
                emp.ExpenseCodeName = GetName(emp.ExpenseCode);
                emp.ProfitCodeName = GetName(emp.ProfitCode);
                emp.DeliveryCodeName = GetName(emp.DeliveryCode);
                emp.CreditCardCodeName = GetName(emp.CreditCardCode);
                emp.DiscountCodeName = GetName(emp.DiscountCode);
            }

            // Master-level medical head — resolved against the HEAD OFFICE branch (029), NOT the
            // employee's own branches, because Head Office holds the medical account. The same
            // account code (e.g. 22-08-011) exists in several branches with DIFFERENT titles, so a
            // branch-less lookup grabbed the wrong one (showed another branch's account holder).
            if (!string.IsNullOrWhiteSpace(form.MedicalCode))
            {
                var _mc = form.MedicalCode.Trim();
                form.MedicalCodeName = await dbContext.Masters.AsNoTracking()
                    .Where(x => x.AccountCode == _mc && x.BranchCode == Constants.HEADOFFICE)
                    .Select(x => x.AccountDescription)
                    .FirstOrDefaultAsync();
            }
        }
        /// <summary>
        /// The employee's ledger account heads for the ESS "money" tabs: advance + loan per
        /// active branch (from the Employee rows), plus the master-level medical head at Head
        /// Office. Titles are resolved against the matching branch (account codes collide across
        /// branches). The ESS ledger view then pulls each head's General-Ledger movement.
        /// </summary>
        /// <summary>
        /// Security gate for the ESS ledger: is this account head (code + branch) one of the
        /// LOGGED-IN user's own accounts? The user's employee is resolved from the JWT user id
        /// (never trusted from the client), so an employee can only ever pull their OWN ledger —
        /// even for a Head Office medical head they otherwise have no branch access to, and never
        /// anyone else's account.
        /// </summary>
        public async Task<bool> IsAccountOwnedByUser(string userId, string accountCode, string branchCode)
        {
            if (string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(accountCode) || string.IsNullOrWhiteSpace(branchCode))
                return false;

            var masterEmployeeId = await dbContext.Users
                .AsNoTracking()
                .Where(u => u.Id == userId)
                .Select(u => u.MasterEmployeeId)
                .FirstOrDefaultAsync();

            if (masterEmployeeId == null)
                return false;

            var heads = await GetEmployeeAccountHeads(masterEmployeeId.Value);
            var code = accountCode.Trim();
            return heads.Any(h => h.AccountCode == code && h.BranchCode == branchCode);
        }

        public async Task<List<ESSAccountHeadVM>> GetEmployeeAccountHeads(int masterEmployeeId)
        {
            var master = await dbContext.MasterEmployees.AsNoTracking()
                .Where(x => x.Id == masterEmployeeId)
                .Select(x => new
                {
                    x.MedicalCode,
                    Employees = x.Employees
                        .Where(e => e.Status == (int)Common.Status.Active)
                        .Select(e => new { e.Code, e.BranchCode, e.AdvanceCode, e.LoanCode })
                        .ToList()
                })
                .FirstOrDefaultAsync();

            if (master == null)
                return new List<ESSAccountHeadVM>();

            var heads = new List<ESSAccountHeadVM>();

            // Advance + loan: one per active branch the employee is opened in.
            foreach (var e in master.Employees)
            {
                if (!string.IsNullOrWhiteSpace(e.AdvanceCode))
                    heads.Add(new ESSAccountHeadVM { Kind = "advance", AccountCode = e.AdvanceCode.Trim(), BranchCode = e.BranchCode, EmployeeCode = e.Code });
                if (!string.IsNullOrWhiteSpace(e.LoanCode))
                    heads.Add(new ESSAccountHeadVM { Kind = "loan", AccountCode = e.LoanCode.Trim(), BranchCode = e.BranchCode, EmployeeCode = e.Code });
            }

            // Medical: master-level, held at Head Office (not per branch).
            if (!string.IsNullOrWhiteSpace(master.MedicalCode))
                heads.Add(new ESSAccountHeadVM { Kind = "medical", AccountCode = master.MedicalCode.Trim(), BranchCode = Constants.HEADOFFICE });

            if (heads.Count == 0)
                return heads;

            // Resolve each head's title against its OWN branch (codes collide across branches) and
            // its branch name.
            var codes = heads.Select(h => h.AccountCode!).Distinct().ToList();
            var branchCodes = heads.Select(h => h.BranchCode!).Where(b => !string.IsNullOrWhiteSpace(b)).Distinct().ToList();

            var accounts = await dbContext.Masters.AsNoTracking()
                .Where(x => codes.Contains(x.AccountCode) && branchCodes.Contains(x.BranchCode))
                .Select(x => new { x.AccountCode, x.BranchCode, x.AccountDescription })
                .ToListAsync();

            var branches = await dbContext.Branches.AsNoTracking()
                .Where(x => branchCodes.Contains(x.Code))
                .Select(x => new { x.Code, x.Name })
                .ToListAsync();

            foreach (var h in heads)
            {
                h.AccountTitle = accounts.FirstOrDefault(a => a.AccountCode == h.AccountCode && a.BranchCode == h.BranchCode)?.AccountDescription;
                h.BranchName = branches.FirstOrDefault(b => b.Code == h.BranchCode)?.Name;
            }

            return heads;
        }

        /// <summary>
        /// Branches an employee draws (or drew) salary in — for the ESS "My Salary Slip". Salary is
        /// paid per branch the employee is opened in, so this lists EVERY branch from their Employee
        /// records, active OR inactive (a past salary in a now-closed posting still matters), keyed
        /// on the (branch, employee-code) pair the salary ledger uses. Unlike the advance/loan heads
        /// this does NOT depend on any account code.
        /// </summary>
        public async Task<List<ESSAccountHeadVM>> GetEmployeeSalaryBranches(int masterEmployeeId)
        {
            var employees = await dbContext.Employees.AsNoTracking()
                .Where(e => e.MasterEmployeeId == masterEmployeeId && e.BranchCode != null)
                .OrderByDescending(e => e.Status == (int)Common.Status.Active)   // active branches first
                .ThenByDescending(e => e.Id)
                .Select(e => new
                {
                    e.Code,
                    e.BranchCode,
                    e.Status,
                    e.DOJ,
                    Designation = e.Designation != null ? e.Designation.Description : null,
                    Department = e.Department != null ? e.Department.Description : null,
                })
                .ToListAsync();

            if (employees.Count == 0)
                return new List<ESSAccountHeadVM>();

            var branchCodes = employees.Select(e => e.BranchCode!).Distinct().ToList();
            var branches = await dbContext.Branches.AsNoTracking()
                .Where(b => branchCodes.Contains(b.Code))
                .Select(b => new { b.Code, b.Name })
                .ToListAsync();

            var result = new List<ESSAccountHeadVM>();
            var seen = new HashSet<string>();
            foreach (var e in employees)
            {
                if (!seen.Add(e.BranchCode!))   // one salary head per branch
                    continue;
                result.Add(new ESSAccountHeadVM
                {
                    Kind = "salary",
                    BranchCode = e.BranchCode,
                    BranchName = branches.FirstOrDefault(b => b.Code == e.BranchCode)?.Name,
                    EmployeeCode = e.Code,
                    // Ordered active-first, so the first row kept per branch is active
                    // whenever any active record exists there.
                    IsActive = e.Status == (int)Common.Status.Active,
                    DesignationName = e.Designation,
                    DepartmentName = e.Department,
                    JoiningDate = e.DOJ,
                });
            }
            return result;
        }

        public async Task<List<dynamic>> GetEmployeesByBranchCode(string branchCode)
        {
            return await employeeFormRepo.GetEmployeesByBranchCode(branchCode);
        }

        public async Task<List<LocationDepartmentVM>> GetLocationDepartments(int locationId)
        {
            return await employeeFormRepo.GetLocationDepartments(locationId);
        }

        public async Task<List<dynamic>> GetEmployeesByLocationCode(string locationCode, string DepartmentCode, string DesignationCode, HrAccessScope? accessScope = null)
        {
            return await employeeFormRepo.GetEmployeesByLocationCode(locationCode, DepartmentCode, DesignationCode, accessScope);
        }

        public Task<List<LocationAssignmentVM>> GetLocationAssignments()
            => employeeFormRepo.GetLocationAssignments();

        public Task<Dictionary<int, int>> GetLocationEmployeeCounts()
            => employeeFormRepo.GetLocationEmployeeCounts();

        public Task<int> AssignLocation(LocationAssignVM entity)
            => employeeFormRepo.AssignLocation(entity.LocationId, entity.MasterEmployeeIds, entity.UserName);
    }
}
