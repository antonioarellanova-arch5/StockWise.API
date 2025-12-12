using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;
using StockWise.Infrastructure.Persistence;

namespace StockWise.Infrastructure.Repositories
{

    public class CategoryRepository : ICategoryRepository
    {
        private readonly StockWiseDbContext _context;

        public CategoryRepository(StockWiseDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category?> GetByIdAsync(int id)
        {
            return await _context.Categories.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Category category) => await _context.Categories.AddAsync(category);

        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;

        public void Update(Category category)
        {
            _context.Categories.Update(category);
        }

        public void Delete(Category category)
        {
            _context.Categories.Remove(category);
        }

        public async Task<Category?> GetByNameAsync(string name)
        {
            return await _context.Categories
                                 .FirstOrDefaultAsync(p => p.Name == name);
        }

    }
}


