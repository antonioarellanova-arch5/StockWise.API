using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockWise.API.Extensions;
using StockWise.API.Filters;
using StockWise.Application.DTOs.Supplier;
using StockWise.Application.Services;
using StockWise.Domain.Entities;

namespace StockWise.API.Controllers;

[ApiController]
[Route("api/[controller]")]
//[Authorize]
public class SupplierController : ControllerBase
{
    private readonly ISupplierService _supplierService;
    private readonly IMapper _mapper;

    public SupplierController(ISupplierService supplierService, IMapper mapper)
    {
        _supplierService = supplierService;
        _mapper = mapper;
    }

    /// <summary>
    /// Retrieves all suppliers.
    /// </summary>
    /// <returns></returns>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<SupplierDto>))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<IEnumerable<SupplierDto>>> GetAll()
    {
        var supplier = await _supplierService.GetAllSuppliersAsync();

        var supplierDtos = _mapper.Map<List<SupplierDto>>(supplier);

        return Ok(supplierDtos);
    }

    /// <summary>
    /// Retrieves the supplier with the specified identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    [HttpGet("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SupplierDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<SupplierDto>> GetSupplierById(int id)
    {
        var supplier = await _supplierService.GetSupplierByIdAsync(id);

        var supplierDto = _mapper.Map<SupplierDto>(supplier);

        return Ok(supplierDto);
    }

    /// <summary>
    /// Creates a new supplier.
    /// </summary>
    /// <param name="createDto"></param>
    /// <returns></returns>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(SupplierDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<SupplierDto>> Create(CreateSupplierDto createDto)
    {
        var supplierEntity = _mapper.Map<Supplier>(createDto);

        var createdSupplier = await _supplierService.CreateSupplierAsync(supplierEntity);

        var createdDto = _mapper.Map<SupplierDto>(createdSupplier);

        return CreatedAtAction(nameof(GetSupplierById), new { id = createdDto.Id }, createdDto);
    }

    /// <summary>
    /// Updates the supplier with the specified identifier.
    /// </summary>
    /// <param name="id"></param>
    /// <param name="updateDto"></param>
    /// <returns></returns>
    [HttpPut("{id}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(SupplierDto))]
    [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
    [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
    public async Task<ActionResult<SupplierDto>> Update(int id,CreateSupplierDto updateDto)
    {
        var supplierEntity = _mapper.Map<Supplier>(updateDto);

        supplierEntity.Id = id;

        var updatedSupplier = await _supplierService.UpdateSupplierAsync(supplierEntity);

        var updatedDto = _mapper.Map<SupplierDto>(updatedSupplier);

        return Ok(updatedDto);
    }

    /// <summary>
    /// Deletes the supplier with the specified identifier.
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
        await _supplierService.DeleteSupplierAsync(id);

        return NoContent();
    }

    // ----------------------------------------
    // ENDPOINT N:M: ASOCIAR PRODUCTO
    // ----------------------------------------

    /// <summary>
    /// Associates a product with a supplier.
    /// </summary>
    /// <param name="supplierId"></param>
    /// <param name="productId"></param>
    /// <returns></returns>
    [HttpPost("{supplierId}/products/{productId}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound, Type = typeof(ApiError))]
    public async Task<ActionResult> AssociateProduct(int supplierId, int productId)
    {
        await _supplierService.AssociateProductAsync(supplierId, productId);

        // 204 No Content indica que la acción fue exitosa pero no hay nada que devolver
        return NoContent();
    }

    // ----------------------------------------
    // ENDPOINT N:M: DESASOCIAR PRODUCTO
    // ----------------------------------------

    // Generalmente se usa DELETE para eliminar una relación específica
    /// <summary>
    /// Dissociates a product from a supplier.
    /// </summary>
    /// <param name="supplierId"></param>
    /// <param name="productId"></param>
    /// <returns></returns>
    [HttpDelete("{supplierId}/products/{productId}")]
    [ServiceFilter(typeof(ValidatePositiveIdFilter))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<ActionResult> DissociateProduct(int supplierId, int productId)
    {
        await _supplierService.DissociateProductAsync(supplierId, productId);

        return NoContent();
    }


}
