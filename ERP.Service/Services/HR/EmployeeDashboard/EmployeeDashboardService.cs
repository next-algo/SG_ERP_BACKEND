using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services.HR
{
    public class EmployeeDashboardService(IEmployeeDashboardRepo _employeeDashboardRepo) : IEmployeeDashboardService
    {
        private readonly IEmployeeDashboardRepo employeeDashboardRepo = _employeeDashboardRepo;

        public async Task<(IEnumerable<WorkforceEmployeeVM> List, int TotalCount)> GetWorkforceEmployees(WorkforceFilterParameters queryParameters)
        {
            return await employeeDashboardRepo.GetWorkforceEmployees(queryParameters);
        }
    }
}
