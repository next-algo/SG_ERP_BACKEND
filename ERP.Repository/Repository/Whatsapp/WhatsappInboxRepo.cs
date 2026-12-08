using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository.Repository
{
    public class WhatsappInboxRepo : IWhatsappInboxRepo
    {
        private readonly DbContext _dbContext;

        public WhatsappInboxRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<WhatsappMessage> InsertMessage(WhatsappMessage message)
        {
            // PKT wall-clock like the rest of the ERP; inbound rows arrive with Meta's time already
            // converted to PKT by the service, so only fill it when missing.
            if (message.CreationDate == default) message.CreationDate = _DateTime.Now();
            await _dbContext.WhatsappMessages.AddAsync(message);
            await _dbContext.SaveChangesAsync();
            return message;
        }

        public async Task<WhatsappMessage?> GetByWamId(string wamId)
        {
            return await _dbContext.WhatsappMessages.FirstOrDefaultAsync(x => x.WamId == wamId);
        }

        public async Task UpdateStatusByWamId(string wamId, string status, DateTime timestamp, string? failedReason = null)
        {
            var message = await _dbContext.WhatsappMessages.FirstOrDefaultAsync(x => x.WamId == wamId);
            if (message == null)
                return;

            // Webhooks can arrive out of order - never step back from Read/Failed to an earlier state.
            var rank = new Dictionary<string, int> { ["Queued"] = 0, ["Sent"] = 1, ["Delivered"] = 2, ["Read"] = 3, ["Failed"] = 4 };
            if (rank.TryGetValue(message.Status ?? "", out var cur) && rank.TryGetValue(status, out var next) && next < cur && message.Status != "Failed")
                return;

            message.Status = status;
            if (!string.IsNullOrWhiteSpace(failedReason)) message.FailedReason = failedReason;
            if (status == WhatsappMessageStatusInbox.SENT) message.SentAt = timestamp;
            else if (status == WhatsappMessageStatusInbox.DELIVERED) message.DeliveredAt = timestamp;
            else if (status == WhatsappMessageStatusInbox.READ) message.ReadAt = timestamp;

            await _dbContext.SaveChangesAsync();
        }

        /// <summary>
        /// One page of the chat list, newest chat first. Filters and paging run in SQL: after a
        /// campaign there are tens of thousands of chats, and sending them all to the browser on
        /// every refresh froze the inbox.
        /// </summary>
        public async Task<WhatsappConversationPageVM> GetConversations(string? search, string? templateName, bool unreadOnly, int skip, int take)
        {
            var term = (search ?? "").Trim();
            var digits = new string(term.Where(char.IsDigit).ToArray());
            if (digits.StartsWith("0")) digits = digits.Substring(1); // "0313..." is stored as "92313..."
            var template = (templateName ?? "").Trim();
            skip = Math.Max(0, skip);
            take = Math.Clamp(take, 1, 200);

            // Empty strings instead of NULL parameters: Npgsql can't infer a type for "@p IS NULL".
            var rows = await _dbContext.Database.SqlQuery<WhatsappConversationRow>($@"
                WITH last AS (
                    SELECT DISTINCT ON (""MobileNumber"") ""MobileNumber"", left(""Body"", 200) AS ""Body"",
                           ""MessageType"", ""Direction"", ""Status"", ""CreationDate""
                    FROM ""WhatsappMessages""
                    ORDER BY ""MobileNumber"", ""CreationDate"" DESC, ""Id"" DESC),
                unread AS (
                    SELECT ""MobileNumber"", count(*)::int AS n FROM ""WhatsappMessages""
                    WHERE ""Direction"" = 'In' AND NOT ""IsReadByStaff"" GROUP BY ""MobileNumber""),
                names AS (
                    SELECT DISTINCT ON (""MobileNumber"") ""MobileNumber"", ""CustomerName"" FROM ""WhatsappMessages""
                    WHERE ""CustomerName"" IS NOT NULL ORDER BY ""MobileNumber"", ""Id"" DESC)
                SELECT l.""MobileNumber"", n.""CustomerName"", l.""Body"", l.""MessageType"", l.""Direction"", l.""Status"",
                       l.""CreationDate"", coalesce(u.n, 0) AS ""UnreadCount"", (count(*) OVER ())::int AS ""Total""
                FROM last l
                LEFT JOIN unread u ON u.""MobileNumber"" = l.""MobileNumber""
                LEFT JOIN names n ON n.""MobileNumber"" = l.""MobileNumber""
                WHERE ({!unreadOnly} OR u.n > 0)
                  AND ({template} = '' OR EXISTS (SELECT 1 FROM ""WhatsappMessages"" t
                                                  WHERE t.""MobileNumber"" = l.""MobileNumber"" AND t.""TemplateName"" = {template}))
                  AND ({term} = ''
                       OR ({digits} <> '' AND l.""MobileNumber"" LIKE '%' || {digits} || '%')
                       OR n.""CustomerName"" ILIKE '%' || {term} || '%')
                ORDER BY l.""CreationDate"" DESC
                OFFSET {skip} LIMIT {take}").ToListAsync();

            // Templates ever sent - only for the numbers on this page
            var numbers = rows.Select(r => r.MobileNumber).ToList();
            var templatePairs = await _dbContext.WhatsappMessages
                .Where(x => numbers.Contains(x.MobileNumber) && x.MessageType == WhatsappInboxMessageType.TEMPLATE && x.TemplateName != null)
                .Select(x => new { x.MobileNumber, x.TemplateName })
                .Distinct()
                .ToListAsync();
            var templatesByNumber = templatePairs
                .GroupBy(x => x.MobileNumber)
                .ToDictionary(g => g.Key, g => g.Select(x => x.TemplateName!).OrderBy(n => n).ToList());

            var page = new WhatsappConversationPageVM
            {
                Items = rows.Select(r => new WhatsappConversationVM
                {
                    MobileNumber = r.MobileNumber,
                    CustomerName = r.CustomerName,
                    LastMessagePreview = r.Body ?? r.MessageType,
                    LastMessageAt = r.CreationDate,
                    LastMessageType = r.MessageType,
                    LastMessageDirection = r.Direction,
                    LastMessageStatus = r.Status,
                    UnreadCount = r.UnreadCount,
                    Templates = templatesByNumber.TryGetValue(r.MobileNumber, out var t) ? t : new List<string>()
                }).ToList(),
                Total = rows.FirstOrDefault()?.Total ?? 0,
            };

            // Header / tab / dropdown numbers - cheap aggregate queries
            page.TotalChats = await _dbContext.WhatsappMessages.Select(x => x.MobileNumber).Distinct().CountAsync();
            var unreadQuery = _dbContext.WhatsappMessages.Where(x => x.Direction == WhatsappMessageDirection.IN && !x.IsReadByStaff);
            page.UnreadMessages = await unreadQuery.CountAsync();
            page.UnreadChats = await unreadQuery.Select(x => x.MobileNumber).Distinct().CountAsync();
            page.TemplateChats = (await _dbContext.WhatsappMessages
                    .Where(x => x.MessageType == WhatsappInboxMessageType.TEMPLATE && x.TemplateName != null)
                    .GroupBy(x => x.TemplateName!)
                    .Select(g => new { Name = g.Key, Chats = g.Select(x => x.MobileNumber).Distinct().Count() })
                    .ToListAsync())
                .ToDictionary(x => x.Name, x => x.Chats);

            // An offset past the end returns no rows (and so no window count) - keep the total
            if (page.Items.Count == 0 && skip > 0)
                page.Total = skip;
            return page;
        }

        public async Task<List<WhatsappMessage>> GetMessages(string mobileNumber, int page, int pageSize)
        {
            return await _dbContext.WhatsappMessages
                .Where(x => x.MobileNumber == mobileNumber)
                .OrderByDescending(x => x.CreationDate)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        /// <summary>
        /// This month's numbers for the inbox header. With a template: only messages sent with that
        /// template, and only replies from the customers who were sent it.
        /// </summary>
        public async Task<Dictionary<string, int>> GetMonthlyStats(int year, int month, string? templateName = null)
        {
            var from = new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc);
            var to = from.AddMonths(1);

            var outboundQuery = _dbContext.WhatsappMessages
                .Where(x => x.Direction == WhatsappMessageDirection.OUT && x.CreationDate >= from && x.CreationDate < to);
            if (!string.IsNullOrWhiteSpace(templateName))
                outboundQuery = outboundQuery.Where(x => x.MessageType == WhatsappInboxMessageType.TEMPLATE && x.TemplateName == templateName);

            // Counted in SQL - loading every outbound row (with its raw payload) here took seconds
            // once a campaign had sent tens of thousands of messages.
            var byStatus = await outboundQuery
                .GroupBy(x => x.Status)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Status ?? "", x => x.Count);
            int Count(params string[] statuses) => statuses.Sum(s => byStatus.TryGetValue(s, out var n) ? n : 0);

            var inboundQuery = _dbContext.WhatsappMessages
                .Where(x => x.Direction == WhatsappMessageDirection.IN && x.CreationDate >= from && x.CreationDate < to);
            if (!string.IsNullOrWhiteSpace(templateName))
                inboundQuery = inboundQuery.Where(x => outboundQuery.Select(o => o.MobileNumber).Contains(x.MobileNumber));
            var inboundCount = await inboundQuery.CountAsync();

            // Keys are already camelCase (Dictionary<string,TValue> keys pass through the JSON
            // serializer verbatim - they don't get the property-casing policy applied to them).
            return new Dictionary<string, int>
            {
                ["totalSent"] = byStatus.Values.Sum(),
                ["delivered"] = Count(WhatsappMessageStatusInbox.DELIVERED, WhatsappMessageStatusInbox.READ),
                ["read"] = Count(WhatsappMessageStatusInbox.READ),
                ["failed"] = Count(WhatsappMessageStatusInbox.FAILED),
                ["pending"] = Count(WhatsappMessageStatusInbox.QUEUED, WhatsappMessageStatusInbox.SENT),
                ["received"] = inboundCount,
            };
        }

        public async Task<List<WhatsappMessage>> GetMessagesBetween(DateTime fromUtc, DateTime toUtc, string? direction = null, IEnumerable<string>? mobileNumbers = null)
        {
            var query = _dbContext.WhatsappMessages.AsNoTracking()
                .Where(x => x.CreationDate >= fromUtc && x.CreationDate < toUtc);
            if (direction != null) query = query.Where(x => x.Direction == direction);
            if (mobileNumbers != null)
            {
                var numbers = mobileNumbers.ToList();
                query = query.Where(x => numbers.Contains(x.MobileNumber));
            }
            return await query.OrderBy(x => x.CreationDate).ToListAsync();
        }

        public async Task MarkConversationRead(string mobileNumber)
        {
            var unread = await _dbContext.WhatsappMessages
                .Where(x => x.MobileNumber == mobileNumber && x.Direction == WhatsappMessageDirection.IN && !x.IsReadByStaff)
                .ToListAsync();

            foreach (var m in unread)
                m.IsReadByStaff = true;

            await _dbContext.SaveChangesAsync();
        }
    }
}
