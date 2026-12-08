using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using ERP.Repository;
using ERP.Repository.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;

namespace ERP.Service.Services
{
    public class WhatsappInboxService : IWhatsappInboxService
    {
        private readonly IWhatsappInboxRepo _repo;
        private readonly IExternalSystemRepo _externalSystemRepo;
        private readonly IHeaderRepo _headerRepo;
        private static readonly HttpClient _http = new HttpClient();

        public WhatsappInboxService(IWhatsappInboxRepo repo, IExternalSystemRepo externalSystemRepo, IHeaderRepo headerRepo)
        {
            _headerRepo = headerRepo;
            _repo = repo;
            _externalSystemRepo = externalSystemRepo;
        }

        private async Task<(string phoneNumberId, string token)> GetCreds()
        {
            var phoneNumberId = await _externalSystemRepo.GetKeyValue(WA_INBOX.PHONE_NUMBER_ID);
            var token = await _externalSystemRepo.GetKeyValue(WA_INBOX.ACCESS_TOKEN);
            if (string.IsNullOrWhiteSpace(phoneNumberId) || string.IsNullOrWhiteSpace(token))
                throw new Exception("WA_INBOX_PHONE_NUMBER_ID / WA_INBOX_ACCESS_TOKEN not configured in GlobalVariables.");
            return (phoneNumberId, token);
        }

        // Canonical form everywhere (DB, Meta calls, webhook matching): international digits, no '+'.
        // Pakistani local "03XXXXXXXXX" becomes "923XXXXXXXXX" - the same shape Meta's webhook uses
        // for inbound "from", so outbound and inbound rows land in the same conversation.
        public static string NormalizeMsisdn(string? mobileNumber)
        {
            var digits = new string((mobileNumber ?? string.Empty).Where(char.IsDigit).ToArray());
            if (digits.StartsWith("00")) digits = digits.Substring(2);
            if (digits.Length == 11 && digits.StartsWith("0")) return "92" + digits.Substring(1);
            if (digits.Length == 10 && digits.StartsWith("3")) return "92" + digits;
            return digits;
        }

        private static readonly HashSet<string> MetaAllowedAudioTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            "audio/aac", "audio/mp4", "audio/mpeg", "audio/amr", "audio/ogg", "audio/opus"
        };

        private static string ToMetaNumber(string mobileNumber) => NormalizeMsisdn(mobileNumber);

        private async Task<(int statusCode, JObject? body, string raw)> CallGraphApi(string phoneNumberId, string token, object payload)
        {
            var url = $"{WA_INBOX.GRAPH_API_BASE}/{phoneNumberId}/messages";
            using var req = new HttpRequestMessage(HttpMethod.Post, url);
            req.Headers.Add("Authorization", $"Bearer {token}");
            req.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");
            var resp = await _http.SendAsync(req);
            var raw = await resp.Content.ReadAsStringAsync();
            JObject? body = null;
            try { body = JObject.Parse(raw); } catch { }
            return ((int)resp.StatusCode, body, raw);
        }

        public async Task<WhatsappMessage> Send(WhatsappSendVM request)
        {
            var (phoneNumberId, token) = await GetCreds();
            var to = ToMetaNumber(request.MobileNumber);
            object payload;

            switch (request.MessageType)
            {
                case WhatsappInboxMessageType.TEXT:
                    payload = new
                    {
                        messaging_product = "whatsapp",
                        to,
                        type = "text",
                        context = request.ReplyToWamId != null ? new { message_id = request.ReplyToWamId } : null,
                        text = new { body = request.Body }
                    };
                    break;

                case WhatsappInboxMessageType.TEMPLATE:
                    var components = new List<object>();
                    // Header media (image/video/document) - an uploaded media id or a public link.
                    if (!string.IsNullOrWhiteSpace(request.TemplateHeaderMediaId) || !string.IsNullOrWhiteSpace(request.TemplateHeaderImageUrl))
                    {
                        var headerType = (request.TemplateHeaderType ?? "image").ToLowerInvariant();
                        var headerMedia = new Dictionary<string, object>();
                        if (!string.IsNullOrWhiteSpace(request.TemplateHeaderMediaId)) headerMedia["id"] = request.TemplateHeaderMediaId;
                        else headerMedia["link"] = request.TemplateHeaderImageUrl!;
                        if (headerType == "document" && !string.IsNullOrWhiteSpace(request.MediaFileName)) headerMedia["filename"] = request.MediaFileName;
                        var headerParam = new Dictionary<string, object> { ["type"] = headerType, [headerType] = headerMedia };
                        components.Add(new { type = "header", parameters = new object[] { headerParam } });
                    }
                    if (request.TemplateBodyParams != null && request.TemplateBodyParams.Count > 0)
                        components.Add(new { type = "body", parameters = request.TemplateBodyParams.Select(p => (object)new { type = "text", text = p }).ToArray() });

                    payload = new
                    {
                        messaging_product = "whatsapp",
                        to,
                        type = "template",
                        template = new
                        {
                            name = request.TemplateName,
                            language = new { code = request.TemplateLanguage ?? "ur" },
                            components
                        }
                    };
                    break;

                case WhatsappInboxMessageType.IMAGE:
                case WhatsappInboxMessageType.VIDEO:
                case WhatsappInboxMessageType.AUDIO:
                case WhatsappInboxMessageType.DOCUMENT:
                case WhatsappInboxMessageType.STICKER:
                    // Prefer a previously-uploaded media_id (via UploadMedia) over a raw link -
                    // audio/sticker in particular require an id in practice for reliable delivery.
                    // Meta rejects keys a media type doesn't support (e.g. "caption" on audio/sticker),
                    // so only add what each type allows: caption -> image/video/document, filename -> document.
                    var mediaObject = new Dictionary<string, object>();
                    if (!string.IsNullOrWhiteSpace(request.MediaId)) mediaObject["id"] = request.MediaId;
                    else mediaObject["link"] = request.MediaUrl ?? string.Empty;

                    var type = request.MessageType;
                    if (!string.IsNullOrWhiteSpace(request.MediaCaption) &&
                        (type == WhatsappInboxMessageType.IMAGE || type == WhatsappInboxMessageType.VIDEO || type == WhatsappInboxMessageType.DOCUMENT))
                        mediaObject["caption"] = request.MediaCaption;
                    if (!string.IsNullOrWhiteSpace(request.MediaFileName) && type == WhatsappInboxMessageType.DOCUMENT)
                        mediaObject["filename"] = request.MediaFileName;

                    payload = new Dictionary<string, object?>
                    {
                        ["messaging_product"] = "whatsapp",
                        ["to"] = to,
                        ["type"] = request.MessageType,
                        [request.MessageType] = mediaObject
                    };
                    break;

                case WhatsappInboxMessageType.LOCATION:
                    payload = new
                    {
                        messaging_product = "whatsapp",
                        to,
                        type = "location",
                        location = new { latitude = request.LocationLat, longitude = request.LocationLng, name = request.LocationName }
                    };
                    break;

                default:
                    throw new Exception($"Unsupported outbound message type: {request.MessageType}");
            }

            var (statusCode, body, raw) = await CallGraphApi(phoneNumberId, token, payload);
            var wamId = body?["messages"]?[0]?["id"]?.ToString();
            var success = statusCode == 200 && wamId != null;

            var message = new WhatsappMessage
            {
                Direction = WhatsappMessageDirection.OUT,
                MobileNumber = NormalizeMsisdn(request.MobileNumber),
                CustomerName = request.CustomerName,
                BranchCode = request.BranchCode,
                WamId = wamId,
                ReplyToWamId = request.ReplyToWamId,
                MessageType = request.MessageType,
                TemplateName = request.TemplateName,
                Body = request.Body ?? request.MediaCaption
                       ?? (request.MessageType == WhatsappInboxMessageType.TEMPLATE ? await RenderTemplateText(request) : null),
                MediaId = request.MediaId ?? request.TemplateHeaderMediaId,
                MediaLocalPath = request.MediaUrl,
                LocationLat = request.LocationLat,
                LocationLng = request.LocationLng,
                LocationName = request.LocationName,
                Status = success ? WhatsappMessageStatusInbox.SENT : WhatsappMessageStatusInbox.FAILED,
                SentAt = success ? _DateTime.Now() : null,
                RawPayload = raw,
                FailedReason = success ? null : raw
            };

            return await _repo.InsertMessage(message);
        }

