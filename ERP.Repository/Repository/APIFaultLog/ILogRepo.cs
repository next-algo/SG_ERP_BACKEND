using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface ILogRepo
    {
        public Task Insert_UserActivityLog(UserActivityLog log);
        public Task<List<UserActivityLog>> GetUserLogs(UserActivityLogQueryVM queryVM);
        public Task<dynamic> GetAPIFaultReport(DateTime From, DateTime To);
        public Task Insert_API_Faults(APIFaultLog log);
        public Task<dynamic> Fault_API_Log_Table_CleaningJob();

    }
}
