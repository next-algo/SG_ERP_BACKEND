using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.DataMigrationModels;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class CommissionService : ICommissionService
    {
        private readonly ICommissionRepo _commissionRepo;
        private readonly IMapper _mapper;
        public CommissionService(ICommissionRepo commissionRepo, IMapper mapper)
        {
            _commissionRepo = commissionRepo;
            _mapper = mapper;
        }

        public async Task<int> InsertOrUpdate(CommissionHeaderDVM Entity)
        {
            var _entity = _mapper.Map<Repository.CommissionHeader>(Entity);

            if (Entity.CommissionStatus == "A")
                _entity.Status = (int)Status.Active;
            else
                _entity.Status = (int)Status.NotActive;

            if (!string.IsNullOrWhiteSpace(Entity.Time?.Trim()))
            {
                var time = TimeSpan.Parse(Entity.Time);
                _entity.TransactionDate = Entity.TransactionDate.Value.Add(time);
                _entity.TransactionDate = _entity.TransactionDate.Value.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours);
            }

            return await _commissionRepo.InsertOrUpdate(_entity);
        }

        public async Task<CommissionHeaderVM> Insert(CommissionHeaderVM Entity)
        {
            var _Entity = _mapper.Map<CommissionHeader>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<CommissionHeaderVM>(await _commissionRepo.Insert(_Entity));
        }


        public async Task<CommissionHeaderVM> Update(CommissionHeaderVM Entity)
        {
            var _Entity = _mapper.Map<CommissionHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<CommissionHeaderVM>(await _commissionRepo.Update(_Entity));
        }

        public async Task<List<CommissionHeaderVM>> Get(QueryParameters queryParameters)
        {
            return _mapper.Map<List<CommissionHeaderVM>>(await _commissionRepo.Get(queryParameters));
        }
    }
}
