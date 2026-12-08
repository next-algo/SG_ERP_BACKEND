using ERP.Common;
using ERP.Common.ViewModel.PriceChange;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface IPriceChangeService
    {
        public Task<PriceChangeHeaderVM> Insert(PriceChangeHeaderVM header);
        public Task<List<PriceChangeHeaderVM>> Get(QueryParameters queryParameters);
        public Task<PriceChangeHeaderVM> Update(PriceChangeHeaderVM Entity);
        public Task<int> UpdatePriceJob();
        public Task<int> UpdateTurnOverPendingSheetJob();
        public Task<int> UpdatePriceListOnShopifyJob();
        public Task<int> UpdateStockOnShopifyJob();
        public Task<List<string>> TestShopifyConnections();
        public Task<int> InsertOrUpdate(PriceListDVM Entity);

        public Task<PriceChangeDetail?> GetItemPriceListByItemCode(string ItemCode, double SMRate, DateTime TransactionDate);


        #region Cost Sheet
        public Task<CostSheetHeaderVM> InsertCostSheet(CostSheetHeaderVM Entity);
        public Task<CostSheetHeaderVM> UpdateCostSheet(CostSheetHeaderVM Entity);
        public Task<List<CostSheetHeaderVM>> GetCostSheet(QueryParameters queryParameters);

        #endregion

        #region Local Cost Sheet
        public Task<LocalCostSheetHeaderVM> InsertLocalCostSheet(LocalCostSheetHeaderVM Entity);
        public Task<LocalCostSheetHeaderVM> UpdateLocalCostSheet(LocalCostSheetHeaderVM Entity);
        public Task<List<LocalCostSheetHeaderVM>> GetLocalCostSheet(QueryParameters queryParameters);

        #endregion

        #region Web Sheet
        public Task<WebSheetHeaderVM> InsertWebSheet(WebSheetHeaderVM Entity);
        public Task<WebSheetHeaderVM> UpdateWebSheet(WebSheetHeaderVM Entity);
        public Task<List<WebSheetHeaderVM>> GetWebSheet(QueryParameters queryParameters);
        #endregion

        #region Turnover Sheet
        public Task<TurnoverSheetHeaderVM> InsertTurnoverSheet(TurnoverSheetHeaderVM Entity);
        public Task<TurnoverSheetHeaderVM> UpdateTurnoverSheet(TurnoverSheetHeaderVM Entity);
        public Task<List<TurnoverSheetHeaderVM>> GetTurnoverSheet(QueryParameters queryParameters);

        #endregion
    }
}
