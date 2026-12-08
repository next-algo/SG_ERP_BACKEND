using AutoMapper;
using ERP.Common;
using ERP.Repository;
using ERP.Repository.Repository;
using Microsoft.EntityFrameworkCore;

namespace ERP.Service.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepo _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepo categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<dynamic> GetCategoryList(QueryParameters parameters)
        {
            return _mapper.Map<IEnumerable<CategoryVM>>(await _categoryRepository.GetAll(parameters));
        }

        public async Task<string?> GetNextCode()
        {
            return await _categoryRepository.GetNextCode();
        }

        public async Task<CategoryVM> Insert(CategoryVM entity)
        {
            return _mapper.Map<CategoryVM>(await _categoryRepository.Insert(_mapper.Map<Category>(entity)));
        }
        public async Task<CategoryVM> Update(CategoryVM entity)
        {
            return _mapper.Map<CategoryVM>(await _categoryRepository.Update(_mapper.Map<Category>(entity)));
        }

        public async Task<bool> CheckCodeAvailability(string code)
        {
            return await _categoryRepository.CheckCodeAvailability(code);
        }

        public async Task<List<Category>> GetCategoriesOfCompany(string code)
        {
            return await _categoryRepository.GetCategoriesOfCompany(code).ToListAsync();
        }

        public async Task<int> Count(QueryParameters parameters)
        {
            return await _categoryRepository.Count(parameters);
        }

        public async Task<List<Category>> GetIncentiveCategoryList()
        {
            return await _categoryRepository.GetIncentiveCategoryList();
        }

        public async Task<int> InsertOrUpdate(CategoryDVM category)
        {
            var entity = _mapper.Map<Category>(category);

            if (category.CategoryStatus == "A")
                entity.Status = (int)Common.Status.Active;
            else
                entity.Status = (int)Common.Status.NotActive;

            return await _categoryRepository.InsertOrUpdate(entity);
        }

    }
}
