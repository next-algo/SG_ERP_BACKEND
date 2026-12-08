namespace ERP.Repository
{
    public class Alert
    {
        public int Id { get; set; }
        public string? ToEmailAddress { get; set; }
        public string? ToPhoneNumber { get; set; }
        public string? CCEmailAddress { get; set; }
        public string? Subject { get; set; }
        public string? Message { get; set; }
        public string? TemplateName { get; set; }
        public string? TemplatePath { get; set; }
        public string? TemplateBodyParams { get; set; }
        public string? Status { get; set; }
        public DateTime CreationDate { get; set; }

    }
}
