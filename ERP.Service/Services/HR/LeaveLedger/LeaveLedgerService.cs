using AutoMapper;
using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services.HR
{
    public class LeaveLedgerService : ILeaveLedgerService
    {
        private readonly IMapper _mapper;
        private readonly ILeaveLedgerRepo _leaveLedgerRepo;

        public LeaveLedgerService(IMapper _mapper, ILeaveLedgerRepo _leaveLedgerRepo)
        {
            this._mapper = _mapper;
            this._leaveLedgerRepo = _leaveLedgerRepo;
        }

        public async Task<int> RunYearAllocation(int year, string? userName)
        {
            return await _leaveLedgerRepo.RunYearAllocation(year, userName);
        }

        public Task<LeaveYearInfoVM> GetLeaveYearInfo() => _leaveLedgerRepo.GetLeaveYearInfo();

        public async Task<List<LeaveBalanceVM>> GetBalance(int masterEmployeeId)
        {
            return await _leaveLedgerRepo.GetBalance(masterEmployeeId);
        }

        public async Task<(IEnumerable<LeaveLedgerVM> List, int TotalCount)> GetLedgerEntries(int masterEmployeeId, QueryParameters queryParameters)
        {
            var (list, totalCount) = await _leaveLedgerRepo.GetLedgerEntries(masterEmployeeId, queryParameters);
            return (_mapper.Map<IEnumerable<LeaveLedgerVM>>(list), totalCount);
        }

        public Task<(IEnumerable<LeaveBalanceReportRowVM> List, int TotalCount, LeaveBalanceReportTotalsVM Totals)> GetBalanceReport(LeaveBalanceReportFilterVM filter, QueryParameters queryParameters)
            => _leaveLedgerRepo.GetBalanceReport(filter, queryParameters);

        public Task<LeaveReportFilterOptionsVM> GetReportFilterOptions() => _leaveLedgerRepo.GetReportFilterOptions();

        public Task<LeaveOpeningGridVM> GetOpeningGrid(LeaveOpeningGridParameters parameters) => _leaveLedgerRepo.GetOpeningGrid(parameters);

        public Task<LeaveOpeningSaveResultVM> SaveOpenings(LeaveOpeningSaveVM vm) => _leaveLedgerRepo.SaveOpenings(vm);

        public Task<int> ClearOpenings(string? userName) => _leaveLedgerRepo.ClearOpenings(userName);

        public async Task<LeaveLedgerVM> Adjust(LeaveAdjustVM vm) => _mapper.Map<LeaveLedgerVM>(await _leaveLedgerRepo.Adjust(vm));

        public Task<List<LeaveOpeningHistoryVM>> GetOpeningHistory(int masterEmployeeId) => _leaveLedgerRepo.GetOpeningHistory(masterEmployeeId);
    }
}
