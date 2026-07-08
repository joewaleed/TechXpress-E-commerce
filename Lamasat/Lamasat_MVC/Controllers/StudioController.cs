using Lamasat.Application.DTOs.Product;
using Lamasat.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Lamasat.Web.Controllers {
    [Authorize(Roles = "Seller,Seeker")]
    public class StudioController : Controller {
        private readonly IProductService _productService;

        public StudioController(IProductService productService) {
            _productService = productService;
        }

        [HttpGet]
        public IActionResult Index() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProduct(CreateProductDto dto) {
            if (!ModelState.IsValid) {
                return View("Index", dto);
            }

            try {
                if (!User.IsInRole("Seeker")) {
                    dto.HandmadeCreditName = null;
                }
                await _productService.CreateProductAsync(dto);

                TempData["Success"] = "Product added successfully!";
                return RedirectToAction(nameof(Index));
            } catch (Exception ex) {
                ModelState.AddModelError("", ex.Message);
                return View("Index", dto);
            }
        }
    }
}