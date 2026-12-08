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
    public class LeaveTypeService : ILeaveTypeService
    {
        private readonly IMapper _mapper;
        private readonly ILeaveTypeRepo _leaveTypeRepo;

        public LeaveTypeService(IMapper _mapper, ILeaveTypeRepo _leaveTypeRepo)
        {
            this._mapper = _mapper;
            this._leaveTypeRepo = _leaveTypeRepo;
        }

        public async Task<LeaveTypeVM> Insert(LeaveTypeVM entity)
        {
            var _Entity = _mapper.Map<LeaveType>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<LeaveTypeVM>(await _leaveTypeRepo.Insert(_Entity));
        }

        public async Task<LeaveTypeVM> Update(LeaveTypeVM entity)
        {
            var _Entity = _mapper.Map<LeaveType>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<LeaveTypeVM>(await _leaveTypeRepo.Update(_Entity));
        }

        public async Task<(IEnumerable<LeaveTypeCountVM> List, int TotalCount)> GetAllLeaveTypes(QueryParameters queryParameters)
        {
            var result = await _leaveTypeRepo.GetAllLeaveTypes(queryParameters);

            var response = new List<LeaveTypeCountVM>
            {
                new LeaveTypeCountVM
                {
                    All = result.All,
                    Active = result.Active,
                    Inactive = result.Inactive,
                    LeaveType = _mapper.Map<List<LeaveTypeVM>>(result.List)
                }
            };

            return (response, result.TotalCount);
        }

        public async Task<IEnumerable<LeaveTypeVM>> GetActiveLeaveTypes()
        {
            return _mapper.Map<IEnumerable<LeaveTypeVM>>(await _leaveTypeRepo.GetActiveLeaveTypes());
        }
    }
}
