using Elite_Services_Hub.Model;
using Elite_Services_Hub.ViewModel;

namespace Elite_Services_Hub.Mapper
{
    public static class CategoryMapper
    {
        public static Category MapToCategoryEntity(CategoryViewModel model, string adminId)
        {
            if (model == null) return null;

            return new Category
            {
                CategoryId = model.CategoryId,
                CategoryName = model.CategoryName,
                CreatedAt = model.CreatedAt,
                AdminId = adminId // auto-set from backend
            };
        }

        public static CategoryResponseViewModel MapToCategoryResponseViewModel(Category category)
        {
            if (category == null) return null;

            return new CategoryResponseViewModel
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName,
                CreatedAt = category.CreatedAt,
                AdminId = category.AdminId
            };
        }
    }
}
