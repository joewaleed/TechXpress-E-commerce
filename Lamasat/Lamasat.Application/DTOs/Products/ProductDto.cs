namespace Lamasat.Application.DTOs.Product
{
    public class ProductDto
    {
        public int ProductId { get; set; }
        public int SellerId { get; set; }
        public string SellerName { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
        public decimal FinalPrice => Price - (Price * (Discount / 100));
        public int Stock { get; set; }
        public string? Images { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal AverageRating { get; set; }
        public int ReviewsCount { get; set; }
        public string? HandmadeCreditName { get; set; }
    }
}