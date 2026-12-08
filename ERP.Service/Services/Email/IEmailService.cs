namespace ERP.Service.Services
{
    public interface IEmailService
    {
        public void SendEmailNow(string toEmailAdrress, string templatename, string templateBodyParams);
        public string ProcessTemplate(string template, Dictionary<string, string> data);
        public string SendEmail(string subject, string body, string fromEmail, string displayName, List<string> toEmails, List<string> ccEmails, string emailUserName, string emailPassword);
    }
}
