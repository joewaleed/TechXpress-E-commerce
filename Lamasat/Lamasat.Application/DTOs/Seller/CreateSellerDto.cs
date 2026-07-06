using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.Seller
{
    public class CreateSellerDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(100)]
        public string StoreName { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? StoreDescription { get; set; }

        public string? StoreLogo { get; set; }
    }
}