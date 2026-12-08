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
    public interface IJobPostingRepo
    {
        public Task<string?> GetNextCode();
        public Task<JobPosting?> Insert(JobPosting entity);
        public Task<JobPosting?> Update(JobPosting entity);
        //public Task<(IEnumerable<JobPostingVM> List, int TotalCount)> GetAllJobPostings(QueryParameters queryParameters);
        public Task<(IEnumerable<JobPosting> List, int TotalCount, int All, int Open, int Close)> GetAllJobPostings(QueryParameters queryParameters);
    }
}
