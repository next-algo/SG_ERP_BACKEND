using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IControlGroupRepo
    {
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<dynamic> GetControlCodes();
        public Task<ControlGroupVM?> Get(string code);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<ControlGroupVM?> Insert(ControlGroupVM entity);
        public Task<ControlGroupVM?> Update(ControlGroupVM entity);
        public Task<bool> Delete(string code);
        public Task<string[]> GetControlCodesOfGroups(string[] groupCodes);
    }
}
