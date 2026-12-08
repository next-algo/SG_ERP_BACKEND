using ERP.Common;

namespace ERP.Service.Services.HR
{
    public interface IHRPolicyService
    {
        Task<HRPolicyVM> Insert(HRPolicyVM entity);
        Task<HRPolicyVM> Update(HRPolicyVM entity);
        Task<(IEnumerable<HRPolicyCountVM> List, int TotalCount)> GetAllHRPolicies(QueryParameters queryParameters);
        Task<IEnumerable<HRPolicyVM>> GetActiveHRPolicies();
        Task<HRPolicyVM> GetPolicyForEmployee(int masterEmployeeId);
        Task<List<HRPolicyVM>> GetPoliciesForEmployee(int masterEmployeeId);
        Task<int> AssignPolicy(HRPolicyAssignVM entity);
        Task<IEnumerable<HRPolicyEmployeeAssignmentVM>> GetEmployeeAssignments();

        // ---- Seasonal windows ----
        Task<HRPolicySeasonalWindowVM> InsertSeasonalWindow(HRPolicySeasonalWindowVM entity);
        Task<HRPolicySeasonalWindowVM> UpdateSeasonalWindow(HRPolicySeasonalWindowVM entity);
        Task<IEnumerable<HRPolicySeasonalWindowVM>> GetSeasonalWindows();
    }
}
