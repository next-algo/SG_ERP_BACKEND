namespace ERP.Repository.Repository
{
    public interface ISMSTemplateRepo
    {
        public SMSTemplate? GetSMSTemplates(string templateName);
        public Task<SMSTemplate?> GetSMSTemplatesByName(string templateName);
    }
}
