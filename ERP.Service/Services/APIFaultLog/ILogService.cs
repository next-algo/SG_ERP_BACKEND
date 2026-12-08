using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Service
{
    public interface ILogService
    {
        public Task Insert_API_Faults(APIFaultLog log);
        public Task<dynamic> GetAPIFaultReport(DateTime From, DateTime To);

        public Task Insert_UserActivityLog(UserActivityLog log);

        public Task<dynamic> GetUserLogs(UserActivityLogQueryVM queryVM);

        public Task<dynamic> Fault_API_Log_Table_CleaningJob();

    }
}
