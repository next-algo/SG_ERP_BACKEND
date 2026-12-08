using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class CollectorService : ICollectorService
    {
        private readonly ICollectorRepo _collectorRepository;
        private readonly IMapper _mapper;

        public CollectorService(ICollectorRepo collectorRepository, IMapper mapper)
        {
            _collectorRepository = collectorRepository;
            _mapper = mapper;
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _collectorRepository.CheckCodeAvailability(code);
        }

        public async Task<IEnumerable<CollectorVM>> GetAll(QueryParameters queryParameters)
        {
            return _mapper.Map<IEnumerable<CollectorVM>>(await _collectorRepository.GetAll(queryParameters));
        }

        public async Task<string?> GetNextCode()
        {
            return await _collectorRepository.GetNextCode();
        }

        public async Task<CollectorVM?> Insert(CollectorVM entity)
        {
            return _mapper.Map<CollectorVM>(await _collectorRepository.Insert(_mapper.Map<Collector>(entity)));
        }

        public async Task<CollectorVM?> Update(CollectorVM entity)
        {
            return _mapper.Map<CollectorVM>(await _collectorRepository.Update(_mapper.Map<Collector>(entity)));
        }

        public async Task<int> InsertOrUpdate(CollectorDVM collector)
        {
            var entity = _mapper.Map<Collector>(collector);

            if (collector.CollectorStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _collectorRepository.InsertOrUpdate(entity);
        }


    }
}
