using ERP.Common;

namespace ERP.Service.Services
{
    public interface IBlackListService
    {
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string mobileNumber);
        public Task<BlackListVM> Insert(BlackListVM entity);
        public Task<BlackListVM> Update(BlackListVM entity);
        public Task<dynamic> CheckMobileNumber(string? MobileNumber);
        public Task<dynamic> CheckMobileNumberBranchWise(string? MobileNumber, string? BranchCode);
    }
}
