using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StockWise.Domain.Entities
{
    public class Purchase
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int SupplierId { get; set; }

        [ForeignKey("SupplierId")]
        public Supplier Supplier { get; set; } // Relación con tu tabla existente de proveedores

        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalCost { get; set; }

        // Relación uno a muchos con los detalles
        public ICollection<PurchaseDetail> Details { get; set; } = new List<PurchaseDetail>();
    }
}

