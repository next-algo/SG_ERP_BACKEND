using ERP.Common;

namespace ERP.Service.Services
{
    public interface IBankService
    {
        public Task<dynamic> GetList(QueryParameters parameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<BankVM> Insert(BankVM entity);
        public Task<BankVM> Update(BankVM entity);
        public Task<int> Count(QueryParameters parameters);
    }
}
