using AutoMapper;
using ERP.Common;
using ERP.Repository;
using HRPolicyEntity = ERP.Repository.Model.Domain.HR.HRPolicy;

namespace ERP.Service.Services.HR
{
    public class HRPolicyService : IHRPolicyService
    {
        private readonly IMapper _mapper;
        private readonly IHRPolicyRepo _hrPolicyRepo;

        public HRPolicyService(IMapper _mapper, IHRPolicyRepo _hrPolicyRepo)
        {
            this._mapper = _mapper;
            this._hrPolicyRepo = _hrPolicyRepo;
        }

        public async Task<HRPolicyVM> Insert(HRPolicyVM entity)
        {
            var _Entity = _mapper.Map<HRPolicyEntity>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<HRPolicyVM>(await _hrPolicyRepo.Insert(_Entity));
        }

        public async Task<HRPolicyVM> Update(HRPolicyVM entity)
        {
            var _Entity = _mapper.Map<HRPolicyEntity>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<HRPolicyVM>(await _hrPolicyRepo.Update(_Entity));
        }

        public async Task<(IEnumerable<HRPolicyCountVM> List, int TotalCount)> GetAllHRPolicies(QueryParameters queryParameters)
        {
            var result = await _hrPolicyRepo.GetAllHRPolicies(queryParameters);

            var _policies = _mapper.Map<List<HRPolicyVM>>(result.List);

            foreach (var _policy in _policies)
                _policy.AssignedEmployeeCount = result.AssignedCounts.TryGetValue(_policy.Id, out var count) ? count : 0;

            var response = new List<HRPolicyCountVM>
            {
                new HRPolicyCountVM
                {
                    All = result.All,
                    Active = result.Active,
                    Inactive = result.Inactive,
                    HRPolicy = _policies
                }
            };

            return (response, result.TotalCount);
        }

        public async Task<IEnumerable<HRPolicyVM>> GetActiveHRPolicies()
        {
            return _mapper.Map<IEnumerable<HRPolicyVM>>(await _hrPolicyRepo.GetActiveHRPolicies());
        }

        public async Task<HRPolicyVM> GetPolicyForEmployee(int masterEmployeeId)
        {
            return _mapper.Map<HRPolicyVM>(await _hrPolicyRepo.GetPolicyForEmployee(masterEmployeeId));
        }

        public async Task<List<HRPolicyVM>> GetPoliciesForEmployee(int masterEmployeeId)
        {
            return _mapper.Map<List<HRPolicyVM>>(await _hrPolicyRepo.GetPoliciesForEmployee(masterEmployeeId));
        }

        public async Task<int> AssignPolicy(HRPolicyAssignVM entity)
        {
            return await _hrPolicyRepo.AssignPolicy(entity.PolicyId, entity.MasterEmployeeIds, entity.UserName);
        }

        public async Task<IEnumerable<HRPolicyEmployeeAssignmentVM>> GetEmployeeAssignments()
        {
            return await _hrPolicyRepo.GetEmployeeAssignments();
        }

        public async Task<HRPolicySeasonalWindowVM> InsertSeasonalWindow(HRPolicySeasonalWindowVM entity)
        {
            var _Entity = _mapper.Map<Repository.Model.Domain.HR.HRPolicySeasonalWindow>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<HRPolicySeasonalWindowVM>(await _hrPolicyRepo.InsertSeasonalWindow(_Entity));
        }

        public async Task<HRPolicySeasonalWindowVM> UpdateSeasonalWindow(HRPolicySeasonalWindowVM entity)
        {
            var _Entity = _mapper.Map<Repository.Model.Domain.HR.HRPolicySeasonalWindow>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<HRPolicySeasonalWindowVM>(await _hrPolicyRepo.UpdateSeasonalWindow(_Entity));
        }

        public async Task<IEnumerable<HRPolicySeasonalWindowVM>> GetSeasonalWindows()
        {
            return _mapper.Map<IEnumerable<HRPolicySeasonalWindowVM>>(await _hrPolicyRepo.GetSeasonalWindows());
        }
    }
}
