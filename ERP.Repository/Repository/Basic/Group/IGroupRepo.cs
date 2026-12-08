using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IGroupRepo
    {
        public Task<int> InsertOrUpdate(Group group);
        public Task<dynamic> GetAll(QueryParameters queryParameters);
    }
}
