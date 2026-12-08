using ERP.Common;
using ERP.Repository.Model.Domain.HR;

namespace ERP.Repository
{
    public interface IHRPolicyRepo
    {
        Task<HRPolicy?> Insert(HRPolicy entity);
        Task<HRPolicy?> Update(HRPolicy entity);
        Task<(IEnumerable<HRPolicy> List, int TotalCount, int All, int Active, int Inactive, Dictionary<int, int> AssignedCounts)> GetAllHRPolicies(QueryParameters queryParameters);
        Task<IEnumerable<HRPolicy>> GetActiveHRPolicies();

        /// <summary>The policy in effect for one employee: explicit assignment ?? IsDefault row.</summary>
        Task<HRPolicy?> GetPolicyForEmployee(int masterEmployeeId);

        /// <summary>Everything currently in effect for one employee (ESS "My Policy"): the
        /// resolved base policy, plus a synthesized second entry if a seasonal window
        /// (Ramzan/winter timings...) is overriding shift/grace/offs today.</summary>
        Task<List<HRPolicy>> GetPoliciesForEmployee(int masterEmployeeId);

        /// <summary>Bulk (re)assignment; policyId null clears the assignment (default applies).</summary>
        Task<int> AssignPolicy(int? policyId, List<int> masterEmployeeIds, string? userName);

        /// <summary>All active employees with their assigned + effective policy (assignment screen).</summary>
        Task<IEnumerable<HRPolicyEmployeeAssignmentVM>> GetEmployeeAssignments();

        // ---- Seasonal windows (Ramzan / winter timings ...) ----
        Task<HRPolicySeasonalWindow?> InsertSeasonalWindow(HRPolicySeasonalWindow entity);
        Task<HRPolicySeasonalWindow?> UpdateSeasonalWindow(HRPolicySeasonalWindow entity);
        Task<IEnumerable<HRPolicySeasonalWindow>> GetSeasonalWindows();
    }
}
