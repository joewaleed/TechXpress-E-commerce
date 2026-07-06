using Lamasat.Domain;

namespace Lamasat.Application.Interfaces
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<Category?> GetCategoryWithProductsAsync(int categoryId);
        Task<IEnumerable<Category>> GetMainCategoriesAsync();
        Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
        Task<IEnumerable<Category>> GetCategoriesWithProductCountsAsync();
        Task<bool> CategoryExistsAsync(int categoryId);
        Task<bool> IsCategoryInUseAsync(int categoryId);
    }
}