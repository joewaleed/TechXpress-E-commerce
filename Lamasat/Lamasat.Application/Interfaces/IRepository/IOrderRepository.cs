using Lamasat.Domain;

namespace Lamasat.Application.Interfaces
{
    public interface IOrderRepository : IGenericRepository<Order>
    {
        Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId);
        Task<IEnumerable<Order>> GetOrdersBySellerAsync(int sellerId);
        Task<Order?> GetOrderWithDetailsAsync(int orderId);
        Task<bool> UpdateOrderStatusAsync(int orderId, string status);
        Task<IEnumerable<Order>> GetPendingOrdersAsync();
        Task<decimal> GetTotalSalesForSellerAsync(int sellerId);
        Task<int> GetOrderCountByStatusAsync(string status);
    }
}