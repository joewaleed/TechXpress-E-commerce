using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.Order
{
    public class CreateOrderDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MinLength(1)]
        public List<OrderItemCreateDto> Items { get; set; } = new();

        [Required]
        public string PaymentMethod { get; set; } = string.Empty;
    }

    public class OrderItemCreateDto
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }
    }
}