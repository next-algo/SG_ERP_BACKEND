namespace ERP.Repository
{
    /// <summary>
    /// One browser a user has signed in from. The browser makes its own random key on first use and
    /// sends it with every request; only its SHA-256 hash is kept. The same browser used by two users
    /// is two rows (devices are per user). CreationDate = first seen.
    /// </summary>
    public class UserDevice : BaseEntity
    {
        public int Id { get; set; }

        public string UserId { get; set; } = string.Empty;

        /// <summary>SHA-256 (hex) of the browser's device key.</summary>
        public string DeviceKeyHash { get; set; } = string.Empty;

        /// <summary>Name the user gave on the approval screen, or one made from the browser ("Chrome · Windows"); admin can rename.</summary>
        public string? DeviceName { get; set; }

        /// <summary>UserSecurity.TYPE_* — MOBILE / TABLET / LAPTOP / PC.</summary>
        public string? DeviceType { get; set; }

        /// <summary>Read from the browser's User-Agent — shown next to the user's own name so a false name stands out.</summary>
        public string? Browser { get; set; }
        public string? OS { get; set; }
        public string? Model { get; set; }

        public string? FirstIP { get; set; }
        public string? LastIP { get; set; }
        public DateTime? LastSeen { get; set; }

        /// <summary>UserSecurity.DEVICE_NOT_APPROVED / DEVICE_APPROVED / DEVICE_BLOCKED.</summary>
        public string ApprovalStatus { get; set; } = "N";
        public string? ApprovedBy { get; set; }
        public DateTime? ApprovedAt { get; set; }
    }
}
