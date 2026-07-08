using Lamasat.Domain;

namespace Lamasat.Application.Interfaces
{
    public interface IReviewRepository : IGenericRepository<Review>
    {
        Task<IEnumerable<Review>> GetReviewsByProductAsync(int productId);
        Task<IEnumerable<Review>> GetReviewsByUserAsync(int userId);
        Task<decimal> GetAverageRatingForProductAsync(int productId);
        Task<bool> HasUserReviewedProductAsync(int userId, int productId);
        Task<IEnumerable<Review>> GetRecentReviewsAsync(int count = 10);
        Task<Review?> GetReviewWithDetailsAsync(int reviewId);
    }
}