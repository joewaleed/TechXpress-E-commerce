using Lamasat.Application.DTOs.Review;
using Lamasat.Application.Interfaces.Services;
using Lamasat_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lamasat_MVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;
        private readonly IReviewService _reviewService;
        private readonly IAuthService _authService;

        public ProductController(
            IProductService productService,
            IReviewService reviewService,
            IAuthService authService)
        {
            _productService = productService;
            _reviewService = reviewService;
            _authService = authService;
        }

        public async Task<IActionResult> Details(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            var reviews = await _reviewService.GetReviewsByProductAsync(id);
            var userId = GetCurrentUserId();

            var viewModel = new ProductViewModel
            {
                Product = product,
                Reviews = reviews,
                HasUserReviewed = userId.HasValue && await _reviewService.HasUserReviewedProductAsync(userId.Value, id),
                UserId = userId ?? 0,
                IsInCart = IsInCart(id)
            };

            return View(viewModel);
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddReview(CreateReviewDto reviewDto)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill all required fields";
                return RedirectToAction("Details", new { id = reviewDto.ProductId });
            }

            try
            {
                await _reviewService.CreateReviewAsync(reviewDto);
                TempData["Success"] = "Review added successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Details", new { id = reviewDto.ProductId });
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> DeleteReview(int id, int productId)
        {
            try
            {
                await _reviewService.DeleteReviewAsync(id);
                TempData["Success"] = "Review deleted successfully!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Details", new { id = productId });
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return userIdClaim != null ? int.Parse(userIdClaim) : null;
        }

        private bool IsInCart(int productId)
        {
            var cart = GetCartFromSession();
            return cart.Items.Any(i => i.ProductId == productId);
        }

        private CartViewModel GetCartFromSession()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            return string.IsNullOrEmpty(cartJson)
                ? new CartViewModel()
                : System.Text.Json.JsonSerializer.Deserialize<CartViewModel>(cartJson) ?? new CartViewModel();
        }
    }
}