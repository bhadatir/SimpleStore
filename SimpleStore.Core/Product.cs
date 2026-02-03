using System.ComponentModel.DataAnnotations;

namespace SimpleStore.Core
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Product Name is required")]
        public string Name { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Price must be positive")]
        public decimal Price { get; set; }

        [Required]
        public int Quantity { get; set; }

        public string Category { get; set; } = "General";
    }
}