using ERP.Common;

namespace ERP.Repository
{
    public interface IEmployeeDashboardRepo
    {
        public Task<(IEnumerable<WorkforceEmployeeVM> List, int TotalCount)> GetWorkforceEmployees(WorkforceFilterParameters queryParameters);
    }
}
