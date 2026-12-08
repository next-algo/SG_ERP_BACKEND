using ERP.Common.ViewModel;

namespace ERP.Repository
{
    public interface IWhatsappInboxRepo
    {
        Task<WhatsappMessage> InsertMessage(WhatsappMessage message);
        Task<WhatsappMessage?> GetByWamId(string wamId);
        Task UpdateStatusByWamId(string wamId, string status, DateTime timestamp, string? failedReason = null);
        Task<WhatsappConversationPageVM> GetConversations(string? search, string? templateName, bool unreadOnly, int skip, int take);
        Task<List<WhatsappMessage>> GetMessages(string mobileNumber, int page, int pageSize);
        Task MarkConversationRead(string mobileNumber);
        Task<Dictionary<string, int>> GetMonthlyStats(int year, int month, string? templateName = null);
        Task<List<WhatsappMessage>> GetMessagesBetween(DateTime fromUtc, DateTime toUtc, string? direction = null, IEnumerable<string>? mobileNumbers = null);
    }
}
