using ERP.Common;

namespace ERP.Service.Services
{
    public interface ITypeService
    {
        public Task<dynamic> GetAll(QueryParameters parameters);
        public Task<int> Count(QueryParameters parameters);
        public Task<int> InsertOrUpdate(TypeDVM type);

        public Task<TypeVM> Insert(TypeVM type);
        public Task<TypeVM> Update(TypeVM type);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
    }
}
