using Lamasat.Application.DTOs.Category;

namespace Lamasat.Application.Interfaces.IService
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryDto>> GetAllCategoriesAsync();
        Task<CategoryDto?> GetCategoryByIdAsync(int id);
        Task<CategoryDto?> GetCategoryWithProductsAsync(int categoryId);
        Task<IEnumerable<CategoryDto>> GetMainCategoriesAsync();
        Task<IEnumerable<CategoryDto>> GetSubCategoriesAsync(int parentId);
        Task<CategoryDto> CreateCategoryAsync(CreateCategoryDto createDto);
        Task<CategoryDto?> UpdateCategoryAsync(int categoryId, CreateCategoryDto updateDto);
        Task<bool> DeleteCategoryAsync(int categoryId);
        Task<bool> CategoryExistsAsync(int categoryId);
        Task<bool> IsCategoryInUseAsync(int categoryId);
    }
}