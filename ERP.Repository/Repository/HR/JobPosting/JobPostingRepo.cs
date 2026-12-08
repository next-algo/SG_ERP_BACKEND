using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.QueryableExtension;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository
{
    public class JobPostingRepo : IJobPostingRepo
    {
        private readonly DbContext _dbContext;

        public JobPostingRepo(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.JobPostings
                                       .IgnoreQueryFilters()
                                       .Select(x => x.TransactionNumber)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.JOB_POSTING_LENGTH);
        }

        public async Task<JobPosting?> Insert(JobPosting entity)
        {
            entity.TransactionNumber = await GetNextCode();

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;
            entity.PostingStatus = JobPostingStatus.Open;

            entity.Branch = null;
            entity.Department = null;
            entity.GoDown = null;

            await _dbContext.JobPostings.AddAsync(entity);

            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.JobPostings
                                   .Include(x => x.Branch)
                                   .Include(x => x.Department)
                                   .Include(x => x.GoDown)
                                   .FirstOrDefaultAsync(x => x.TransactionNumber == entity.TransactionNumber);
        }

        public async Task<JobPosting?> Update(JobPosting entity)
        {
            //All ChangeLog Object
            //Header  ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            //Status  ChangeLog Object
            ChangeLog statusChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.JobPostings.FirstOrDefaultAsync(x => x.TransactionNumber == entity.TransactionNumber);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            _existingEntity.PositionTitle = _ValueComparison.IsUpdatedValue(_existingEntity.PositionTitle, _existingEntity.PositionTitle, entity.PositionTitle, entity.PositionTitle, "PositionTitle", ref headerChangeLog, "", "HEADER");
            _existingEntity.DepartmentCode = _ValueComparison.IsUpdatedValue(_existingEntity.DepartmentCode, _existingEntity.DepartmentCode, entity.DepartmentCode, entity.DepartmentCode, "DepartmentCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.BranchCode = _ValueComparison.IsUpdatedValue(_existingEntity.BranchCode, _existingEntity.BranchCode, entity.BranchCode, entity.BranchCode, "BranchCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.GoDownCode = _ValueComparison.IsUpdatedValue(_existingEntity.GoDownCode, _existingEntity.GoDownCode, entity.GoDownCode, entity.GoDownCode, "GoDownCode", ref headerChangeLog, "", "HEADER");

            _existingEntity.PostedDate = _ValueComparison.IsUpdatedValue(_existingEntity.PostedDate, _existingEntity.PostedDate, entity.PostedDate, entity.PostedDate, "PostedDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.ApplicationDeadline = _ValueComparison.IsUpdatedValue(_existingEntity.ApplicationDeadline, _existingEntity.ApplicationDeadline, entity.ApplicationDeadline, entity.ApplicationDeadline, "ApplicationDeadline", ref headerChangeLog, "", "HEADER");
            _existingEntity.NumberOfVacancies = _ValueComparison.IsUpdatedValue(_existingEntity.NumberOfVacancies, _existingEntity.NumberOfVacancies, entity.NumberOfVacancies, entity.NumberOfVacancies, "NumberOfVacancies", ref headerChangeLog, "", "HEADER");

            // ---------- View Model Sections ----------

            // ----- EligibilityInfo (JobEligibilityVM) field-level change logs -----
            _existingEntity.EligibilityInfo ??= new JobEligibilityVM();
            var _newEligibility = entity.EligibilityInfo ?? new JobEligibilityVM();

            _existingEntity.EligibilityInfo.SalaryMin = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.SalaryMin, _existingEntity.EligibilityInfo.SalaryMin, _newEligibility.SalaryMin, _newEligibility.SalaryMin, "SalaryMin", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");
            _existingEntity.EligibilityInfo.SalaryMax = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.SalaryMax, _existingEntity.EligibilityInfo.SalaryMax, _newEligibility.SalaryMax, _newEligibility.SalaryMax, "SalaryMax", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");
            _existingEntity.EligibilityInfo.AgeMin = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.AgeMin, _existingEntity.EligibilityInfo.AgeMin, _newEligibility.AgeMin, _newEligibility.AgeMin, "AgeMin", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");
            _existingEntity.EligibilityInfo.AgeMax = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.AgeMax, _existingEntity.EligibilityInfo.AgeMax, _newEligibility.AgeMax, _newEligibility.AgeMax, "AgeMax", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");
            _existingEntity.EligibilityInfo.ExperienceMin = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.ExperienceMin, _existingEntity.EligibilityInfo.ExperienceMin, _newEligibility.ExperienceMin, _newEligibility.ExperienceMin, "ExperienceMin", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");
            _existingEntity.EligibilityInfo.ExperienceMax = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.ExperienceMax, _existingEntity.EligibilityInfo.ExperienceMax, _newEligibility.ExperienceMax, _newEligibility.ExperienceMax, "ExperienceMax", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");
            _existingEntity.EligibilityInfo.Gender = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.Gender, _existingEntity.EligibilityInfo.Gender, _newEligibility.Gender, _newEligibility.Gender, "Gender", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");
            _existingEntity.EligibilityInfo.WorkingHours = _ValueComparison.IsUpdatedValue(_existingEntity.EligibilityInfo.WorkingHours, _existingEntity.EligibilityInfo.WorkingHours, _newEligibility.WorkingHours, _newEligibility.WorkingHours, "WorkingHours", ref headerChangeLog, "EligibilityInfo", "ELIGIBILITY");

            // ----- RoleInfo (JobRoleVM) field-level change logs -----
            _existingEntity.RoleInfo ??= new JobRoleVM();
            var _newRole = entity.RoleInfo ?? new JobRoleVM();

            _existingEntity.RoleInfo.Employment = _ValueComparison.IsUpdatedValue(_existingEntity.RoleInfo.Employment, _existingEntity.RoleInfo.Employment, _newRole.Employment, _newRole.Employment, "Employment", ref headerChangeLog, "RoleInfo", "ROLE");
            _existingEntity.RoleInfo.WorkMode = _ValueComparison.IsUpdatedValue(_existingEntity.RoleInfo.WorkMode, _existingEntity.RoleInfo.WorkMode, _newRole.WorkMode, _newRole.WorkMode, "WorkMode", ref headerChangeLog, "RoleInfo", "ROLE");
            _existingEntity.RoleInfo.Qualification = _ValueComparison.IsUpdatedValue(_existingEntity.RoleInfo.Qualification, _existingEntity.RoleInfo.Qualification, _newRole.Qualification, _newRole.Qualification, "Qualification", ref headerChangeLog, "RoleInfo", "ROLE");

            // ----- DetailInfo (JobDetailVM) field-level change logs -----
            _existingEntity.DetailInfo ??= new JobDetailVM();
            var _newDetail = entity.DetailInfo ?? new JobDetailVM();

            _existingEntity.DetailInfo.JobDescription = _ValueComparison.IsUpdatedValue(_existingEntity.DetailInfo.JobDescription, _existingEntity.DetailInfo.JobDescription, _newDetail.JobDescription, _newDetail.JobDescription, "JobDescription", ref headerChangeLog, "DetailInfo", "DETAIL");
            _existingEntity.DetailInfo.Skills = _ValueComparison.IsUpdatedValue(_existingEntity.DetailInfo.Skills, _existingEntity.DetailInfo.Skills, _newDetail.Skills, _newDetail.Skills, "Skills", ref headerChangeLog, "DetailInfo", "DETAIL");
            _existingEntity.DetailInfo.Benefits = _ValueComparison.IsUpdatedValue(_existingEntity.DetailInfo.Benefits, _existingEntity.DetailInfo.Benefits, _newDetail.Benefits, _newDetail.Benefits, "Benefits", ref headerChangeLog, "DetailInfo", "DETAIL");

            var _oldPostingStatus = _existingEntity.PostingStatus;
            _ValueComparison.IsUpdatedValue(_oldPostingStatus, _oldPostingStatus, entity.PostingStatus, entity.PostingStatus, "PostingStatus", ref statusChangeLog, "", "STATUS");
            _existingEntity.PostingStatus = _ValueComparison.IsUpdatedValue(_oldPostingStatus, _oldPostingStatus, entity.PostingStatus, entity.PostingStatus, "PostingStatus", ref headerChangeLog, "", "HEADER");

            _existingEntity.Status = _ValueComparison.IsUpdatedValue(_existingEntity.Status, _existingEntity.Status, entity.Status, entity.Status, "Status", ref headerChangeLog, "", "HEADER");
            _existingEntity.Platform = _ValueComparison.IsUpdatedValue(_existingEntity.Platform, _existingEntity.Platform, entity.Platform, entity.Platform, "Platform", ref headerChangeLog, "", "HEADER");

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

            //  Append statusChangeLog to StatusChangeLogs
            if (statusChangeLog.Details.Count > 0)
            {
                if (_existingEntity.StatusChangeLogs == null)
                    _existingEntity.StatusChangeLogs = new List<ChangeLog>();

                statusChangeLog.UpdatedBy = _existingEntity.ModifiedBy;
                statusChangeLog.DateTime = DateTime.UtcNow;
                _existingEntity.StatusChangeLogs.Add(statusChangeLog);
            }

            // Single Update call EF Core tracks entity automatically
            _dbContext.JobPostings.Update(_existingEntity);
            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.JobPostings
                                   .Include(x => x.Branch)
                                   .Include(x => x.Department)
                                   .Include(x => x.GoDown)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.TransactionNumber == entity.TransactionNumber);
        }

        /*        public async Task<(IEnumerable<JobPostingVM> List, int TotalCount)> GetAllJobPostings(QueryParameters queryParameters)
                {
                    IQueryable<JobPosting> _query = _dbContext.JobPostings
                                                            .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA, x => queryParameters.BranchCode.Contains(x.BranchCode))
                                                            .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA, x => queryParameters.ReportType.Contains(x.PostingStatus.Trim().ToUpper()))
                                                            .Include(x => x.Branch)
                                                            .Include(x => x.Department)
                                                            .Include(x => x.GoDown);

                    // =========================
                    // Date Filtering
                    // =========================

                    if (queryParameters.From != null && queryParameters.To != null)
                    {
                        var offset = _DateTime.GetUTCOffset();

                        var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                        var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                        _query = _query.Where(x =>
                            x.PostedDate >= fromDate &&
                            x.PostedDate < toDate);
                    }
                    var All = _query.Count();
                    var Open = _query.Where(x => x.PostingStatus == JobPostingStatus.Open).Count();
                    var Closed = _query.Where(x => x.PostingStatus == JobPostingStatus.Close).Count();

                    if (queryParameters.OrderBy != "null")
                    {
                        _query = _query
                        .OrderBy(queryParameters.FindSortOrder());
                    }

                    if (queryParameters.HasQuery())
                    {
                        _query = _query.Where(x =>

                        //Filter Grids and Search bars

                        x.PositionTitle.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                        x.Branch.Name.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                        x.Department.Description.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                        x.PostingStatus.ToUpper().Contains(queryParameters.Search.ToUpper()) ||
                        x.TransactionNumber.ToUpper().Contains(queryParameters.Search.ToUpper())
                        );
                    }
                    var totalCount = await _query.CountAsync();

                    var list = await _query
                         .Skip(queryParameters.Skip)
                         .Take(queryParameters.PageCount)
                         .AsNoTracking()
                         .ToListAsync();

                    return (list, totalCount);
                }*/

        public async Task<(IEnumerable<JobPosting> List, int TotalCount, int All, int Open, int Close)> GetAllJobPostings(QueryParameters queryParameters)
        {
            IQueryable<JobPosting> _baseQuery = _dbContext.JobPostings;

            var All = await _baseQuery.CountAsync();

            var Open = await _baseQuery.CountAsync(x => x.PostingStatus == JobPostingStatus.Open);

            var Close = await _baseQuery.CountAsync(x => x.PostingStatus == JobPostingStatus.Close);

            IQueryable<JobPosting> _query = _baseQuery
                .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA,
                    x => queryParameters.BranchCode.Contains(x.BranchCode))
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA,
                    x => queryParameters.ReportType.Contains(x.PostingStatus.Trim().ToUpper()))
                .Include(x => x.Branch)
                .Include(x => x.Department)
                .Include(x => x.GoDown)
                .Include(x => x.JobApplications);

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                _query = _query.Where(x =>
                    x.PostedDate >= fromDate &&
                    x.PostedDate < toDate);
            }


            if (queryParameters.OrderBy != "null")
            {
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                _query = _query.Where(x =>
                    x.PositionTitle.ToUpper().Contains(search) ||
                    x.Branch.Name.ToUpper().Contains(search) ||
                    x.Department.Description.ToUpper().Contains(search) ||
                    x.PostingStatus.ToUpper().Contains(search) ||
                    x.TransactionNumber.ToUpper().Contains(search));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount, All, Open, Close);
        }
    }
}
