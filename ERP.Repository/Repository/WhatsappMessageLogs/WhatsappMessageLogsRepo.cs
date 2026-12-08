using ERP.Common;
using ERP.Common.Helper;
using Microsoft.EntityFrameworkCore;
using System.Linq.Dynamic.Core;

namespace ERP.Repository.Repository
{
    public class WhatsappMessageLogsRepo : IWhatsappMessageLogsRepo
    {
        private DbContext _dbContext;

        public WhatsappMessageLogsRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<WhatsappMessageLog>> GetWhatsappMessagesList(QueryParameters queryParameters, int status)
        {
            IQueryable<WhatsappMessageLog> _query = _dbContext.WhatsappMessageLogs.Include(x => x.Branch);

            if (status != 0)
            {
                _query = _query.Where(x => x.Status == status);
            }

            if (queryParameters.OrderBy != "null")
            {
                _query = _query
                .OrderBy(queryParameters.FindSortOrder());
            }

            if (queryParameters.HasQuery())
            {
                queryParameters.Search = queryParameters.Search.ToLower();

                _query = _query.Where(x =>
                    x.MobileNumber.ToLower().Contains(queryParameters.Search) ||
                    x.AccountCode.ToLower().Contains(queryParameters.Search) ||
                    x.CustomerName.ToLower().Contains(queryParameters.Search)
                );
            }

            GlobalVariables.TotalCount = await _query.CountAsync();

            return await _query
              .Skip(queryParameters.Skip)
               .Take(queryParameters.PageCount)
               .AsNoTracking()
               .ToListAsync();
        }

        public async Task<List<WhatsappMessageLog>> GetWhatsAppMessagesInQueue(string Subject)
        {
            var pendingWhatsappMessages = await _dbContext.WhatsappMessageLogs
                .Where(x =>
                    x.Status == WhatsappMessageStatus.IN_QUEUE &&
                    x.Subject == Subject)
                .ToListAsync();

            foreach (var message in pendingWhatsappMessages)
                message.Status = WhatsappMessageStatus.IN_PROCESS;

            await _dbContext.SaveChangesAsync();

            return pendingWhatsappMessages;
        }

        public async Task UpdateWhatsappMessageStatus(WhatsappMessageLog Message, int Status)
        {
            var existingMessage = await _dbContext.WhatsappMessageLogs
                .FirstOrDefaultAsync(x => x.Id == Message.Id);

            existingMessage.Status = Status;
            existingMessage.Response = Message.Response;
            existingMessage.Attachment = Message.Attachment;

            await _dbContext.SaveChangesAsync();
        }

        public Task Insert(WhatsappMessageLog Message)
        {
            _dbContext.WhatsappMessageLogs.Add(Message);
            return _dbContext.SaveChangesAsync();
        }
    }
}
