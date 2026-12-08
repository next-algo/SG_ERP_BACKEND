namespace ERP.Repository
{
    public class FBRLog
    {
        public DateTime DateTime { get; set; } = DateTime.UtcNow;
        public string? FBRCode { get; set; }
        public string? RetryBy { get; set; }
    }
}
