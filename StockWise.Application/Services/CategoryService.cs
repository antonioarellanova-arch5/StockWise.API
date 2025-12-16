using AutoMapper;
using StockWise.Application.DTOs.Catergory;
using StockWise.Application.Exceptions;
using StockWise.Application.Interfaces;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync()
        {
            var categories = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto> GetCategoryByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);

            if (category == null)
            {
                throw new NotFoundException(nameof(Category), id);
            }

            var categoryDto = _mapper.Map<CategoryDto>(category);

            return categoryDto;
        }

        public async Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto dto) 
        {
            var existingCategory = await _repository.GetByNameAsync(dto.Name);

            if (existingCategory != null)
            {
                throw new ConflictException("Category", dto.Name);
            }

            var categoryEntity = _mapper.Map<Category>(dto);

            await _repository.AddAsync(categoryEntity);
            await _repository.SaveChangesAsync();

            var createdCategoryWithDetails = await _repository.GetByIdAsync(categoryEntity.Id);

            if (createdCategoryWithDetails == null)
            {
                throw new InvalidOperationException($"Failed to retrieve the created Category with ID " +
                    $"{categoryEntity.Id}. Data integrity error.");
            }

            var createdDto = _mapper.Map<CategoryDto>(createdCategoryWithDetails);

            return createdDto;
        }

        public async Task<CategoryDto> UpdateCategoryAsync(int id, CreateCategoryDto dto)
        {
            var existingCategory = await _repository.GetByIdAsync(id);

            if (existingCategory == null)
            {
                throw new NotFoundException(nameof(Category), id);
            }

            if (existingCategory.Name != dto.Name)
            {
                var categoryWithNewName = await _repository.GetByNameAsync(dto.Name);

                if (categoryWithNewName != null && categoryWithNewName.Id != id)
                {
                    throw new ConflictException("Category", dto.Name);
                }
            }

            _mapper.Map(dto, existingCategory);

            existingCategory.UpdatedAt = DateTime.UtcNow;

            _repository.Update(existingCategory);
            await _repository.SaveChangesAsync();

            var categoryWithDetails = await _repository.GetByIdAsync(existingCategory.Id);

            var updatedDto = _mapper.Map<CategoryDto>(categoryWithDetails);

            return updatedDto;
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