        public async Task<(string mediaId, string mimeType, string localPath)> UploadMedia(Stream fileStream, string fileName, string mimeType)
        {
            // Browsers send "audio/mpeg; codecs=..." style values - Meta wants the bare type.
            mimeType = (mimeType ?? string.Empty).Split(';')[0].Trim();

            if (mimeType.StartsWith("audio/") && !MetaAllowedAudioTypes.Contains(mimeType))
                throw new InvalidOperationException($"Audio format '{mimeType}' is not accepted by WhatsApp. Use mp3, aac, ogg (opus), amr or m4a.");

            // Buffer once: the bytes go to Meta AND are kept locally so our own sent media
            // stays viewable in the inbox (Meta never gives outbound media back to us).
            using var buffer = new MemoryStream();
            await fileStream.CopyToAsync(buffer);
            var bytes = buffer.ToArray();

            var (phoneNumberId, token) = await GetCreds();
            var url = $"{WA_INBOX.GRAPH_API_BASE}/{phoneNumberId}/media";

            using var content = new MultipartFormDataContent();
            using var streamContent = new ByteArrayContent(bytes);
            streamContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(mimeType);
            content.Add(streamContent, "file", fileName);
            content.Add(new StringContent("whatsapp"), "messaging_product");
            content.Add(new StringContent(mimeType), "type");

            using var req = new HttpRequestMessage(HttpMethod.Post, url) { Content = content };
            req.Headers.Add("Authorization", $"Bearer {token}");
            var resp = await _http.SendAsync(req);
            var raw = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
                throw new Exception($"Media upload to Meta failed: {raw}");

            var mediaId = JObject.Parse(raw)["id"]?.ToString();
            if (string.IsNullOrEmpty(mediaId))
                throw new Exception($"Media upload to Meta returned no id: {raw}");

            var localName = MediaFileName(mediaId, fileName, mimeType);
            Directory.CreateDirectory(MediaFolder);
            await File.WriteAllBytesAsync(Path.Combine(MediaFolder, localName), bytes);

            return (mediaId, mimeType, $"/Resources/WhatsappMedia/{localName}");
        }

        // ======================= Media storage / serving =======================

        private static string MediaFolder => Path.Combine(Directory.GetCurrentDirectory(), "Resources", "WhatsappMedia");

        private static readonly Dictionary<string, string> MimeExtensions = new(StringComparer.OrdinalIgnoreCase)
        {
            ["image/jpeg"] = ".jpg", ["image/png"] = ".png", ["image/webp"] = ".webp", ["image/gif"] = ".gif",
            ["video/mp4"] = ".mp4", ["video/3gpp"] = ".3gp",
            ["audio/ogg"] = ".ogg", ["audio/mpeg"] = ".mp3", ["audio/mp4"] = ".m4a", ["audio/aac"] = ".aac", ["audio/amr"] = ".amr",
            ["application/pdf"] = ".pdf", ["text/plain"] = ".txt",
            ["application/msword"] = ".doc", ["application/vnd.openxmlformats-officedocument.wordprocessingml.document"] = ".docx",
            ["application/vnd.ms-excel"] = ".xls", ["application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"] = ".xlsx",
            ["application/vnd.ms-powerpoint"] = ".ppt", ["application/vnd.openxmlformats-officedocument.presentationml.presentation"] = ".pptx",
        };

        // "{mediaId}__{original name}" keeps the document's real name recoverable from the path
        // (shown in the chat and used as the download name) without an extra column.
        private static string MediaFileName(string mediaId, string? originalName, string? mimeType)
        {
            var bareMime = (mimeType ?? string.Empty).Split(';')[0].Trim();
            var ext = Path.GetExtension(originalName ?? string.Empty);
            if (string.IsNullOrEmpty(ext)) ext = MimeExtensions.TryGetValue(bareMime, out var e) ? e : ".bin";
            var safe = string.IsNullOrWhiteSpace(originalName) ? null
                : new string(Path.GetFileNameWithoutExtension(originalName).Select(c => char.IsLetterOrDigit(c) || c == '-' || c == '_' || c == ' ' ? c : '_').ToArray()).Trim();
            if (!string.IsNullOrEmpty(safe) && safe.Length > 80) safe = safe.Substring(0, 80);
            return string.IsNullOrEmpty(safe) ? $"{mediaId}{ext}" : $"{mediaId}__{safe}{ext}";
        }

