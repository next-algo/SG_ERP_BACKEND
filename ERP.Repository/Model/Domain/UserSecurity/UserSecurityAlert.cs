namespace ERP.Repository
{
    /// <summary>
    /// Something the admin should look at: a new device, a sign-in from outside the branch network,
    /// a session replaced from another device, too many devices, a blocked device trying to sign in.
    /// Alerts never stop anyone. CreationDate = raised.
    /// </summary>
    public class UserSecurityAlert : BaseEntity
    {
        public int Id { get; set; }

        /// <summary>UserSecurity.ALERT_*.</summary>
        public string AlertType { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
        public int? UserDeviceId { get; set; }
        public string? IP { get; set; }

        /// <summary>Plain-English details, e.g. which device replaced which.</summary>
        public string? Details { get; set; }

        /// <summary>UserSecurity.ALERT_OPEN / ALERT_REVIEWED.</summary>
        public string ReviewStatus { get; set; } = "O";
        public string? ReviewedBy { get; set; }
        public DateTime? ReviewedAt { get; set; }
    }
}
