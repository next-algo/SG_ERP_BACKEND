namespace ERP.Repository
{
    /// <summary>
    /// A sign-in held at a device that is not approved (Device Lock on). The waiting screen shows a
    /// 6-digit code; the admin types that code to find and approve exactly this request. The waiting
    /// screen polls with a secret ticket and is signed in once approved. Code and ticket are stored
    /// only as hashes. CreationDate = asked.
    /// </summary>
    public class DeviceApprovalRequest : BaseEntity
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;
        public int UserDeviceId { get; set; }

        public string CodeHash { get; set; } = string.Empty;
        public string TicketHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }

        /// <summary>UserSecurity.REQUEST_*.</summary>
        public string RequestStatus { get; set; } = "P";

        /// <summary>What the user typed on the waiting screen.</summary>
        public string? DeviceName { get; set; }
        public string? DeviceType { get; set; }

        public string? IP { get; set; }

        public string? DecidedBy { get; set; }
        public DateTime? DecidedAt { get; set; }
    }
}
