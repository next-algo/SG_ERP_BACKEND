using ERP.Common.Helper;
using ERP.Repository;
using ERP.Repository.Repository;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Nustache.Core;
using System.Net.Mail;

namespace ERP.Service.Services
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IEmailTemplateRepo _emailTemplateRepository;
        private readonly IAlertRepo _alertRepository;
        private readonly IExternalSystemRepo _externalSystemRepository;

        public EmailService(ILogger<EmailService> logger, IEmailTemplateRepo emailTemplateRepository, IAlertRepo alertRepository, IExternalSystemRepo externalSystemRepository)
        {
            _logger = logger;
            _emailTemplateRepository = emailTemplateRepository;
            _alertRepository = alertRepository;
            _externalSystemRepository = externalSystemRepository;
        }
        public string ProcessTemplate(string template, Dictionary<string, string> data)
        {
            return Render.StringToString(template, data);
        }

        public string SendEmail(string subject, string body, string? fromEmail, string displayName, List<string> toEmails, List<string>? ccEmails, string emailUserName, string emailPassword)
        {
            try
            {
                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient
                {
                    Port = 587,
                    UseDefaultCredentials = false,
                    Host = "smtp.gmail.com",
                    EnableSsl = true
                };

                mail.IsBodyHtml = true;
                mail.From = new MailAddress(emailUserName, displayName);

                foreach (var email in toEmails)
                {
                    mail.To.Add(email);
                }


                mail.Subject = subject;
                mail.Body = body;

                SmtpServer.Credentials = new System.Net.NetworkCredential(emailUserName, emailPassword);

                Task.Run(() =>
                {
                    SmtpServer.Send(mail);
                });

                return Common.EmailStatus.Send;
            }
            catch (Exception ex)
            {
                _logger.LogError(toEmails.FirstOrDefault().ToString() + "[EmailHelper] Failed to send an email." + ex.Message);
                return Common.EmailStatus.Fail;
            }
        }

        public void SendEmail(string toEmailAdrress, string templatename, string templateBodyParams)
        {
            try
            {
                var emailTemplate = _emailTemplateRepository.GetEmailTemplates(templatename);

                if (emailTemplate != null)
                {
                    var emailAlert = new Alert()
                    {
                        Subject = emailTemplate.Subject,
                        ToEmailAddress = toEmailAdrress,
                        TemplateName = emailTemplate.Name,
                        TemplatePath = emailTemplate.Path,
                        TemplateBodyParams = templateBodyParams,
                        Status = Common.EmailStatus.Pending,
                        CreationDate = _DateTime.Now(),
                    };

                    _alertRepository.SaveAlert(emailAlert);
                }
            }
            catch (Exception)
            {

            }
        }

        public void SendEmailNow(string toEmailAdrress, string templatename, string templateBodyParams)
        {
            var emailTemplate = _emailTemplateRepository.GetEmailTemplates(templatename);
            var externalSystem = _externalSystemRepository.GetExternalSystem(Common.ExternalSystem.Email);

            var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(templateBodyParams);
            var template = File.ReadAllText(emailTemplate.Path);
            var emailBody = ProcessTemplate(template, data);

            var toEmails = toEmailAdrress != null ? toEmailAdrress.Split(';').ToList() : new List<string>();

            SendEmail(emailTemplate.Subject, emailBody, null, externalSystem.UserName, toEmails, null, externalSystem.UserName, externalSystem.Password);

        }

    }
}
