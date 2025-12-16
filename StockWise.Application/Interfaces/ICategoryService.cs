using StockWise.Application.DTOs.Catergory;

namespace StockWise.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto> GetCategoryByIdAsync(int id);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto newCategory);
        Task<CategoryDto> UpdateCategoryAsync(int id, CreateCategoryDto dto);
        Task DeleteCategoryAsync(int id);
    }
}