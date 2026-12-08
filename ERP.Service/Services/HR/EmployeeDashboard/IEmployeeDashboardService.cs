using ERP.Common;

namespace ERP.Service.Services.HR
{
    public interface IEmployeeDashboardService
    {
        public Task<(IEnumerable<WorkforceEmployeeVM> List, int TotalCount)> GetWorkforceEmployees(WorkforceFilterParameters queryParameters);
    }
}
