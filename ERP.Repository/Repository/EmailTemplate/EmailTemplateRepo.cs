namespace ERP.Repository.Repository
{
    public class EmailTemplateRepo : IEmailTemplateRepo
    {

        private DbContext _dbContext;

        public EmailTemplateRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public EmailTemplate? GetEmailTemplates(string templateName)
        {
            return _dbContext.EmailTemplates.Where(x => x.Name == templateName).FirstOrDefault();
        }
    }
}
