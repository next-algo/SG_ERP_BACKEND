namespace ERP.Repository
{
    /// <summary>
    /// One sign-in. Its Id travels in the JWT (claim "ssid"); every API request checks the session is
    /// still open, so Logout / Block / Single Session take effect at once instead of when the 8-hour
    /// token runs out. CreationDate = signed in.
    /// </summary>
    public class UserLoginSession : BaseEntity
    {
        /// <summary>32 hex characters.</summary>
        public string Id { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;

        /// <summary>Null for a browser that sent no device key (a frontend from before this feature).</summary>
        public int? UserDeviceId { get; set; }

        public string? IP { get; set; }
        public DateTime LastSeen { get; set; }

        public DateTime? EndedAt { get; set; }
        /// <summary>UserSecurity.END_*.</summary>
        public string? EndReason { get; set; }
        public string? EndedBy { get; set; }
    }
}
