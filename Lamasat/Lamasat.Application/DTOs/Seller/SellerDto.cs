namespace Lamasat.Application.DTOs.Seller
{
    public class SellerDto
    {
        public int SellerId { get; set; }
        public int UserId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string? StoreDescription { get; set; }
        public string? StoreLogo { get; set; }
        public decimal Balance { get; set; }
        public string VerificationStatus { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public decimal TotalEarnings { get; set; }
    }
}