using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockWise.API.Extensions;
using StockWise.API.Filters;
using StockWise.Application.DTOs.Product;
using StockWise.Application.Services;
using StockWise.Domain.Entities;

namespace StockWise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IMapper _mapper;

    public ProductsController(IProductService productService, IMapper mapper)
    {
        _productService = productService;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves all products.
    /// </summary>
    /// <returns>An <see cref="ActionResult{T}"/> containing a collection of <see cref="ProductDto"/> objects with details of all
    /// products. Returns a 200 OK response with the list of products, or a 500 Internal Server Error if an unexpected
    /// error occurs.</returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<ProductDto>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
    {
        var products = await _productService.GetAllProductsAsync();

        var productDtos = _mapper.Map<List<ProductDto>>(products);

        return Ok(productDtos);
    }

    /// <summary>
    /// Retrieves the product with the specified identifier.
    /// </summary>
    /// <param name="id">The unique identifier of the product to retrieve. Must be a positive integer.</param>
    /// <example>GET /api/products/5</example>
    /// <returns>An <see cref="ActionResult{T}"/> containing a <see cref="ProductDto"/> if the product is found; a 404 Not Found
    /// response if the product does not exist; or a 400 Bad Request response if the identifier is invalid.</returns>
    [HttpGet("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))] 
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ProductDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))] 
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<ProductDto>> GetProductById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        var productDto = _mapper.Map<ProductDto>(product);

        return Ok(productDto);
    }

    /// <summary>
    /// Creates a new product using the specified product details.
    /// </summary>
    /// <remarks>Returns a 400 Bad Request if the input data is invalid, a 409 Conflict if a product with the
    /// same unique constraints already exists, or a 500 Internal Server Error for unexpected failures. The response
    /// includes the location of the newly created product resource.</remarks>
    /// <param name="createDto">An object containing the information required to create the product. Must not be null and must include all
    /// mandatory product fields.</param>
    /// <returns>An ActionResult containing the created product details if successful. Returns a 201 Created response with the
    /// product data, or an error response if the request is invalid or a conflict occurs.</returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created,Type = typeof(ProductDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<ProductDto>> Create(CreateProductDto createDto)
    {
        // 1. Mapeo de ENTRADA: DTO -> Entidad
        var productEntity = _mapper.Map<Product>(createDto);

        // 2. Llama al Servicio (usa la Entidad)
        var createdProduct = await _productService.CreateProductAsync(productEntity);

        // 3. Mapeo de SALIDA: Entidad -> DTO (para devolver el resultado con el ID)
        var createdDto = _mapper.Map<ProductDto>(createdProduct);

        // 4. Devuelve la respuesta 201 Created con la URL del nuevo recurso
        // Usamos GetProductById (que crearemos luego) como placeholder para la URL
        return CreatedAtAction(nameof(GetProductById), new { id = createdDto.Id }, createdDto);
    }

    /// <summary>
    /// Updates the product with the specified identifier using the provided update data.
    /// </summary>
    /// <remarks>Returns a 404 Not Found response if the product does not exist. Returns a 400 Bad Request
    /// response if the input data is invalid. Returns a 409 Conflict response if the update would result in a conflict,
    /// such as a duplicate value. Returns a 500 Internal Server Error response for unexpected errors.</remarks>
    /// <param name="id">The unique identifier of the product to update. Must be a positive integer.</param>
    /// <param name="updateDto">An object containing the updated product information. All required fields must be provided.</param>
    /// <returns>An <see cref="ActionResult{ProductDto}"/> containing the updated product data if the update is successful;
    /// otherwise, an error response indicating the reason for failure.</returns>
    [HttpPut("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ProductDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<ProductDto>> Update(int id, ProductUpdateDto updateDto)
    {
        // 1. Mapeo de ENTRADA: DTO -> Entidad
        var productEntity = _mapper.Map<Product>(updateDto);

        productEntity.Id = id;

        // 2. Llama al Servicio (usa la Entidad)
        var updatedProduct = await _productService.UpdateProductAsync(productEntity);

        // 3. Mapeo de SALIDA: Entidad -> DTO (para devolver el resultado actualizado)
        var updatedDto = _mapper.Map<ProductDto>(updatedProduct);

        return Ok(updatedDto);
    }

    /// <summary>
    /// Deletes the product with the specified identifier.
    /// </summary>
    /// <remarks>Returns a 400 Bad Request response if the identifier is not valid, a 404 Not Found response
    /// if the product does not exist, or a 500 Internal Server Error response if an unexpected error occurs.</remarks>
    /// <param name="id">The unique identifier of the product to delete. Must be a positive integer.</param>
    /// <returns>A result indicating the outcome of the delete operation. Returns a 204 No Content response if the product was
    /// successfully deleted; otherwise, returns an appropriate error response.</returns>
    [HttpDelete("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult> Delete(int id)
    {
        await _productService.DeleteProductAsync(id);

        return NoContent();
    }


}
