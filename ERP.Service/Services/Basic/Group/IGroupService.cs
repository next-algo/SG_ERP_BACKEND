using ERP.Common;

namespace ERP.Service.Services
{
    public interface IGroupService
    {
        public Task<int> InsertOrUpdate(GroupDVM group);
        public Task<dynamic> GetAll(QueryParameters queryParameters);
    }
}
