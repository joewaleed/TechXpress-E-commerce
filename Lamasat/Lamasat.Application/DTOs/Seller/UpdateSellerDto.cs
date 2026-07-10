using Microsoft.AspNetCore.Http;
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

        public IFormFile? LogoFile { get; set; }
        public string? LogoUrl { get; set; }

        public string? RejectionReason { get; set; }
        public string VerificationStatus { get; set; } = "Pending";
    }
}