using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Lamasat_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lamasat_MVC.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IUserService _userService;
        private readonly IOrderService _orderService;
        private readonly IProductService _productService;
        private readonly ISellerService _sellerService;
        private readonly IReviewService _reviewService;

        public DashboardController(
            IUserService userService,
            IOrderService orderService,
            IProductService productService,
            ISellerService sellerService,
            IReviewService reviewService)
        {
            _userService = userService;
            _orderService = orderService;
            _productService = productService;
            _sellerService = sellerService;
            _reviewService = reviewService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var user = await _userService.GetUserByIdAsync(userId.Value);
            if (user == null)
                return RedirectToAction("Login", "Auth");

            var orders = await _orderService.GetOrdersByUserAsync(userId.Value);
            var reviews = await _reviewService.GetReviewsByUserAsync(userId.Value);

            var viewModel = new DashboardViewModel
            {
                User = user,
                RecentOrders = orders.Take(5),
                TotalOrders = orders.Count(),
                TotalSpent = orders.Sum(o => o.TotalAmount),
                PendingOrders = orders.Count(o => o.Status == "Pending"),
                CompletedOrders = orders.Count(o => o.Status == "Completed" || o.Status == "Delivered"),
                TotalReviews = reviews.Count()
            };

            // Check if user is seller
            var seller = await _sellerService.GetSellerByUserIdAsync(userId.Value);
            if (seller != null)
            {
                viewModel.IsSeller = true;
                viewModel.VerificationStatus = seller.VerificationStatus;
                viewModel.Balance = seller.Balance;

                var sellerProducts = await _productService.GetProductsBySellerAsync(seller.SellerId);
                viewModel.TotalProducts = sellerProducts.Count();
                viewModel.LowStockProducts = sellerProducts.Where(p => p.Stock <= 10).Take(5);

                var sellerOrders = await _orderService.GetOrdersBySellerAsync(seller.SellerId);
                viewModel.TotalSales = sellerOrders.Count();
                viewModel.TotalEarnings = await _orderService.GetTotalSalesForSellerAsync(seller.SellerId);
                viewModel.RecentSellerOrders = sellerOrders.Take(5);
            }

            return View(viewModel);
        }

        public async Task<IActionResult> Orders()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var orders = await _orderService.GetOrdersByUserAsync(userId.Value);
            return View(orders);
        }

        public async Task<IActionResult> OrderDetails(int id)
        {
            var order = await _orderService.GetOrderWithDetailsAsync(id);
            if (order == null)
                return NotFound();

            var userId = GetCurrentUserId();
            if (order.UserId != userId && !User.IsInRole("Admin"))
                return Forbid();

            return View(order);
        }

        [HttpPost]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
                return Json(new { success = false, message = "Please login" });

            try
            {
                var result = await _orderService.CancelOrderAsync(id);
                if (result)
                    return Json(new { success = true, message = "Order cancelled successfully" });

                return Json(new { success = false, message = "Unable to cancel order" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return userIdClaim != null ? int.Parse(userIdClaim) : null;
        }
    }
}