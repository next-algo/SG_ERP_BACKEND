using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IPriceChangeRepo
    {
        public Task<PriceChangeHeader> Insert(PriceChangeHeader header);
        public Task<List<PriceChangeHeader>> Get(QueryParameters queryParameters);
        public Task<List<PriceChangeHeader>> GetLocalPrice_CostSheet(QueryParameters queryParameters);
        public Task<List<PriceChangeHeader>> GetTurnoverSheet_CostSheet(QueryParameters queryParameters);
        public Task<PriceChangeHeader> Update(PriceChangeHeader Entity);
        public Task<int> UpdatePriceJob();
        public Task<int> UpdateTurnOverPendingSheetJob();
        public Task<int> UpdatePriceListOnShopifyJob();
        public Task<int> UpdateStockOnShopifyJob();
        public Task<List<string>> TestShopifyConnections();

        public Task<int> InsertOrUpdate(PriceChangeHeader Entity);

        public Task<PriceChangeDetail?> GetItemPriceListByItemCode(string ItemCode, double? SMRate, DateTime TransactionDate);
        public Task<PriceChangeDetail?> GetItemPriceListByItemCode_ForMRP(string ItemCode, double? MRPRate, DateTime TransactionDate);

        #region Cost Sheet
        public Task<PriceChangeHeader> InsertCostSheet(PriceChangeHeader Entity);
        public Task<PriceChangeHeader> UpdateCostSheet(PriceChangeHeader Entity);

        #endregion

        #region Web Sheet
        public Task<PriceChangeHeader> InsertWebSheet(PriceChangeHeader Entity);
        public Task<PriceChangeHeader> UpdateWebSheet(PriceChangeHeader Entity);
        public Task<List<PriceChangeHeader>> GetWebSheet(QueryParameters queryParameters);

        #endregion
    }
}
