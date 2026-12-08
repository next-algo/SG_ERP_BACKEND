using ERP.Common;

namespace ERP.Service.Services
{
    /// <summary>
    /// Generic notification center — any module calls Notify* to persist a
    /// notification for a recipient. Every Notify* method returns the resolved
    /// UserId alongside the VM so the CALLING CONTROLLER (the only layer that can
    /// see UsersHub — ERP.Service/ERP.Repository don't reference the ERP project)
    /// can push it live over SignalR right after; null UserId (or null result)
    /// means there was nobody to notify (e.g. the employee has no linked login).
    /// </summary>
    public interface INotificationService
    {
        Task<(NotificationVM? Notification, string? UserId)> NotifyUser(
            string userId, string type, string title, string message, string? referenceType = null, int? referenceId = null);

        /// <summary>Resolves the employee's linked login account, then behaves like NotifyUser.</summary>
        Task<(NotificationVM? Notification, string? UserId)> NotifyEmployee(
            int masterEmployeeId, string type, string title, string message, string? referenceType = null, int? referenceId = null);

        /// <summary>Notifies every HR-level user (the same pool unrouted requests fall back to).</summary>
        Task<List<(NotificationVM Notification, string UserId)>> NotifyHR(
            string type, string title, string message, string? referenceType = null, int? referenceId = null);

        Task<(IEnumerable<NotificationVM> List, int TotalCount, int UnreadCount)> GetMyNotifications(string userId, bool unreadOnly, int skip, int pageCount);
        Task MarkAsRead(int id, string userId);
        Task MarkAllAsRead(string userId);
    }
}
