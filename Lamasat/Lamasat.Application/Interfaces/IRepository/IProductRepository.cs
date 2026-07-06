using Lamasat.Domain;

namespace Lamasat.Application.Interfaces
{
    public interface IProductRepository : IGenericRepository<Product>
    {
        Task<IEnumerable<Product>> GetProductsByCategoryAsync(int categoryId);
        Task<IEnumerable<Product>> GetProductsBySellerAsync(int sellerId);
        Task<IEnumerable<Product>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<Product>> GetFilteredProductsAsync(
            int? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool? inStock = null,
            string? sortBy = null,
            bool ascending = true);
        Task<IEnumerable<Product>> GetFeaturedProductsAsync(int count = 10);
        Task<IEnumerable<Product>> GetNewArrivalsAsync(int count = 10);
        Task<IEnumerable<Product>> GetOnSaleProductsAsync(int count = 10);
        Task<bool> UpdateStockAsync(int productId, int quantity);
        Task<bool> IsProductOwnedBySellerAsync(int productId, int sellerId);
        Task<decimal> GetAverageRatingAsync(int productId);
        Task<int> GetTotalProductCountAsync();
        Task<IEnumerable<Product>> GetProductsWithLowStockAsync(int threshold = 10);
    }
}