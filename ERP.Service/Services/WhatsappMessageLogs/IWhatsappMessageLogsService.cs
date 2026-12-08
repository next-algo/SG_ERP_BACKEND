using ERP.Common;
using ERP.Repository;

namespace ERP.Service
{
    public interface IWhatsappMessageLogsService
    {
        public Task<List<WhatsappMessageLog>> GetWhatsappMessagesList(QueryParameters queryParameters, int status);


        public Task<WhatsappMessageLog> SendComplaintMessageToCustomer(ComplaintVM complaint, string? userName);

        public Task<WhatsappMessageLog> SendComplaintMessageToTechnician(ComplaintVM complaint, string? userName);
    }
}
