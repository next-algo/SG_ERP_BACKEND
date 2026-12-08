using ERP.Repository;
using ERP.Repository.Repository;
using ERP.Service.Services;
using Newtonsoft.Json;

namespace ERP.BackendJobs.Email
{
    public class EmailJob : IEmailJob
    {
        private readonly IAlertRepo _alertRepository;
        private readonly IExternalSystemRepo _externalSystemRepository;
        private readonly IEmailService _emailService;

        public EmailJob(IAlertRepo alertRepository, IExternalSystemRepo externalSystemRepository, IEmailService emailService)
        {
            _alertRepository = alertRepository;
            _externalSystemRepository = externalSystemRepository;
            _emailService = emailService;
        }

        public void SendEmails()
        {
            try
            {
                var externalSystem = _externalSystemRepository.GetExternalSystem(Common.ExternalSystem.Email);
                var emailAlerts = _alertRepository.GetPendingAlerts();

                foreach (var item in emailAlerts)
                {
                    item.Status = SendEmail(item, externalSystem);
                }


                #region Update Email Status

                foreach (var item in emailAlerts)
                {
                    var response = _alertRepository.UpdateAlert(item);
                }

                #endregion

            }

            catch (Exception)
            {

            }
        }

        private string SendEmail(Alert emailAlerts, ExternalSystem externalSystem)
        {
            var data = JsonConvert.DeserializeObject<Dictionary<string, string>>(emailAlerts.TemplateBodyParams);
            var template = File.ReadAllText(emailAlerts.TemplatePath);
            var emailBody = _emailService.ProcessTemplate(template, data);

            var toEmails = emailAlerts.ToEmailAddress != null ? emailAlerts.ToEmailAddress.Split(';').ToList() : new List<string>();
            var ccEmails = emailAlerts.CCEmailAddress != null ? emailAlerts.CCEmailAddress.Split(';').ToList() : new List<string>();

            return _emailService.SendEmail(emailAlerts.Subject, emailBody, null, externalSystem.UserName, toEmails, ccEmails, externalSystem.UserName, externalSystem.Password);

        }
    }
}
