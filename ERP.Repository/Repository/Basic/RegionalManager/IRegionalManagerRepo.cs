using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IRegionalManagerRepo
    {
        public Task<int> InsertOrUpdate(RegionalManager regionalManager);

        public Task<IEnumerable<RegionalManager>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<RegionalManager?> Insert(RegionalManager entity);
        public Task<RegionalManager?> Update(RegionalManager entity);
    }
}
