using Lamasat.Application.DTOs.Order;

namespace Lamasat_MVC.Models
{
    public class CheckoutViewModel
    {
        public CartViewModel Cart { get; set; } = new();
        public CreateOrderDto Order { get; set; } = new();
        public List<string> PaymentMethods { get; set; } = new()
        {
            "Cash on Delivery",
            "Credit Card",
            "Bank Transfer"
        };
        public string? ErrorMessage { get; set; }
    }
}