        /// <summary>
        /// Bytes for a message's media. Uses our stored copy when this server has it; otherwise
        /// (e.g. the webhook landed on another server, or the file was cleaned up) re-downloads it
        /// from Meta by media id - Meta keeps media for about 30 days - and caches it.
        /// </summary>
        public async Task<(byte[] bytes, string? mimeType, string fileName)?> GetMediaContent(string wamId)
        {
            var message = await _repo.GetByWamId(wamId);
            if (message == null) return null;

            var localName = message.MediaLocalPath?.Split('/').LastOrDefault();
            if (!string.IsNullOrEmpty(localName))
            {
                var path = Path.Combine(MediaFolder, localName);
                if (File.Exists(path)) return (await File.ReadAllBytesAsync(path), message.MediaMimeType, localName);
            }

            if (string.IsNullOrEmpty(message.MediaId)) return null;
            var cached = Directory.Exists(MediaFolder) ? Directory.GetFiles(MediaFolder, message.MediaId + "*").FirstOrDefault() : null;
            if (cached != null) return (await File.ReadAllBytesAsync(cached), message.MediaMimeType, Path.GetFileName(cached));

            var downloaded = await DownloadFromMeta(message.MediaId);
            if (downloaded == null) return null;
            var name = localName ?? MediaFileName(message.MediaId, null, downloaded.Value.mimeType);
            Directory.CreateDirectory(MediaFolder);
            await File.WriteAllBytesAsync(Path.Combine(MediaFolder, name), downloaded.Value.bytes);
            return (downloaded.Value.bytes, message.MediaMimeType ?? downloaded.Value.mimeType, name);
        }

        private async Task<(byte[] bytes, string? mimeType)?> DownloadFromMeta(string mediaId)
        {
            var (_, token) = await GetCreds();
            using var metaReq = new HttpRequestMessage(HttpMethod.Get, $"{WA_INBOX.GRAPH_API_BASE}/{mediaId}");
            metaReq.Headers.Add("Authorization", $"Bearer {token}");
            var metaResp = await _http.SendAsync(metaReq);
            if (!metaResp.IsSuccessStatusCode) return null;
            var metaJson = JObject.Parse(await metaResp.Content.ReadAsStringAsync());
            var mediaUrl = metaJson["url"]?.ToString();
            if (mediaUrl == null) return null;

            using var fileReq = new HttpRequestMessage(HttpMethod.Get, mediaUrl);
            fileReq.Headers.Add("Authorization", $"Bearer {token}");
            var fileResp = await _http.SendAsync(fileReq);
            if (!fileResp.IsSuccessStatusCode) return null;
            return (await fileResp.Content.ReadAsByteArrayAsync(), metaJson["mime_type"]?.ToString());
        }

        public async Task<WhatsappMessage> React(WhatsappReactVM request)
        {
            var (phoneNumberId, token) = await GetCreds();
            var to = ToMetaNumber(request.MobileNumber);

            var payload = new
            {
                messaging_product = "whatsapp",
                to,
                type = "reaction",
                reaction = new { message_id = request.TargetWamId, emoji = request.Emoji }
            };

            var (statusCode, body, raw) = await CallGraphApi(phoneNumberId, token, payload);
            var wamId = body?["messages"]?[0]?["id"]?.ToString();
            var success = statusCode == 200 && wamId != null;

            var message = new WhatsappMessage
            {
                Direction = WhatsappMessageDirection.OUT,
                MobileNumber = NormalizeMsisdn(request.MobileNumber),
                WamId = wamId,
                MessageType = WhatsappInboxMessageType.REACTION,
                ReactionEmoji = request.Emoji,
                ReactionTargetWamId = request.TargetWamId,
                Status = success ? WhatsappMessageStatusInbox.SENT : WhatsappMessageStatusInbox.FAILED,
                SentAt = success ? _DateTime.Now() : null,
                RawPayload = raw,
                FailedReason = success ? null : raw
            };

            return await _repo.InsertMessage(message);
        }

        public async Task MarkAsRead(string mobileNumber)
        {
            var (phoneNumberId, token) = await GetCreds();

            // Mark every unread inbound message's wamid as read on Meta's side (blue tick for the customer),
            // then flag them read on our side too.
            mobileNumber = NormalizeMsisdn(mobileNumber);
            var messages = await _repo.GetMessages(mobileNumber, 1, 50);
            foreach (var m in messages.Where(x => x.Direction == WhatsappMessageDirection.IN && !x.IsReadByStaff && x.WamId != null))
            {
                var payload = new { messaging_product = "whatsapp", status = "read", message_id = m.WamId };
                await CallGraphApi(phoneNumberId, token, payload);
            }

            await _repo.MarkConversationRead(mobileNumber);
        }

        public Task<WhatsappConversationPageVM> GetConversations(string? search, string? templateName, bool unreadOnly, int skip, int take)
            => _repo.GetConversations(search, templateName, unreadOnly, skip, take);
        public Task<Dictionary<string, int>> GetMonthlyStats(int year, int month, string? templateName = null) => _repo.GetMonthlyStats(year, month, templateName);

        // ======================= Customer info panel =======================

