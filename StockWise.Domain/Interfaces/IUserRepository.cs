using StockWise.Domain.Entities;

namespace StockWise.Domain.Interfaces
{
    public interface IUserRepository
    {
        Task<IEnumerable<User>> GetAllAsync();
        Task<User?> GetByIdAsync(int id);
        Task<bool> SaveChangesAsync();
        void Update(User existingUser);
        void Delete(User user);
    }
}

