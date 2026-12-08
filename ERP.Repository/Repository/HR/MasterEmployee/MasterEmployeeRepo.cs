using ERP.Common;
using ERP.Common.Helper;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace ERP.Repository
{
    public class MasterEmployeeRepo(DbContext _dbContext) : IMasterEmployeeRepo
    {
        private readonly DbContext dbContext = _dbContext;

        public async Task<MasterEmployee?> Insert(MasterEmployee entity)
        {

            // Linked via Employee.MasterEmployeeId -> MasterEmployees.Id; match on the
            // human employee number through the navigation.
            var _isLinkedToEmployee = await dbContext.Employees
            .AsNoTracking()
            .AnyAsync(x => x.MasterEmployees != null && x.MasterEmployees.EmpNo == entity.EmpNo);

            if (_isLinkedToEmployee)
                throw new Exception($"Employee Number '{entity.EmpNo}' already exists! This form is linked to an Employee and can no longer be Insert.");

            // Guard the reporting hierarchy: no self-reporting, no cycles of any depth,
            // and only the organisation head may have an empty ReportTo.
            // ReportTo stores MasterEmployees.Id values; a new row has Id 0 (not yet in the
            // tree), so only the single-root rule can trigger here.
            await ValidateReportingHierarchy(entity.Id, entity.ReportTo);

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;

            // Default the application status (same convention as JobApplication)
            if (string.IsNullOrEmpty(entity.ApplicationStatus))
                entity.ApplicationStatus = EmployeeStatus.Probation;

            // ---------- Handle the JSON List / ChangeLog sections gracefully ----------
            // Never persist a null list - default each one to an empty list so the
            // JSON column is always well formed ([] instead of null).
            entity.Education ??= new List<EmployeeEducationVM>();
            entity.PrevEmployment ??= new List<EmployeePrevEmploymentVM>();
            entity.Children ??= new List<EmployeeChildVM>();
            entity.Siblings ??= new List<EmployeeSiblingVM>();
            entity.References ??= new List<EmployeeReferenceVM>();
            entity.ChangeLogs ??= new List<ChangeLog>();
            entity.StatusChangeLogs ??= new List<ChangeLog>();

            // Navigation properties are read-only here - never insert them.
            entity.Designation = null;
            entity.Department = null;
            entity.Location = null;
            entity.Employees = null;

            await dbContext.MasterEmployees.AddAsync(entity);

            var _result = await dbContext.SaveChangesAsync();

            return await dbContext.MasterEmployees
                                   .Include(x => x.Designation)
                                   .Include(x => x.Department)
                                   .Include(x => x.Location)
                                   .Include(x => x.Employees)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.EmpNo == entity.EmpNo);
        }

        public async Task<MasterEmployee?> Update(MasterEmployee entity)
        {
            // Header / sections / lists change log
            ChangeLog headerChangeLog = new ChangeLog();

            // Separate change log stream for ApplicationStatus
            ChangeLog statusChangeLog = new ChangeLog();

            var _existingEntity = await dbContext.MasterEmployees.FirstOrDefaultAsync(x => x.Id == entity.Id);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            // Only when the EmpNo is being changed, block it if the new EmpNo is already taken by an Employee
            if (entity.EmpNo != _existingEntity.EmpNo)
            {
                var _isLinkedToEmployee = await dbContext.Employees
                  .AsNoTracking()
                  .AnyAsync(x => x.MasterEmployees != null && x.MasterEmployees.EmpNo == entity.EmpNo);

                if (_isLinkedToEmployee)
                    throw new Exception($"Employee Number '{entity.EmpNo}' already exists! It is linked to an Employee and cannot be assigned to this form.");
            }

            // Guard the reporting hierarchy: no self-reporting, no cycles of any depth,
            // and only the organisation head may have an empty ReportTo.
            // ReportTo stores MasterEmployees.Id values, so validate against the row's Id.
            await ValidateReportingHierarchy(_existingEntity.Id, entity.ReportTo);

            // ---------- Header Fields (personalInfo) ----------
            _existingEntity.EmpNo = _ValueComparison.IsUpdatedValue(_existingEntity.EmpNo, _existingEntity.EmpNo, entity.EmpNo, entity.EmpNo, "EmpNo", ref headerChangeLog, "", "HEADER");
            _existingEntity.ReportTo = _ValueComparison.IsUpdatedValue(_existingEntity.ReportTo, _existingEntity.ReportTo, entity.ReportTo, entity.ReportTo, "ReportTo", ref headerChangeLog, "", "HEADER");
            _existingEntity.TransactionDate = _ValueComparison.IsUpdatedValue(_existingEntity.TransactionDate, _existingEntity.TransactionDate, entity.TransactionDate, entity.TransactionDate, "TransactionDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.Duration = _ValueComparison.IsUpdatedValue(_existingEntity.Duration, _existingEntity.Duration, entity.Duration, entity.Duration, "Duration", ref headerChangeLog, "", "HEADER");
            _existingEntity.PostApplied = _ValueComparison.IsUpdatedValue(_existingEntity.PostApplied, _existingEntity.PostApplied, entity.PostApplied, entity.PostApplied, "PostApplied", ref headerChangeLog, "", "HEADER");
            _existingEntity.ApplyDate = _ValueComparison.IsUpdatedValue(_existingEntity.ApplyDate, _existingEntity.ApplyDate, entity.ApplyDate, entity.ApplyDate, "ApplyDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.JoinDate = _ValueComparison.IsUpdatedValue(_existingEntity.JoinDate, _existingEntity.JoinDate, entity.JoinDate, entity.JoinDate, "JoinDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.DesignationCode = _ValueComparison.IsUpdatedValue(_existingEntity.DesignationCode, _existingEntity.DesignationCode, entity.DesignationCode, entity.DesignationCode, "DesignationCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.DepartmentCode = _ValueComparison.IsUpdatedValue(_existingEntity.DepartmentCode, _existingEntity.DepartmentCode, entity.DepartmentCode, entity.DepartmentCode, "DepartmentCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.LocationId = _ValueComparison.IsUpdatedValue(_existingEntity.LocationId, _existingEntity.LocationId, entity.LocationId, entity.LocationId, "LocationId", ref headerChangeLog, "", "HEADER");
            _existingEntity.FullName = _ValueComparison.IsUpdatedValue(_existingEntity.FullName, _existingEntity.FullName, entity.FullName, entity.FullName, "FullName", ref headerChangeLog, "", "HEADER");
            _existingEntity.Cnic = _ValueComparison.IsUpdatedValue(_existingEntity.Cnic, _existingEntity.Cnic, entity.Cnic, entity.Cnic, "Cnic", ref headerChangeLog, "", "HEADER");
            _existingEntity.FatherName = _ValueComparison.IsUpdatedValue(_existingEntity.FatherName, _existingEntity.FatherName, entity.FatherName, entity.FatherName, "FatherName", ref headerChangeLog, "", "HEADER");
            _existingEntity.Occupation = _ValueComparison.IsUpdatedValue(_existingEntity.Occupation, _existingEntity.Occupation, entity.Occupation, entity.Occupation, "Occupation", ref headerChangeLog, "", "HEADER");
            _existingEntity.BankName = _ValueComparison.IsUpdatedValue(_existingEntity.BankName, _existingEntity.BankName, entity.BankName, entity.BankName, "BankName", ref headerChangeLog, "", "HEADER");
            _existingEntity.BankAccount = _ValueComparison.IsUpdatedValue(_existingEntity.BankAccount, _existingEntity.BankAccount, entity.BankAccount, entity.BankAccount, "BankAccount", ref headerChangeLog, "", "HEADER");
            _existingEntity.PermAddress = _ValueComparison.IsUpdatedValue(_existingEntity.PermAddress, _existingEntity.PermAddress, entity.PermAddress, entity.PermAddress, "PermAddress", ref headerChangeLog, "", "HEADER");
            _existingEntity.CurrAddress = _ValueComparison.IsUpdatedValue(_existingEntity.CurrAddress, _existingEntity.CurrAddress, entity.CurrAddress, entity.CurrAddress, "CurrAddress", ref headerChangeLog, "", "HEADER");
            _existingEntity.Mobile = _ValueComparison.IsUpdatedValue(_existingEntity.Mobile, _existingEntity.Mobile, entity.Mobile, entity.Mobile, "Mobile", ref headerChangeLog, "", "HEADER");
            _existingEntity.Emergency = _ValueComparison.IsUpdatedValue(_existingEntity.Emergency, _existingEntity.Emergency, entity.Emergency, entity.Emergency, "Emergency", ref headerChangeLog, "", "HEADER");
            _existingEntity.Email = _ValueComparison.IsUpdatedValue(_existingEntity.Email, _existingEntity.Email, entity.Email, entity.Email, "Email", ref headerChangeLog, "", "HEADER");
            _existingEntity.Dob = _ValueComparison.IsUpdatedValue(_existingEntity.Dob, _existingEntity.Dob, entity.Dob, entity.Dob, "Dob", ref headerChangeLog, "", "HEADER");
            _existingEntity.Religion = _ValueComparison.IsUpdatedValue(_existingEntity.Religion, _existingEntity.Religion, entity.Religion, entity.Religion, "Religion", ref headerChangeLog, "", "HEADER");
            _existingEntity.Nationality = _ValueComparison.IsUpdatedValue(_existingEntity.Nationality, _existingEntity.Nationality, entity.Nationality, entity.Nationality, "Nationality", ref headerChangeLog, "", "HEADER");
            _existingEntity.BloodGroup = _ValueComparison.IsUpdatedValue(_existingEntity.BloodGroup, _existingEntity.BloodGroup, entity.BloodGroup, entity.BloodGroup, "BloodGroup", ref headerChangeLog, "", "HEADER");
            _existingEntity.Dependents = _ValueComparison.IsUpdatedValue(_existingEntity.Dependents, _existingEntity.Dependents, entity.Dependents, entity.Dependents, "Dependents", ref headerChangeLog, "", "HEADER");
            _existingEntity.Kids = _ValueComparison.IsUpdatedValue(_existingEntity.Kids, _existingEntity.Kids, entity.Kids, entity.Kids, "Kids", ref headerChangeLog, "", "HEADER");
            _existingEntity.CnicExpiry = _ValueComparison.IsUpdatedValue(_existingEntity.CnicExpiry, _existingEntity.CnicExpiry, entity.CnicExpiry, entity.CnicExpiry, "CnicExpiry", ref headerChangeLog, "", "HEADER");
            _existingEntity.CovidVax = _ValueComparison.IsUpdatedValue(_existingEntity.CovidVax, _existingEntity.CovidVax, entity.CovidVax, entity.CovidVax, "CovidVax", ref headerChangeLog, "", "HEADER");
            _existingEntity.Gender = _ValueComparison.IsUpdatedValue(_existingEntity.Gender, _existingEntity.Gender, entity.Gender, entity.Gender, "Gender", ref headerChangeLog, "", "HEADER");
            _existingEntity.MaritalStatus = _ValueComparison.IsUpdatedValue(_existingEntity.MaritalStatus, _existingEntity.MaritalStatus, entity.MaritalStatus, entity.MaritalStatus, "MaritalStatus", ref headerChangeLog, "", "HEADER");
            _existingEntity.Accommodation = _ValueComparison.IsUpdatedValue(_existingEntity.Accommodation, _existingEntity.Accommodation, entity.Accommodation, entity.Accommodation, "Accommodation", ref headerChangeLog, "", "HEADER");
            _existingEntity.IncomePersons = _ValueComparison.IsUpdatedValue(_existingEntity.IncomePersons, _existingEntity.IncomePersons, entity.IncomePersons, entity.IncomePersons, "IncomePersons", ref headerChangeLog, "", "HEADER");
            _existingEntity.Attachment = _ValueComparison.IsUpdatedValue(_existingEntity.Attachment, _existingEntity.Attachment, entity.Attachment, entity.Attachment, "Attachment", ref headerChangeLog, "", "HEADER");
            _existingEntity.Documents = _ValueComparison.IsUpdatedValue(_existingEntity.Documents, _existingEntity.Documents, entity.Documents, entity.Documents, "Documents", ref headerChangeLog, "", "HEADER");

            // ApplicationStatus -> tracked in its own separate change log stream (StatusChangeLogs)
            var _oldApplicationStatus = _existingEntity.ApplicationStatus;

            _ValueComparison.IsUpdatedValue(_oldApplicationStatus, _oldApplicationStatus, entity.ApplicationStatus, entity.ApplicationStatus, "ApplicationStatus", ref statusChangeLog, "", "STATUS");
            _existingEntity.ApplicationStatus = _ValueComparison.IsUpdatedValue(_oldApplicationStatus, _oldApplicationStatus, entity.ApplicationStatus, entity.ApplicationStatus, "ApplicationStatus", ref headerChangeLog, "", "HEADER");

            // SeparationDate travels with the status change — log it in the same STATUS stream
            // (so a resignation/termination shows both the status and the date) plus the header log.
            var _oldSeparationDate = _existingEntity.SeparationDate;
            _ValueComparison.IsUpdatedValue(_oldSeparationDate, _oldSeparationDate, entity.SeparationDate, entity.SeparationDate, "SeparationDate", ref statusChangeLog, "", "STATUS");
            _existingEntity.SeparationDate = _ValueComparison.IsUpdatedValue(_oldSeparationDate, _oldSeparationDate, entity.SeparationDate, entity.SeparationDate, "SeparationDate", ref headerChangeLog, "", "HEADER");

            // Medical account head — master-level (Head Office pays), tracked in the header log.
            _existingEntity.MedicalCode = _ValueComparison.IsUpdatedValue(_existingEntity.MedicalCode, _existingEntity.MedicalCode, entity.MedicalCode, entity.MedicalCode, "MedicalCode", ref headerChangeLog, "", "HEADER");

            // Per-employee overtime eligibility — tracked in the header log.
            _existingEntity.OvertimeAllowed = _ValueComparison.IsUpdatedValue(_existingEntity.OvertimeAllowed, _existingEntity.OvertimeAllowed, entity.OvertimeAllowed, entity.OvertimeAllowed, "OvertimeAllowed", ref headerChangeLog, "", "HEADER");

            // ---------- Single VM Sections (deep field-level change logs) ----------
            _existingEntity.Conveyance = _ValueComparison.IsUpdatedValue(_existingEntity.Conveyance, _existingEntity.Conveyance, entity.Conveyance, entity.Conveyance, "Conveyance", ref headerChangeLog, "Conveyance", "CONVEYANCE");
            _existingEntity.LastEmployment = _ValueComparison.IsUpdatedValue(_existingEntity.LastEmployment, _existingEntity.LastEmployment, entity.LastEmployment, entity.LastEmployment, "LastEmployment", ref headerChangeLog, "LastEmployment", "LASTEMPLOYMENT");
            _existingEntity.Skills = _ValueComparison.IsUpdatedValue(_existingEntity.Skills, _existingEntity.Skills, entity.Skills, entity.Skills, "Skills", ref headerChangeLog, "Skills", "SKILLS");
            _existingEntity.Family = _ValueComparison.IsUpdatedValue(_existingEntity.Family, _existingEntity.Family, entity.Family, entity.Family, "Family", ref headerChangeLog, "Family", "FAMILY");
            _existingEntity.FinalInfo = _ValueComparison.IsUpdatedValue(_existingEntity.FinalInfo, _existingEntity.FinalInfo, entity.FinalInfo, entity.FinalInfo, "FinalInfo", ref headerChangeLog, "FinalInfo", "FINAL");
            _existingEntity.Declaration = _ValueComparison.IsUpdatedValue(_existingEntity.Declaration, _existingEntity.Declaration, entity.Declaration, entity.Declaration, "Declaration", ref headerChangeLog, "Declaration", "DECLARATION");
            _existingEntity.OfficeUse = _ValueComparison.IsUpdatedValue(_existingEntity.OfficeUse, _existingEntity.OfficeUse, entity.OfficeUse, entity.OfficeUse, "OfficeUse", ref headerChangeLog, "OfficeUse", "OFFICEUSE");

            // ---------- List VM Sections (per-item, per-field change logs) ----------
            // The helper walks each list item and logs entries like "EducationList[0].Degree".
            // Default any incoming null list to an empty list so the diff is graceful.
            _existingEntity.Education = _ValueComparison.IsUpdatedValue(_existingEntity.Education, _existingEntity.Education, entity.Education ?? new List<EmployeeEducationVM>(), entity.Education ?? new List<EmployeeEducationVM>(), "Education", ref headerChangeLog, "Education", "EDUCATION");
            _existingEntity.PrevEmployment = _ValueComparison.IsUpdatedValue(_existingEntity.PrevEmployment, _existingEntity.PrevEmployment, entity.PrevEmployment ?? new List<EmployeePrevEmploymentVM>(), entity.PrevEmployment ?? new List<EmployeePrevEmploymentVM>(), "PrevEmployment", ref headerChangeLog, "PrevEmployment", "PREVEMPLOYMENT");
            _existingEntity.Children = _ValueComparison.IsUpdatedValue(_existingEntity.Children, _existingEntity.Children, entity.Children ?? new List<EmployeeChildVM>(), entity.Children ?? new List<EmployeeChildVM>(), "Children", ref headerChangeLog, "Children", "CHILDREN");
            _existingEntity.Siblings = _ValueComparison.IsUpdatedValue(_existingEntity.Siblings, _existingEntity.Siblings, entity.Siblings ?? new List<EmployeeSiblingVM>(), entity.Siblings ?? new List<EmployeeSiblingVM>(), "Siblings", ref headerChangeLog, "Siblings", "SIBLINGS");
            _existingEntity.References = _ValueComparison.IsUpdatedValue(_existingEntity.References, _existingEntity.References, entity.References ?? new List<EmployeeReferenceVM>(), entity.References ?? new List<EmployeeReferenceVM>(), "References", ref headerChangeLog, "References", "REFERENCES");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");

            _existingEntity.ModificationDate = DateTime.UtcNow;
            _existingEntity.ModifiedBy = entity.ModifiedBy;

            // Append headerChangeLog to ChangeLogs
            if (headerChangeLog.Details.Count > 0)
            {
                if (_existingEntity.ChangeLogs == null)
                    _existingEntity.ChangeLogs = new List<ChangeLog>();

                headerChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                headerChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.ChangeLogs.Add(headerChangeLog);
            }

            // Append statusChangeLog to StatusChangeLogs
            if (statusChangeLog.Details.Count > 0)
            {
                if (_existingEntity.StatusChangeLogs == null)
                    _existingEntity.StatusChangeLogs = new List<ChangeLog>();

                statusChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                statusChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.StatusChangeLogs.Add(statusChangeLog);
            }

            // Navigation properties are read-only here - never write them.
            _existingEntity.Designation = null;
            _existingEntity.Department = null;

            // Single Update call - EF Core writes all columns (incl. JSON sections/lists)
            dbContext.MasterEmployees.Update(_existingEntity);
            var _result = await dbContext.SaveChangesAsync();

            return await dbContext.MasterEmployees
                                   .Include(x => x.Designation)
                                   .Include(x => x.Department)
                                   .Include(x => x.Location)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.EmpNo == entity.EmpNo);
        }

        /// <summary>
        /// Returns every MasterEmployee as a flat hierarchy node (org chart source).
        /// Id = EmpNo, ParentId = ReportTo (null for the top of the tree), Name = FullName,
        /// Desgnation = Designation.Description, Department = Department.Description, ImageUrl = Attachment.
        /// The client builds the tree from Id / ParentId.
        /// </summary>
        public async Task<List<EmployeeHierarchyVM>> GetEmployeeHierarchy()
        {
            // Only current staff belong on the org chart: active rows, minus employees
            // whose ApplicationStatus marks them separated (resigned/terminated/retired).
            var _all = await dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.Status == (int)Common.Status.Active)
                .Select(x => new
                {
                    x.Id,
                    x.EmpNo,
                    x.ReportTo,
                    x.ApplicationStatus,
                    x.FullName,
                    Desgnation = x.Designation != null ? x.Designation.Description : null,
                    Department = x.Department != null ? x.Department.Description : null,
                    ImageUrl = x.Attachment
                })
                .ToListAsync();

            var _byId = _all.ToDictionary(x => x.Id);
            var _excluded = _all
                .Where(x => x.ApplicationStatus != null && EmployeeStatus.Separated.Contains(x.ApplicationStatus))
                .Select(x => x.Id)
                .ToHashSet();

            // A separated manager's reports must not dangle: walk their ParentId up to
            // the nearest still-employed ancestor. (The offboarding hook will re-point
            // ReportTo permanently; this keeps the chart intact until then.)
            int? ResolveParent(int? parentId)
            {
                var guard = 0;
                while (parentId.HasValue && _excluded.Contains(parentId.Value) && guard++ < 50)
                    parentId = _byId.TryGetValue(parentId.Value, out var p) ? p.ReportTo : null;
                return parentId;
            }

            return _all
                .Where(x => !_excluded.Contains(x.Id))
                .Select(x => new EmployeeHierarchyVM
                {
                    // Tree keys are MasterEmployees.Id values — ReportTo is an Id-based
                    // self-FK, so Id/ParentId must come from the same keyspace. EmpNo is
                    // carried separately for display only.
                    Id = x.Id,
                    EmpNo = x.EmpNo,
                    ParentId = ResolveParent(x.ReportTo),
                    Name = x.FullName,
                    Desgnation = x.Desgnation,
                    Department = x.Department,
                    ImageUrl = x.ImageUrl
                })
                .ToList();
        }

        public async Task<MasterEmployee?> GetDetails(GetDetailsParameters queryParameters)
        {
            int empNo;
            int maxEmpNo;

            MasterEmployee? employee = null;

            // Employees: Active status first, then ordered by Branch Name
            IQueryable<MasterEmployee> query = _dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.EmpNo != null)
                .Include(x => x.Employees
                    .OrderBy(e => e.Status == (int)Status.Active ? 0 : 1)
                    .ThenBy(e => e.Branch!.Name))
                .Include(x => x.MasterEmployees)
                .Include(x => x.Designation)
                .Include(x => x.Department)
                .Include(x => x.Location);

            // =============================================
            // Get Max Employee Number
            // =============================================

            maxEmpNo = await query
                .Select(x => x.EmpNo!)
                .MaxAsync();

            // =============================================
            // If No Transaction Number
            // =============================================

            if (string.IsNullOrWhiteSpace(queryParameters.TransactionNumber))
            {
                return await query.FirstOrDefaultAsync(x => x.EmpNo == maxEmpNo);
            }

            if (!int.TryParse(queryParameters.TransactionNumber, out empNo))
            {
                throw new Exception("Invalid Employee Number.");
            }

            // =============================================
            // Lower Bound Check
            // =============================================

            if (empNo == int.Parse(Constants.DEFAULT_EMP_NUMBER) &&
                queryParameters.UpOrDown < 0)
            {
                return new MasterEmployee
                {
                    EmpNo = empNo
                };
            }

            // =============================================
            // Upper Bound Check
            // =============================================

            if (empNo == maxEmpNo &&
                queryParameters.UpOrDown > 0)
            {
                return new MasterEmployee
                {
                    EmpNo = empNo
                };
            }

            // =============================================
            // Greater Than Max
            // =============================================

            if (empNo > maxEmpNo)
            {
                return await query.FirstOrDefaultAsync(x => x.EmpNo == maxEmpNo);
            }

            // =============================================
            // Less Than Default
            // =============================================

            if (empNo < int.Parse(Constants.DEFAULT_EMP_NUMBER))
            {
                return await query.FirstOrDefaultAsync(x =>
                    x.EmpNo == int.Parse(Constants.DEFAULT_EMP_NUMBER));
            }

            // =============================================
            // NEXT RECORD
            // =============================================

            if (queryParameters.UpOrDown > 0)
            {
                empNo = await query
                    .Where(x => x.EmpNo > empNo)
                    .MinAsync(x => x.EmpNo!);
            }

            // =============================================
            // PREVIOUS RECORD
            // =============================================

            else if (queryParameters.UpOrDown < 0)
            {
                empNo = await query
                    .Where(x => x.EmpNo < empNo)
                    .MaxAsync(x => x.EmpNo!);
            }

            // =============================================
            // Final Fetch
            // =============================================

            employee = await query.FirstOrDefaultAsync(x => x.EmpNo == empNo);

            return employee;
        }
        public async Task<(IEnumerable<MasterEmployeeBasicVM> List, int TotalCount)> GetAllMasterEmployees(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null)
        {
            var query = BuildListQuery(queryParameters, filter);

            var totalCount = await query.CountAsync();

            // Same rule as HRPolicyRepo.GetPolicyForEmployee: an inactive or missing assignment
            // falls back to the default policy.
            var _defaultPolicyName = await dbContext.HRPolicies.AsNoTracking()
                .Where(p => p.IsDefault).Select(p => p.Name).FirstOrDefaultAsync();

            var list = await query
                .AsNoTracking()
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .Select(x => new MasterEmployeeBasicVM
                {
                    PolicyName = x.Policy != null && x.Policy.IsActive ? x.Policy.Name : _defaultPolicyName,
                    IsDefaultPolicy = x.Policy == null || !x.Policy.IsActive || x.Policy.IsDefault,
                    Id = x.Id,
                    EmpNo = x.EmpNo,
                    FullName = x.FullName,
                    FatherName = x.FatherName,
                    Cnic = x.Cnic,
                    Mobile = x.Mobile,
                    Email = x.Email,
                    PostApplied = x.PostApplied,
                    ApplicationStatus = x.ApplicationStatus,
                    DepartmentName = x.Department.Description,
                    DesignationName = x.Designation.Description,
                    LocationName = x.Location != null ? x.Location.Name : null,
                    BloodGroup = x.BloodGroup,
                    Status = x.Status
                })
                .ToListAsync();

            return (list, totalCount);
        }

        /// <summary>
        /// Excel of Master Employee Maintenance: every employee matching the list's current status
        /// chip, search and filters (no paging), with the basic fields and salary.
        /// </summary>
        public async Task<List<MasterEmployeeExportVM>> GetMasterEmployeesForExport(QueryParameters queryParameters, MasterEmployeeFilterVM? filter)
        {
            var query = BuildListQuery(queryParameters, filter);

            var _defaultPolicyName = await dbContext.HRPolicies.AsNoTracking()
                .Where(p => p.IsDefault).Select(p => p.Name).FirstOrDefaultAsync();

            var _rows = await query
                .AsNoTracking()
                .Select(x => new
                {
                    x.EmpNo, x.FullName, x.FatherName, x.ApplicationStatus, x.Cnic, x.CnicExpiry, x.Dob,
                    x.Gender, x.MaritalStatus, x.Religion, x.BloodGroup, x.Mobile, x.Emergency, x.Email,
                    x.JoinDate, x.BankName, x.BankAccount, x.CurrAddress, x.PermAddress, x.OvertimeAllowed,
                    DepartmentName = x.Department != null ? x.Department.Description : null,
                    DesignationName = x.Designation != null ? x.Designation.Description : null,
                    LocationName = x.Location != null ? x.Location.Name : null,
                    PolicyName = x.Policy != null && x.Policy.IsActive ? x.Policy.Name : _defaultPolicyName,
                    Branches = x.Employees
                        .Where(e => e.Status == (int)Common.Status.Active)
                        .OrderBy(e => e.BranchCode)
                        .Select(e => new { e.BranchCode, e.Code, e.Salary, e.IncentiveAmount })
                        .ToList()
                })
                .ToListAsync();

            return _rows.Select(x =>
            {
                var _basic = x.Branches.Sum(b => b.Salary ?? 0);
                var _incentive = x.Branches.Sum(b => b.IncentiveAmount ?? 0);
                return new MasterEmployeeExportVM
                {
                    EmpNo = x.EmpNo,
                    FullName = x.FullName,
                    FatherName = x.FatherName,
                    DepartmentName = x.DepartmentName,
                    DesignationName = x.DesignationName,
                    LocationName = x.LocationName,
                    ApplicationStatus = x.ApplicationStatus,
                    Cnic = x.Cnic,
                    CnicExpiry = x.CnicExpiry,
                    Dob = x.Dob,
                    Gender = x.Gender,
                    MaritalStatus = x.MaritalStatus,
                    Religion = x.Religion,
                    BloodGroup = x.BloodGroup,
                    Mobile = x.Mobile,
                    Emergency = x.Emergency,
                    Email = x.Email,
                    JoinDate = x.JoinDate,
                    BankName = x.BankName,
                    BankAccount = x.BankAccount,
                    SalaryCodes = string.Join(", ", x.Branches.Select(b => b.BranchCode + "-" + b.Code)),
                    BasicSalary = _basic,
                    Incentive = _incentive,
                    TotalSalary = _basic + _incentive,
                    CurrAddress = x.CurrAddress,
                    PermAddress = x.PermAddress,
                    PolicyName = x.PolicyName,
                    OvertimeAllowed = x.OvertimeAllowed,
                };
            }).ToList();
        }

        /// <summary>
        /// The list's filtered + sorted query, shared by the page and the Excel: status chip
        /// (ReportType), sort, the search box, then the filter popup.
        /// </summary>
        private IQueryable<MasterEmployee> BuildListQuery(QueryParameters queryParameters, MasterEmployeeFilterVM? filter)
        {
            IQueryable<MasterEmployee> query = dbContext.MasterEmployees
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA,
                    x => queryParameters.ReportType.Contains(x.ApplicationStatus.Trim().ToUpper()));

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                query = query.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            if (queryParameters.OrderBy != "null")
            {
                queryParameters.OrderBy = queryParameters.OrderBy switch
                {
                    "empNo" => "EmpNo",
                    "fullName" => "FullName",
                    "fatherName" => "FatherName",
                    "cnic" => "Cnic",
                    "mobile" => "Mobile",
                    "email" => "Email",
                    "applicationStatus" => "ApplicationStatus",
                    "departmentName" => "Department.Description",
                    "designationName" => "Designation.Description",
                    "locationName" => "Location.Name",
                    "policyName" => "Policy.Name",
                    "bloodGroup" => "BloodGroup",
                    "postApplied" => "PostApplied",
                    _ => queryParameters.OrderBy
                };
                query = query.OrderBy(queryParameters.FindSortOrder());
            }
            else
            {
                // No column chosen → default newest-first.
                query = query.OrderByDescending(x => x.EmpNo);
            }

            // Dynamic search: pick a column (or ALL) and a mode (CONTAINS / EQUALS). Empty / "null"
            // search = no filter. Case-insensitive throughout; nullable columns are guarded so a
            // missing value simply doesn't match rather than throwing.
            if (!string.IsNullOrWhiteSpace(queryParameters.Search)
                && queryParameters.Search.Trim().ToUpper() != "NULL")
            {
                var _s = queryParameters.Search.Trim().ToUpper();
                var _col = (queryParameters.SearchColumn ?? "ALL").Trim().ToUpper();
                var _equals = (queryParameters.SearchMode ?? "CONTAINS").Trim().ToUpper() == "EQUALS";

                switch (_col)
                {
                    case "EMPNO":
                        query = _equals
                            ? query.Where(x => x.EmpNo.ToString() == _s)
                            : query.Where(x => x.EmpNo.ToString().Contains(_s));
                        break;
                    case "NAME":
                        query = _equals
                            ? query.Where(x => x.FullName != null && x.FullName.ToUpper() == _s)
                            : query.Where(x => x.FullName != null && x.FullName.ToUpper().Contains(_s));
                        break;
                    case "CNIC":
                        query = _equals
                            ? query.Where(x => x.Cnic != null && x.Cnic.ToUpper() == _s)
                            : query.Where(x => x.Cnic != null && x.Cnic.ToUpper().Contains(_s));
                        break;
                    case "MOBILE":
                        query = _equals
                            ? query.Where(x => x.Mobile != null && x.Mobile.ToUpper() == _s)
                            : query.Where(x => x.Mobile != null && x.Mobile.ToUpper().Contains(_s));
                        break;
                    case "DESIGNATION":
                        query = _equals
                            ? query.Where(x => x.Designation != null && x.Designation.Description != null && x.Designation.Description.ToUpper() == _s)
                            : query.Where(x => x.Designation != null && x.Designation.Description != null && x.Designation.Description.ToUpper().Contains(_s));
                        break;
                    case "DEPARTMENT":
                        query = _equals
                            ? query.Where(x => x.Department != null && x.Department.Description != null && x.Department.Description.ToUpper() == _s)
                            : query.Where(x => x.Department != null && x.Department.Description != null && x.Department.Description.ToUpper().Contains(_s));
                        break;
                    case "FATHERNAME":
                        query = _equals
                            ? query.Where(x => x.FatherName != null && x.FatherName.ToUpper() == _s)
                            : query.Where(x => x.FatherName != null && x.FatherName.ToUpper().Contains(_s));
                        break;
                    case "POSTAPPLIED":
                        query = _equals
                            ? query.Where(x => x.PostApplied != null && x.PostApplied.ToUpper() == _s)
                            : query.Where(x => x.PostApplied != null && x.PostApplied.ToUpper().Contains(_s));
                        break;
                    case "LOCATION":
                        query = _equals
                            ? query.Where(x => x.Location != null && x.Location.Name != null && x.Location.Name.ToUpper() == _s)
                            : query.Where(x => x.Location != null && x.Location.Name != null && x.Location.Name.ToUpper().Contains(_s));
                        break;
                    default: // ALL
                        query = _equals
                            ? query.Where(x =>
                                (x.FullName != null && x.FullName.ToUpper() == _s) ||
                                x.EmpNo.ToString() == _s ||
                                (x.Cnic != null && x.Cnic.ToUpper() == _s) ||
                                (x.Mobile != null && x.Mobile.ToUpper() == _s) ||
                                (x.FatherName != null && x.FatherName.ToUpper() == _s) ||
                                (x.PostApplied != null && x.PostApplied.ToUpper() == _s) ||
                                (x.Location != null && x.Location.Name != null && x.Location.Name.ToUpper() == _s) ||
                                (x.Department != null && x.Department.Description != null && x.Department.Description.ToUpper() == _s) ||
                                (x.Designation != null && x.Designation.Description != null && x.Designation.Description.ToUpper() == _s))
                            : query.Where(x =>
                                (x.FullName != null && x.FullName.ToUpper().Contains(_s)) ||
                                x.EmpNo.ToString().Contains(_s) ||
                                (x.Cnic != null && x.Cnic.ToUpper().Contains(_s)) ||
                                (x.Mobile != null && x.Mobile.ToUpper().Contains(_s)) ||
                                (x.FatherName != null && x.FatherName.ToUpper().Contains(_s)) ||
                                (x.PostApplied != null && x.PostApplied.ToUpper().Contains(_s)) ||
                                (x.Location != null && x.Location.Name != null && x.Location.Name.ToUpper().Contains(_s)) ||
                                (x.Department != null && x.Department.Description != null && x.Department.Description.ToUpper().Contains(_s)) ||
                                (x.Designation != null && x.Designation.Description != null && x.Designation.Description.ToUpper().Contains(_s)));
                        break;
                }
            }

            return ApplyAdvancedFilter(query, filter);
        }

        // Religion is saved as a code (I / C / H / S / O) by the form, but imported staff carry
        // words (MUSLIM, CHRISTIAN): a code filter matches both spellings.
        private static readonly Dictionary<string, string[]> _religionAliases = new()
        {
            ["I"] = new[] { "I", "MUSLIM", "ISLAM" },
            ["C"] = new[] { "C", "CHRISTIAN", "CHRISTIANITY" },
            ["H"] = new[] { "H", "HINDU", "HINDUISM" },
            ["S"] = new[] { "S", "SIKH", "SIKHISM" },
            ["O"] = new[] { "O", "OTHER" },
        };

        /// <summary>The filter popup of Master Employee Maintenance. Empty fields are skipped.</summary>
        private IQueryable<MasterEmployee> ApplyAdvancedFilter(IQueryable<MasterEmployee> query, MasterEmployeeFilterVM? filter)
        {
            if (filter == null)
                return query;

            if (filter.FilterEmpNo.HasValue)
            {
                var _empNo = filter.FilterEmpNo.Value;
                query = query.Where(x => x.EmpNo == _empNo);
            }

            if (!string.IsNullOrWhiteSpace(filter.FilterDepartmentCode))
            {
                var _dept = filter.FilterDepartmentCode.Trim();
                query = query.Where(x => x.DepartmentCode == _dept);
            }

            if (!string.IsNullOrWhiteSpace(filter.FilterDesignationCode))
            {
                var _desig = filter.FilterDesignationCode.Trim();
                query = query.Where(x => x.DesignationCode == _desig);
            }

            if (!string.IsNullOrWhiteSpace(filter.FilterLocationCode))
            {
                var _desig = filter.FilterLocationCode.Trim();
                query = query.Where(x => x.Location.Code == _desig);
            }

            // Whole days, same UTC-offset convention as the list's other date filters.
            if (filter.FilterJoinFrom.HasValue)
            {
                var _from = filter.FilterJoinFrom.Value.Date.AddHours(-_DateTime.GetUTCOffset());
                query = query.Where(x => x.JoinDate >= _from);
            }

            if (filter.FilterJoinTo.HasValue)
            {
                var _to = filter.FilterJoinTo.Value.Date.AddDays(1).AddHours(-_DateTime.GetUTCOffset());
                query = query.Where(x => x.JoinDate < _to);
            }

            if (!string.IsNullOrWhiteSpace(filter.FilterBloodGroup))
            {
                var _bg = filter.FilterBloodGroup.Trim().ToUpper();
                query = query.Where(x => x.BloodGroup != null && x.BloodGroup.Trim().ToUpper() == _bg);
            }

            if (!string.IsNullOrWhiteSpace(filter.FilterReligion))
            {
                var _code = filter.FilterReligion.Trim().ToUpper();
                var _names = _religionAliases.TryGetValue(_code, out var _aliases) ? _aliases : new[] { _code };
                query = query.Where(x => x.Religion != null && _names.Contains(x.Religion.Trim().ToUpper()));
            }

            // Policy in force, same rule as the list's Policy column: the assigned policy while it
            // is active; no assignment (or an inactive one) means the default policy applies.
            if (filter.FilterPolicyId.HasValue)
            {
                var _pid = filter.FilterPolicyId.Value;
                query = query.Where(x =>
                    (x.PolicyId == _pid && x.Policy != null && x.Policy.IsActive) ||
                    ((x.PolicyId == null || (x.Policy != null && !x.Policy.IsActive))
                        && dbContext.HRPolicies.Any(p => p.Id == _pid && p.IsDefault)));
            }

            if (filter.FilterOvertimeAllowed.HasValue)
            {
                var _ot = filter.FilterOvertimeAllowed.Value;
                query = query.Where(x => x.OvertimeAllowed == _ot);
            }

            // Salary = basic + incentive over the ACTIVE branch rows (one person can be paid from
            // several branches), same total the Excel shows.
            if (filter.FilterSalaryFrom.HasValue)
            {
                var _min = filter.FilterSalaryFrom.Value;
                query = query.Where(x => x.Employees
                    .Where(e => e.Status == (int)Common.Status.Active)
                    .Sum(e => (e.Salary ?? 0) + (e.IncentiveAmount ?? 0)) >= _min);
            }

            if (filter.FilterSalaryTo.HasValue)
            {
                var _max = filter.FilterSalaryTo.Value;
                query = query.Where(x => x.Employees
                    .Where(e => e.Status == (int)Common.Status.Active)
                    .Sum(e => (e.Salary ?? 0) + (e.IncentiveAmount ?? 0)) <= _max);
            }

            return query;
        }

        public async Task<bool> IsEmpNoExists(int? empNo)
        {
            if (!empNo.HasValue || empNo <= 0)
                throw new ArgumentException("Employee Number can't be null or empty.");

            return await dbContext.MasterEmployees
                .AnyAsync(x => x.EmpNo == empNo.Value);
        }
        public async Task<int?> GetNextCode()
        {
            var maxEmpNo = await _dbContext.MasterEmployees
                                           .IgnoreQueryFilters()
                                           .MaxAsync(x => (int?)x.EmpNo);

            var nextCode = (maxEmpNo ?? 0) + 1;

            //// Check maximum allowed length
            //if (nextCode.ToString().Length > 0)
            //    return null;

            return nextCode;
        }
        public async Task<Dictionary<string, int>> GetEmpFormStatusCounts(QueryParameters queryParameters, MasterEmployeeFilterVM? filter = null)
        {
            // The filter popup narrows the chip counts too, so each chip matches what it will list.
            IQueryable<MasterEmployee> query = ApplyAdvancedFilter(_dbContext.MasterEmployees.AsNoTracking(), filter);

            // =========================
            // Date Filtering
            // =========================

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                query = query.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }
            // =========================
            // Group + Count
            // =========================

            var counts = await query
                .GroupBy(x => x.ApplicationStatus)
                .Select(x => new
                {
                    Status = x.Key,
                    Count = x.Count()
                })
                .ToListAsync();

            // =========================
            // Final Fixed Key/Value Result (keys hardcoded, all statuses default to 0)
            // =========================

            Dictionary<string, int> result = new Dictionary<string, int>
            {
                { "Permanent",   0 },
                { "Contract", 0 },
                { "Probation", 0 },
                { "Temporary",  0 },
                { "Intern", 0 },
                { "PartTime",    0 },
                { "Freelancer",  0 },
                { "DailyWage",  0 },
                { "Trainee",  0 },
                { "Remote",  0 },
                { "Outsourced",  0 },
                { "Resigned",  0 },
                { "Terminated",  0 },
                { "Retired",  0 },
                { "Suspended",  0 },
                { "OnLeave",  0 },
            };

            foreach (var item in counts)
            {
                if (item.Status == EmployeeStatus.Permanent)
                    result["Permanent"] = item.Count;
                else if (item.Status == EmployeeStatus.Contract)
                    result["Contract"] = item.Count;
                else if (item.Status == EmployeeStatus.Probation)
                    result["Probation"] = item.Count;
                else if (item.Status == EmployeeStatus.Temporary)
                    result["Temporary"] = item.Count;
                else if (item.Status == EmployeeStatus.Intern)
                    result["Intern"] = item.Count;
                else if (item.Status == EmployeeStatus.PartTime)
                    result["PartTime"] = item.Count;
                else if (item.Status == EmployeeStatus.Freelancer)
                    result["Freelancer"] = item.Count;
                else if (item.Status == EmployeeStatus.DailyWage)
                    result["DailyWage"] = item.Count;
                else if (item.Status == EmployeeStatus.Trainee)
                    result["Trainee"] = item.Count;
                else if (item.Status == EmployeeStatus.Remote)
                    result["Remote"] = item.Count;
                else if (item.Status == EmployeeStatus.Outsourced)
                    result["Outsourced"] = item.Count;
                else if (item.Status == EmployeeStatus.Resigned)
                    result["Resigned"] = item.Count;
                else if (item.Status == EmployeeStatus.Terminated)
                    result["Terminated"] = item.Count;
                else if (item.Status == EmployeeStatus.Retired)
                    result["Retired"] = item.Count;
                else if (item.Status == EmployeeStatus.Suspended)
                    result["Suspended"] = item.Count;
                else if (item.Status == EmployeeStatus.OnLeave)
                    result["OnLeave"] = item.Count;
            }

            return result;
        }

        // NOTE: works on MasterEmployees.Id values throughout — ReportTo is an Id-based
        // self-FK, NOT the human EmpNo number. A new (not yet saved) row passes Id 0.
        private async Task ValidateReportingHierarchy(int id, int? reportTo)
        {
            // 'Report To' is optional — an employee with no manager is allowed (the org head, or
            // anyone HR hasn't placed in the hierarchy yet). No single-root restriction, so an
            // empty value never errors. The self-report / cycle checks below only run when one is set.
            if (!reportTo.HasValue)
                return;

            // 1. Self reporting
            if (reportTo.Value == id)
                throw new Exception($"An employee cannot report to themselves.");

            // 2. Cycle detection - walk UP the chain from the assigned manager. If the walk
            //    reaches this employee, assigning the manager would close a loop of any depth
            //    (A -> B, A -> B -> C -> A, ...). The whole Id -> ReportTo map is loaded in
            //    one query (small table) so the walk itself costs no further round-trips.
            var _reportingMap = await dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.ReportTo != null)
                .Select(x => new { x.Id, x.ReportTo })
                .ToDictionaryAsync(x => x.Id, x => x.ReportTo);

            var _path = new List<int> { id, reportTo.Value };
            var _visited = new HashSet<int> { reportTo.Value };
            var _current = reportTo.Value;

            while (_reportingMap.TryGetValue(_current, out var _next) && _next.HasValue)
            {
                if (_next.Value == id)
                    throw new Exception($"Circular reporting is not allowed: {string.Join(" -> ", _path)} -> {id}.");

                // Existing bad data already contains a loop above the manager; stop walking so
                // we don't spin forever. The chain never reaches this employee, so the assignment is safe.
                if (!_visited.Add(_next.Value))
                    break;

                _path.Add(_next.Value);
                _current = _next.Value;
            }
        }

        public async Task<List<LocationAssignmentVM>> GetLocationAssignments()
        {
            var _rows = await dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus))
                .OrderBy(x => x.EmpNo)
                .Select(x => new
                {
                    x.Id,
                    x.EmpNo,
                    x.FullName,
                    DepartmentName = x.Department != null ? x.Department.Description : null,
                    DesignationName = x.Designation != null ? x.Designation.Description : null,
                    x.LocationId,
                    LocationName = x.Location != null ? x.Location.Name : null,
                    // Active branch postings only - what a "filter by branch" should mean.
                    Branches = x.Employees!
                        .Where(e => e.Status == (int)Common.Status.Active && e.BranchCode != null)
                        .Select(e => new { e.BranchCode, Name = e.Branch != null ? e.Branch.Name : e.BranchCode })
                        .ToList(),
                })
                .ToListAsync();

            return _rows.Select(x => new LocationAssignmentVM
            {
                MasterEmployeeId = x.Id,
                EmpNo = x.EmpNo,
                FullName = x.FullName,
                DepartmentName = x.DepartmentName,
                DesignationName = x.DesignationName,
                LocationId = x.LocationId,
                LocationName = x.LocationName,
                BranchCodes = x.Branches.Select(b => b.BranchCode!).Distinct().ToList(),
                BranchNames = x.Branches.Select(b => b.Name!).Distinct().ToList(),
            }).ToList();
        }

        /// <summary>LocationId -> number of still-employed employees tagged to it.</summary>
        public async Task<Dictionary<int, int>> GetLocationEmployeeCounts()
        {
            return await dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.LocationId != null
                         && (x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus)))
                .GroupBy(x => x.LocationId!.Value)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);
        }

        /// <summary>
        /// Departments that have still-employed staff at one location, with the head count —
        /// the choices in User → HR → Location Access → Departments (STM-1390).
        /// </summary>
        public async Task<List<LocationDepartmentVM>> GetLocationDepartments(int locationId)
        {
            return await dbContext.MasterEmployees
                .AsNoTracking()
                .Where(x => x.LocationId == locationId
                         && x.DepartmentCode != null && x.DepartmentCode != ""
                         && (x.ApplicationStatus == null || !EmployeeStatus.Separated.Contains(x.ApplicationStatus)))
                .GroupBy(x => new { x.DepartmentCode, Name = x.Department != null ? x.Department.Description : null })
                .Select(g => new LocationDepartmentVM { Code = g.Key.DepartmentCode, Name = g.Key.Name, EmployeeCount = g.Count() })
                .OrderBy(x => x.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Bulk location tag. Only employees whose location actually changes are touched, and
        /// each gets a change-log entry (old -> new location name) like a form edit would.
        /// locationId null removes the tag. Returns the number of employees changed.
        /// </summary>
        public async Task<int> AssignLocation(int? locationId, List<int> masterEmployeeIds, string? userName)
        {
            if (masterEmployeeIds == null || masterEmployeeIds.Count == 0)
                throw new Exception("No employees selected!");

            string? _newName = null;
            if (locationId != null)
            {
                var _location = await dbContext.BasicMaintenances
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == locationId && x.Type == Common.BasicMaintenanceType.Location)
                    ?? throw new Exception("Location not found!");

                if (_location.Status != (int)Common.Status.Active)
                    throw new Exception("Location '" + _location.Name + "' is inactive and cannot be assigned!");

                _newName = _location.Name;
            }

            var _employees = await dbContext.MasterEmployees
                .Include(x => x.Location)
                .Where(x => masterEmployeeIds.Contains(x.Id) && x.LocationId != locationId)
                .ToListAsync();

            if (_employees.Count == 0)
                return 0;

            var _now = DateTime.UtcNow;
            foreach (var emp in _employees)
            {
                // New list instance (not an in-place Add): ChangeLogs is a JSON-converted column,
                // and EF only sees the change when the property value itself is replaced.
                emp.ChangeLogs = new List<ChangeLog>(emp.ChangeLogs ?? new List<ChangeLog>())
                {
                    new ChangeLog
                {
                    DateTime = _now,
                    UpdatedBy = userName ?? "SYSTEM",
                    Details = new List<ChangeLogDetail>
                    {
                        new ChangeLogDetail
                        {
                            VariableName = "Location",
                            OldValue = emp.Location?.Name,
                            NewValue = _newName,
                            Type = "UPDATE",
                            EntryType = "HEADER",
                            Info = "Bulk location assignment",
                        }
                    }
                }
                };

                emp.LocationId = locationId;
                emp.Location = null;
                emp.ModificationDate = _now;
                emp.ModifiedBy = userName;
            }

            await dbContext.SaveChangesAsync();
            return _employees.Count;
        }

        public async Task<List<dynamic>> GetEmployeesByBranchCode(string branchCode)
        {
            // Branch filter — exact per-branch (one code, or a comma-separated multi-select). The
            // old branchCode.Contains(x.BranchCode) was a reversed SUBSTRING match: it asked "is the
            // employee's branch a substring of the selected code", which quietly returns the wrong
            // set for any code that shares digits with another. Use an exact IN membership instead.
            var _branchCodes = branchCode.ToUpper() == Common.Constants.ALLDATA
                ? null
                : branchCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

            // Keep employees who have left / been taken off duty out of the picker — a resigned,
            // terminated, retired or suspended person should not appear in an employee dropdown.
            // Employees with no status recorded still show.
            var _allItems = _dbContext.MasterEmployees
                .Where(x => x.Status == (int)Common.Status.Active && x.Status != (int)Common.Status.Deleted && x.Status != (int)Common.Status.NotActive)
                .Where(x => x.ApplicationStatus == null || !EmployeeStatus.SeparatedOrSuspended.Contains(x.ApplicationStatus))
                .WhereIf(_branchCodes != null, x => x.Employees.Any(e => e.BranchCode != null && _branchCodes!.Contains(e.BranchCode) && e.Status == (int)Common.Status.Active))
                ;
            // id = MasterEmployees.Id — the value the caller filters logs by (CapacityCode is matched
            // against AttendanceLog.MasterEmployeeId, which is an Id, NOT EmpNo). empNo is returned
            // only for display. Using EmpNo as the value made "select employee" return no logs
            // (it filtered MasterEmployeeId == EmpNo, which is a different employee / nobody).
            var result = await _allItems
                .Select(x => new
                {
                    id = x.Id,
                    empNo = x.EmpNo,
                    name = x.FullName ?? x.Employees.Select(e => e.Name).FirstOrDefault(),
                })
                .AsNoTracking()
                .OrderBy(x => x.empNo)
                .ToDynamicListAsync();
            return result;
        }

        public async Task<List<dynamic>> GetEmployeesByLocationCode(string locationCode, string DepartmentCode, string DesignationCode, HrAccessScope? accessScope = null)
        {
            // Location filter - one code, a comma-separated multi-select, or "ALL" (exact match, same as the branch picker).
            // "ALL" means every employee, with or without a location (the controller turns a non Super Admin's ALL into
            // their own location codes). The code is matched on LOC rows only, because a BasicMaintenance Code repeats across Types.
            var _locationCodes = locationCode.ToUpper() == Common.Constants.ALLDATA
                ? null
                : locationCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

            var _departmentCodes = DepartmentCode.ToUpper() == Common.Constants.ALLDATA
                ? null
                : DepartmentCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

            var _designationCodes = DesignationCode.ToUpper() == Common.Constants.ALLDATA
                ? null
                : DesignationCode.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();

            //// Same as GetEmployeesByBranchCode: people who have left / been taken off duty stay out of the picker.
            //var _separatedStatuses = new[]
            //{
            //    Common.EmployeeStatus.Resigned, Common.EmployeeStatus.Terminated,
            //    Common.EmployeeStatus.Retired, Common.EmployeeStatus.Suspended,
            //};

            var result = await _dbContext.MasterEmployees
                //.Where(x => x.Status == (int)Common.Status.Active)
                //.Where(x => x.ApplicationStatus == null || !_separatedStatuses.Contains(x.ApplicationStatus))
                .WhereIf(_locationCodes != null, x => x.Location != null &&x.Location.Type == Common.BasicMaintenanceType.Location && _locationCodes!.Contains(x.Location.Code!))
                .WhereIf(_departmentCodes != null,x => x.Department != null &&_departmentCodes!.Contains(x.Department.Code!))
                .WhereIf(_designationCodes != null,x => x.Designation != null &&_designationCodes!.Contains(x.Designation.Code!))
                .WhereHrAccess(accessScope)
                .Select(x => new
                {
                    // id = MasterEmployeeId: the punch-history popup and the Attendance Logs employee
                    // filter (CapacityCode) are keyed on it, not on EmpNo.
                    id = x.Id,
                    empNo = x.EmpNo,
                    name = x.FullName ?? x.Employees.Select(e => e.Name).FirstOrDefault(),
                })
                .AsNoTracking()
                .OrderBy(x => x.empNo)
                .ToDynamicListAsync();
            return result;
        }
    }
}
