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
    public class HolidayService : IHolidayService
    {
        private readonly IMapper _mapper;
        private readonly IHolidayRepo _holidayRepo;

        public HolidayService(IMapper _mapper, IHolidayRepo _holidayRepo)
        {
            this._mapper = _mapper;
            this._holidayRepo = _holidayRepo;
        }

        public async Task<HolidayVM> Insert(HolidayVM entity)
        {
            var _Entity = _mapper.Map<Holiday>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<HolidayVM>(await _holidayRepo.Insert(_Entity));
        }

        public async Task<HolidayVM> Update(HolidayVM entity)
        {
            var _Entity = _mapper.Map<Holiday>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<HolidayVM>(await _holidayRepo.Update(_Entity));
        }

        public async Task<(IEnumerable<HolidayCountVM> List, int TotalCount)> GetAllHolidays(QueryParameters queryParameters)
        {
            var result = await _holidayRepo.GetAllHolidays(queryParameters);

            var response = new List<HolidayCountVM>
            {
                new HolidayCountVM
                {
                    All = result.All,
                    Active = result.Active,
                    Cancelled = result.Cancelled,
                    Holiday = _mapper.Map<List<HolidayVM>>(result.List)
                }
            };

            return (response, result.TotalCount);
        }
    }
}
