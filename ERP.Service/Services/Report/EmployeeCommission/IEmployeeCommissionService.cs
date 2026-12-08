using ERP.Common;
using ERP.Common.ViewModel;

namespace ERP.Service.Services
{
    public interface IEmployeeCommissionService
    {
        public Task<dynamic> GetEmployeeWiseSaleWithMarginNCommission(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeWisePerformance(ItemFilterVM salesFilter);
        public Task<dynamic> GetShopWiseEmployeePerformanceComparison(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeCommissionSummary(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV_BranchWise(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeWiseTurnOverComission(ItemFilterVM salesFilter);
        public Task<dynamic> GetBranchWiseEmployeeRows(ItemFilterVM salesFilter);
        public Task<List<EmployeeCommissionVM>> GetBranchWiseEmployeeTurnoverRows(ItemFilterVM salesFilter);
        public Task<dynamic> GetEmployeeWiseFixCommissionSummary(ItemFilterVM salesFilter);
        public Task<dynamic> GetItemWiseFixCommission(ItemFilterVM salesFilter);
        public Task<dynamic> GetShopCommissionComparison(ItemFilterVM salesFilter);
    }
}
