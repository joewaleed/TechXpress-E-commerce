using Lamasat.Application.DTOs.Review;

namespace Lamasat.Application.Interfaces.Services
{
    public interface IReviewService
    {
        Task<IEnumerable<ReviewDto>> GetReviewsByProductAsync(int productId);
        Task<IEnumerable<ReviewDto>> GetReviewsByUserAsync(int userId);
        Task<ReviewDto?> GetReviewByIdAsync(int reviewId);
        Task<ReviewDto> CreateReviewAsync(CreateReviewDto createDto);
        Task<ReviewDto?> UpdateReviewAsync(int reviewId, UpdateReviewDto updateDto);
        Task<bool> DeleteReviewAsync(int reviewId);
        Task<decimal> GetAverageRatingForProductAsync(int productId);
        Task<bool> HasUserReviewedProductAsync(int userId, int productId);
        Task<IEnumerable<ReviewDto>> GetRecentReviewsAsync(int count = 10);
    }
}