using ERP.Common;

namespace ERP.Service.Services
{
    public interface IControlService
    {
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<ControlVM> Insert(ControlVM entity);
        public Task<ControlVM> Update(ControlVM entity);

        public Task<int> InsertOrUpdate(ControlDVM control);
    }
}
