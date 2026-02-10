using System.ComponentModel.DataAnnotations;

namespace ProductAPI.DTOs
{
    public class ProductDTO
    {
        [Required]
        public string Name { get; set; }

        public string Description { get; set; }

        [Range(1, 999999)]
        public decimal Price { get; set; }

        [Range(0, 100000)]
        public int Quantity { get; set; }
    }
}
