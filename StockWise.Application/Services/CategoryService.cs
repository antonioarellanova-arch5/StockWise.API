using StockWise.Application.Exceptions;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Category> GetCategoryByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
            {
                throw new NotFoundException(nameof(Category), id);
            }
            return category;
        }

        public async Task<Category> CreateCategoryAsync(Category newCategory)
        {
            var existingCategory = await _repository.GetByNameAsync(newCategory.Name);

            if (existingCategory != null)
            {
                throw new ConflictException("Category", newCategory.Name);
            }

            await _repository.AddAsync(newCategory);
            await _repository.SaveChangesAsync();

            var createdCategoryWithDetails = await _repository.GetByIdAsync(newCategory.Id);

            if (createdCategoryWithDetails == null)
            {
                throw new InvalidOperationException($"Failed to retrieve the created Category with ID {newCategory.Id}. Data integrity error.");
            }

            return createdCategoryWithDetails;
        }

        public async Task<Category?> UpdateCategoryAsync(Category updatedCategory)
        {
            var existingCategory = await _repository.GetByIdAsync(updatedCategory.Id);

            if (existingCategory == null)
            {
                throw new NotFoundException(nameof(Category), updatedCategory.Id);
            }

            if (existingCategory.Name != updatedCategory.Name)
            {
                var categoryWithNewName = await _repository.GetByNameAsync(updatedCategory.Name);

                if (categoryWithNewName != null)
                {
                    throw new ConflictException("Category", updatedCategory.Name);
                }
            }

            existingCategory.Name = updatedCategory.Name;

            existingCategory.UpdatedAt = DateTime.UtcNow;

            _repository.Update(existingCategory); 
            await _repository.SaveChangesAsync(); 

            var categoryWithDetails = await _repository.GetByIdAsync(existingCategory.Id);

            return categoryWithDetails;
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var existingCategory = await _repository.GetByIdAsync(id);

            if (existingCategory == null)
            {
                throw new NotFoundException(nameof(Category), id);
            }

            _repository.Delete(existingCategory);

            await _repository.SaveChangesAsync();
        }

    }
}

