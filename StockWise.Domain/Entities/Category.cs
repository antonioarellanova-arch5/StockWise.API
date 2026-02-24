namespace StockWise.Domain.Entities
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        // --- PROPIEDAD DE NAVEGACIÓN ---
        // Una Categoría tiene muchos Productos. 
        // Usamos ICollection para que EF Core pueda manejar la lista de hijos.
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
