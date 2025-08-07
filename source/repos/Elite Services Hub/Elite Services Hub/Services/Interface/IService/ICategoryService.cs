using Elite_Services_Hub.ViewModel;

namespace Elite_Services_Hub.Services.Interface.IService
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryResponseViewModel>> GetAllCategoriesAsync();
        Task<CategoryResponseViewModel> GetCategoryByIdAsync(Guid id);
        Task<bool> CreateCategoryAsync(CategoryViewModel model, string adminId);
        Task<bool> UpdateCategoryAsync(CategoryViewModel model);
        Task<bool> DeleteCategoryAsync(Guid id);
    }
}
