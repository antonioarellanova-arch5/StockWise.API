using AutoMapper;
using StockWise.Application.DTOs.Purchase;
using StockWise.Application.DTOs.PurchaseDetail;
using StockWise.Application.Exceptions;
using StockWise.Application.Interfaces;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;

namespace StockWise.Application.Services
{
    public class PurchaseService : IPurchaseService
    {
        private readonly IPurchaseRepository _purchaseRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;


        public PurchaseService(IPurchaseRepository purchaseRepository, IProductRepository productRepository, IMapper mapper)
        {
            _purchaseRepository = purchaseRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<PurchaseDto>> GetAllPurchasesAsync()
        {
            var purchases = await _purchaseRepository.GetAllAsync();

            return _mapper.Map<IEnumerable<PurchaseDto>>(purchases);
        }

        public async Task<PurchaseDetailDto> GetPurchaseByIdAsync(int id)
        {
            var purchase = await _purchaseRepository.GetByIdWithDetailsAsync(id);

            if (purchase == null)
            {
                throw new NotFoundException(nameof(Purchase), id);
            }   

            var purchaseDetailDto = _mapper.Map<PurchaseDetailDto>(purchase);

            return purchaseDetailDto;
        }

        public async Task<bool> RegisterPurchaseAsync(PurchaseCreateDto purchaseDto)
        {
            // 1. Mapeo DTO
            var purchase = new Purchase
            {
                SupplierId = purchaseDto.SupplierId,
                OrderDate = purchaseDto.OrderDate,
                // Calculamos el total sumando (cantidad * precio) de cada línea
                TotalCost = purchaseDto.Details.Sum(d => d.Quantity * d.UnitPrice),
                Details = purchaseDto.Details.Select(d => new PurchaseDetail
                {
                    ProductId = d.ProductId,
                    Quantity = d.Quantity,
                    UnitPrice = d.UnitPrice
                }).ToList()
            };

            // 2. Lógica de Stock (Antes de guardar la compra, actualizamos productos)
            foreach (var detail in purchase.Details)
            {
                // Obtenemos el producto para actualizar su stock
                var product = await _productRepository.GetByIdAsync(detail.ProductId);
                if (product != null)
                {
                    // Incrementamos el stock del producto con la cantidad comprada
                    product.StockQuantity += detail.Quantity;
                    _productRepository.Update(product);
                }
            }

            // 3. Llamamos al Repositorio para persistir la compra
            // El repositorio se encargará de guardar la compra y, gracias a la relación,
            // también guardará las líneas (PurchaseDetails)
            return await _purchaseRepository.AddAsync(purchase);
        }
    }
}
