namespace StockWise.Application.DTOs.Catergory
{
    /// <summary>
    /// Data Transfer Object para la respuesta de una Categoría.
    /// </summary>
    public class CategoryDto
    {
        /// <summary>
        /// Unique identifier of the category.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the category. Must be unique.
        /// </summary>
        public string Name { get; set; }
    }
}