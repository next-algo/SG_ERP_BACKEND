using ERP.Common;

namespace ERP.Service.Services.HR
{
    public interface ILeaveLedgerService
    {
        Task<int> RunYearAllocation(int year, string? userName);
        Task<LeaveYearInfoVM> GetLeaveYearInfo();
        Task<List<LeaveBalanceVM>> GetBalance(int masterEmployeeId);
        Task<(IEnumerable<LeaveLedgerVM> List, int TotalCount)> GetLedgerEntries(int masterEmployeeId, QueryParameters queryParameters);

        /// <summary>HR Leave Dashboard's company-wide balance grid, one row per employee for a single leave type.</summary>
        Task<(IEnumerable<LeaveBalanceReportRowVM> List, int TotalCount, LeaveBalanceReportTotalsVM Totals)> GetBalanceReport(LeaveBalanceReportFilterVM filter, QueryParameters queryParameters);
        Task<LeaveReportFilterOptionsVM> GetReportFilterOptions();

        // ---------- Opening balance (HR go-live) + adjustments ----------
        Task<LeaveOpeningGridVM> GetOpeningGrid(LeaveOpeningGridParameters parameters);
        Task<LeaveOpeningSaveResultVM> SaveOpenings(LeaveOpeningSaveVM vm);
        Task<int> ClearOpenings(string? userName);
        Task<LeaveLedgerVM> Adjust(LeaveAdjustVM vm);
        Task<List<LeaveOpeningHistoryVM>> GetOpeningHistory(int masterEmployeeId);
    }
}
