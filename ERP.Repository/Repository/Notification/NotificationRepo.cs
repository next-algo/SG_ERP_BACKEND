using ERP.Common;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    public class NotificationRepo(DbContext dbContext) : INotificationRepo
    {
        public async Task<Notification> Insert(Notification entity)
        {
            entity.CreationDate = DateTime.UtcNow;
            await dbContext.Notifications.AddAsync(entity);
            await dbContext.SaveChangesAsync();
            return entity;
        }

        public async Task<List<Notification>> InsertMany(List<Notification> entities)
        {
            var _now = DateTime.UtcNow;
            foreach (var entity in entities)
                entity.CreationDate = _now;

            await dbContext.Notifications.AddRangeAsync(entities);
            await dbContext.SaveChangesAsync();
            return entities;
        }

        public async Task<string?> ResolveUserIdForEmployee(int masterEmployeeId)
        {
            return await dbContext.Users
                .AsNoTracking()
                .Where(x => x.MasterEmployeeId == masterEmployeeId)
                .Select(x => x.Id)
                .FirstOrDefaultAsync();
        }

        public async Task<List<string>> ResolveHRUserIds()
        {
            // HR notifications go to HR-role users only; Admin / Super Admin don't handle leaves.
            // IRole is the role the user logs in with (it goes into the JWT and is what
            // User Management edits). AspNetUserRoles only holds the role picked at
            // creation and is never updated, so it listed ~340 "Admin" users on prod.
            return await dbContext.Users
                .AsNoTracking()
                .Where(x => x.IRole != null && x.IRole.Name == Roles.HR)
                .Select(x => x.Id)
                .ToListAsync();
        }

        public async Task<(IEnumerable<Notification> List, int TotalCount, int UnreadCount)> GetForUser(string userId, bool unreadOnly, int skip, int pageCount)
        {
            var _query = dbContext.Notifications.AsNoTracking().Where(x => x.UserId == userId);

            var _unreadCount = await _query.CountAsync(x => !x.IsRead);

            if (unreadOnly)
                _query = _query.Where(x => !x.IsRead);

            var _totalCount = await _query.CountAsync();

            var _list = await _query
                .OrderByDescending(x => x.CreationDate)
                .Skip(skip)
                .Take(pageCount)
                .ToListAsync();

            return (_list, _totalCount, _unreadCount);
        }

        public async Task MarkAsRead(int id, string userId)
        {
            // Scoped to the caller's own userId so one user can't mark another's notification read.
            var _entity = await dbContext.Notifications.FirstOrDefaultAsync(x => x.Id == id && x.UserId == userId);
            if (_entity == null || _entity.IsRead)
                return;

            _entity.IsRead = true;
            _entity.ReadDate = DateTime.UtcNow;
            await dbContext.SaveChangesAsync();
        }

        public async Task MarkAllAsRead(string userId)
        {
            var _now = DateTime.UtcNow;

            // Set-based — no need to load rows just to flip one column on each.
            await dbContext.Notifications
                .Where(x => x.UserId == userId && !x.IsRead)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(n => n.IsRead, true)
                    .SetProperty(n => n.ReadDate, _now));
        }
    }
}
