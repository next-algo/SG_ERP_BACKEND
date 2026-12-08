using ERP.Repository.Repository;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Nustache.Core;

namespace ERP.Service.Services
{
    public class SMSService : ISMSService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly ISMSTemplateRepo _SMSTemplateRepository;
        private readonly IExternalSystemRepo _externalSystemRepository;

        public SMSService(ILogger<EmailService> logger, ISMSTemplateRepo sMSTemplateRepository, IExternalSystemRepo externalSystemRepository)
        {
            _logger = logger;
            _SMSTemplateRepository = sMSTemplateRepository;
            _externalSystemRepository = externalSystemRepository;
        }

        public void SendSMSNow(string toPhoneNumber, string templatename, string templateBodyParams)
        {
            var _smstemplate = _SMSTemplateRepository.GetSMSTemplates(templatename);
            var _externalSystem = _externalSystemRepository.GetExternalSystem(Common.ExternalSystem.SMS);

            var _data = JsonConvert.DeserializeObject<Dictionary<string, string>>(templateBodyParams);
            var _template = _smstemplate.Description;
            var _smsBody = ProcessTemplate(_template, _data);

            Task.Run(() =>
            {
                SendSMS(_externalSystem.UserName, toPhoneNumber, _smsBody, _externalSystem.Password);
            });
        }
        public string ProcessTemplate(string? template, Dictionary<string, string>? data)
        {
            return Render.StringToString(template, data);
        }
        public string? SendSMS(string? Masking, string toNumber, string MessageText, string? MyPassword)
        {
            using var client = new HttpClient();

            string URI = "https://sendpk.com" +
            "/api/sms.php?" +
            "api_key=" + MyPassword +
            "&sender=" + Masking +
            "&mobile=" + toNumber +
            "&message=" + Uri.UnescapeDataString(MessageText);

            try
            {
                var result = client.Send(new HttpRequestMessage(HttpMethod.Head, URI));
                return result.ToString();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex.Message);
                return ex.Message;
            }
        }
    }
}
