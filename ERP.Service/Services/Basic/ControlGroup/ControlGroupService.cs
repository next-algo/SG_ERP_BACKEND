using ERP.Common;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class ControlGroupService : IControlGroupService
    {
        private readonly IControlGroupRepo _controlGroupRepo;

        public ControlGroupService(IControlGroupRepo controlGroupRepo)
        {
            _controlGroupRepo = controlGroupRepo;
        }

        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            return await _controlGroupRepo.GetAll(queryParameters);
        }

        public async Task<dynamic> GetControlCodes()
        {
            return await _controlGroupRepo.GetControlCodes();
        }

        public async Task<ControlGroupVM?> Get(string code)
        {
            return await _controlGroupRepo.Get(code);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _controlGroupRepo.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _controlGroupRepo.GetNextCode();
        }

        public async Task<ControlGroupVM?> Insert(ControlGroupVM entity)
        {
            return await _controlGroupRepo.Insert(entity);
        }

        public async Task<ControlGroupVM?> Update(ControlGroupVM entity)
        {
            return await _controlGroupRepo.Update(entity);
        }

        public async Task<bool> Delete(string code)
        {
            return await _controlGroupRepo.Delete(code);
        }
    }
}
