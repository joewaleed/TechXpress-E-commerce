using CloudinaryDotNet.Actions;
using Lamasat.Application.DTOs.Product;

namespace Lamasat.Application.Interfaces.Services
{
    public interface IProductService
    {
        Task<IEnumerable<ProductDto>> GetAllProductsAsync();
        Task<ProductDto?> GetProductByIdAsync(int id);
        Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<ProductDto>> GetProductsBySellerAsync(int sellerId);
        Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<ProductDto>> GetFilteredProductsAsync(
            int? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool? inStock = null,
            string? sortBy = null,
            bool ascending = true);
        Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count = 10);
        Task<IEnumerable<ProductDto>> GetNewArrivalsAsync(int count = 10);
        Task<IEnumerable<ProductDto>> GetOnSaleProductsAsync(int count = 10);
        Task<ProductDto> CreateProductAsync(CreateProductDto createDto);
        Task<ProductDto?> UpdateProductAsync(UpdateProductDto updateDto);
        Task<bool> DeleteProductAsync(int productId);
        Task<bool> UpdateStockAsync(int productId, int quantity);
        Task<bool> IsProductOwnedBySellerAsync(int productId, int sellerId);
        Task<IEnumerable<ProductDto>> GetProductsWithLowStockAsync(int threshold = 10);
    }
}