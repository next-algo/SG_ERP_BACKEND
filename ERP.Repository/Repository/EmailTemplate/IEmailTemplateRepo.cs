namespace ERP.Repository.Repository
{
    public interface IEmailTemplateRepo
    {
        EmailTemplate? GetEmailTemplates(string templateName);
    }
}
