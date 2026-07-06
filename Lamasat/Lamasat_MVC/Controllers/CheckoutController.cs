using Lamasat.Application.DTOs.Order;
using Lamasat.Application.Interfaces.Services;
using Lamasat_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lamasat_MVC.Controllers
{
    [Authorize]
    public class CheckoutController : Controller
    {
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;

        public CheckoutController(
            IOrderService orderService,
            IProductService productService)
        {
            _orderService = orderService;
            _productService = productService;
        }

        public IActionResult Index()
        {
            var cart = GetCartFromSession();
            if (!cart.Items.Any())
            {
                TempData["Error"] = "Your cart is empty";
                return RedirectToAction("Index", "Cart");
            }

            var viewModel = new CheckoutViewModel
            {
                Cart = cart,
                Order = new CreateOrderDto
                {
                    UserId = GetCurrentUserId() ?? 0,
                    Items = cart.Items.Select(i => new OrderItemCreateDto
                    {
                        ProductId = i.ProductId,
                        Quantity = i.Quantity
                    }).ToList()
                }
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder(string paymentMethod)
        {
            var cart = GetCartFromSession();
            if (!cart.Items.Any())
            {
                TempData["Error"] = "Your cart is empty";
                return RedirectToAction("Index", "Cart");
            }

            var userId = GetCurrentUserId();
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var createOrderDto = new CreateOrderDto
            {
                UserId = userId.Value,
                PaymentMethod = paymentMethod,
                Items = cart.Items.Select(i => new OrderItemCreateDto
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity
                }).ToList()
            };

            try
            {
                var order = await _orderService.CreateOrderAsync(createOrderDto);

                // Clear cart
                SaveCartToSession(new CartViewModel());

                TempData["Success"] = $"Order #{order.OrderId} placed successfully!";
                return RedirectToAction("Details", "Order", new { id = order.OrderId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Index");
            }
        }

        private CartViewModel GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            return string.IsNullOrEmpty(cartJson)
                ? new CartViewModel()
                : System.Text.Json.JsonSerializer.Deserialize<CartViewModel>(cartJson) ?? new CartViewModel();
        }

        private void SaveCartToSession(CartViewModel cart)
        {
            HttpContext.Session.SetString("Cart", System.Text.Json.JsonSerializer.Serialize(cart));
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return userIdClaim != null ? int.Parse(userIdClaim) : null;
        }
    }
}