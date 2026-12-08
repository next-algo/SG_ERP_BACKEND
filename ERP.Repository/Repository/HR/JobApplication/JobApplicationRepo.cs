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
    public class JobApplicationRepo : IJobApplicationRepo
    {
        private readonly DbContext _dbContext;

        public JobApplicationRepo(DbContext _dbContext)
        {
            this._dbContext = _dbContext;
        }

        public async Task<string?> GetNextCode()
        {
            var list = await _dbContext.JobApplications
                                       .IgnoreQueryFilters()
                                       .Select(x => x.TransactionNumber)
                                       .ToListAsync();
            // Highest + 1, or the lowest free code once the highest has reached the limit
            return CodeSequence.Next(list, Constants.JOB_APPLICATION_LENGTH);
        }

        public async Task<JobApplication?> Insert(JobApplication entity)
        {
            entity.TransactionNumber = await GetNextCode();

            entity.CreationDate = DateTime.UtcNow;
            entity.CreatedBy = entity.CreatedBy;

            // Default the application status (lives inside ExperienceInfo)
            entity.ExperienceInfo ??= new ApplicantExperienceVM();
            if (string.IsNullOrEmpty(entity.ApplicationStatus))
                entity.ApplicationStatus = ApplicationStatus.Applied;

            entity.JobPosting = null;
            entity.Branch = null;
            entity.Department = null;
            entity.GoDown = null;

            await _dbContext.JobApplications.AddAsync(entity);

            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.JobApplications
                                   .Include(x => x.JobPosting)
                                   .Include(x => x.Branch)
                                   .Include(x => x.Department)
                                   .Include(x => x.GoDown)
                                   .FirstOrDefaultAsync(x => x.TransactionNumber == entity.TransactionNumber);
        }

        public async Task<JobApplication?> Update(JobApplication entity)
        {
            //Header ChangeLog Object
            ChangeLog headerChangeLog = new ChangeLog();

            //Status ChangeLog Object (ApplicationStatus)
            ChangeLog statusChangeLog = new ChangeLog();

            var _existingEntity = await _dbContext.JobApplications.FirstOrDefaultAsync(x => x.TransactionNumber == entity.TransactionNumber);

            if (_existingEntity == null)
                throw new Exception("Not Found!");

            // ---------- Header Fields (jobInfo) ----------
            _existingEntity.TransactionDate = _ValueComparison.IsUpdatedValue(_existingEntity.TransactionDate, _existingEntity.TransactionDate, entity.TransactionDate, entity.TransactionDate, "ApplyDate", ref headerChangeLog, "", "HEADER");
            _existingEntity.JobPostingNumber = _ValueComparison.IsUpdatedValue(_existingEntity.JobPostingNumber, _existingEntity.JobPostingNumber, entity.JobPostingNumber, entity.JobPostingNumber, "JobPostingNumber", ref headerChangeLog, "", "HEADER");
            _existingEntity.DepartmentCode = _ValueComparison.IsUpdatedValue(_existingEntity.DepartmentCode, _existingEntity.DepartmentCode, entity.DepartmentCode, entity.DepartmentCode, "DepartmentCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.BranchCode = _ValueComparison.IsUpdatedValue(_existingEntity.BranchCode, _existingEntity.BranchCode, entity.BranchCode, entity.BranchCode, "BranchCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.GoDownCode = _ValueComparison.IsUpdatedValue(_existingEntity.GoDownCode, _existingEntity.GoDownCode, entity.GoDownCode, entity.GoDownCode, "GoDownCode", ref headerChangeLog, "", "HEADER");
            _existingEntity.ScreeningRemarks = _ValueComparison.IsUpdatedValue(_existingEntity.ScreeningRemarks, _existingEntity.ScreeningRemarks, entity.ScreeningRemarks, entity.ScreeningRemarks, "ScreeningRemarks", ref headerChangeLog, "", "HEADER");
            _existingEntity.Platform = _ValueComparison.IsUpdatedValue(_existingEntity.Platform, _existingEntity.Platform, entity.Platform, entity.Platform, "Platform", ref headerChangeLog, "", "HEADER");

            _existingEntity.Attachment = _ValueComparison.IsUpdatedValue(_existingEntity.Attachment, _existingEntity.Attachment, entity.Attachment, entity.Attachment, "Attachment", ref headerChangeLog, "", "HEADER");
            // ApplicationStatus is tracked in TWO separate change-log streams:
            //   1) StatusChangeLogs -> its own dedicated status history
            //   2) ChangeLogs       -> alongside the other header fields
            // Capture the ORIGINAL value first so both comparisons see the real old value.
            // (Otherwise the first call mutates _existingEntity.ApplicationStatus to the new
            //  value, and the second comparison sees old == new and logs nothing.)
            var _oldApplicationStatus = _existingEntity.ApplicationStatus;

            _ValueComparison.IsUpdatedValue(_oldApplicationStatus, _oldApplicationStatus, entity.ApplicationStatus, entity.ApplicationStatus, "ApplicationStatus", ref statusChangeLog, "HEADER", "STATUS"); // saprate Fields for statusChangeLogs (Saprate ChangeLogs)
            _existingEntity.ApplicationStatus = _ValueComparison.IsUpdatedValue(_oldApplicationStatus, _oldApplicationStatus, entity.ApplicationStatus, entity.ApplicationStatus, "ApplicationStatus", ref headerChangeLog, "", "HEADER");   // ChangeLog wirth header Fields (applies the new value)

            // ---------- View Model Sections ----------

            // ----- PersonalInfo (ApplicantPersonalVM) field-level change logs -----
            _existingEntity.PersonalInfo ??= new ApplicantPersonalVM();
            var _newPersonal = entity.PersonalInfo ?? new ApplicantPersonalVM();

            _existingEntity.PersonalInfo.ApplicantName = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.ApplicantName, _existingEntity.PersonalInfo.ApplicantName, _newPersonal.ApplicantName, _newPersonal.ApplicantName, "ApplicantName", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.Cnic = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.Cnic, _existingEntity.PersonalInfo.Cnic, _newPersonal.Cnic, _newPersonal.Cnic, "Cnic", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.FatherName = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.FatherName, _existingEntity.PersonalInfo.FatherName, _newPersonal.FatherName, _newPersonal.FatherName, "FatherName", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.Contact = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.Contact, _existingEntity.PersonalInfo.Contact, _newPersonal.Contact, _newPersonal.Contact, "Contact", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.Email = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.Email, _existingEntity.PersonalInfo.Email, _newPersonal.Email, _newPersonal.Email, "Email", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.Religion = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.Religion, _existingEntity.PersonalInfo.Religion, _newPersonal.Religion, _newPersonal.Religion, "Religion", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.LastSalary = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.LastSalary, _existingEntity.PersonalInfo.LastSalary, _newPersonal.LastSalary, _newPersonal.LastSalary, "LastSalary", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.Residence = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.Residence, _existingEntity.PersonalInfo.Residence, _newPersonal.Residence, _newPersonal.Residence, "Residence", ref headerChangeLog, "PersonalInfo", "PERSONAL");
            _existingEntity.PersonalInfo.MaritalStatus = _ValueComparison.IsUpdatedValue(_existingEntity.PersonalInfo.MaritalStatus, _existingEntity.PersonalInfo.MaritalStatus, _newPersonal.MaritalStatus, _newPersonal.MaritalStatus, "MaritalStatus", ref headerChangeLog, "PersonalInfo", "PERSONAL");

            // ----- ExperienceInfo (ApplicantExperienceVM) field-level change logs -----
            _existingEntity.ExperienceInfo ??= new ApplicantExperienceVM();
            var _newExperience = entity.ExperienceInfo ?? new ApplicantExperienceVM();

            _existingEntity.ExperienceInfo.LastEducation = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.LastEducation, _existingEntity.ExperienceInfo.LastEducation, _newExperience.LastEducation, _newExperience.LastEducation, "LastEducation", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.LastDesignation = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.LastDesignation, _existingEntity.ExperienceInfo.LastDesignation, _newExperience.LastDesignation, _newExperience.LastDesignation, "LastDesignation", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.LastJobExperience = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.LastJobExperience, _existingEntity.ExperienceInfo.LastJobExperience, _newExperience.LastJobExperience, _newExperience.LastJobExperience, "LastJobExperience", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.ExpectedSalary = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.ExpectedSalary, _existingEntity.ExperienceInfo.ExpectedSalary, _newExperience.ExpectedSalary, _newExperience.ExpectedSalary, "ExpectedSalary", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.TotalExperience = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.TotalExperience, _existingEntity.ExperienceInfo.TotalExperience, _newExperience.TotalExperience, _newExperience.TotalExperience, "TotalExperience", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.RelevantExperience = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.RelevantExperience, _existingEntity.ExperienceInfo.RelevantExperience, _newExperience.RelevantExperience, _newExperience.RelevantExperience, "RelevantExperience", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.LastCompanyName = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.LastCompanyName, _existingEntity.ExperienceInfo.LastCompanyName, _newExperience.LastCompanyName, _newExperience.LastCompanyName, "LastCompanyName", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.NoticePeriod = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.NoticePeriod, _existingEntity.ExperienceInfo.NoticePeriod, _newExperience.NoticePeriod, _newExperience.NoticePeriod, "NoticePeriod", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");
            _existingEntity.ExperienceInfo.Skills = _ValueComparison.IsUpdatedValue(_existingEntity.ExperienceInfo.Skills, _existingEntity.ExperienceInfo.Skills, _newExperience.Skills, _newExperience.Skills, "Skills", ref headerChangeLog, "ExperienceInfo", "EXPERIENCE");

            // ApplicationStatus -> tracked in its own separate change log stream (StatusChangeLogs)

            // ----- ReferenceInfo (ApplicantReferenceVM) field-level change logs -----
            _existingEntity.ReferenceInfo ??= new ApplicantReferenceVM();
            var _newReference = entity.ReferenceInfo ?? new ApplicantReferenceVM();

            _existingEntity.ReferenceInfo.RefName = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceInfo.RefName, _existingEntity.ReferenceInfo.RefName, _newReference.RefName, _newReference.RefName, "RefName", ref headerChangeLog, "ReferenceInfo", "REFERENCE");
            _existingEntity.ReferenceInfo.RefDepartment = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceInfo.RefDepartment, _existingEntity.ReferenceInfo.RefDepartment, _newReference.RefDepartment, _newReference.RefDepartment, "RefDepartment", ref headerChangeLog, "ReferenceInfo", "REFERENCE");
            _existingEntity.ReferenceInfo.RefDesignation = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceInfo.RefDesignation, _existingEntity.ReferenceInfo.RefDesignation, _newReference.RefDesignation, _newReference.RefDesignation, "RefDesignation", ref headerChangeLog, "ReferenceInfo", "REFERENCE");
            _existingEntity.ReferenceInfo.RefRelation = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceInfo.RefRelation, _existingEntity.ReferenceInfo.RefRelation, _newReference.RefRelation, _newReference.RefRelation, "RefRelation", ref headerChangeLog, "ReferenceInfo", "REFERENCE");
            _existingEntity.ReferenceInfo.Branch = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceInfo.Branch, _existingEntity.ReferenceInfo.Branch, _newReference.Branch, _newReference.Branch, "Branch", ref headerChangeLog, "ReferenceInfo", "REFERENCE");
            _existingEntity.ReferenceInfo.GoDown = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceInfo.GoDown, _existingEntity.ReferenceInfo.GoDown, _newReference.GoDown, _newReference.GoDown, "GoDown", ref headerChangeLog, "ReferenceInfo", "REFERENCE");
            _existingEntity.ReferenceInfo.Remarks = _ValueComparison.IsUpdatedValue(_existingEntity.ReferenceInfo.Remarks, _existingEntity.ReferenceInfo.Remarks, _newReference.Remarks, _newReference.Remarks, "Remarks", ref headerChangeLog, "ReferenceInfo", "REFERENCE");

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

            // Single Update call EF Core tracks entity automatically
            _dbContext.JobApplications.Update(_existingEntity);
            var _result = await _dbContext.SaveChangesAsync();

            return await _dbContext.JobApplications
                                   .Include(x => x.JobPosting)
                                   .Include(x => x.Branch)
                                   .Include(x => x.Department)
                                   .Include(x => x.GoDown)
                                   .AsNoTracking()
                                   .FirstOrDefaultAsync(x => x.TransactionNumber == entity.TransactionNumber);
        }

        public async Task<(IEnumerable<JobApplication> List, int TotalCount)> GetAllJobApplications(QueryParameters queryParameters)
        {
            IQueryable<JobApplication> _query = _dbContext.JobApplications
                .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA,
                    x => queryParameters.BranchCode.Contains(x.BranchCode))
                .WhereIf(queryParameters.ReportType.ToUpper() != Constants.ALLDATA,
                    x => queryParameters.ReportType.Contains(x.ApplicationStatus.Trim().ToUpper()))
                .Include(x => x.JobPosting)
                .Include(x => x.Branch)
                .Include(x => x.Department)
                .Include(x => x.GoDown);

            if (queryParameters.From != null && queryParameters.To != null)
            {
                var offset = _DateTime.GetUTCOffset();

                var fromDate = queryParameters.From.Value.Date.AddHours(-offset);
                var toDate = queryParameters.To.Value.Date.AddDays(1).AddHours(-offset);

                _query = _query.Where(x =>
                    x.TransactionDate >= fromDate &&
                    x.TransactionDate < toDate);
            }

            if (queryParameters.OrderBy != "null")
            {
                _query = _query.OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                var search = queryParameters.Search.ToUpper();

                // PersonalInfo is an owned JSON column, so ApplicantName / Cnic / Contact translate
                // to SQL JSON_VALUE - the whole filter runs in the database.
                _query = _query.Where(x =>
                    (x.TransactionNumber != null && x.TransactionNumber.ToUpper().Contains(search)) ||
                    (x.JobPosting != null && x.JobPosting.PositionTitle != null && x.JobPosting.PositionTitle.ToUpper().Contains(search)) ||
                    (x.PersonalInfo != null && x.PersonalInfo.ApplicantName != null && x.PersonalInfo.ApplicantName.ToUpper().Contains(search)) ||
                    (x.PersonalInfo != null && x.PersonalInfo.Cnic != null && x.PersonalInfo.Cnic.ToUpper().Contains(search)) ||
                    (x.PersonalInfo != null && x.PersonalInfo.Contact != null && x.PersonalInfo.Contact.ToUpper().Contains(search)) ||
                    (x.Department != null && x.Department.Description != null && x.Department.Description.ToUpper().Contains(search)));
            }

            var totalCount = await _query.CountAsync();

            var list = await _query
                .Skip(queryParameters.Skip)
                .Take(queryParameters.PageCount)
                .AsNoTracking()
                .ToListAsync();

            return (list, totalCount);
        }

        public async Task<IEnumerable<JobApplication>> GetApplicantsByJobPosting(string jobPostingNumber)
        {
            
            // ---------- Below details: Applications for this posting (indexed FK lookup) ----------
            // JobPosting nav is intentionally NOT included - all rows share one posting,
            // so JobApplied is filled once from the header above to avoid a redundant join.
            var applications = await _dbContext.JobApplications
                                               .Where(x => x.JobPostingNumber == jobPostingNumber)
                                               .Include(x => x.Branch)
                                               .Include(x => x.Department)
                                               .Include(x => x.GoDown)
                                               .AsNoTracking()
                                               .ToListAsync();

            return applications;
        }

        public async Task<Dictionary<string, int>> GetJobApplicationStatusCounts(QueryParameters queryParameters)
        {
            IQueryable<JobApplication> query = _dbContext.JobApplications
                                                  .WhereIf(queryParameters.BranchCode.ToUpper() != Constants.ALLDATA, x => queryParameters.BranchCode.Contains(x.BranchCode))
                                                  .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(queryParameters.FilterDescription) && queryParameters.FilterDescription.ToUpper() != Constants.ALLDATA)
            {
                query = query.Where(x => x.JobPostingNumber == queryParameters.FilterDescription);
            }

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
                { "Applied",   0 },
                { "ShortList", 0 },
                { "Interview", 0 },
                { "Rejected",  0 },
                { "Forwarded", 0 },
                { "OnHold",    0 },
                { "Accepted",  0 }
            };

            foreach (var item in counts)
            {
                if (item.Status == ApplicationStatus.Applied)
                    result["Applied"] = item.Count;
                else if (item.Status == ApplicationStatus.ShortList)
                    result["ShortList"] = item.Count;
                else if (item.Status == ApplicationStatus.Interview)
                    result["Interview"] = item.Count;
                else if (item.Status == ApplicationStatus.Rejected)
                    result["Rejected"] = item.Count;
                else if (item.Status == ApplicationStatus.Forwarded)
                    result["Forwarded"] = item.Count;
                else if (item.Status == ApplicationStatus.OnHold)
                    result["OnHold"] = item.Count;
                else if (item.Status == ApplicationStatus.Accepted)
                    result["Accepted"] = item.Count;
            }

            return result;
        }
    }
}
