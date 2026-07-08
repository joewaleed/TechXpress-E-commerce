using Lamasat.Domain;

namespace Lamasat.Application.Interfaces
{
    public interface IPaymentRepository : IGenericRepository<Payment>
    {
        Task<Payment?> GetPaymentByOrderIdAsync(int orderId);
        Task<bool> UpdatePaymentStatusAsync(int paymentId, string status);
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status);
        Task<decimal> GetTotalRevenueAsync();
        Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate);
    }
}