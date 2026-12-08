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
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IMapper _mapper;
        private readonly IJobApplicationRepo _jobApplicationRepo;

        public JobApplicationService(IMapper _mapper, IJobApplicationRepo _jobApplicationRepo)
        {
            this._mapper = _mapper;
            this._jobApplicationRepo = _jobApplicationRepo;
        }

        public async Task<JobApplicationVM> Insert(JobApplicationVM entity)
        {
            var _Entity = _mapper.Map<JobApplication>(entity);

            _Entity.CreatedBy = entity.UserName;
        
            return _mapper.Map<JobApplicationVM>(await _jobApplicationRepo.Insert(_Entity));
        }

        public async Task<JobApplicationVM> Update(JobApplicationVM entity)
        {
            var _Entity = _mapper.Map<JobApplication>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<JobApplicationVM>(await _jobApplicationRepo.Update(_Entity));
        }

        public async Task<(IEnumerable<JobApplicationVM> List, int TotalCount)> GetAllJobApplications(QueryParameters queryParameters)
        {
            var (items, totalCount) = await _jobApplicationRepo.GetAllJobApplications(queryParameters);
            return (_mapper.Map<IEnumerable<JobApplicationVM>>(items), totalCount);
        }

        public async Task<List<JobApplicationVM>> GetApplicantsByJobPosting(string jobPostingNumber)
        {
            var applications = await _jobApplicationRepo.GetApplicantsByJobPosting(jobPostingNumber);

            return _mapper.Map<List<JobApplicationVM>>(applications);
        }

        public async Task<Dictionary<string, int>> GetJobApplicationStatusCounts(QueryParameters queryParameters)
        {
            return await _jobApplicationRepo.GetJobApplicationStatusCounts(queryParameters);
        }
    }
}
