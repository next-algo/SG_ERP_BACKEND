using ERP.Common;
using ERP.Common.ViewModel.Header;

namespace ERP.Service.Services
{
    public interface IIncentiveService
    {
        public Task<dynamic> GetIncentiveOfCompany_CategoryWise(IncentiveQueryParameters queryParameters);
        public Task<dynamic> GetIncentiveOfCompany_ItemWise(IncentiveQueryParameters queryParameters);
        public Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_PurchaseWise(IncentiveQueryParameters queryParameters);
        public Task<List<IncentiveOfCompanyDetailVM>> GetIncentiveOfCompany_SaleWise(IncentiveQueryParameters queryParameters);
        public Task<VoucherHeaderVM> InsertAutomatedJVForIncentive(IncentiveAutoJVVM header);
        public Task<VoucherHeaderVM> UpdateAutomatedJVForIncentive(IncentiveAutoJVVM header);

        public Task<List<IncentiveReceivingHeaderJVVM>> GetIncentiveJVs(string companyCode, string status);
        public Task<VoucherHeaderVM> InsertIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header);
        public Task<dynamic> GetIncentiveReceivingJVDetails(int JVEntryId);
        public Task<int> SaveAsDraftIncentiveReceivableJV(IncentiveReceivingHeaderJVVM header);
        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CompanyWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode);
        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveCategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired, string? SeriesCode);
        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_IncentiveTypeWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired);
        public Task<List<IncentiveComparisonReport>> IncentiveComparisonReport_CategoryWise(DateTime FromDate, DateTime ToDate, string CompanyCode, string IncentiveCategory, bool IsAnnualIncentiveRequired);
        public Task<List<IncentiveOfCompanyDetailVM>> GetAllRawData(int HeaderId);
    }
}
