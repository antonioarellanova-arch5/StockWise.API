using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockWise.Application.DTOs;
using StockWise.Application.Services;
using StockWise.Domain.Entities;

namespace StockWise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize] 
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;
    private readonly IMapper _mapper;

    public ProductsController(IProductService productService, IMapper mapper)
    {
        _productService = productService;
        _mapper = mapper;
    }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll()
    {
        var products = await _productService.GetAllProductsAsync();

        var productDtos = _mapper.Map<List<ProductDto>>(products);

        return Ok(productDtos);
    }

    [HttpGet("{id}")] 
    public async Task<ActionResult<ProductDto>> GetProductById(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound($"Product with ID {id} not found.");
        }

        var productDto = _mapper.Map<ProductDto>(product);

        return Ok(productDto);
    }

    [HttpPost]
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
        return CreatedAtAction(nameof(GetAll), new { id = createdDto.Id }, createdDto);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> Update(int id, ProductUpdateDto updateDto)
    {
        // 1. Validación de Consistencia: El ID de la ruta debe coincidir con el ID del cuerpo
        if (id != updateDto.Id)
        {
            return BadRequest("ID mismatch: The ID in the route must match the ID in the body.");
        }

        // 2. Mapeo de ENTRADA: DTO -> Entidad
        var productEntity = _mapper.Map<Product>(updateDto);

        // 3. Llama al Servicio (usa la Entidad)
        var updatedProduct = await _productService.UpdateProductAsync(productEntity);

        // 4. Manejo de errores: Si el producto no existía
        if (updatedProduct == null)
        {
            return NotFound($"Product with ID {id} not found.");
        }

        // 5. Mapeo de SALIDA: Entidad -> DTO (para devolver el resultado actualizado)
        var updatedDto = _mapper.Map<ProductDto>(updatedProduct);

        return Ok(updatedDto);
    }

    [HttpDelete("{id}")] 
    public async Task<ActionResult> Delete(int id)
    {
        var success = await _productService.DeleteProductAsync(id);

        if (!success)
        {
            return NotFound($"Product with ID {id} not found.");
        }

        return NoContent();
    }

}
