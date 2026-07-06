using Lamasat.Application.Interfaces;
using Lamasat.Domain;
using Lamasat.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lamasat.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepository<Order>, IOrderRepository
    {
        public OrderRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Order>> GetOrdersByUserAsync(int userId)
        {
            return await _dbSet
                .Where(o => o.UserId == userId)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.Payment)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Order>> GetOrdersBySellerAsync(int sellerId)
        {
            return await _dbSet
                .Where(o => o.OrderItems.Any(oi => oi.Product.SellerId == sellerId))
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.Payment)
                .Include(o => o.User)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<Order?> GetOrderWithDetailsAsync(int orderId)
        {
            return await _dbSet
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.Seller)
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .ThenInclude(p => p.Category)
                .Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == orderId);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            var order = await GetByIdAsync(orderId);
            if (order == null)
                return false;

            order.Status = status;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Order>> GetPendingOrdersAsync()
        {
            return await _dbSet
                .Where(o => o.Status == "Pending" || o.Status == "Processing")
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Product)
                .Include(o => o.User)
                .OrderBy(o => o.CreatedAt)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalSalesForSellerAsync(int sellerId)
        {
            return await _dbSet
                .Where(o => o.Status == "Completed" || o.Status == "Delivered")
                .SelectMany(o => o.OrderItems)
                .Where(oi => oi.Product.SellerId == sellerId)
                .SumAsync(oi => oi.UnitPrice * oi.Quantity);
        }

        public async Task<int> GetOrderCountByStatusAsync(string status)
        {
            return await _dbSet
                .CountAsync(o => o.Status == status);
        }
    }
}