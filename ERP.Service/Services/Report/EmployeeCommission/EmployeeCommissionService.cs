using ERP.Common;
using ERP.Common.ViewModel;
using ERP.Repository.Repository;
using ERP.Repository.Repository.CashVoucher;

namespace ERP.Service.Services
{
    public class EmployeeCommissionService : IEmployeeCommissionService
    {
        private readonly IHeaderRepo _invHeaderRepo;
        private readonly ITransactionRepo _transactionRepo;
        private readonly ILedgerRepo _ledgerRepo;
        public EmployeeCommissionService(IHeaderRepo dashboardRepository, ITransactionRepo saleDetailRepository, ILedgerRepo cashVoucherRepo)
        {
            _invHeaderRepo = dashboardRepository;
            _transactionRepo = saleDetailRepository;
            _ledgerRepo = cashVoucherRepo;
        }

        public async Task<dynamic> GetEmployeeWisePerformance(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetEmployeeWisePerformance(salesFilter);
        }

        public async Task<dynamic> GetShopWiseEmployeePerformanceComparison(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetShopWiseEmployeePerformanceComparison(salesFilter);
        }

        public async Task<dynamic> GetEmployeeWiseSaleWithMarginNCommission(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetEmployeeWiseSaleWithMarginNCommission(salesFilter);
        }

        public async Task<dynamic> GetEmployeeCommissionSummary(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetEmployeeCommissionSummary(salesFilter);
        }

        public async Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetEmployeeCommissionSummaryForAutomatedJV(salesFilter);
        }

        public async Task<dynamic> GetEmployeeCommissionSummaryForAutomatedJV_BranchWise(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetEmployeeCommissionSummaryForAutomatedJV_BranchWise(salesFilter);
        }

        public async Task<dynamic> GetEmployeeWiseTurnOverComission(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetEmployeeWiseTurnOverComission(salesFilter);
        }

        public async Task<dynamic> GetBranchWiseEmployeeRows(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetBranchWiseEmployeeRows(salesFilter);
        }
        public async Task<List<EmployeeCommissionVM>> GetBranchWiseEmployeeTurnoverRows(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetBranchWiseEmployeeTurnoverRows(salesFilter);
        }
        public async Task<dynamic> GetEmployeeWiseFixCommissionSummary(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetEmployeeWiseFixCommissionSummary(salesFilter);
        }

        public async Task<dynamic> GetItemWiseFixCommission(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetItemWiseFixCommission(salesFilter);
        }

        public async Task<dynamic> GetShopCommissionComparison(ItemFilterVM salesFilter)
        {
            return await _transactionRepo.GetShopCommissionComparison(salesFilter);
        }
    }
}
