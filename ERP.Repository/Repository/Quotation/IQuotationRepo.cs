using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IQuotationRepo
    {
        public Task<Quotation_Header?> Insert(Quotation_Header Entity);
        public Task<Quotation_Header?> Update(Quotation_Header Entity);
        public Task<List<Quotation_Header>?> Get(QueryParameters queryParameters);
    }
}
