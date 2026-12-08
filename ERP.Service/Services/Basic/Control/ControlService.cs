using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class ControlService : IControlService
    {
        private readonly IControlRepo _controlRepository;
        private readonly IMapper _mapper;

        public ControlService(IControlRepo controlRepository, IMapper mapper)
        {
            _controlRepository = controlRepository;
            _mapper = mapper;
        }
        public async Task<dynamic> GetAll(QueryParameters queryParameters)
        {
            return await _controlRepository.GetAll(queryParameters);
        }
        public async Task<ControlVM> Insert(ControlVM entity)
        {
            return _mapper.Map<ControlVM>(await _controlRepository.Insert(_mapper.Map<Control>(entity)));
        }
        public async Task<ControlVM> Update(ControlVM entity)
        {
            return _mapper.Map<ControlVM>(await _controlRepository.Update(_mapper.Map<Control>(entity)));
        }

        public async Task<int> InsertOrUpdate(ControlDVM control)
        {
            var entity = _mapper.Map<Control>(control);

            if (control.ControlStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _controlRepository.InsertOrUpdate(entity);
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _controlRepository.CheckCodeAvailability(code);
        }

        public async Task<string?> GetNextCode()
        {
            return await _controlRepository.GetNextCode();
        }
    }
}
