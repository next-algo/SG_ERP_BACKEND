using Microsoft.EntityFrameworkCore;

namespace ERP.Repository.Repository
{
    public class SMSTemplateRepo : ISMSTemplateRepo
    {
        private DbContext _dbContext;

        public SMSTemplateRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public SMSTemplate? GetSMSTemplates(string templateName)
        {
            return _dbContext.SMSTemplates.Where(x => x.Name == templateName).FirstOrDefault();
        }
        public async Task<SMSTemplate?> GetSMSTemplatesByName(string templateName)
        {
            return await _dbContext.SMSTemplates.FirstOrDefaultAsync(x => x.Name.Trim().ToUpper() == templateName.Trim().ToUpper());
        }
    }
}
