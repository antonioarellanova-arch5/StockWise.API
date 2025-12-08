using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockWise.Infrastructure.Persistence
{
    public class StockWiseDbContext: DbContext
    {
        // "túnel" que permite que la configuración de Program.cs llegue a EF Core
        public StockWiseDbContext(DbContextOptions<StockWiseDbContext> options)
            : base(options)
        {
        }
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;
        public DbSet<User> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de precisión para el precio (Recomendado para SQL Server)
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);
        }
    }
}


