using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public class JobPostingService : IJobPostingService
    {
        private readonly IMapper _mapper;
        private readonly IJobPostingRepo _jobPostingRepo;

        public JobPostingService(IMapper _mapper, IJobPostingRepo _jobPostingRepo)
        {
            this._mapper = _mapper;
            this._jobPostingRepo = _jobPostingRepo;
        }

        public async Task<JobPostingVM> Insert(JobPostingVM entity)
        {
            var _Entity = _mapper.Map<JobPosting>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<JobPostingVM>(await _jobPostingRepo.Insert(_Entity));
        }

        public async Task<JobPostingVM> Update(JobPostingVM entity)
        {
            var _Entity = _mapper.Map<JobPosting>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<JobPostingVM>(await _jobPostingRepo.Update(_Entity));
        }

        //public async Task<(IEnumerable<JobPostingVM> List, int TotalCount)> GetAllJobPostings(QueryParameters queryParameters)
        //{
        //    var (items, totalCount) = await _jobPostingRepo.GetAllJobPostings(queryParameters);
        //    return (_mapper.Map<IEnumerable<JobPostingVM>>(items), totalCount);
        //}

        public async Task<(IEnumerable<JobPostingCountVM> List, int TotalCount)> GetAllJobPostings(QueryParameters queryParameters)
        {
            var result = await _jobPostingRepo.GetAllJobPostings(queryParameters);

            var response = new List<JobPostingCountVM>
            {
                new JobPostingCountVM
                {
                    All = result.All,
                    Open = result.Open,
                    Close = result.Close,
                    JobPosting = _mapper.Map<List<JobPostingVM>>(result.List)
                }
            };

            return (response, result.TotalCount);
        }
    }
}
