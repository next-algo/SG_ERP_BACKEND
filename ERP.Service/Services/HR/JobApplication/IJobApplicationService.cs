using ERP.Common;
using ERP.Common.ViewModel.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public interface IJobApplicationService
    {
        public Task<JobApplicationVM> Insert(JobApplicationVM entity);
        public Task<JobApplicationVM> Update(JobApplicationVM entity);
        public Task<(IEnumerable<JobApplicationVM> List, int TotalCount)> GetAllJobApplications(QueryParameters queryParameters);
        public Task<List<JobApplicationVM>> GetApplicantsByJobPosting(string jobPostingNumber);
        public Task<Dictionary<string, int>> GetJobApplicationStatusCounts(QueryParameters queryParameters);
    }
}
