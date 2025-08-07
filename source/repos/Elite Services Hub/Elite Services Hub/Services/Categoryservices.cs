using Elite_Services_Hub.Model;
using Elite_Services_Hub.ViewModel;
using Elite_Services_Hub.Mapper;
using Elite_Services_Hub.Services.Interface.IService;
using Elite_Services_Hub.Repository.Interface.IRepository;

namespace Elite_Services_Hub.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        public async Task<IEnumerable<CategoryResponseViewModel>> GetAllCategoriesAsync()
        {
            var categories = await _categoryRepository.GetAllAsync();
            return categories.Select(CategoryMapper.MapToCategoryResponseViewModel);
        }

        public async Task<CategoryResponseViewModel> GetCategoryByIdAsync(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            return CategoryMapper.MapToCategoryResponseViewModel(category);
        }

        public async Task<bool> CreateCategoryAsync(CategoryViewModel model, string adminId)
        {
            var category = CategoryMapper.MapToCategoryEntity(model, adminId);
            await _categoryRepository.AddAsync(category);
            return await _categoryRepository.SaveChangesAsync();
        }

        public async Task<bool> UpdateCategoryAsync(CategoryViewModel model)
        {
            var category = await _categoryRepository.GetByIdAsync(model.CategoryId);
            if (category == null) return false;

            category.CategoryName = model.CategoryName;
            category.CreatedAt = model.CreatedAt;
            // category.AdminId = ... Don't change admin here.

            _categoryRepository.Update(category);
            return await _categoryRepository.SaveChangesAsync();
        }

        public async Task<bool> DeleteCategoryAsync(Guid id)
        {
            var category = await _categoryRepository.GetByIdAsync(id);
            if (category == null) return false;

            _categoryRepository.Delete(category);
            return await _categoryRepository.SaveChangesAsync();
        }
    }
}
