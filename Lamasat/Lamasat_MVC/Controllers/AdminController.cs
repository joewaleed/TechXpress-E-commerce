using Lamasat.Application.DTOs.Category;
using Lamasat.Application.DTOs.Seller;
using Lamasat.Application.DTOs.User;
using Lamasat.Application.Interfaces.IService;
using Lamasat.Application.Services;
using Lamasat_MVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lamasat_MVC.Controllers {
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller {
        private readonly ICategoryService _categoryService;
        private readonly ISellerService _sellerService;
        private readonly IUserService _userService;

        public AdminController(ICategoryService categoryService, ISellerService sellerService, IUserService userService) {
            _categoryService = categoryService;
            _sellerService = sellerService;
            _userService = userService;
        }


        public async Task<IActionResult> Index(string tab = "dashboard") {
            var categories = await _categoryService.GetAllCategoriesAsync();
            var users = await _userService.GetAllUsersAsync();

            var viewModel = new AdminDashboardViewModel {
                Categories = categories,
                AllUsers = users
            };

            ViewBag.ActiveTab = tab;

            return View(viewModel);
        }

        public async Task<IActionResult> SellerProfile(int sellerId) {
            var seller = await _sellerService.GetSellerByIdAsync(sellerId);
            if (seller == null) return NotFound();
            return View(seller);
        }

        [HttpPost]
        public async Task<IActionResult> ProcessSeller(int sellerId, string status, string? reason) {
            var sellerDto = await _sellerService.GetSellerByIdAsync(sellerId);
            if (sellerDto == null) return NotFound();

            var updateDto = new UpdateSellerDto {
                SellerId = sellerDto.SellerId,
                StoreName = sellerDto.StoreName,
                VerificationStatus = status,
                RejectionReason = reason
            };

            // 3. Now pass the Update DTO to the service
            await _sellerService.UpdateSellerAsync(updateDto);

            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> SellerDetails(int sellerId) {
            var seller = await _sellerService.GetSellerByIdAsync(sellerId);
            return View(seller);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCategory(CreateCategoryDto dto) {
            if (!ModelState.IsValid) {
                var categories = await _categoryService.GetAllCategoriesAsync();
                return View("Index", categories);
            }

            await _categoryService.CreateCategoryAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategoryAjax([FromBody] CreateCategoryDto dto) {
            if (!ModelState.IsValid) return Json(new { success = false });

            var category = await _categoryService.CreateCategoryAsync(dto);

            return Json(new { success = true, categoryId = category.CategoryId });
        }

        [HttpPost]
        public async Task<IActionResult> ApproveSeller(int sellerId) {
            // Fetches profile record, changes status tracker string to "Approved", and saves context
            var success = await _sellerService.UpdateVerificationStatusAsync(sellerId, "Approved");
            return Json(new { success = success });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUserStatus(int userId, string actionType) {
            if (actionType == "Ban") {
                await _userService.ToggleUserStatusAsync(userId, isActive: false);
            } else if (actionType == "Unban") {
                await _userService.ToggleUserStatusAsync(userId, isActive: true);
            }

            return RedirectToAction(nameof(Index), new { tab = "sellers" });
        }

        [HttpPost]
        public async Task<IActionResult> RejectSeller(int sellerId) {
            var success = await _sellerService.UpdateVerificationStatusAsync(sellerId, "Rejected");
            return Json(new { success = success });
        }
    }
}