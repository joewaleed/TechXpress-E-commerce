using AutoMapper;
using Lamasat.Application.DTOs.Order;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Domain;

namespace Lamasat.Application.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IPaymentRepository _paymentRepository;
        private readonly IMapper _mapper;
        private const decimal PLATFORM_CUT_PERCENTAGE = 0.05m; // 5%

        public OrderService(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IPaymentRepository paymentRepository,
            IMapper mapper)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _paymentRepository = paymentRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersByUserAsync(int userId)
        {
            var orders = await _orderRepository.GetOrdersByUserAsync(userId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<IEnumerable<OrderDto>> GetOrdersBySellerAsync(int sellerId)
        {
            var orders = await _orderRepository.GetOrdersBySellerAsync(sellerId);
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<OrderDto?> GetOrderWithDetailsAsync(int orderId)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            return order == null ? null : _mapper.Map<OrderDto>(order);
        }

        public async Task<OrderDto> CreateOrderAsync(CreateOrderDto createDto)
        {
            // 1. Calculate total amount and validate stock
            decimal totalAmount = 0;
            var orderItems = new List<OrderItem>();

            foreach (var item in createDto.Items)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product == null)
                    throw new Exception($"Product with ID {item.ProductId} not found");

                if (product.Stock < item.Quantity)
                    throw new Exception($"Insufficient stock for product: {product.Title}");

                totalAmount += product.Price * item.Quantity;

                orderItems.Add(new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    UnitPrice = product.Price
                });

                // Update stock
                await _productRepository.UpdateStockAsync(item.ProductId, -item.Quantity);
            }

            // 2. Calculate platform cut
            var platformCut = totalAmount * PLATFORM_CUT_PERCENTAGE;

            // 3. Create order
            var order = new Order
            {
                UserId = createDto.UserId,
                TotalAmount = totalAmount,
                PlatformCut = platformCut,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                OrderItems = orderItems
            };

            await _orderRepository.AddAsync(order);
            await _orderRepository.SaveChangesAsync();

            // 4. Create payment
            var payment = new Payment
            {
                OrderId = order.OrderId,
                Method = createDto.PaymentMethod,
                Status = "Pending",
                TransactionDate = DateTime.UtcNow
            };

            await _paymentRepository.AddAsync(payment);
            await _paymentRepository.SaveChangesAsync();

            // 5. Return order with details
            var createdOrder = await _orderRepository.GetOrderWithDetailsAsync(order.OrderId);
            return _mapper.Map<OrderDto>(createdOrder);
        }

        public async Task<bool> UpdateOrderStatusAsync(int orderId, string status)
        {
            return await _orderRepository.UpdateOrderStatusAsync(orderId, status);
        }

        public async Task<IEnumerable<OrderDto>> GetPendingOrdersAsync()
        {
            var orders = await _orderRepository.GetPendingOrdersAsync();
            return _mapper.Map<IEnumerable<OrderDto>>(orders);
        }

        public async Task<decimal> GetTotalSalesForSellerAsync(int sellerId)
        {
            return await _orderRepository.GetTotalSalesForSellerAsync(sellerId);
        }

        public async Task<int> GetOrderCountByStatusAsync(string status)
        {
            return await _orderRepository.GetOrderCountByStatusAsync(status);
        }

        public async Task<bool> CancelOrderAsync(int orderId)
        {
            var order = await _orderRepository.GetOrderWithDetailsAsync(orderId);
            if (order == null || order.Status != "Pending")
                return false;

            // Return stock to products
            foreach (var item in order.OrderItems)
            {
                await _productRepository.UpdateStockAsync(item.ProductId, item.Quantity);
            }

            // Update order status
            order.Status = "Cancelled";
            await _orderRepository.SaveChangesAsync();

            // Update payment status
            if (order.Payment != null)
            {
                order.Payment.Status = "Cancelled";
                await _paymentRepository.SaveChangesAsync();
            }

            return true;
        }
    }
}