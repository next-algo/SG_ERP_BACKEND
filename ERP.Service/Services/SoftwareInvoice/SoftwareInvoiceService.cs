using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;

namespace ERP.Service
{
    public class SoftwareInvoiceService : ISoftwareInvoiceService
    {
        private readonly ISoftwareInvoiceRepo _softwareInvoiceRepo;

        public SoftwareInvoiceService(ISoftwareInvoiceRepo softwareInvoiceRepo)
        {
            _softwareInvoiceRepo = softwareInvoiceRepo;
        }
        public async Task<SoftwareInvoice> InsertInvoice(SoftwareInvoice model)
        {
            return await _softwareInvoiceRepo.InsertInvoice(model);
        }
        public async Task<SoftwareInvoice> UpdateInvoice(SoftwareInvoice Entity)
        {
            return await _softwareInvoiceRepo.UpdateInvoice(Entity);
        }
        public async Task<SoftwareInvoiceAlert?> GetPendingInvoiceAlert()
        {
            return await _softwareInvoiceRepo.GetPendingInvoiceAlert();
        }
        public async Task<dynamic> GetInvoiceList(InvoiceQueryParameters queryParameters)
        {
            return await _softwareInvoiceRepo.GetInvoiceList(queryParameters);
        }

        public async Task<string?> GetInvoiceDueAlert()
        {
            return await _softwareInvoiceRepo.GetInvoiceDueAlert();
        }
    }
}
