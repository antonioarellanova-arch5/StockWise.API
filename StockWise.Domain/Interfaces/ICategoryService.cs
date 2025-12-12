using StockWise.Domain.Entities;

namespace StockWise.Application.Services
{
    public interface ICategoryService
    {
        Task<IEnumerable<Category>> GetAllCategoriesAsync();
        Task<Category> GetCategoryByIdAsync(int id);
        Task<Category> CreateCategoryAsync(Category newCategory);
        Task<Category?> UpdateCategoryAsync(Category updatedCategory);
        Task DeleteCategoryAsync(int id);
    }
}


