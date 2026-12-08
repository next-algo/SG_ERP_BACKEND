using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface ISeriesService
    {
        public Task<int> InsertOrUpdate(SeriesDVM category);

        public Task<dynamic> GetSeriesList(QueryParameters parameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<SeriesVM> Insert(SeriesVM entity);
        public Task<SeriesVM> Update(SeriesVM entity);
        public Task<List<Series>> GetSeriesOfCapacity(string code);
    }
}
