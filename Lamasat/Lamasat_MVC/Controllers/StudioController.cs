using Lamasat.Application.DTOs.Product;
using Lamasat.Application.DTOs.Seller;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Application.Services;
using Lamasat.Domain;
using Lamasat.Infrastructure;
using Lamasat.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lamasat.Web.Controllers {
    [Authorize(Roles = "Seller,Seeker")]
    public class StudioController : Controller {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;
        private readonly ISellerService _sellerService;
        private readonly ICloudinaryService _cloudinaryService;
        private readonly AppDbContext _context;

        public StudioController(
            IProductService productService,
            ICategoryService categoryService,
            ISellerService sellerService,
            ICloudinaryService cloudinaryService,
            AppDbContext context) {
            _productService = productService;
            _categoryService = categoryService;
            _sellerService = sellerService;
            _cloudinaryService = cloudinaryService;
            _context = context;
        }

        [HttpGet]
        public IActionResult ApplyForStore() {
            var model = new Lamasat.Application.DTOs.Seller.UpdateSellerDto();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Archive(int id) {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.IsActive = false;
            _context.Update(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Unarchive(int id) {
            var product = await _context.Products.FindAsync(id);
            if (product == null) return NotFound();

            product.IsActive = true;
            _context.Update(product);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Index() {
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");
            var seller = await _sellerService.GetSellerByUserIdAsync(userId);
            if (seller == null) return View("ApplyForStore");
            if (seller.VerificationStatus != "Approved") return View("PendingReview");
            ViewBag.Categories = await _categoryService.GetAllCategoriesAsync();
            var products = await _productService.GetProductsBySellerAsync(seller.SellerId);
            ViewBag.Products = products ?? new List<ProductDto>();

            return View();
        }

        private async Task<int?> GetSellerId() {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (int.TryParse(userIdClaim, out int userId)) {
                var sellerProfile = await _sellerService.GetSellerByUserIdAsync(userId);

                if (sellerProfile != null) {
                    return sellerProfile.SellerId;
                }
            }

            return null;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto) {
            if (!ModelState.IsValid) {
                ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();
                return View(dto);
            }

            try {
                var sellerId = await GetSellerId();
                if (!sellerId.HasValue) {
                    TempData["Error"] = "You need to be a seller to add products.";
                    return RedirectToAction(nameof(Index));
                }

                dto.SellerId = sellerId.Value;

                var product = await _productService.CreateProductAsync(dto);

                TempData["Success"] = $"Product '{product.Title}' added successfully!";
                return RedirectToAction(nameof(Index));
            } catch (Exception ex) {
                TempData["Error"] = ex.Message;
                ViewBag.Categories = await _categoryService.GetMainCategoriesAsync();
                return View(dto);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateProfile(UpdateSellerDto dto) {
            if (dto.LogoFile != null) {
                dto.LogoUrl = await _cloudinaryService.UploadLogoAsync(dto.LogoFile);
            }
            await _sellerService.UpdateSellerAsync(dto);
            return RedirectToAction(nameof(Index));
        }
    }
}