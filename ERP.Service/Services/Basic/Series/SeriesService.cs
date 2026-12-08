using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;
using Microsoft.EntityFrameworkCore;

namespace ERP.Service.Services
{
    public class SeriesService : ISeriesService
    {
        private readonly ISeriesRepo _seriesRepo;
        private readonly IMapper _mapper;

        public SeriesService(ISeriesRepo seriesRepo, IMapper mapper)
        {
            _seriesRepo = seriesRepo;
            _mapper = mapper;
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _seriesRepo.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _seriesRepo.GetNextCode();
        }

        public async Task<dynamic> GetSeriesList(QueryParameters parameters)
        {
            return _mapper.Map<IEnumerable<SeriesVM>>(await _seriesRepo.GetAll(parameters));
        }

        public async Task<SeriesVM> Insert(SeriesVM entity)
        {
            return _mapper.Map<SeriesVM>(await _seriesRepo.Insert(_mapper.Map<Series>(entity)));
        }
        public async Task<SeriesVM> Update(SeriesVM entity)
        {
            return _mapper.Map<SeriesVM>(await _seriesRepo.Update(_mapper.Map<Series>(entity)));
        }
        public async Task<int> InsertOrUpdate(SeriesDVM category)
        {
            var entity = _mapper.Map<Series>(category);

            if (category.SeriesStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _seriesRepo.InsertOrUpdate(entity);
        }
        public async Task<List<Series>> GetSeriesOfCapacity(string code)
        {
            return await _seriesRepo.GetSeries(code).ToListAsync();
        }
    }
}
