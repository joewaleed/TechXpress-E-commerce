using Lamasat.Application.DTOs.Product;
using Lamasat.Application.DTOs.Review;
using System.ComponentModel.DataAnnotations;

namespace Lamasat_MVC.Models
{
    public class ProductViewModel
    {
        public ProductDto Product { get; set; } = new();
        public IEnumerable<ReviewDto> Reviews { get; set; } = new List<ReviewDto>();
        public bool HasUserReviewed { get; set; }
        public int UserId { get; set; }
        public int Quantity { get; set; } = 1;
        public bool IsInCart { get; set; }
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }

        [MaxLength(150)]
        public string? HandmadeCreditName { get; set; }
    }
}