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
            // Incluimos la categoría para que no venga nula (Eager Loading)
            return await _context.Products.Include(p => p.Category).ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(int id)
        {
            return await _context.Products.Include(p => p.Category).FirstOrDefaultAsync(x => x.Id == id);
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

    }
}


