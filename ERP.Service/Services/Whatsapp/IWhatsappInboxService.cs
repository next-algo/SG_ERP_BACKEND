using ERP.Common.ViewModel;
using ERP.Repository;

namespace ERP.Service
{
    public interface IWhatsappInboxService
    {
        Task<WhatsappMessage> Send(WhatsappSendVM request);
        Task<(string mediaId, string mimeType, string localPath)> UploadMedia(Stream fileStream, string fileName, string mimeType);
        Task<WhatsappMessage> React(WhatsappReactVM request);
        Task MarkAsRead(string mobileNumber);
        Task<WhatsappConversationPageVM> GetConversations(string? search, string? templateName, bool unreadOnly, int skip, int take);
        Task<Dictionary<string, int>> GetMonthlyStats(int year, int month, string? templateName = null);
        Task<List<WhatsappTemplateVM>> GetTemplates();
        Task<WhatsappCustomerProfileVM> GetCustomerProfile(string mobileNumber);
        Task<List<WhatsappQuickReplyVM>> GetQuickReplies();
        Task<List<WhatsappQuickReplyVM>> SaveQuickReply(WhatsappQuickReplyVM reply);
        Task<List<WhatsappQuickReplyVM>> DeleteQuickReply(string id);
        Task<(byte[] bytes, string? mimeType, string fileName)?> GetMediaContent(string wamId);
        Task<WhatsappReportVM> GetReport(DateTime fromDate, DateTime toDate, string? templateName, string? status);

        // ---- Connection settings (admin) ----
        Task<WhatsappSettingsVM> GetSettings();
        Task SaveSettings(WhatsappSettingsVM settings);
        Task<WhatsappConnectionStatusVM> CheckConnection();
        Task LinkAppToWhatsappAccount();
        Task<List<WhatsappMessage>> GetMessages(string mobileNumber, int page, int pageSize);

        /// <summary>
        /// Handles Meta's raw webhook JSON: persists inbound messages / status updates.
        /// Returns a list of (eventName, payload) tuples the caller should push over SignalR.
        /// </summary>
        Task<List<(string EventName, object Payload)>> ProcessWebhook(string rawJson);

        string HandleWebhookVerification(string mode, string verifyToken, string challenge);
    }
}
