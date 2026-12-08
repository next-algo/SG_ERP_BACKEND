using ERP.Common;
using ERP.Repository.Model.Domain;

namespace ERP.Repository.Repository
{
    public interface IControlRepo
    {
        public Task<dynamic> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Control?> Insert(Control entity);
        public Task<Control?> Update(Control entity);
        public Task<int> InsertOrUpdate(Control control);
    }
}
