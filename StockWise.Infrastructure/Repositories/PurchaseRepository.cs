using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;
using StockWise.Infrastructure.Persistence;

namespace StockWise.Infrastructure.Repositories
{
    public class PurchaseRepository : IPurchaseRepository
    {
        private readonly StockWiseDbContext _context;

        public PurchaseRepository(StockWiseDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Purchase>> GetAllAsync()
        {
            return await _context.Purchases
                .AsNoTracking()
                .Include(p => p.Supplier)
                .OrderByDescending(p => p.OrderDate)
                .ToListAsync();
        }

        public async Task<Purchase?> GetByIdWithDetailsAsync(int id)
        {
            return await _context.Purchases
                .AsNoTracking()                     // Lectura rápida
                .Include(p => p.Supplier)           // Primer Join: El proveedor
                .Include(p => p.Details)            // Segundo Join: Las líneas de la compra
                    .ThenInclude(d => d.Product)    // Tercer Join: El nombre del producto dentro de cada línea
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> AddAsync(Purchase purchase)
        {
            // Añadimos la entidad al contexto
            await _context.Purchases.AddAsync(purchase);

            // Guardamos cambios. Si devuelve > 0, es que se guardó correctamente.
            // El método SaveChangesAsync devuelve el número de registros afectados.
            return await _context.SaveChangesAsync() > 0;
        }

    }
}