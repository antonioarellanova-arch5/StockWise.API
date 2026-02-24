using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;
using StockWise.Infrastructure.Persistence;

namespace StockWise.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly StockWiseDbContext _context;

        public ProductRepository(StockWiseDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .AsNoTracking()
                .Include(p => p.Category)
                .Include(p => p.ProductSuppliers) 
                    .ThenInclude(ps => ps.Supplier)
                .ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products
                .Include(p => p.Category)
                // Incluye la tabla de join N:M
                .Include(p => p.ProductSuppliers)
                    // Luego, incluye la entidad Supplier a través de esa tabla de join
                    .ThenInclude(ps => ps.Supplier)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task AddAsync(Product product) => await _context.Products.AddAsync(product);

        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;

        public void Update(Product product)
        {
            _context.Products.Update(product);
        }

        public void Delete(Product product)
        {
            _context.Products.Remove(product);
        }

        public async Task<Product?> GetByNameAsync(string name)
        {
            return await _context.Products
                                 .FirstOrDefaultAsync(p => p.Name == name);
        }

        public async Task<IEnumerable<Product>> GetBySupplierIdAsync(int supplierId)
        {
            return await _context.Products
               .AsNoTracking()
               .Where(p => p.ProductSuppliers.Any(ps => ps.SupplierId == supplierId))
               .ToListAsync();
        }

    }
}


