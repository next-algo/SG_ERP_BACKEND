using ERP.Common;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository
{
    public interface IJobApplicationRepo
    {
        public Task<string?> GetNextCode();
        public Task<JobApplication?> Insert(JobApplication entity);
        public Task<JobApplication?> Update(JobApplication entity);
        public Task<(IEnumerable<JobApplication> List, int TotalCount)> GetAllJobApplications(QueryParameters queryParameters);
        public Task<IEnumerable<JobApplication>> GetApplicantsByJobPosting(string jobPostingNumber);
        public Task<Dictionary<string, int>> GetJobApplicationStatusCounts(QueryParameters queryParameters);
    }
}
