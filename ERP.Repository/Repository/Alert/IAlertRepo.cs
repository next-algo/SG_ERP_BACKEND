namespace ERP.Repository.Repository
{
    public interface IAlertRepo
    {
        List<Alert> GetPendingAlerts();

        void SaveAlert(Alert model);

        int UpdateAlert(Alert alerts);

        void SaveEmailAlertInBulk(List<Alert> models);
    }
}
