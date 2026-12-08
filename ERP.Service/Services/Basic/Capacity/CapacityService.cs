using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;
using Microsoft.EntityFrameworkCore;

namespace ERP.Service.Services
{
    public class CapacityService : ICapacityService
    {
        private readonly ICapacityRepo _capacityRepository;
        private readonly IMapper _mapper;

        public CapacityService(ICapacityRepo capacityRepository, IMapper mapper)
        {
            _capacityRepository = capacityRepository;
            _mapper = mapper;
        }

        public async Task<int> Count(QueryParameters parameters)
        {
            return await _capacityRepository.Count(parameters);
        }

        public async Task<dynamic> GetList(QueryParameters parameters)
        {
            return _mapper.Map<IEnumerable<CapacityVM>>(await _capacityRepository.GetAll(parameters));
        }

        public async Task<List<Capacity>> GetCapacitiesOfCategory(string code)
        {
            return await _capacityRepository.GetCapacities(code).ToListAsync();
        }

        public async Task<int> InsertOrUpdate(CapacityDVM capacity)
        {
            var entity = _mapper.Map<Capacity>(capacity);

            if (capacity.CapacityStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _capacityRepository.InsertOrUpdate(entity);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _capacityRepository.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _capacityRepository.GetNextCode();
        }

        public async Task<CapacityVM> Insert(CapacityVM entity)
        {
            return _mapper.Map<CapacityVM>(await _capacityRepository.Insert(_mapper.Map<Capacity>(entity)));
        }

        public async Task<CapacityVM> Update(CapacityVM entity)
        {
            return _mapper.Map<CapacityVM>(await _capacityRepository.Update(_mapper.Map<Capacity>(entity)));
        }
    }
}
