using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Lamasat.Application.DTOs.Review;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Domain;

namespace Lamasat.Application.Services
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ReviewService(
            IReviewRepository reviewRepository,
            IProductRepository productRepository,
            IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByProductAsync(int productId)
        {
            var reviews = await _reviewRepository.GetReviewsByProductAsync(productId);
            return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
        }

        public async Task<IEnumerable<ReviewDto>> GetReviewsByUserAsync(int userId)
        {
            var reviews = await _reviewRepository.GetReviewsByUserAsync(userId);
            return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
        }

        public async Task<ReviewDto?> GetReviewByIdAsync(int reviewId)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            return review == null ? null : _mapper.Map<ReviewDto>(review);
        }

        public async Task<ReviewDto> CreateReviewAsync(CreateReviewDto createDto)
        {
            // Check if product exists
            var product = await _productRepository.GetByIdAsync(createDto.ProductId);
            if (product == null)
                throw new Exception($"Product with ID {createDto.ProductId} not found");

            // Check if user already reviewed this product
            if (await _reviewRepository.HasUserReviewedProductAsync(createDto.UserId, createDto.ProductId))
                throw new Exception("You have already reviewed this product");

            var review = _mapper.Map<Review>(createDto);
            review.CreatedAt = DateTime.UtcNow;

            await _reviewRepository.AddAsync(review);
            await _reviewRepository.SaveChangesAsync();

            return _mapper.Map<ReviewDto>(review);
        }

        public async Task<ReviewDto?> UpdateReviewAsync(int reviewId, UpdateReviewDto updateDto)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
                return null;

            _mapper.Map(updateDto, review);
            await _reviewRepository.SaveChangesAsync();

            return _mapper.Map<ReviewDto>(review);
        }

        public async Task<bool> DeleteReviewAsync(int reviewId)
        {
            var review = await _reviewRepository.GetByIdAsync(reviewId);
            if (review == null)
                return false;

            _reviewRepository.Delete(review);
            await _reviewRepository.SaveChangesAsync();
            return true;
        }

        public async Task<decimal> GetAverageRatingForProductAsync(int productId)
        {
            return await _reviewRepository.GetAverageRatingForProductAsync(productId);
        }

        public async Task<bool> HasUserReviewedProductAsync(int userId, int productId)
        {
            return await _reviewRepository.HasUserReviewedProductAsync(userId, productId);
        }

        public async Task<IEnumerable<ReviewDto>> GetRecentReviewsAsync(int count = 10)
        {
            var reviews = await _reviewRepository.GetRecentReviewsAsync(count);
            return _mapper.Map<IEnumerable<ReviewDto>>(reviews);
        }
    }
}