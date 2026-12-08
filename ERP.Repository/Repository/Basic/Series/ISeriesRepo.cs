using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ISeriesRepo
    {
        public Task<int> InsertOrUpdate(Series series);

        public Task<IEnumerable<Series>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Series?> Insert(Series entity);
        public Task<Series?> Update(Series entity);
        public IQueryable<Series> GetSeries(string code);
    }
}
