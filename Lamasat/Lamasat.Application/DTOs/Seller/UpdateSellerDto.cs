using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.Seller
{
    public class UpdateSellerDto
    {
        [Required]
        public int SellerId { get; set; }

        [Required]
        [MaxLength(100)]
        public string StoreName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? StoreDescription { get; set; }

        public string? StoreLogo { get; set; }
    }
}