        /// <summary>
        /// Everything staff need beside a chat: the WhatsApp history with this customer.
        /// </summary>
        public async Task<WhatsappCustomerProfileVM> GetCustomerProfile(string mobileNumber)
        {
            var msisdn = NormalizeMsisdn(mobileNumber);
            var profile = new WhatsappCustomerProfileVM { MobileNumber = msisdn };

            // WhatsApp history
            var history = await _repo.GetMessagesBetween(new DateTime(2000, 1, 1), DateTime.Now.AddYears(1), null, new[] { msisdn });
            profile.MessagesSent = history.Count(x => x.Direction == WhatsappMessageDirection.OUT && x.MessageType != WhatsappInboxMessageType.REACTION);
            profile.MessagesReceived = history.Count(x => x.Direction == WhatsappMessageDirection.IN);
            profile.FirstContactAt = history.FirstOrDefault()?.CreationDate;
            profile.LastIncomingAt = history.LastOrDefault(x => x.Direction == WhatsappMessageDirection.IN)?.CreationDate;
            var whatsappName = history.LastOrDefault(x => !string.IsNullOrWhiteSpace(x.CustomerName))?.CustomerName;


            // Open accounts first, then newest sale
            profile.Accounts = profile.Accounts.OrderBy(a => a.IsClosed).ThenByDescending(a => a.SaleDate).ToList();
            profile.TotalBalance = profile.Accounts.Where(a => !a.IsClosed).Sum(a => a.Balance);
            profile.TotalOverdue = profile.Accounts.Sum(a => a.Overdue);
            profile.Name ??= whatsappName;
            return profile;
        }

        // ======================= Quick replies =======================
        // A short list shared by everyone using the inbox, kept as JSON in GlobalVariables
        // (no table needed for a few dozen saved messages).

        public async Task<List<WhatsappQuickReplyVM>> GetQuickReplies()
        {
            var json = await _externalSystemRepo.GetKeyValue(WA_INBOX.QUICK_REPLIES);
            if (string.IsNullOrWhiteSpace(json)) return new();
            try { return JsonConvert.DeserializeObject<List<WhatsappQuickReplyVM>>(json) ?? new(); }
            catch { return new(); }
        }

