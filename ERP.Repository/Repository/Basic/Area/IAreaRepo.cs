using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IAreaRepo
    {
        public Task<int> InsertOrUpdate(Area area);

        public Task<IEnumerable<Area>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Area?> Insert(Area entity);
        public Task<Area?> Update(Area entity);
    }
}
