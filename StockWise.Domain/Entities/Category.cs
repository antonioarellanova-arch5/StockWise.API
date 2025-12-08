using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockWise.Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Propiedades de Auditoría
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // --- PROPIEDAD DE NAVEGACIÓN ---
        // Una Categoría tiene muchos Productos. 
        // Usamos ICollection para que EF Core pueda manejar la lista de hijos.
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