        public async Task<List<WhatsappQuickReplyVM>> SaveQuickReply(WhatsappQuickReplyVM reply)
        {
            var text = (reply.Text ?? string.Empty).Trim();
            if (text.Length == 0) throw new InvalidOperationException("Write the message to save.");
            var shortcut = new string((reply.Shortcut ?? string.Empty).Trim().TrimStart('/').ToLowerInvariant()
                .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_').ToArray());
            if (shortcut.Length == 0) throw new InvalidOperationException("Give it a shortcut, e.g. /price.");

            var list = await GetQuickReplies();
            if (list.Any(x => x.Shortcut == shortcut && x.Id != reply.Id))
                throw new InvalidOperationException($"/{shortcut} is already used by another quick reply.");

            var existing = string.IsNullOrEmpty(reply.Id) ? null : list.FirstOrDefault(x => x.Id == reply.Id);
            if (existing != null) { existing.Shortcut = shortcut; existing.Text = text; }
            else list.Add(new WhatsappQuickReplyVM { Id = Guid.NewGuid().ToString("N"), Shortcut = shortcut, Text = text });

            list = list.OrderBy(x => x.Shortcut).ToList();
            await _externalSystemRepo.SetKeyValue(WA_INBOX.QUICK_REPLIES, JsonConvert.SerializeObject(list));
            return list;
        }

        public async Task<List<WhatsappQuickReplyVM>> DeleteQuickReply(string id)
        {
            var list = await GetQuickReplies();
            list.RemoveAll(x => x.Id == id);
            await _externalSystemRepo.SetKeyValue(WA_INBOX.QUICK_REPLIES, JsonConvert.SerializeObject(list));
            return list;
        }

        // ======================= Report =======================

        private const string FREE_TEXT_LABEL = "Chat messages (not template)";
        private static readonly TimeSpan PKT_OFFSET = TimeSpan.FromHours(5); // Pakistan has no DST

        // The ERP stores Pakistan wall-clock time (Npgsql legacy timestamp mode treats written values
        // as local time - same convention as _DateTime.Now() everywhere else). Meta sends Unix UTC
        // seconds, so shift them to PKT before saving or they land 5 hours in the past.
        private static DateTime MetaTimeToPkt(string unixSeconds) =>
            DateTime.SpecifyKind(DateTimeOffset.FromUnixTimeSeconds(long.Parse(unixSeconds)).UtcDateTime + PKT_OFFSET, DateTimeKind.Unspecified);
        private static readonly TimeSpan REPLY_WINDOW = TimeSpan.FromDays(7);

        private static bool IsDeliveredOrRead(string status) =>
            status == WhatsappMessageStatusInbox.DELIVERED || status == WhatsappMessageStatusInbox.READ;

        private static bool IsPending(string status) =>
            status == WhatsappMessageStatusInbox.QUEUED || status == WhatsappMessageStatusInbox.SENT;

        /// <summary>
        /// Outbound performance for a date range. fromDate/toDate are Pakistan calendar dates.
        /// A sent message counts as "replied" when the customer wrote back after it - before our
        /// next message to them and within 7 days - so each reply is credited to one message only.
        /// </summary>
        public async Task<WhatsappReportVM> GetReport(DateTime fromDate, DateTime toDate, string? templateName, string? status)
        {
            // Stored times are PKT wall-clock (see MetaTimeToPkt), so calendar dates compare directly.
            var fromUtc = fromDate.Date;
            var toUtc = toDate.Date.AddDays(1);

            var outbound = (await _repo.GetMessagesBetween(fromUtc, toUtc, WhatsappMessageDirection.OUT))
                .Where(x => x.MessageType != WhatsappInboxMessageType.REACTION)
                .ToList();
            var numbers = outbound.Select(x => x.MobileNumber).Distinct().ToList();
            var inboundForReplies = numbers.Count == 0 ? new List<WhatsappMessage>()
                : await _repo.GetMessagesBetween(fromUtc, toUtc + REPLY_WINDOW, WhatsappMessageDirection.IN, numbers);
            var incomingInRange = await _repo.GetMessagesBetween(fromUtc, toUtc, WhatsappMessageDirection.IN);

            var names = inboundForReplies.Concat(incomingInRange).Concat(outbound)
                .Where(x => !string.IsNullOrWhiteSpace(x.CustomerName))
                .GroupBy(x => x.MobileNumber)
                .ToDictionary(g => g.Key, g => g.Last().CustomerName);
            var inboundByNumber = inboundForReplies.GroupBy(x => x.MobileNumber)
                .ToDictionary(g => g.Key, g => g.OrderBy(x => x.CreationDate).ToList());

            // Build one row per sent message, with its reply (if any).
            var rows = new List<(WhatsappMessage Msg, WhatsappReportRowVM Row)>();
            foreach (var group in outbound.GroupBy(x => x.MobileNumber))
            {
                var sent = group.OrderBy(x => x.CreationDate).ToList();
                inboundByNumber.TryGetValue(group.Key, out var replies);
                for (int i = 0; i < sent.Count; i++)
                {
                    var m = sent[i];
                    var windowEnd = m.CreationDate + REPLY_WINDOW;
                    if (i + 1 < sent.Count && sent[i + 1].CreationDate < windowEnd) windowEnd = sent[i + 1].CreationDate;
                    var reply = replies?.FirstOrDefault(r => r.CreationDate > m.CreationDate && r.CreationDate <= windowEnd);

                    rows.Add((m, new WhatsappReportRowVM
                    {
                        SentAt = m.CreationDate,
                        MobileNumber = m.MobileNumber,
                        CustomerName = names.TryGetValue(m.MobileNumber, out var n) ? n : null,
                        Message = m.MessageType == WhatsappInboxMessageType.TEMPLATE ? (m.TemplateName ?? "template") : FREE_TEXT_LABEL,
                        Body = m.Body,
                        Status = m.Status,
                        DeliveredAt = m.DeliveredAt,
                        ReadAt = m.ReadAt,
                        RepliedAt = reply?.CreationDate,
                        ReplyText = reply == null ? null : (reply.Body ?? reply.MessageType),
                        FailedReason = m.FailedReason,
                    }));
                }
            }

            var templateNames = rows.Select(r => r.Row.Message).Distinct().OrderBy(x => x).ToList();

            // Filters
            IEnumerable<(WhatsappMessage Msg, WhatsappReportRowVM Row)> filtered = rows;
            if (!string.IsNullOrWhiteSpace(templateName)) filtered = filtered.Where(r => r.Row.Message == templateName);
            filtered = status switch
            {
                "Read" => filtered.Where(r => r.Msg.Status == WhatsappMessageStatusInbox.READ),
                "Delivered" => filtered.Where(r => r.Msg.Status == WhatsappMessageStatusInbox.DELIVERED),
                "NotRead" => filtered.Where(r => r.Msg.Status == WhatsappMessageStatusInbox.DELIVERED),
                "Failed" => filtered.Where(r => r.Msg.Status == WhatsappMessageStatusInbox.FAILED),
                "Pending" => filtered.Where(r => IsPending(r.Msg.Status)),
                "Replied" => filtered.Where(r => r.Row.RepliedAt != null),
                "NoReply" => filtered.Where(r => r.Row.RepliedAt == null && r.Msg.Status != WhatsappMessageStatusInbox.FAILED),
                _ => filtered,
            };
            var list = filtered.ToList();

            var report = new WhatsappReportVM { TemplateNames = templateNames };
            report.Summary = new WhatsappReportSummaryVM
            {
                Sent = list.Count,
                Delivered = list.Count(r => IsDeliveredOrRead(r.Msg.Status)),
                Read = list.Count(r => r.Msg.Status == WhatsappMessageStatusInbox.READ),
                Failed = list.Count(r => r.Msg.Status == WhatsappMessageStatusInbox.FAILED),
                Pending = list.Count(r => IsPending(r.Msg.Status)),
                Replied = list.Count(r => r.Row.RepliedAt != null),
                Customers = list.Select(r => r.Msg.MobileNumber).Distinct().Count(),
                CustomersReplied = list.Where(r => r.Row.RepliedAt != null).Select(r => r.Msg.MobileNumber).Distinct().Count(),
                IncomingMessages = incomingInRange.Count,
            };

            // Daily series - every day in the range, even empty ones, so the chart has no gaps.
            var byDay = list.GroupBy(r => r.Msg.CreationDate.Date).ToDictionary(g => g.Key, g => g.ToList());
            var inByDay = incomingInRange.GroupBy(x => x.CreationDate.Date).ToDictionary(g => g.Key, g => g.Count());
            for (var day = fromDate.Date; day <= toDate.Date; day = day.AddDays(1))
            {
                byDay.TryGetValue(day, out var dayRows);
                dayRows ??= new();
                report.Daily.Add(new WhatsappReportDayVM
                {
                    Date = day,
                    Sent = dayRows.Count,
                    Delivered = dayRows.Count(r => IsDeliveredOrRead(r.Msg.Status)),
                    Read = dayRows.Count(r => r.Msg.Status == WhatsappMessageStatusInbox.READ),
                    Failed = dayRows.Count(r => r.Msg.Status == WhatsappMessageStatusInbox.FAILED),
                    Replied = dayRows.Count(r => r.Row.RepliedAt != null),
                    IncomingMessages = inByDay.TryGetValue(day, out var c) ? c : 0,
                });
            }

            report.ByTemplate = list.GroupBy(r => r.Row.Message)
                .Select(g => new WhatsappReportTemplateVM
                {
                    Name = g.Key,
                    Sent = g.Count(),
                    Delivered = g.Count(r => IsDeliveredOrRead(r.Msg.Status)),
                    Read = g.Count(r => r.Msg.Status == WhatsappMessageStatusInbox.READ),
                    Failed = g.Count(r => r.Msg.Status == WhatsappMessageStatusInbox.FAILED),
                    Replied = g.Count(r => r.Row.RepliedAt != null),
                })
                .OrderByDescending(x => x.Sent).ToList();

            report.Rows = list.Select(r => r.Row).OrderByDescending(r => r.SentAt).Take(5000).ToList();
            return report;
        }

        // ======================= Connection settings =======================

        public async Task<WhatsappSettingsVM> GetSettings()
        {
            var token = await _externalSystemRepo.GetKeyValue(WA_INBOX.ACCESS_TOKEN);
            return new WhatsappSettingsVM
            {
                PhoneNumberId = await _externalSystemRepo.GetKeyValue(WA_INBOX.PHONE_NUMBER_ID),
                WabaId = await _externalSystemRepo.GetKeyValue(WA_INBOX.WABA_ID),
                VerifyToken = await _externalSystemRepo.GetKeyValue(WA_INBOX.WEBHOOK_VERIFY_TOKEN),
                // Never send the token back - only enough to recognise which one is saved.
                AccessTokenHint = string.IsNullOrWhiteSpace(token) ? null : $"…{token[^6..]}",
            };
        }

        public async Task SaveSettings(WhatsappSettingsVM settings)
        {
            if (!string.IsNullOrWhiteSpace(settings.PhoneNumberId))
                await _externalSystemRepo.SetKeyValue(WA_INBOX.PHONE_NUMBER_ID, settings.PhoneNumberId.Trim());
            if (!string.IsNullOrWhiteSpace(settings.WabaId))
                await _externalSystemRepo.SetKeyValue(WA_INBOX.WABA_ID, settings.WabaId.Trim());
            if (!string.IsNullOrWhiteSpace(settings.VerifyToken))
                await _externalSystemRepo.SetKeyValue(WA_INBOX.WEBHOOK_VERIFY_TOKEN, settings.VerifyToken.Trim());
            if (!string.IsNullOrWhiteSpace(settings.AccessToken))
                await _externalSystemRepo.SetKeyValue(WA_INBOX.ACCESS_TOKEN, settings.AccessToken.Trim());
        }

        private async Task<(bool ok, JObject? body)> GraphGet(string path, string token)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, $"{WA_INBOX.GRAPH_API_BASE}/{path}");
            req.Headers.Add("Authorization", $"Bearer {token}");
            var resp = await _http.SendAsync(req);
            var raw = await resp.Content.ReadAsStringAsync();
            JObject? body = null;
            try { body = JObject.Parse(raw); } catch { }
            return (resp.IsSuccessStatusCode, body);
        }

        private static string GraphError(JObject? body, string fallback) =>
            body?["error"]?["message"]?.ToString() ?? fallback;

        public async Task<WhatsappConnectionStatusVM> CheckConnection()
        {
            var status = new WhatsappConnectionStatusVM();
            var token = await _externalSystemRepo.GetKeyValue(WA_INBOX.ACCESS_TOKEN);
            var phoneNumberId = await _externalSystemRepo.GetKeyValue(WA_INBOX.PHONE_NUMBER_ID);
            var wabaId = await _externalSystemRepo.GetKeyValue(WA_INBOX.WABA_ID);

            if (string.IsNullOrWhiteSpace(token)) { status.Problems.Add("No access token saved."); return status; }

            // 1. Token: valid? which app? expiry? permissions?
            var (tokenOk, tokenBody) = await GraphGet($"debug_token?input_token={Uri.EscapeDataString(token)}", token);
            var data = tokenBody?["data"];
            if (!tokenOk || data == null || data.Value<bool?>("is_valid") != true)
            {
                status.Problems.Add("Access token is invalid or revoked: " + GraphError(tokenBody, data?["error"]?["message"]?.ToString() ?? "unknown error"));
                return status;
            }
            status.TokenValid = true;
            status.TokenAppId = data.Value<string>("app_id");
            status.TokenAppName = data.Value<string>("application");
            var expires = data.Value<long?>("expires_at") ?? 0;
            status.TokenExpiresAt = expires > 0 ? DateTimeOffset.FromUnixTimeSeconds(expires).UtcDateTime : null;
            status.TokenScopes = data["scopes"]?.Select(s => s.ToString()).ToList() ?? new();
            if (!status.TokenScopes.Contains("whatsapp_business_messaging"))
                status.Problems.Add("Token is missing the whatsapp_business_messaging permission - messages can't be sent.");
            if (!status.TokenScopes.Contains("whatsapp_business_management"))
                status.Problems.Add("Token is missing the whatsapp_business_management permission - templates and linking won't work.");
            if (status.TokenExpiresAt != null)
                status.Problems.Add($"Token expires on {status.TokenExpiresAt:dd-MMM-yyyy}. Generate a never-expiring system user token.");

            // 2. Phone number
            if (string.IsNullOrWhiteSpace(phoneNumberId)) status.Problems.Add("Phone Number ID is not set.");
            else
            {
                var (phoneOk, phone) = await GraphGet($"{phoneNumberId}?fields=display_phone_number,verified_name,quality_rating", token);
                if (!phoneOk) status.Problems.Add("Phone number not reachable with this token: " + GraphError(phone, "unknown error"));
                else
                {
                    status.PhoneDisplayNumber = phone?.Value<string>("display_phone_number");
                    status.PhoneVerifiedName = phone?.Value<string>("verified_name");
                    status.PhoneQuality = phone?.Value<string>("quality_rating");
                }
            }

            // 3. Is the token's app subscribed to the WhatsApp account (needed for webhooks)?
            if (string.IsNullOrWhiteSpace(wabaId)) status.Problems.Add("WhatsApp Business Account ID is not set.");
            else
            {
                var (appsOk, apps) = await GraphGet($"{wabaId}/subscribed_apps", token);
                if (!appsOk) status.Problems.Add("Could not read linked apps: " + GraphError(apps, "unknown error"));
                else
                {
                    var linked = ((JArray?)apps?["data"] ?? new JArray())
                        .Select(a => a["whatsapp_business_api_data"])
                        .Where(a => a != null).ToList();
                    status.LinkedApps = linked.Select(a => a!.Value<string>("name") ?? a!.Value<string>("id") ?? "").ToList();
                    status.AppLinked = linked.Any(a => a!.Value<string>("id") == status.TokenAppId);
                    if (!status.AppLinked)
                        status.Problems.Add("This app isn't linked to the WhatsApp account yet, so replies and ticks won't arrive. Use \"Link app\".");
                }
            }
            return status;
        }

        public async Task LinkAppToWhatsappAccount()
        {
            var (_, token) = await GetCreds();
            var wabaId = await _externalSystemRepo.GetKeyValue(WA_INBOX.WABA_ID);
            if (string.IsNullOrWhiteSpace(wabaId))
                throw new InvalidOperationException("Set the WhatsApp Business Account ID first.");

            // Subscribes the token's own app to the WABA - other apps (e.g. a BSP) stay subscribed.
            using var req = new HttpRequestMessage(HttpMethod.Post, $"{WA_INBOX.GRAPH_API_BASE}/{wabaId}/subscribed_apps");
            req.Headers.Add("Authorization", $"Bearer {token}");
            var resp = await _http.SendAsync(req);
            var raw = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
            {
                JObject? body = null;
                try { body = JObject.Parse(raw); } catch { }
                throw new InvalidOperationException(GraphError(body, "WhatsApp refused the link request."));
            }
        }

        /// <summary>
        /// Plain-English reason for a delivery failure reported in Meta's status webhook, with the
        /// error code kept at the end so it can be looked up.
        /// </summary>
        private static string DescribeMetaError(JToken? err)
        {
            if (err == null) return "WhatsApp could not deliver this message.";
            var code = err.Value<int?>("code");
            var title = err.Value<string>("title") ?? err.Value<string>("message");
            var details = err["error_data"]?.Value<string>("details");
            var reason = code switch
            {
                131026 => "Message undeliverable - the number may not be on WhatsApp, may have blocked this business, or may be using an outdated WhatsApp version.",
                131049 => "Not delivered by Meta to protect the customer from too many marketing messages. Try again later.",
                131047 => "More than 24 hours since the customer last messaged - only a template can be sent now.",
                131050 => "The customer has stopped receiving marketing messages from this business.",
                131051 => "This message type isn't supported.",
                131052 => "Media could not be downloaded from the customer's message.",
                131053 => "Media upload failed - the file type or size isn't supported.",
                131031 => "The WhatsApp business account is restricted or locked.",
                131042 => "Payment issue on the WhatsApp business account.",
                131056 => "Too many messages to this number in a short time. Wait and try again.",
                130472 => "Not delivered - the customer is part of a Meta experiment that limits business messages.",
                132000 => "Template values don't match the template (wrong number of values).",
                132001 => "Template not found or not approved in this language.",
                132012 => "A template value is in the wrong format.",
                133010 => "The business phone number isn't registered.",
                _ => title ?? "WhatsApp could not deliver this message.",
            };
            if (!string.IsNullOrWhiteSpace(details) && code is not (131026 or 131049)) reason += $" ({details})";
            return code != null ? $"{reason} [Meta error {code}]" : reason;
        }

        // Approved templates change rarely - keep Meta's list for 10 minutes so every send doesn't refetch it.
        private static List<WhatsappTemplateVM>? _templateCache;
        private static DateTime _templateCacheAt;

        /// <summary>
        /// The text the customer actually receives for a template send: header text, body with the
        /// {{n}} values filled in, and footer - so the inbox shows the real message, not just a name.
        /// </summary>
        private async Task<string?> RenderTemplateText(WhatsappSendVM request)
        {
            try
            {
                if (_templateCache == null || DateTime.UtcNow - _templateCacheAt > TimeSpan.FromMinutes(10))
                {
                    _templateCache = await GetTemplates();
                    _templateCacheAt = DateTime.UtcNow;
                }
                var tpl = _templateCache.FirstOrDefault(t => t.Name == request.TemplateName && t.Language == (request.TemplateLanguage ?? t.Language))
                          ?? _templateCache.FirstOrDefault(t => t.Name == request.TemplateName);
                if (tpl == null) return null;

                var values = request.TemplateBodyParams ?? new List<string>();
                var body = System.Text.RegularExpressions.Regex.Replace(tpl.BodyText, @"\{\{\s*(\d+)\s*\}\}", m =>
                {
                    var i = int.Parse(m.Groups[1].Value) - 1;
                    return i >= 0 && i < values.Count ? values[i] : m.Value;
                });

                var parts = new List<string>();
                if (tpl.HeaderFormat == "TEXT" && !string.IsNullOrWhiteSpace(tpl.HeaderText)) parts.Add($"*{tpl.HeaderText}*");
                parts.Add(body);
                if (!string.IsNullOrWhiteSpace(tpl.FooterText)) parts.Add($"_{tpl.FooterText}_");
                return string.Join("\n\n", parts);
            }
            catch
            {
                return null; // never block a send because the preview text couldn't be built
            }
        }

        public async Task<List<WhatsappTemplateVM>> GetTemplates()
        {
            var (_, token) = await GetCreds();
            var wabaId = await _externalSystemRepo.GetKeyValue(WA_INBOX.WABA_ID);
            if (string.IsNullOrWhiteSpace(wabaId))
                throw new InvalidOperationException("WA_INBOX_WABA_ID not configured in GlobalVariables.");

            var url = $"{WA_INBOX.GRAPH_API_BASE}/{wabaId}/message_templates?fields=name,language,status,category,components&limit=200";
            using var req = new HttpRequestMessage(HttpMethod.Get, url);
            req.Headers.Add("Authorization", $"Bearer {token}");
            var resp = await _http.SendAsync(req);
            var raw = await resp.Content.ReadAsStringAsync();
            if (!resp.IsSuccessStatusCode)
                throw new InvalidOperationException(JObject.Parse(raw)["error"]?["message"]?.ToString() ?? "Could not load templates from WhatsApp.");

            var result = new List<WhatsappTemplateVM>();
            foreach (var t in (JArray?)JObject.Parse(raw)["data"] ?? new JArray())
            {
                if (t.Value<string>("status") != "APPROVED") continue;
                var vm = new WhatsappTemplateVM
                {
                    Name = t.Value<string>("name") ?? string.Empty,
                    Language = t.Value<string>("language") ?? "en",
                    Category = t.Value<string>("category"),
                };
                foreach (var c in (JArray?)t["components"] ?? new JArray())
                {
                    switch (c.Value<string>("type"))
                    {
                        case "HEADER":
                            vm.HeaderFormat = c.Value<string>("format");
                            vm.HeaderText = c.Value<string>("text");
                            vm.HeaderExampleUrl = c["example"]?["header_handle"]?.FirstOrDefault()?.ToString();
                            break;
                        case "BODY":
                            vm.BodyText = c.Value<string>("text") ?? string.Empty;
                            vm.BodyExamples = c["example"]?["body_text"]?.FirstOrDefault()?.Select(x => x.ToString()).ToList() ?? new();
                            break;
                        case "FOOTER":
                            vm.FooterText = c.Value<string>("text");
                            break;
                        case "BUTTONS":
                            vm.Buttons = c["buttons"]?.Select(b => b.Value<string>("text") ?? string.Empty).ToList() ?? new();
                            break;
                    }
                }
                vm.ParamCount = System.Text.RegularExpressions.Regex.Matches(vm.BodyText, @"\{\{\s*(\d+)\s*\}\}")
                    .Select(m => int.Parse(m.Groups[1].Value)).DefaultIfEmpty(0).Max();
                result.Add(vm);
            }
            return result.OrderBy(x => x.Name).ToList();
        }

        public Task<List<WhatsappMessage>> GetMessages(string mobileNumber, int page, int pageSize) => _repo.GetMessages(NormalizeMsisdn(mobileNumber), page, pageSize);

        public string HandleWebhookVerification(string mode, string verifyToken, string challenge)
        {
            var expected = _externalSystemRepo.GetKeyValue(WA_INBOX.WEBHOOK_VERIFY_TOKEN).GetAwaiter().GetResult();
            if (mode == "subscribe" && verifyToken == expected)
                return challenge;
            throw new UnauthorizedAccessException("Webhook verification failed.");
        }

        public async Task<List<(string EventName, object Payload)>> ProcessWebhook(string rawJson)
        {
            var events = new List<(string, object)>();
            var root = JObject.Parse(rawJson);
            var entries = root["entry"] as JArray;
            if (entries == null) return events;

            foreach (var entry in entries)
            {
                var changes = entry["changes"] as JArray;
                if (changes == null) continue;

                foreach (var change in changes)
                {
                    var value = change["value"];
                    if (value == null) continue;

                    var contactName = value["contacts"]?[0]?["profile"]?["name"]?.ToString();

                    // --- Inbound messages (customer -> us) ---
                    var messages = value["messages"] as JArray;
                    if (messages != null)
                    {
                        foreach (var msg in messages)
                        {
                            var saved = await PersistInboundMessage(msg, contactName);
                            if (saved != null)
                                events.Add(("WhatsappMessageReceived", saved));
                        }
                    }

                    // --- Status updates (our outbound message -> sent/delivered/read/failed) ---
                    var statuses = value["statuses"] as JArray;
                    if (statuses != null)
                    {
                        foreach (var st in statuses)
                        {
                            var wamId = st["id"]?.ToString();
                            var status = st["status"]?.ToString();
                            var ts = st["timestamp"]?.ToString();
                            if (wamId == null || status == null) continue;

                            var statusCap = char.ToUpper(status[0]) + status.Substring(1); // sent -> Sent
                            var timestamp = ts != null
                                ? MetaTimeToPkt(ts)
                                : _DateTime.Now();

                            // A "failed" status carries Meta's reason - keep it so the inbox can say why.
                            string? failedReason = null;
                            if (statusCap == WhatsappMessageStatusInbox.FAILED)
                                failedReason = DescribeMetaError(st["errors"]?.FirstOrDefault());

                            await _repo.UpdateStatusByWamId(wamId, statusCap, timestamp, failedReason);
                            events.Add(("WhatsappStatusUpdated", new { wamId, status = statusCap, timestamp, failedReason }));
                        }
                    }
                }
            }

            return events;
        }

        private async Task<WhatsappMessage?> PersistInboundMessage(JToken msg, string? contactName)
        {
            var from = msg["from"]?.ToString();
            var wamId = msg["id"]?.ToString();
            var type = msg["type"]?.ToString();
            var tsRaw = msg["timestamp"]?.ToString();
            if (from == null || wamId == null || type == null) return null;
            // Meta re-delivers a webhook after a failure - never store the same message twice.
            if (await _repo.GetByWamId(wamId) != null) return null;

            var message = new WhatsappMessage
            {
                Direction = WhatsappMessageDirection.IN,
                MobileNumber = from,
                CustomerName = contactName,
                WamId = wamId,
                ReplyToWamId = msg["context"]?["id"]?.ToString(),
                MessageType = type,
                RawPayload = msg.ToString(),
                Status = WhatsappMessageStatusInbox.DELIVERED,
                CreationDate = tsRaw != null ? MetaTimeToPkt(tsRaw) : _DateTime.Now()
            };

            switch (type)
            {
                case "text":
                    message.Body = msg["text"]?["body"]?.ToString();
                    break;
                case "image":
                case "video":
                case "audio":
                case "document":
                case "sticker":
                    message.MediaId = msg[type]?["id"]?.ToString();
                    message.MediaMimeType = msg[type]?["mime_type"]?.ToString();
                    message.Body = msg[type]?["caption"]?.ToString();
                    if (!string.IsNullOrEmpty(message.MediaId))
                        message.MediaLocalPath = await DownloadAndStoreMedia(message.MediaId, message.MediaMimeType, msg[type]?["filename"]?.ToString());
                    break;
                case "location":
                    message.LocationLat = (double?)msg["location"]?["latitude"];
                    message.LocationLng = (double?)msg["location"]?["longitude"];
                    message.LocationName = msg["location"]?["name"]?.ToString();
                    break;
                case "reaction":
                    message.ReactionTargetWamId = msg["reaction"]?["message_id"]?.ToString();
                    message.ReactionEmoji = msg["reaction"]?["emoji"]?.ToString();
                    break;
                case "contacts":
                    message.Body = msg["contacts"]?.ToString();
                    break;
                case "button":
                case "interactive":
                    message.Body = msg["button"]?["text"]?.ToString()
                                    ?? msg["interactive"]?["button_reply"]?["title"]?.ToString()
                                    ?? msg["interactive"]?["list_reply"]?["title"]?.ToString();
                    break;
            }

            return await _repo.InsertMessage(message);
        }

        private async Task<string?> DownloadAndStoreMedia(string mediaId, string? mimeType, string? originalName)
        {
            try
            {
                var downloaded = await DownloadFromMeta(mediaId);
                if (downloaded == null) return null;

                var fileName = MediaFileName(mediaId, originalName, mimeType ?? downloaded.Value.mimeType);
                Directory.CreateDirectory(MediaFolder);
                await File.WriteAllBytesAsync(Path.Combine(MediaFolder, fileName), downloaded.Value.bytes);

                return $"/Resources/WhatsappMedia/{fileName}";
            }
            catch
            {
                return null; // media download best-effort; message row is still saved without it
            }
        }
    }
}
