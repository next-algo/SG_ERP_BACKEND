using ERP.Common;
using ERP.Repository;

namespace ERP.Service.Services
{
    public interface ICategoryService
    {
        public Task<dynamic> GetCategoryList(QueryParameters parameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<CategoryVM> Insert(CategoryVM entity);
        public Task<CategoryVM> Update(CategoryVM entity);

        public Task<List<Category>> GetCategoriesOfCompany(string code);
        public Task<List<Category>> GetIncentiveCategoryList();
        public Task<int> Count(QueryParameters parameters);
        public Task<int> InsertOrUpdate(CategoryDVM category);

    }
}
