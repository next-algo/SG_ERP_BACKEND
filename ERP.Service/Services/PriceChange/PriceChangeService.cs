using AutoMapper;
using ERP.Common;
using ERP.Common.ViewModel.PriceChange;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service.Services
{
    public class PriceChangeService : IPriceChangeService
    {
        private readonly IPriceChangeRepo _priceChangeRepo;
        private readonly IMapper _mapper;

        public PriceChangeService(IPriceChangeRepo priceChangeRepo, IMapper mapper)
        {
            _priceChangeRepo = priceChangeRepo;
            _mapper = mapper;
        }
        public async Task<List<PriceChangeHeaderVM>> Get(QueryParameters queryParameters)
        {
            return _mapper.Map<List<PriceChangeHeaderVM>>(await _priceChangeRepo.Get(queryParameters));
        }

        public async Task<PriceChangeHeaderVM> Insert(PriceChangeHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.CreatedBy = Entity.UserName;

            return _mapper.Map<PriceChangeHeaderVM>(await _priceChangeRepo.Insert(_Entity));
        }

        public async Task<PriceChangeHeaderVM> Update(PriceChangeHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<PriceChangeHeaderVM>(await _priceChangeRepo.Update(_Entity));
        }

        public async Task<int> UpdatePriceJob()
        {
            return await _priceChangeRepo.UpdatePriceJob();
        }

        public async Task<int> UpdateTurnOverPendingSheetJob()
        {
            return await _priceChangeRepo.UpdateTurnOverPendingSheetJob();
        }

        public async Task<int> UpdatePriceListOnShopifyJob()
        {
            return await _priceChangeRepo.UpdatePriceListOnShopifyJob();
        }

        public async Task<int> UpdateStockOnShopifyJob()
        {
            return await _priceChangeRepo.UpdateStockOnShopifyJob();
        }

        public async Task<List<string>> TestShopifyConnections()
        {
            return await _priceChangeRepo.TestShopifyConnections();
        }



        public async Task<int> InsertOrUpdate(PriceListDVM Entity)
        {
            var _entity = _mapper.Map<PriceChangeHeader>(Entity);

            if (Entity.PriceListStatus == "A")
                _entity.Status = (int)Common.Status.Active;
            else
                _entity.Status = (int)Common.Status.NotActive;


            if (!string.IsNullOrWhiteSpace(Entity.Time?.Trim()))
            {
                var time = TimeSpan.Parse(Entity.Time);
                _entity.TransactionDate = Entity.TransactionDate.Value.Add(time);
                _entity.TransactionDate = _entity.TransactionDate.AddHours((-1) * TimeZoneInfo.FindSystemTimeZoneById("Pakistan Standard Time").BaseUtcOffset.Hours);
            }

            return await _priceChangeRepo.InsertOrUpdate(_entity);
        }

        public async Task<PriceChangeDetail?> GetItemPriceListByItemCode(string ItemCode, double SMRate, DateTime TransactionDate)
        {
            return await _priceChangeRepo.GetItemPriceListByItemCode(ItemCode, SMRate, TransactionDate);
        }


        #region Cost Sheet
        public async Task<CostSheetHeaderVM> InsertCostSheet(CostSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<CostSheetHeaderVM>(await _priceChangeRepo.InsertCostSheet(_Entity));
        }

        public async Task<CostSheetHeaderVM> UpdateCostSheet(CostSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<CostSheetHeaderVM>(await _priceChangeRepo.UpdateCostSheet(_Entity));
        }
        public async Task<List<CostSheetHeaderVM>> GetCostSheet(QueryParameters queryParameters)
        {
            return _mapper.Map<List<CostSheetHeaderVM>>(await _priceChangeRepo.Get(queryParameters));
        }
        #endregion

        #region Local Cost Sheet
        public async Task<LocalCostSheetHeaderVM> InsertLocalCostSheet(LocalCostSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<LocalCostSheetHeaderVM>(await _priceChangeRepo.InsertCostSheet(_Entity));
        }

        public async Task<LocalCostSheetHeaderVM> UpdateLocalCostSheet(LocalCostSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<LocalCostSheetHeaderVM>(await _priceChangeRepo.UpdateCostSheet(_Entity));
        }
        public async Task<List<LocalCostSheetHeaderVM>> GetLocalCostSheet(QueryParameters queryParameters)
        {
            return _mapper.Map<List<LocalCostSheetHeaderVM>>(await _priceChangeRepo.GetLocalPrice_CostSheet(queryParameters));
        }
        #endregion

        #region Web Sheet
        public async Task<WebSheetHeaderVM> InsertWebSheet(WebSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<WebSheetHeaderVM>(await _priceChangeRepo.InsertWebSheet(_Entity));
        }

        public async Task<WebSheetHeaderVM> UpdateWebSheet(WebSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<WebSheetHeaderVM>(await _priceChangeRepo.UpdateWebSheet(_Entity));
        }
        public async Task<List<WebSheetHeaderVM>> GetWebSheet(QueryParameters queryParameters)
        {
            return _mapper.Map<List<WebSheetHeaderVM>>(await _priceChangeRepo.GetWebSheet(queryParameters));
        }
        #endregion

        #region Turnover Sheet
        public async Task<TurnoverSheetHeaderVM> InsertTurnoverSheet(TurnoverSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<TurnoverSheetHeaderVM>(await _priceChangeRepo.InsertCostSheet(_Entity));
        }

        public async Task<TurnoverSheetHeaderVM> UpdateTurnoverSheet(TurnoverSheetHeaderVM Entity)
        {
            var _Entity = _mapper.Map<PriceChangeHeader>(Entity);

            _Entity.ModifiedBy = Entity.UserName;

            return _mapper.Map<TurnoverSheetHeaderVM>(await _priceChangeRepo.UpdateCostSheet(_Entity));
        }
        public async Task<List<TurnoverSheetHeaderVM>> GetTurnoverSheet(QueryParameters queryParameters)
        {
            return _mapper.Map<List<TurnoverSheetHeaderVM>>(await _priceChangeRepo.GetTurnoverSheet_CostSheet(queryParameters));
        }
        #endregion
    }
}
