namespace ERP.Repository.Repository
{
    public class AlertRepo : IAlertRepo
    {
        private DbContext _dbContext;

        public AlertRepo(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Alert> GetPendingAlerts()
        {
            return _dbContext.Alerts.Where(x => x.Status == Common.EmailStatus.Pending).Take(Common.Constants.MAX_ALERT_LIMIT).ToList();
        }

        public void SaveAlert(Alert model)
        {
            _dbContext.Alerts.Add(model);
            _dbContext.SaveChanges();
        }

        public void SaveEmailAlertInBulk(List<Alert> models)
        {
            _dbContext.Alerts.AddRangeAsync(models);
            _dbContext.SaveChanges();
        }

        public int UpdateAlert(Alert alert)
        {
            var result = _dbContext.Alerts.Where(i => i.Id == alert.Id).FirstOrDefault();
            result.Status = alert.Status;
            return _dbContext.SaveChanges();
        }
    }
}
