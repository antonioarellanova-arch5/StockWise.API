using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;
using StockWise.Domain.Interfaces;
using StockWise.Infrastructure.Persistence;

namespace StockWise.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly StockWiseDbContext _context;

        public UserRepository(StockWiseDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            return await _context.Users
                .OrderByDescending(u => u.IsActive) 
                .ThenBy(u => u.FullName)
                .ToListAsync();
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<bool> SaveChangesAsync() => await _context.SaveChangesAsync() > 0;

        public void Update(User user)
        {
            _context.Users.Update(user);
        }

        public void Delete(User user)
        {
            _context.Users.Remove(user);
        }

    }
}