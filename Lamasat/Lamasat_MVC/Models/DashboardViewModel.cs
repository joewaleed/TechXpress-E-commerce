using Lamasat.Application.DTOs.Order;
using Lamasat.Application.DTOs.Product;
using Lamasat.Application.DTOs.User;

namespace Lamasat_MVC.Models
{
    public class DashboardViewModel
    {
        // User Info
        public UserDto User { get; set; } = new();
        public string FullName => $"{User.FirstName} {User.LastName}";

        // Orders
        public IEnumerable<OrderDto> RecentOrders { get; set; } = new List<OrderDto>();
        public int TotalOrders { get; set; }
        public decimal TotalSpent { get; set; }
        public int PendingOrders { get; set; }
        public int CompletedOrders { get; set; }

        // Reviews
        public int TotalReviews { get; set; }

        // Seller specific
        public bool IsSeller { get; set; }
        public int TotalProducts { get; set; }
        public int TotalSales { get; set; }
        public decimal TotalEarnings { get; set; }
        public decimal Balance { get; set; }
        public string VerificationStatus { get; set; } = "Pending";
        public IEnumerable<ProductDto> LowStockProducts { get; set; } = new List<ProductDto>();
        public IEnumerable<OrderDto> RecentSellerOrders { get; set; } = new List<OrderDto>();
    }
}