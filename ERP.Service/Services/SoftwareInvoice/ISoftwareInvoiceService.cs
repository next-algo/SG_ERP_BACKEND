using ERP.Common;
using ERP.Repository;

namespace ERP.Service
{
    public interface ISoftwareInvoiceService
    {
        public Task<SoftwareInvoice> InsertInvoice(SoftwareInvoice model);
        public Task<SoftwareInvoice> UpdateInvoice(SoftwareInvoice Entity);
        public Task<SoftwareInvoiceAlert?> GetPendingInvoiceAlert();
        public Task<dynamic> GetInvoiceList(InvoiceQueryParameters queryParameters);
        public Task<string?> GetInvoiceDueAlert();

    }
}
