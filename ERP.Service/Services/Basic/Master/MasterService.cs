using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.Report;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class MasterService : IMasterService
    {
        private readonly IMasterRepo _masterRepository;
        private readonly IMapper _mapper;

        public MasterService(IMasterRepo masterRepository, IMapper mapper)
        {
            _masterRepository = masterRepository;
            _mapper = mapper;

        }

        public async Task<bool> CheckCodeAvailability(Master Entity)
        {
            return await _masterRepository.CheckCodeAvailability(Entity);
        }

        public async Task<List<dynamic>> GetAll(QueryParameters queryParameters)
        {
            return await _masterRepository.GetAll(queryParameters);
        }

        public async Task<List<dynamic>> GetAllByAdvancedFilters(AccountCodeFilterVM queryParameters)
        {
            return await _masterRepository.GetAllByAdvancedFilters(queryParameters);
        }
        public async Task<List<MasterVM>> GetAllData(QueryParameters queryParameters)
        {
            return _mapper.Map<List<MasterVM>>(await _masterRepository.GetAllData(queryParameters));
        }

        public async Task<MasterVM> Insert(MasterVM entity)
        {
            var _Entity = _mapper.Map<Master>(entity);

            _Entity.CreatedBy = entity.UserName;

            return _mapper.Map<MasterVM>(await _masterRepository.Insert(_Entity));
        }

        public async Task<MasterVM> Update(MasterVM entity)
        {
            var _Entity = _mapper.Map<Master>(entity);

            _Entity.ModifiedBy = entity.UserName;

            return _mapper.Map<MasterVM>(await _masterRepository.Update(_Entity));
        }

        public async Task<int> InsertOrUpdate(MasterDVM master)
        {
            var entity = _mapper.Map<Master>(master);

            if (master.MasterStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            entity.BranchCode = entity.BranchCode.PadLeft(entity.BranchCode.Length + 1, '0');

            return await _masterRepository.InsertOrUpdate(entity);
        }

        public async Task<List<ChartOfAccountVM>> GetAllChartOfAccounts(QueryParameters queryParameters)
        {
            return await _masterRepository.GetAllChartOfAccounts(queryParameters);
        }

        public async Task<string> GetMaxNumber(string BranchCode, string? AccountCode, string Level)
        {
            return await _masterRepository.GetMaxNumber(BranchCode, AccountCode, Level);
        }

        public async Task<bool> AccountDuplicateChecker(string AccountCode)
        {
            return await _masterRepository.AccountDuplicateChecker(AccountCode);
        }
    }
}
