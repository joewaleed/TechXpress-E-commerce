using Lamasat.Application.DTOs.Order;

namespace Lamasat.Application.Interfaces.Services
{
    public interface IPaymentService
    {
        Task<PaymentDto?> GetPaymentByIdAsync(int paymentId);
        Task<PaymentDto?> GetPaymentByOrderIdAsync(int orderId);
        Task<IEnumerable<PaymentDto>> GetPaymentsByStatusAsync(string status);
        Task<bool> UpdatePaymentStatusAsync(int paymentId, string status);
        Task<bool> ProcessPaymentAsync(int paymentId);
        Task<bool> CancelPaymentAsync(int paymentId);
        Task<decimal> GetTotalRevenueAsync();
        Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync();
    }
}