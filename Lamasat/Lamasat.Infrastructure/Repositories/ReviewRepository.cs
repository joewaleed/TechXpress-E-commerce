using Lamasat.Application.Interfaces;
using Lamasat.Domain;
using Lamasat.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lamasat.Infrastructure.Repositories
{
    public class ReviewRepository : GenericRepository<Review>, IReviewRepository
    {
        public ReviewRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Review>> GetReviewsByProductAsync(int productId)
        {
            return await _dbSet
                .Where(r => r.ProductId == productId)
                .Include(r => r.User)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Review>> GetReviewsByUserAsync(int userId)
        {
            return await _dbSet
                .Where(r => r.UserId == userId)
                .Include(r => r.Product)
                .ThenInclude(p => p.Seller)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
        }

        public async Task<decimal> GetAverageRatingForProductAsync(int productId)
        {
            var product = await _dbSet
                .Where(r => r.ProductId == productId)
                .ToListAsync();

            if (!product.Any())
                return 0m;

            var totalRating = product.Sum(r => r.Rating);
            var count = product.Count();
            return totalRating / count;
        }

        public async Task<bool> HasUserReviewedProductAsync(int userId, int productId)
        {
            return await _dbSet
                .AnyAsync(r => r.UserId == userId && r.ProductId == productId);
        }

        public async Task<IEnumerable<Review>> GetRecentReviewsAsync(int count = 10)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Product)
                .OrderByDescending(r => r.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        public async Task<Review?> GetReviewWithDetailsAsync(int reviewId)
        {
            return await _dbSet
                .Include(r => r.User)
                .Include(r => r.Product)
                .ThenInclude(p => p.Seller)
                .FirstOrDefaultAsync(r => r.ReviewId == reviewId);
        }
    }
}