using AutoMapper;
using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public class InstallerPriceListService : IInstallerPriceListService
    {
        private readonly IInstallerPriceListRepo _installerPriceListRepo;
        private readonly IMapper _mapper;

        public InstallerPriceListService(IInstallerPriceListRepo installerPriceListRepo, IMapper mapper)
        {
            _installerPriceListRepo = installerPriceListRepo;
            _mapper = mapper;
        }

        public async Task<(IEnumerable<InstallerPriceListVM> List, int TotalCount)> GetAll(QueryParameters queryParameters)
        {
            var (list, totalCount) = await _installerPriceListRepo.GetAll(queryParameters);
            return (_mapper.Map<IEnumerable<InstallerPriceListVM>>(list), totalCount);
        }

        public async Task<InstallerPriceListVM?> Insert(InstallerPriceListVM entity)
        {
            var _Entity = _mapper.Map<InstallerPriceList>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<InstallerPriceListVM>(await _installerPriceListRepo.Insert(_Entity));
        }

        public async Task<InstallerPriceListVM?> Update(InstallerPriceListVM entity)
        {
            var _Entity = _mapper.Map<InstallerPriceList>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<InstallerPriceListVM>(await _installerPriceListRepo.Update(_Entity));
        }
    }
}
