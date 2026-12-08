using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IWhatsappMessageLogsRepo
    {
        public Task<List<WhatsappMessageLog>> GetWhatsappMessagesList(QueryParameters queryParameters, int status);

        public Task<List<WhatsappMessageLog>> GetWhatsAppMessagesInQueue(string Subject);

        public Task UpdateWhatsappMessageStatus(WhatsappMessageLog Message, int Status);
        public Task Insert(WhatsappMessageLog Message);
    }
}
