using Lamasat.Application.Interfaces;
using Lamasat.Domain;
using Lamasat.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lamasat.Infrastructure.Repositories
{
    public class PaymentRepository : GenericRepository<Payment>, IPaymentRepository
    {
        public PaymentRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Payment?> GetPaymentByOrderIdAsync(int orderId)
        {
            return await _dbSet
                .Include(p => p.Order)
                .ThenInclude(o => o.User)
                .FirstOrDefaultAsync(p => p.OrderId == orderId);
        }

        public async Task<bool> UpdatePaymentStatusAsync(int paymentId, string status)
        {
            var payment = await GetByIdAsync(paymentId);
            if (payment == null)
                return false;

            payment.Status = status;
            payment.TransactionDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status)
        {
            return await _dbSet
                .Where(p => p.Status == status)
                .Include(p => p.Order)
                .OrderByDescending(p => p.TransactionDate)
                .ToListAsync();
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _dbSet
                .Where(p => p.Status == "Completed")
                .SumAsync(p => p.Order.TotalAmount);
        }

        public async Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _dbSet
                .Where(p => p.Status == "Completed" && p.TransactionDate >= startDate && p.TransactionDate <= endDate)
                .SumAsync(p => p.Order.TotalAmount);
        }
    }
}