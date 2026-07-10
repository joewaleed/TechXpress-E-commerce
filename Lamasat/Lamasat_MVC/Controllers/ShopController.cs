using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Interfaces.Services;
using Lamasat_MVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Lamasat_MVC.Controllers
{
    public class ShopController : Controller
    {
        private readonly IProductService _productService;
        private readonly ICategoryService _categoryService;

        public ShopController(
            IProductService productService,
            ICategoryService categoryService)
        {
            _productService = productService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Index(
            int? categoryId,
            string? search,
            string? sortBy,
            bool ascending = true,
            int page = 1)
        {
            var products = await _productService.GetFilteredProductsAsync(
                categoryId, null, null, true, sortBy, ascending);

            var viewModel = new ShopViewModel
            {
                Products = products,
                Categories = await _categoryService.GetMainCategoriesAsync(),
                SelectedCategoryId = categoryId,
                SearchTerm = search,
                SortBy = sortBy,
                Ascending = ascending,
                CurrentPage = page,
                TotalPages = (int)Math.Ceiling(products.Count() / 12.0),
                TotalCount = products.Count()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Category(int id, string? sortBy, bool ascending = true) {
            var products = await _productService.GetProductsByCategoryAsync(id);
            var category = await _categoryService.GetCategoryByIdAsync(id);

            // 1. Detect if the user is currently viewing the Arabic version of the site
            var isArabic = CultureInfo.CurrentCulture.TwoLetterISOLanguageName.Equals("ar", StringComparison.OrdinalIgnoreCase);

            // 2. Fall back cleanly to the correct localized field string
            ViewBag.CategoryName = category != null
                ? (isArabic ? category.NameAr : category.NameEn)
                : "Category";

            ViewBag.CategoryId = id;

            // Apply sorting (This logic remains perfect!)
            products = sortBy?.ToLower() switch {
                "price" => ascending ? products.OrderBy(p => p.Price) : products.OrderByDescending(p => p.Price),
                "name" => ascending ? products.OrderBy(p => p.Title) : products.OrderByDescending(p => p.Title),
                "newest" => products.OrderByDescending(p => p.CreatedAt),
                _ => products
            };

            return View(products);
        }

        public async Task<IActionResult> Search(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return RedirectToAction("Index");

            var products = await _productService.SearchProductsAsync(q);
            ViewBag.SearchTerm = q;
            ViewBag.ResultCount = products.Count();
            return View(products);
        }
    }
}