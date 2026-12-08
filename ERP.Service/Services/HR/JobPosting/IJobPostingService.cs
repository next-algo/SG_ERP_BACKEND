using ERP.Common;
using ERP.Common.ViewModel.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public interface IJobPostingService
    {
        public Task<JobPostingVM> Insert(JobPostingVM entity);
        public Task<JobPostingVM> Update(JobPostingVM entity);
        //public Task<(IEnumerable<JobPostingVM> List, int TotalCount)> GetAllJobPostings(QueryParameters queryParameters);
        public Task<(IEnumerable<JobPostingCountVM> List, int TotalCount)> GetAllJobPostings(QueryParameters queryParameters);
    }
}
