using System.ComponentModel.DataAnnotations;

namespace StockWise.Application.DTOs
{
    public class ProductUpdateDto
    {
        [Required]
        public int Id { get; set; } 
        [Required]
        public string? Name { get; set; }
        public string? Description { get; set; }
        [Required]
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        [Required]
        public int CategoryId { get; set; }
    }
}
