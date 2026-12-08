using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace ERP.Common.ViewModel
{
    // ---- Meta webhook payload (loosely typed - message/status shape varies per type) ----
    public class WhatsappWebhookRootVM
    {
        [JsonProperty("object")]
        public string? Object { get; set; }

        [JsonProperty("entry")]
        public List<WhatsappWebhookEntryVM>? Entry { get; set; }
    }

    public class WhatsappWebhookEntryVM
    {
        public string? Id { get; set; }
        public List<WhatsappWebhookChangeVM>? Changes { get; set; }
    }

    public class WhatsappWebhookChangeVM
    {
        public WhatsappWebhookValueVM? Value { get; set; }
        public string? Field { get; set; }
    }

    public class WhatsappWebhookValueVM
    {
        [JsonProperty("messaging_product")]
        public string? MessagingProduct { get; set; }
        public WhatsappWebhookMetadataVM? Metadata { get; set; }
        public List<JObject>? Contacts { get; set; }
        public List<JObject>? Messages { get; set; }
        public List<JObject>? Statuses { get; set; }
    }

    public class WhatsappWebhookMetadataVM
    {
        [JsonProperty("display_phone_number")]
        public string? DisplayPhoneNumber { get; set; }
        [JsonProperty("phone_number_id")]
        public string? PhoneNumberId { get; set; }
    }

    // ---- Requests our own frontend/controller sends ----
    public class WhatsappSendVM
    {
        public string MobileNumber { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty; // text/template/image/video/audio/document/sticker/location/contacts
        public string? Body { get; set; } // text
        public string? TemplateName { get; set; }
        public string? TemplateLanguage { get; set; } = "ur";
        public List<string>? TemplateBodyParams { get; set; }
        public string? TemplateHeaderImageUrl { get; set; } // public link for the header media
        public string? TemplateHeaderMediaId { get; set; } // or an id from UploadMedia - preferred
        public string? TemplateHeaderType { get; set; } // image/video/document (default image)
        public string? CustomerName { get; set; } // shown in the inbox for system-sent messages
        public string? MediaUrl { get; set; } // for image/video/audio/document/sticker sent by link
        public string? MediaId { get; set; } // for media uploaded via UploadMedia() first - preferred over MediaUrl
        public string? MediaCaption { get; set; }
        public string? MediaFileName { get; set; } // document file name shown to the customer
        public string? ReplyToWamId { get; set; }
        public double? LocationLat { get; set; }
        public double? LocationLng { get; set; }
        public string? LocationName { get; set; }
        public string? BranchCode { get; set; }
    }

    public class WhatsappReactVM
    {
        public string MobileNumber { get; set; } = string.Empty;
        public string TargetWamId { get; set; } = string.Empty;
        public string Emoji { get; set; } = string.Empty;
    }

    // Approved Meta template, flattened for the send form: which variables the body needs and
    // whether the header needs an image.
    public class WhatsappTemplateVM
    {
        public string Name { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string? Category { get; set; }
        public string? HeaderFormat { get; set; } // TEXT/IMAGE/VIDEO/DOCUMENT or null
        public string? HeaderText { get; set; }
        public string? HeaderExampleUrl { get; set; }
        public string BodyText { get; set; } = string.Empty;
        public List<string> BodyExamples { get; set; } = new();
        public int ParamCount { get; set; }
        public string? FooterText { get; set; }
        public List<string> Buttons { get; set; } = new();
    }

    // Connection settings edited from the inbox's Settings panel (stored in GlobalVariables).
    // AccessToken is write-only: GET returns only a hint, and an empty value on save keeps the old token.
    public class WhatsappSettingsVM
    {
        public string? PhoneNumberId { get; set; }
        public string? WabaId { get; set; }
        public string? VerifyToken { get; set; }
        public string? AccessToken { get; set; }
        public string? AccessTokenHint { get; set; }
    }

    public class WhatsappConnectionStatusVM
    {
        public bool TokenValid { get; set; }
        public string? TokenAppId { get; set; }
        public string? TokenAppName { get; set; }
        public DateTime? TokenExpiresAt { get; set; } // null = never expires
        public List<string> TokenScopes { get; set; } = new();
        public string? PhoneDisplayNumber { get; set; }
        public string? PhoneVerifiedName { get; set; }
        public string? PhoneQuality { get; set; }
        public List<string> LinkedApps { get; set; } = new();
        public bool AppLinked { get; set; } // token's app is subscribed to the WABA (receives webhooks)
        public List<string> Problems { get; set; } = new();
    }

    // ---- Customer info panel (right side of a chat) ----
    public class WhatsappCustomerProfileVM
    {
        public string MobileNumber { get; set; } = string.Empty;
        public string? Name { get; set; }          // from the ERP customer record, else WhatsApp name
        public string? FatherName { get; set; }
        public string? CNIC { get; set; }
        public string? Address { get; set; }
        public int MessagesSent { get; set; }
        public int MessagesReceived { get; set; }
        public DateTime? FirstContactAt { get; set; }
        public DateTime? LastIncomingAt { get; set; }
        public double TotalBalance { get; set; }
        public double TotalOverdue { get; set; }
        public List<WhatsappCustomerAccountVM> Accounts { get; set; } = new();
    }

    public class WhatsappCustomerAccountVM
    {
        public string BranchCode { get; set; } = string.Empty;
        public string? BranchName { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public DateTime? SaleDate { get; set; }
        public double SaleAmount { get; set; }
        public double InstallmentAmount { get; set; }
        public int Months { get; set; }
        public double Balance { get; set; }
        public double Overdue { get; set; }        // due till today minus paid (0 when closed / up to date)
        public double? LastPaymentAmount { get; set; }
        public DateTime? LastPaymentDate { get; set; }
        public string? Collector { get; set; }
        public string? Salesman { get; set; }
        public bool IsClosed { get; set; }
    }

    // Saved message staff can drop into the composer ("/shortcut" or the quick-reply panel).
    public class WhatsappQuickReplyVM
    {
        public string? Id { get; set; } // null for a new reply - must be nullable or [ApiController] rejects it as "required"
        public string Shortcut { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }

    // ---- Report ----
    public class WhatsappReportVM
    {
        public WhatsappReportSummaryVM Summary { get; set; } = new();
        public List<WhatsappReportDayVM> Daily { get; set; } = new();
        public List<WhatsappReportTemplateVM> ByTemplate { get; set; } = new();
        public List<WhatsappReportRowVM> Rows { get; set; } = new();
        public List<string> TemplateNames { get; set; } = new(); // for the filter dropdown
    }

    public class WhatsappReportSummaryVM
    {
        public int Sent { get; set; }
        public int Delivered { get; set; }   // delivered or read
        public int Read { get; set; }
        public int Failed { get; set; }
        public int Pending { get; set; }
        public int Replied { get; set; }     // sent messages that got a customer reply
        public int Customers { get; set; }   // distinct numbers messaged
        public int CustomersReplied { get; set; }
        public int IncomingMessages { get; set; }
    }

    public class WhatsappReportDayVM
    {
        public DateTime Date { get; set; }
        public int Sent { get; set; }
        public int Delivered { get; set; }
        public int Read { get; set; }
        public int Failed { get; set; }
        public int Replied { get; set; }
        public int IncomingMessages { get; set; }
    }

    public class WhatsappReportTemplateVM
    {
        public string Name { get; set; } = string.Empty;
        public int Sent { get; set; }
        public int Delivered { get; set; }
        public int Read { get; set; }
        public int Failed { get; set; }
        public int Replied { get; set; }
    }

    public class WhatsappReportRowVM
    {
        public DateTime SentAt { get; set; }
        public string MobileNumber { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public string Message { get; set; } = string.Empty; // template name or message type
        public string? Body { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime? DeliveredAt { get; set; }
        public DateTime? ReadAt { get; set; }
        public DateTime? RepliedAt { get; set; }
        public string? ReplyText { get; set; }
        public string? FailedReason { get; set; }
    }

    public class WhatsappConversationVM
    {
        public string MobileNumber { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public string? LastMessagePreview { get; set; }
        public DateTime? LastMessageAt { get; set; }
        public string? LastMessageType { get; set; }
        public string? LastMessageDirection { get; set; } // IN/OUT - list shows ticks only for OUT
        public string? LastMessageStatus { get; set; }
        public int UnreadCount { get; set; }
        public List<string> Templates { get; set; } = new(); // templates ever sent to this number - for the chat-list filter
    }

    /// <summary>
    /// One page of the chat list. Search / unread / template filters run in the database, so a
    /// campaign with tens of thousands of chats never has to reach the browser in one go.
    /// </summary>
    public class WhatsappConversationPageVM
    {
        public List<WhatsappConversationVM> Items { get; set; } = new();
        public int Total { get; set; }            // chats matching the current filters
        public int TotalChats { get; set; }       // all chats, unfiltered (header)
        public int UnreadChats { get; set; }      // chats with at least one unread message (Unread tab badge)
        public int UnreadMessages { get; set; }   // unread messages overall (new-message sound)
        public Dictionary<string, int> TemplateChats { get; set; } = new(); // template -> chats sent it (filter dropdown)
    }

    /// <summary>Raw row of the chat-list SQL (DISTINCT ON last message per number).</summary>
    public class WhatsappConversationRow
    {
        public string MobileNumber { get; set; } = string.Empty;
        public string? CustomerName { get; set; }
        public string? Body { get; set; }
        public string? MessageType { get; set; }
        public string? Direction { get; set; }
        public string? Status { get; set; }
        public DateTime CreationDate { get; set; }
        public int UnreadCount { get; set; }
        public int Total { get; set; }
    }
}
