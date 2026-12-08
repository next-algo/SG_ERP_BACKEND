using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IVerificationRepo
    {
        public Task<int> InsertOrUpdate(Verification verification);

        public Task<IEnumerable<Verification>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Verification?> Insert(Verification entity);
        public Task<Verification?> Update(Verification entity);
    }
}
