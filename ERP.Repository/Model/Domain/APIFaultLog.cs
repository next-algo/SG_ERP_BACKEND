namespace ERP.Repository.Model.Domain
{
    public class APIFaultLog
    {
        public int Id { get; set; }
        public string? Username { get; set; }
        public string? API_Url { get; set; }
        public string? ErrorMessage { get; set; }
        public string? Data { get; set; }
        public string? TransactionMode { get; set; }
        public char Status { get; set; }
        public DateTime CreationDate { get; set; } = DateTime.UtcNow;
    }
}
