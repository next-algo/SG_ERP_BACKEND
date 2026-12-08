namespace ERP.Common
{
    /// <summary>Read model for one notification row (see Notification entity for field meanings).</summary>
    public class NotificationVM
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? ReferenceType { get; set; }
        public int? ReferenceId { get; set; }
        public bool IsRead { get; set; }
        public DateTime CreationDate { get; set; }
    }
}
