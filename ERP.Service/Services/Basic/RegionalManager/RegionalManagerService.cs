using AutoMapper;
using ERP.Common;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class RegionalManagerService : IRegionalManagerService
    {
        private readonly IRegionalManagerRepo _regionalManagerRepo;
        private readonly IMapper _mapper;

        public RegionalManagerService(IRegionalManagerRepo regionalManagerRepo, IMapper mapper)
        {
            _regionalManagerRepo = regionalManagerRepo;
            _mapper = mapper;
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _regionalManagerRepo.CheckCodeAvailability(code);
        }

        public async Task<dynamic> GetAll(QueryParameters parameters)
        {
            return _mapper.Map<IEnumerable<RegionalManagerVM>>(await _regionalManagerRepo.GetAll(parameters));
        }

        public async Task<string?> GetNextCode()
        {
            return await _regionalManagerRepo.GetNextCode();
        }

        public async Task<RegionalManagerVM> Insert(RegionalManagerVM entity)
        {
            return _mapper.Map<RegionalManagerVM>(await _regionalManagerRepo.Insert(_mapper.Map<RegionalManager>(entity)));
        }

        public async Task<RegionalManagerVM> Update(RegionalManagerVM entity)
        {
            return _mapper.Map<RegionalManagerVM>(await _regionalManagerRepo.Update(_mapper.Map<RegionalManager>(entity)));
        }

        public async Task<int> InsertOrUpdate(RegionalManagerDVM RegionalManager)
        {
            var entity = _mapper.Map<RegionalManager>(RegionalManager);

            if (RegionalManager.RegionalManagerStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _regionalManagerRepo.InsertOrUpdate(entity);
        }

    }
}
