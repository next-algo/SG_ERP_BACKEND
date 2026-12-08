using ERP.Common;
using ERP.Common.ViewModel.Installer;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IInstallerRepo
    {
        public Task<InstallerHeader?> Insert(InstallerHeader Entity);
        public Task<InstallerHeader?> Update(InstallerHeader Entity);
        public Task<List<InstallerHeader>?> Get(QueryParameters queryParameters);
        //public Task<int[]> GetInstallerStatusCounts(QueryParameters queryParameters);
        public Task<Dictionary<string, int>> GetInstallerStatusCounts(QueryParameters queryParameters);
        public Task<List<InstallerDetails>> DailyInstallationReport(QueryParameters queryParametersstring);
        public Task<List<InstallationComparisionVM>> InstallerAndBranchWiseInstallationComparisonReport(QueryParameters queryParameters);
        public Task<List<dynamic>> InstallerAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode);
        public Task<InstallerHeader?> GetDetails(GetDetailsParameters queryParameters);
        public Task<MonthlySaleComparisonResult> MonthlyInstallerComparisonReport(ItemFilterVM salesFilter);
        public Task<List<dynamic>> SalesVsInstallationReport(QueryParameters queryParameters);
    }
}
