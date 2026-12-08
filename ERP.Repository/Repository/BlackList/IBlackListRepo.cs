using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IBlackListRepo
    {
        public Task<IEnumerable<BlackListNumber>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string? MobileNumber);
        public Task<BlackListNumber?> Insert(BlackListNumber entity);
        public Task<BlackListNumber?> Update(BlackListNumber entity);
        public Task<dynamic> CheckMobileNumber(string? MobileNumber);
        public Task<dynamic> CheckMobileNumberBranchWise(string? MobileNumber, string? BranchCode);
    }
}
