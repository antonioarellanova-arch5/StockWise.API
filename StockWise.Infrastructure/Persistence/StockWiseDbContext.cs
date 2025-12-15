using Microsoft.EntityFrameworkCore;
using StockWise.Domain.Entities;

namespace StockWise.Infrastructure.Persistence
{
    public class StockWiseDbContext: DbContext
    {
        // "túnel" que permite que la configuración de Program.cs llegue a EF Core
        public StockWiseDbContext(DbContextOptions<StockWiseDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Product> Products { get; set; } = null!;
        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Supplier> Suppliers { get; set; } 
        public DbSet<ProductSupplier> ProductSuppliers { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configuración de la clave compuesta para la relación N:M
            modelBuilder.Entity<ProductSupplier>()
                .HasKey(ps => new { ps.ProductId, ps.SupplierId }); // Clave compuesta

            // Configuración de las Claves Foráneas de la tabla ProductSupplier
            modelBuilder.Entity<ProductSupplier>()
                .HasOne(ps => ps.Product) // Un ProductSupplier tiene un Product
                .WithMany(p => p.ProductSuppliers) // El Product tiene muchos ProductSuppliers
                .HasForeignKey(ps => ps.ProductId);

            modelBuilder.Entity<ProductSupplier>()
                .HasOne(ps => ps.Supplier) // Un ProductSupplier tiene un Supplier
                .WithMany(s => s.ProductSuppliers) // El Supplier tiene muchos ProductSuppliers
                .HasForeignKey(ps => ps.SupplierId);

            base.OnModelCreating(modelBuilder);

            // Configuración de precisión para el precio (Recomendado para SQL Server)
            modelBuilder.Entity<Product>()
                .Property(p => p.Price)
                .HasPrecision(18, 2);
        }
    }
}


