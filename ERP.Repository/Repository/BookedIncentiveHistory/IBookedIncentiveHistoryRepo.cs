using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IBookedIncentiveHistoryRepo
    {
        public Task<int> Insert(List<IncentiveHistory> Entity);
        public Task<List<IncentiveHistory>> Update(List<IncentiveHistory> Entity, int HeaderId, string ModifiedBy);
        public Task<bool> IsSnapshotAdded(int HeaderId);
        public Task<int> ResyncSnapshotWithJV(int HeaderId, string ModifiedBy);
        public Task<List<IncentiveOfCompanyDetailVM>> GetAllRawData(int HeaderId);
    }
}
