using Lamasat.Application.Interfaces;
using Lamasat.Domain;
using Lamasat.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Lamasat.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepository<Product>, IProductRepository
    {
        public ProductRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId)
        {
            return await _dbSet
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Include(p => p.Reviews)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsBySellerAsync(int sellerId)
        {
            return await _dbSet
                .Where(p => p.SellerId == sellerId && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Include(p => p.Reviews)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await _dbSet.Where(p => p.IsActive).ToListAsync();

            searchTerm = searchTerm.ToLower();
            return await _dbSet
                .Where(p => p.IsActive &&
                    (p.Title.ToLower().Contains(searchTerm) ||
                     p.Description.ToLower().Contains(searchTerm) ||
                     p.Category.NameAr.ToLower().Contains(searchTerm)||
                     p.Category.NameEn.ToLower().Contains(searchTerm)))
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Include(p => p.Reviews)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetFilteredProductsAsync(
            int? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool? inStock = null,
            string? sortBy = null,
            bool ascending = true)
        {
            var query = _dbSet.Where(p => p.IsActive);

            if (categoryId.HasValue)
                query = query.Where(p => p.CategoryId == categoryId.Value);

            if (minPrice.HasValue)
                query = query.Where(p => p.Price >= minPrice.Value);

            if (maxPrice.HasValue)
                query = query.Where(p => p.Price <= maxPrice.Value);

            if (inStock.HasValue)
                query = query.Where(p => p.Stock > 0 == inStock.Value);  // Stock

            // الترتيب
            query = sortBy?.ToLower() switch
            {
                "price" => ascending ? query.OrderBy(p => p.Price) : query.OrderByDescending(p => p.Price),
                "discount" => ascending ? query.OrderBy(p => p.Discount) : query.OrderByDescending(p => p.Discount),
                "newest" => query.OrderByDescending(p => p.CreatedAt),
                _ => ascending ? query.OrderBy(p => p.Title) : query.OrderByDescending(p => p.Title)
            };

            return await query
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Include(p => p.Reviews)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 10)
        {
            // بما إنه مش موجود IsFeatured، هنرجع أحدث المنتجات
            return await _dbSet
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Include(p => p.Reviews)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetNewArrivalsAsync(int count = 10)
        {
            return await _dbSet
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .Take(count)
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Include(p => p.Reviews)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetOnSaleProductsAsync(int count = 10)
        {
            return await _dbSet
                .Where(p => p.IsActive && p.Discount > 0)
                .OrderByDescending(p => p.Discount)
                .Take(count)
                .Include(p => p.Category)
                .Include(p => p.Seller)
                .Include(p => p.Reviews)
                .ToListAsync();
        }

        public async Task<bool> UpdateStockAsync(int productId, int quantity)
        {
            var product = await GetByIdAsync(productId);
            if (product == null)
                return false;

            if (product.Stock + quantity < 0)  // Stock
                return false;

            product.Stock += quantity;  // Stock
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> IsProductOwnedBySellerAsync(int productId, int sellerId)
        {
            var product = await GetByIdAsync(productId);
            return product != null && product.SellerId == sellerId;
        }

        public async Task<decimal> GetAverageRatingAsync(int productId)
        {
            var product = await GetByIdAsync(productId);
            if (product == null || !product.Reviews.Any())
                return 0m;  

            var totalRating = product.Reviews.Sum(r => r.Rating);
            var count = product.Reviews.Count();
            return totalRating / count;  
        }

        public async Task<int> GetTotalProductCountAsync()
        {
            return await _dbSet.CountAsync(p => p.IsActive);
        }

        public async Task<IEnumerable<Product>> GetProductsWithLowStockAsync(int threshold = 10)
        {
            return await _dbSet
                .Where(p => p.IsActive && p.Stock <= threshold && p.Stock > 0)  // Stock
                .Include(p => p.Seller)
                .Include(p => p.Category)
                .ToListAsync();
        }
    }
}