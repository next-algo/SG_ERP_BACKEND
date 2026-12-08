using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ICommissionRepo
    {
        public Task<int> InsertOrUpdate(CommissionHeader Entity);
        public Task<CommissionHeader> Insert(CommissionHeader Entity);
        public Task<CommissionHeader> Update(CommissionHeader Entity);
        public Task<List<CommissionHeader>> Get(QueryParameters queryParameters);
    }
}
