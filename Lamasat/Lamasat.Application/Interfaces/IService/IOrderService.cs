using Lamasat.Application.DTOs.Order;

namespace Lamasat.Application.Interfaces.Services
{
    public interface IOrderService
    {
        Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(int userId);
        Task<IEnumerable<OrderDto>> GetOrdersBySellerAsync(int sellerId);
        Task<OrderDto?> GetOrderWithDetailsAsync(int orderId);
        Task<OrderDto> CreateOrderAsync(CreateOrderDto createDto);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<IEnumerable<OrderDto>> GetPendingOrdersAsync();
        Task<decimal> GetTotalSalesForSellerAsync(int sellerId);
        Task<int> GetOrderCountByStatusAsync(string status);
        Task<bool> CancelOrderAsync(int orderId);
    }
}