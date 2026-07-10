using Microsoft.AspNetCore.Http;

namespace Lamasat.Application.DTOs.Seller
{
    public class SellerDto
    {
        public int SellerId { get; set; }
        public int UserId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string? StoreDescription { get; set; }
        public IFormFile? LogoFile { get; set; }
        public string? RejectionReason { get; set; }
        public string? LogoUrl { get; set; }
        public decimal Balance { get; set; }
        public string VerificationStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalEarnings { get; set; }
    }
}