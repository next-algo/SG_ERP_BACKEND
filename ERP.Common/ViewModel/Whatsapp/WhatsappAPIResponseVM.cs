namespace ERP.Common.ViewModel
{
    public class WhatsappAPIResponseVM
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;

        // Success Response
        public WhatsappResponseDataVM? Data { get; set; }

        // Error Response
        public Dictionary<string, List<string>>? Errors { get; set; }
    }

    public class WhatsappResponseDataVM
    {
        public long Id { get; set; }
        public string Direction { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
    }

}
