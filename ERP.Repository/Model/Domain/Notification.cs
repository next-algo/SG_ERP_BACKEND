using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.Model.Domain
{
    /// <summary>
    /// One notification for one recipient. Deliberately generic so every module
    /// (not just HR) can reuse this same table instead of growing its own:
    ///  - Type is a free-form category (see Common.NotificationType) that drives
    ///    the icon/color on the FE.
    ///  - ReferenceType + ReferenceId are a polymorphic pointer back to whatever
    ///    record triggered it (e.g. Type=LEAVE, ReferenceType="Leave", ReferenceId=17),
    ///    instead of adding a dedicated FK column per module.
    /// A "notify everyone" case is simply one row per recipient, so read/unread
    /// stays a single bool per row — no separate read-receipts table needed.
    /// </summary>
    public class Notification : BaseEntity
    {
        [Key]
        public int Id { get; set; }

        // Recipient — AspNetUsers.Id. Plain string (no FK/nav property), same as
        // CreatedBy/ModifiedBy elsewhere: a loose reference, not a hard constraint.
        public string UserId { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        // null when the notification has nothing to open (e.g. a plain announcement).
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime? ReadDate { get; set; }
    }
}
