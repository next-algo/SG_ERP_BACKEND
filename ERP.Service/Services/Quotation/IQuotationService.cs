using ERP.Common;
using ERP.Common.ViewModel.Header;

namespace ERP.Service.Services
{
    public interface IQuotationService
    {
        public Task<QuotationHeaderVM> Insert(QuotationHeaderVM Entity);
        public Task<List<QuotationHeaderVM>> Get(QueryParameters queryParameters);
        public Task<QuotationHeaderVM> Update(QuotationHeaderVM Entity);
    }
}
