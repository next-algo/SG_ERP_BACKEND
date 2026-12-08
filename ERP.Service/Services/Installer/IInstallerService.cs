using ERP.Common;
using ERP.Common.ViewModel.Installer;

namespace ERP.Service.Services.Installer
{
    public interface IInstallerService
    {
        public Task<InstallerHeaderVM> Insert(InstallerHeaderVM Entity);
        public Task<List<InstallerHeaderVM>> Get(QueryParameters queryParameters);
        public Task<InstallerHeaderVM> Update(InstallerHeaderVM Entity);
        //public Task<int[]> GetInstallerStatusCounts(QueryParameters queryParameters);
        public Task<Dictionary<string, int>> GetInstallerStatusCounts(QueryParameters queryParameters);
        public Task<List<InstallerDetailVM>> DailyInstallationReport(QueryParameters queryParameters);
        public Task<List<InstallationComparisionVM>> InstallerAndBranchWiseInstallationComparisonReport(QueryParameters queryParameters);
        public Task<List<dynamic>> InstallerAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode);
        public Task<InstallerHeaderVM?> GetDetails(GetDetailsParameters queryParameters);
        public Task<MonthlySaleComparisonResult> MonthlyInstallerComparisonReport(ItemFilterVM salesFilter);
        public Task<List<dynamic>> SalesVsInstallationReport(QueryParameters queryParameters);
    }
}
