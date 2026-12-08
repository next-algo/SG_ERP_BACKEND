using ERP.Repository.Model.Domain;

namespace ERP.Repository
{
    /// <summary>
    /// Pure persistence for the generic Notification center — no SignalR here.
    /// (The live push happens at the Controller layer, which is the only layer
    /// that can see UsersHub; ERP.Repository/ERP.Service don't reference ERP.)
    /// </summary>
    public interface INotificationRepo
    {
        Task<Notification> Insert(Notification entity);

        /// <summary>One SaveChanges for many rows — used for broadcasts (e.g. NotifyHR)
        /// so notifying N users costs one round-trip, not N.</summary>
        Task<List<Notification>> InsertMany(List<Notification> entities);

        /// <summary>The login account (AspNetUsers.Id) linked to this employee, or null if unlinked.</summary>
        Task<string?> ResolveUserIdForEmployee(int masterEmployeeId);

        /// <summary>Every login account whose role is HR-level (Admin / Super Admin / SADMIN).</summary>
        Task<List<string>> ResolveHRUserIds();

        Task<(IEnumerable<Notification> List, int TotalCount, int UnreadCount)> GetForUser(string userId, bool unreadOnly, int skip, int pageCount);
        Task MarkAsRead(int id, string userId);
        Task MarkAllAsRead(string userId);
    }
}
