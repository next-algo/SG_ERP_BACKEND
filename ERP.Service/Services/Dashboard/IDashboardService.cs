using ERP.Common;

namespace ERP.Service.Services
{
    public interface IDashboardService
    {
        public Task<List<SaleVM>> GetCCISaleWithAQ(ItemFilterVM salesFilter);
        public Task<SaleMonthWiseVM> GetTotalSaleMonthWise(ItemFilterVM salesFilter);
        public Task<SaleMonthWiseVM> GetTotalSaleMonthWiseCumulative(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetZoneWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTypeWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCompanyWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCategoryWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCapacityWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetSeriesWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetEmployeeWiseSale(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetItemWiseSale(ItemFilterVM salesFilter);

        public Task<List<SaleVM>> GetSale(DateTime from, DateTime to);

        public Task<long> GetSaleSum(DateTime from, DateTime to, string saleType);
        public Task<long> GetSaleCount(DateTime from, DateTime to, string saleType);

        public Task<SaleMonthWiseVM> SaleMonthWise(DateTime From, DateTime To, string SaleType);
        public Task<SaleMonthWiseVM> SaleMonthWiseCumulative(DateTime From, DateTime To, string SaleType);

        public Task<List<SaleVM>> BranchWiseSale(DateTime From, DateTime To, string SaleType, int Count);

        public Task<List<SaleVM>> BranchWiseSaleCount(DateTime From, DateTime To, string SaleType, int Count);

        public Task<List<SaleVM>> TopEmployees(DateTime From, DateTime To, string SaleType, int Count, int SortType);
        public Task<List<SaleVM>> TopEmployeesByCount(DateTime From, DateTime To, string SaleType, int Count, int SortType);

        public Task<List<SaleVM>> TopCompanies(DateTime From, DateTime To, string SaleType, int Count, int SortType);

        public Task<List<SaleVM>> TopCategory(DateTime From, DateTime To, string SaleType, int Count, int SortType);


        #region Margin Dashboard Margin
        public Task<List<SaleVM>> GetCCISaleWithAQWithMargin(ItemFilterVM salesFilter);
        public Task<SaleMonthWiseVM> GetTotalSaleMonthWiseWithMargin(ItemFilterVM salesFilter);
        public Task<SaleMonthWiseVM> GetTotalSaleMonthWiseCumulativeWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSaleAndStockWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetZoneWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTypeWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCategoryWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCompanyWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCapacityWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetSeriesWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetItemWiseSaleWithMargin(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetEmployeeWiseSaleWithMargin(ItemFilterVM salesFilter);
        #endregion


        #region  Complaint VS Sale Dashboard
        public Task<SaleVM> GetSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<SaleMonthWiseVM> GetMonthWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<SaleMonthWiseVM> GetMonthWiseCumulativeSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetBranchWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetTypeWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCategoryWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCompanyWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetCapacityWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetSeriesWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetItemWiseSaleWithComplaint(ItemFilterVM salesFilter);
        public Task<List<SaleVM>> GetComplaintTypeWiseData(ItemFilterVM salesFilter);

        #endregion
    }
}
