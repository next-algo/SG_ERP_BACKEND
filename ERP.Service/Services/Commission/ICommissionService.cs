using ERP.Common;
using ERP.Common.ViewModel.DataMigrationModels;

namespace ERP.Service.Services
{
    public interface ICommissionService
    {
        public Task<int> InsertOrUpdate(CommissionHeaderDVM Entity);

        public Task<CommissionHeaderVM> Insert(CommissionHeaderVM Entity);
        public Task<CommissionHeaderVM> Update(CommissionHeaderVM Entity);
        public Task<List<CommissionHeaderVM>> Get(QueryParameters queryParameters);

    }
}
