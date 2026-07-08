using Lamasat.Application.Interfaces;
using Lamasat.Domain;
using Lamasat.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Lamasat.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepository<Category>, ICategoryRepository
    {
        public CategoryRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<Category?> GetCategoryWithProductsAsync(int categoryId)
        {
            return await _dbSet
                .Include(c => c.Products)
                .ThenInclude(p => p.Seller)
                .Include(c => c.Products)
                .ThenInclude(p => p.Reviews)
                .FirstOrDefaultAsync(c => c.CategoryId == categoryId);
        }

        public async Task<IEnumerable<Category>> GetMainCategoriesAsync()
        {
            return await _dbSet
                .Where(c => c.ParentId == null)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId)
        {
            return await _dbSet
                .Where(c => c.ParentId == parentId)
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetCategoriesWithProductCountsAsync()
        {
            return await _dbSet
                .Include(c => c.Products)
                .Select(c => new Category
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    Products = c.Products.Where(p => p.IsActive).ToList()
                })
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<bool> CategoryExistsAsync(int categoryId)
        {
            return await _dbSet.AnyAsync(c => c.CategoryId == categoryId);
        }

        public async Task<bool> IsCategoryInUseAsync(int categoryId)
        {
            return await _dbSet.AnyAsync(c => c.CategoryId == categoryId && c.Products.Any());
        }
    }
}