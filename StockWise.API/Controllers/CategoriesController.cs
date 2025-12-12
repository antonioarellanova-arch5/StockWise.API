using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using StockWise.API.Extensions;
using StockWise.API.Filters;
using StockWise.Application.DTOs.Catergory;
using StockWise.Application.Services;
using StockWise.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace StockWise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _categoryService;
    private readonly IMapper _mapper;

    public CategoriesController(ICategoryService categoryService, IMapper mapper)
    {
        _categoryService = categoryService;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves all categories.   
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<CategoryDto>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<IEnumerable<CategoryDto>>> GetAll()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();

        var categoryDtos = _mapper.Map<List<CategoryDto>>(categories);

        return Ok(categoryDtos);
    }


    /// <summary>
    /// Retrieves the category with the specified identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CategoryDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<CategoryDto>> GetCategoryById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        var categoryDto = _mapper.Map<CategoryDto>(category);

        return Ok(categoryDto);
    }


    /// <summary>
    /// Creates a new category.
    /// </summary>
    /// <param name="createDto"></param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(CategoryDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto createDto)
    {
        var categoryEntity = _mapper.Map<Category>(createDto);

        var createdCategory = await _categoryService.CreateCategoryAsync(categoryEntity);

        var createdDto = _mapper.Map<CategoryDto>(createdCategory);

        return CreatedAtAction(nameof(GetCategoryById), new { id = createdDto.Id }, createdDto);
    }


    /// <summary>
    /// Updates the category with the specified identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="updateDto"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(CategoryDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<CategoryDto>> Update(int id, CreateCategoryDto updateDto)
    {
        var categoryEntity = _mapper.Map<Category>(updateDto);

        categoryEntity.Id = id;

        var updatedCategory = await _categoryService.UpdateCategoryAsync(categoryEntity);

        var updatedDto = _mapper.Map<CategoryDto>(updatedCategory);

        return Ok(updatedDto);
    }


    /// <summary>
    /// Deletes the category with the specified identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpDelete("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult> Delete(int id)
    {
        await _categoryService.DeleteCategoryAsync(id);

        return NoContent();
    }


}
