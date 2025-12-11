using StockWise.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockWise.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task<bool> SaveChangesAsync(); // Para guardar cambios en la DB
        void Update(Product product);
        void Delete(Product product);
        Task<Product?> GetByNameAsync(string name);
    }
}
