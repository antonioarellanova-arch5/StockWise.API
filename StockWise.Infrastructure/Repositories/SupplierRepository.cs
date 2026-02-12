using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;
using StockWise.Infrastructure.Persistence;

namespace StockWise.Infrastructure.Repositories
{

    public class SupplierRepository : ISupplierRepository
    {
        private readonly StockWiseDbContext _context;

        public SupplierRepository(StockWiseDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync()
        {
            return await _context.Suppliers
                .OrderBy(s => s.Name)
                .ThenBy(s => s.ContactEmail)
                .ToListAsync();
        }

        public async Task<Supplier?> GetByIdAsync(int id)
        {
            return await _context.Suppliers
                .Include(s => s.ProductSuppliers)       
                .ThenInclude(ps => ps.Product)          
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Supplier supplier) => await _context.Suppliers.AddAsync(supplier);

        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;

        public void Update(Supplier supplier)
        {
            _context.Suppliers.Update(supplier);
        }

        public void Delete(Supplier supplier)
        {
            _context.Suppliers.Remove(supplier);
        }

        public async Task<Supplier?> GetByNameAsync(string name)
        {
            return await _context.Suppliers
                                 .FirstOrDefaultAsync(p => p.Name == name);
        }

        // LÓGICA N:M: Implementación de la gestión de ProductSupplier
        public async Task AddProductSupplierAsync(ProductSupplier productSupplier)
        {
            // Simplemente añade la entidad de join al DbSet
            await _context.ProductSuppliers.AddAsync(productSupplier);
        }

        public void RemoveProductSupplier(ProductSupplier productSupplier)
        {
            // Simplemente elimina la entidad de join
            _context.ProductSuppliers.Remove(productSupplier);
        }

        public async Task<ProductSupplier?> GetProductSupplierByIdsAsync(int productId, int supplierId)
        {
            // Busca la fila de conexión específica
            return await _context.ProductSuppliers
                                 .FirstOrDefaultAsync(ps => ps.ProductId == productId && ps.SupplierId == supplierId);
        }

    }
}


