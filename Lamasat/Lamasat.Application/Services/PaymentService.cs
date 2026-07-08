using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AutoMapper;
using Lamasat.Application.DTOs.Order;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Domain;

namespace Lamasat.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IOrderRepository orderRepository,
            IMapper mapper)
        {
            _paymentRepository = paymentRepository;
            _orderRepository = orderRepository;
            _mapper = mapper;
        }

        public async Task<PaymentDto?> GetPaymentByIdAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<PaymentDto?> GetPaymentByOrderIdAsync(int orderId)
        {
            var payment = await _paymentRepository.GetPaymentByOrderIdAsync(orderId);
            return payment == null ? null : _mapper.Map<PaymentDto>(payment);
        }

        public async Task<IEnumerable<PaymentDto>> GetPaymentsByStatusAsync(string status)
        {
            var payments = await _paymentRepository.GetPaymentsByStatusAsync(status);
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }

        public async Task<bool> UpdatePaymentStatusAsync(int paymentId, string status)
        {
            return await _paymentRepository.UpdatePaymentStatusAsync(paymentId, status);
        }

        public async Task<bool> ProcessPaymentAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return false;

            if (payment.Status != "Pending")
                return false;

            // Simulate payment processing
            payment.Status = "Completed";
            payment.TransactionDate = DateTime.UtcNow;

            // Update order status
            await _orderRepository.UpdateOrderStatusAsync(payment.OrderId, "Processing");

            await _paymentRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelPaymentAsync(int paymentId)
        {
            var payment = await _paymentRepository.GetByIdAsync(paymentId);
            if (payment == null)
                return false;

            if (payment.Status == "Completed")
                return false;

            payment.Status = "Cancelled";
            await _paymentRepository.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            return await _paymentRepository.GetTotalRevenueAsync();
        }

        public async Task<decimal> GetRevenueByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            return await _paymentRepository.GetRevenueByDateRangeAsync(startDate, endDate);
        }

        public async Task<IEnumerable<PaymentDto>> GetAllPaymentsAsync()
        {
            var payments = await _paymentRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<PaymentDto>>(payments);
        }
    }
}