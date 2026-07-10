using Lamasat.Application.DTOs.Product;
using Lamasat.Application.DTOs.Seller;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lamasat_MVC.Controllers
{
    [Authorize(Roles = "Seller,Admin")]
    public class VendorController : Controller
    {
        private readonly IProductService _productService;
        private readonly IOrderService _orderService;
        private readonly ISellerService _sellerService;
        private readonly ICategoryService _categoryService;
        private readonly IUserService _userService;

        public VendorController(
            IProductService productService,
            IOrderService orderService,
            ISellerService sellerService,
            ICategoryService categoryService,
            IUserService userService)
        {
            _productService = productService;
            _orderService = orderService;
            _sellerService = sellerService;
            _categoryService = categoryService;
            _userService = userService;
        }

        public async Task<IActionResult> Dashboard()
        {
            var sellerId = await GetSellerId();
            if (!sellerId.HasValue)
                return RedirectToAction("Create");

            var seller = await _sellerService.GetSellerByIdAsync(sellerId.Value);
            var products = await _productService.GetProductsBySellerAsync(sellerId.Value);
            var orders = await _orderService.GetOrdersBySellerAsync(sellerId.Value);
            var pendingOrders = orders.Where(o => o.Status == "Pending" || o.Status == "Processing");

            ViewBag.Seller = seller;
            ViewBag.TotalProducts = products.Count();
            ViewBag.TotalOrders = orders.Count();
            ViewBag.PendingOrders = pendingOrders.Count();
            ViewBag.TotalEarnings = await _orderService.GetTotalSalesForSellerAsync(sellerId.Value);
            ViewBag.Balance = await _sellerService.GetSellerBalanceAsync(sellerId.Value);
            ViewBag.LowStockProducts = products.Where(p => p.Stock <= 10);

            return View(products);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
                return RedirectToAction("Login", "Auth");

            var existingSeller = await _sellerService.GetSellerByUserIdAsync(userId.Value);
            if (existingSeller != null)
                return RedirectToAction("Dashboard");

            var user = await _userService.GetUserByIdAsync(userId.Value);
            ViewBag.UserName = $"{user?.FirstName} {user?.LastName}";
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateSellerDto createDto)
        {
            if (!ModelState.IsValid)
                return View(createDto);

            try
            {
                var seller = await _sellerService.CreateSellerAsync(createDto);
                TempData["Success"] = "Seller account created! Waiting for verification.";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(createDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> AddProduct()
        {
            ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();
            return View(new CreateProductDto());
        }

        [HttpPost]
        public async Task<IActionResult> AddProduct(CreateProductDto createDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();
                return View(createDto);
            }

            try
            {
                var sellerId = await GetSellerId();
                if (!sellerId.HasValue)
                {
                    TempData["Error"] = "You need to be a seller to add products.";
                    return RedirectToAction("Create");
                }

                createDto.SellerId = sellerId.Value;
                var product = await _productService.CreateProductAsync(createDto);
                TempData["Success"] = $"Product '{product.Title}' added successfully!";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();
                return View(createDto);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditProduct(int id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
                return NotFound();

            var sellerId = await GetSellerId();
            if (!sellerId.HasValue || !await _productService.IsProductOwnedBySellerAsync(id, sellerId.Value))
                return Forbid();

            ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();

            var updateDto = new UpdateProductDto
            {
                ProductId = product.ProductId,
                CategoryId = product.CategoryId,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Discount = product.Discount,
                Stock = product.Stock,
                Images = product.Images,
                IsActive = product.IsActive
            };

            return View(updateDto);
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(UpdateProductDto updateDto)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();
                return View(updateDto);
            }

            try
            {
                var sellerId = await GetSellerId();
                if (!sellerId.HasValue || !await _productService.IsProductOwnedBySellerAsync(updateDto.ProductId, sellerId.Value))
                    return Forbid();

                var product = await _productService.UpdateProductAsync(updateDto);
                TempData["Success"] = $"Product '{product?.Title}' updated successfully!";
                return RedirectToAction("Dashboard");
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
                ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();
                return View(updateDto);
            }
        }

        [HttpPost]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var sellerId = await GetSellerId();
            if (!sellerId.HasValue || !await _productService.IsProductOwnedBySellerAsync(id, sellerId.Value))
                return Forbid();

            await _productService.DeleteProductAsync(id);
            TempData["Success"] = "Product deleted successfully!";
            return RedirectToAction("Dashboard");
        }

        public async Task<IActionResult> Orders()
        {
            var sellerId = await GetSellerId();
            if (!sellerId.HasValue)
                return RedirectToAction("Create");

            var orders = await _orderService.GetOrdersBySellerAsync(sellerId.Value);
            return View(orders);
        }

        public async Task<IActionResult> Withdrawals()
        {
            var sellerId = await GetSellerId();
            if (!sellerId.HasValue)
                return RedirectToAction("Create");

            var withdrawals = await _sellerService.GetSellerWithdrawalsAsync(sellerId.Value);
            var balance = await _sellerService.GetSellerBalanceAsync(sellerId.Value);

            ViewBag.Balance = balance;
            return View(withdrawals);
        }

        [HttpPost]
        public async Task<IActionResult> RequestWithdrawal(CreateWithdrawalDto createDto)
        {
            try
            {
                await _sellerService.RequestWithdrawalAsync(createDto);
                TempData["Success"] = "Withdrawal request submitted!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return RedirectToAction("Withdrawals");
        }

        private async Task<int?> GetSellerId()
        {
            var userId = GetCurrentUserId();
            if (!userId.HasValue)
                return null;

            var seller = await _sellerService.GetSellerByUserIdAsync(userId.Value);
            return seller?.SellerId;
        }

        private int? GetCurrentUserId()
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            return userIdClaim != null ? int.Parse(userIdClaim) : null;
        }
    }
}