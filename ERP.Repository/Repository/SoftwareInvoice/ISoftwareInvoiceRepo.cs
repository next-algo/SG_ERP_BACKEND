using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ISoftwareInvoiceRepo
    {
        public Task<dynamic> GetInvoiceList(InvoiceQueryParameters queryParameters);
        public Task<SoftwareInvoiceAlert?> GetPendingInvoiceAlert();
        public Task<SoftwareInvoice> InsertInvoice(SoftwareInvoice model);
        public Task<SoftwareInvoice> UpdateInvoice(SoftwareInvoice Entity);
        public Task<string?> GetInvoiceDueAlert();
    }
}
