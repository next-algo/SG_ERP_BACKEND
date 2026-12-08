using ERP.Common;

namespace ERP.Service.Services
{
    public interface IVerificationService
    {
        public Task<int> InsertOrUpdate(VerificationDVM verification);

        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<VerificationOfficerVM> Insert(VerificationOfficerVM entity);
        public Task<VerificationOfficerVM> Update(VerificationOfficerVM entity);
    }
}
