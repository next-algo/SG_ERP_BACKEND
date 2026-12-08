using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class AreaService : IAreaService
    {
        private readonly IAreaRepo _areaRepository;
        private readonly IMapper _mapper;

        public AreaService(IAreaRepo areaRepository, IMapper mapper)
        {
            _areaRepository = areaRepository;
            _mapper = mapper;
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _areaRepository.CheckCodeAvailability(code);
        }

        public async Task<IEnumerable<AreaVM>> GetAll(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<AreaVM>>(await _areaRepository.GetAll(queryParameters));
        }

        public async Task<string?> GetNextCode()
        {
            return await _areaRepository.GetNextCode();
        }

        public async Task<AreaVM?> Insert(AreaVM entity)
        {
            return _mapper.Map<AreaVM>(await _areaRepository.Insert(_mapper.Map<Area>(entity)));
        }

        public async Task<int> InsertOrUpdate(AreaDVM area)
        {
            var entity = _mapper.Map<Area>(area);

            if (area.AreaStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _areaRepository.InsertOrUpdate(entity);
        }

        public async Task<AreaVM?> Update(AreaVM entity)
        {
            return _mapper.Map<AreaVM>(await _areaRepository.Update(_mapper.Map<Area>(entity)));
        }
    }
}
