using ERP.Common;
using ERP.Repository.Model.Domain.HR;

namespace ERP.Repository
{
    public interface ILeaveLedgerRepo
    {
        Task<int> RunYearAllocation(int year, string? createdBy);
        Task<int> AllocateForEmployee(int masterEmployeeId, string? createdBy);
        Task<LeaveYearInfoVM> GetLeaveYearInfo();
        Task<List<LeaveBalanceVM>> GetBalance(int masterEmployeeId);
        Task<(IEnumerable<LeaveLedger> List, int TotalCount)> GetLedgerEntries(int masterEmployeeId, QueryParameters queryParameters);

        /// <summary>HR Leave Dashboard's company-wide balance grid, one row per employee for a single leave type.</summary>
        Task<(IEnumerable<LeaveBalanceReportRowVM> List, int TotalCount, LeaveBalanceReportTotalsVM Totals)> GetBalanceReport(LeaveBalanceReportFilterVM filter, QueryParameters queryParameters);
        Task<LeaveReportFilterOptionsVM> GetReportFilterOptions();

        // ---------- Opening balance (HR go-live) + adjustments ----------
        Task<LeaveOpeningGridVM> GetOpeningGrid(LeaveOpeningGridParameters parameters);
        Task<LeaveOpeningSaveResultVM> SaveOpenings(LeaveOpeningSaveVM vm);
        Task<int> ClearOpenings(string? userName);
        Task<LeaveLedger> Adjust(LeaveAdjustVM vm);
        Task<List<LeaveOpeningHistoryVM>> GetOpeningHistory(int masterEmployeeId);
    }
}
