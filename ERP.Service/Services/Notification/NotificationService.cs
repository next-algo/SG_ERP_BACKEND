using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Model.Domain;

namespace ERP.Service.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IMapper _mapper;
        private readonly INotificationRepo _notificationRepo;

        public NotificationService(IMapper mapper, INotificationRepo notificationRepo)
        {
            _mapper = mapper;
            _notificationRepo = notificationRepo;
        }

        public async Task<(NotificationVM? Notification, string? UserId)> NotifyUser(
            string userId, string type, string title, string message, string? referenceType = null, int? referenceId = null)
        {
            var _entity = await _notificationRepo.Insert(new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                ReferenceType = referenceType,
                ReferenceId = referenceId
            });

            return (_mapper.Map<NotificationVM>(_entity), userId);
        }

        public async Task<(NotificationVM? Notification, string? UserId)> NotifyEmployee(
            int masterEmployeeId, string type, string title, string message, string? referenceType = null, int? referenceId = null)
        {
            var _userId = await _notificationRepo.ResolveUserIdForEmployee(masterEmployeeId);

            // No linked login account — nothing to notify (same gap Leave Approvals hits today).
            if (_userId == null)
                return (null, null);

            return await NotifyUser(_userId, type, title, message, referenceType, referenceId);
        }

        public async Task<List<(NotificationVM Notification, string UserId)>> NotifyHR(
            string type, string title, string message, string? referenceType = null, int? referenceId = null)
        {
            var _hrUserIds = await _notificationRepo.ResolveHRUserIds();

            // One INSERT for every HR user instead of N — an HR pool can be sizeable
            // (every HR-role account), so N sequential round-trips
            // to a remote DB made an unrouted Apply visibly slow.
            var _entities = _hrUserIds.Select(userId => new Notification
            {
                UserId = userId,
                Type = type,
                Title = title,
                Message = message,
                ReferenceType = referenceType,
                ReferenceId = referenceId
            }).ToList();

            var _inserted = await _notificationRepo.InsertMany(_entities);

            return _inserted
                .Select(n => (_mapper.Map<NotificationVM>(n), n.UserId))
                .ToList();
        }

        public async Task<(IEnumerable<NotificationVM> List, int TotalCount, int UnreadCount)> GetMyNotifications(string userId, bool unreadOnly, int skip, int pageCount)
        {
            var (_list, _totalCount, _unreadCount) = await _notificationRepo.GetForUser(userId, unreadOnly, skip, pageCount);
            return (_mapper.Map<IEnumerable<NotificationVM>>(_list), _totalCount, _unreadCount);
        }

        public Task MarkAsRead(int id, string userId) => _notificationRepo.MarkAsRead(id, userId);

        public Task MarkAllAsRead(string userId) => _notificationRepo.MarkAllAsRead(userId);
    }
}
