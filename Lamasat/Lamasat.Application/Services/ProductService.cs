using AutoMapper;
using Lamasat.Application.DTOs.Product;
using Lamasat.Application.Interfaces;
using Lamasat.Application.Interfaces.Services;
using Lamasat.Domain;

namespace Lamasat.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            var products = await _productRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _productRepository.GetByIdAsync(id);
            return product == null ? null : _mapper.Map<ProductDto>(product);
        }

        public async Task<IEnumerable<ProductDto>> GetProductsByCategoryAsync(int categoryId)
        {
            var products = await _productRepository.GetProductsByCategoryAsync(categoryId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetProductsBySellerAsync(int sellerId)
        {
            var products = await _productRepository.GetProductsBySellerAsync(sellerId);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> SearchProductsAsync(string searchTerm)
        {
            var products = await _productRepository.SearchProductsAsync(searchTerm);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetFilteredProductsAsync(
            int? categoryId = null,
            decimal? minPrice = null,
            decimal? maxPrice = null,
            bool? inStock = null,
            string? sortBy = null,
            bool ascending = true)
        {
            var products = await _productRepository.GetFilteredProductsAsync(
                categoryId, minPrice, maxPrice, inStock, sortBy, ascending);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetFeaturedProductsAsync(int count = 10)
        {
            var products = await _productRepository.GetFeaturedProductsAsync(count);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetNewArrivalsAsync(int count = 10)
        {
            var products = await _productRepository.GetNewArrivalsAsync(count);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<IEnumerable<ProductDto>> GetOnSaleProductsAsync(int count = 10)
        {
            var products = await _productRepository.GetOnSaleProductsAsync(count);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createDto)
        {
            var product = _mapper.Map<Product>(createDto);
            product.IsActive = true;
            product.CreatedAt = DateTime.UtcNow;

            await _productRepository.AddAsync(product);
            await _productRepository.SaveChangesAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<ProductDto?> UpdateProductAsync(UpdateProductDto updateDto)
        {
            var product = await _productRepository.GetByIdAsync(updateDto.ProductId);
            if (product == null)
                return null;

            _mapper.Map(updateDto, product);
            await _productRepository.SaveChangesAsync();

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<bool> DeleteProductAsync(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return false;

            product.IsActive = false; 
            await _productRepository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateStockAsync(int productId, int quantity)
        {
            return await _productRepository.UpdateStockAsync(productId, quantity);
        }

        public async Task<bool> IsProductOwnedBySellerAsync(int productId, int sellerId)
        {
            return await _productRepository.IsProductOwnedBySellerAsync(productId, sellerId);
        }

        public async Task<IEnumerable<ProductDto>> GetProductsWithLowStockAsync(int threshold = 10)
        {
            var products = await _productRepository.GetProductsWithLowStockAsync(threshold);
            return _mapper.Map<IEnumerable<ProductDto>>(products);
        }
    }
}