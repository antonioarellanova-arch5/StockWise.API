using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StockWise.API.Extensions;
using StockWise.Application.DTOs.Purchase;
using StockWise.Application.DTOs.PurchaseDetail;
using StockWise.Application.Interfaces;

namespace StockWise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]

    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchasesController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        /// <summary>
        /// Retrieves all purchase records.
        /// </summary>
        /// <returns>An <see cref="ActionResult{T}"/> containing a collection of <see cref="PurchaseDto"/> objects with HTTP
        /// status code 200 (OK) if successful; or an error response with status code 500 (Internal Server Error) if an
        /// unexpected error occurs.</returns>
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(IEnumerable<PurchaseDto>))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
        public async Task<ActionResult<IEnumerable<PurchaseDto>>> GetAll()
        {
            var purchases = await _purchaseService.GetAllPurchasesAsync();

            return Ok(purchases);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PurchaseDetailDto>> GetById(int id)
        {
            var purchase = await _purchaseService.GetPurchaseByIdAsync(id);
            return Ok(purchase);
        }

        // Este endpoint es el "Cerebro de la Operación". Su función real es triple:
        // Crea la Factura: Genera un registro en la tabla Purchases con el ID del proveedor y el coste total.
        // Crea las Líneas: Registra cada producto comprado en PurchaseDetails.
        // Suma el Stock: Lo más importante: localiza cada producto en tu tabla Products y le suma la cantidad que acabas de comprar.
        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created, Type = typeof(PurchaseCreateDto))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(ApiError))]
        [ProducesResponseType(StatusCodes.Status409Conflict, Type = typeof(ApiError))]
        [ProducesResponseType(StatusCodes.Status500InternalServerError, Type = typeof(ApiError))]
        public async Task<IActionResult> CreatePurchase([FromBody] PurchaseCreateDto purchaseDto)
        {
            if (purchaseDto == null || !purchaseDto.Details.Any())
            {
                return BadRequest("La compra debe tener al menos un producto.");
            }

            var result = await _purchaseService.RegisterPurchaseAsync(purchaseDto);

            if (!result)
            {
                return BadRequest("No se pudo completar el registro de la compra.");
            }

            return Ok(new { message = "Compra registrada y stock actualizado correctamente." });
        }
    }

}
