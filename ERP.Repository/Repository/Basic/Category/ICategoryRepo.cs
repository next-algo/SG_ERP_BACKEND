using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface ICategoryRepo
    {
        // public IQueryable<Category> GetAll(QueryParameters queryParameters);
        public IQueryable<Category> GetCategoriesOfCompany(string code);
        public Task<int> InsertOrUpdate(Category category);
        public Task<int> Count(QueryParameters queryParameters);
        public Task<List<Category>> GetIncentiveCategoryList();

        public Task<IEnumerable<Category>> GetAll(QueryParameters queryParameters);
        public Task<bool> CheckCodeAvailability(string code);
        public Task<string?> GetNextCode();
        public Task<Category?> Insert(Category entity);
        public Task<Category?> Update(Category entity);
    }
}
