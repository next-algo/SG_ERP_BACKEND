using ERP.Common;

namespace ERP.Service.Services
{
    public interface IControlGroupService
    {
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<dynamic> GetControlCodes();
        public Task<ControlGroupVM?> Get(string code);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<ControlGroupVM?> Insert(ControlGroupVM entity);
        public Task<ControlGroupVM?> Update(ControlGroupVM entity);
        public Task<bool> Delete(string code);
    }
}
