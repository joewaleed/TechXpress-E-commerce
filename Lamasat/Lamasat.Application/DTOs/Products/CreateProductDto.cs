using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace Lamasat.Application.DTOs.Product
{
    public class CreateProductDto
    {
        [Required]
        public int SellerId { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, 100)]
        public decimal Discount { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public string? HandmadeCreditName { get; set; }
        public IFormFile ImageFile { get; set; } = null!;
    }
}