using Lamasat.Application.DTOs.Category;
using Lamasat.Application.DTOs.Product;

namespace Lamasat_MVC.Models
{
    public class ShopViewModel
    {
        public IEnumerable<ProductDto> Products { get; set; } = new List<ProductDto>();
        public IEnumerable<CategoryDto> Categories { get; set; } = new List<CategoryDto>();
        public int? SelectedCategoryId { get; set; }
        public string? SearchTerm { get; set; }
        public string? SortBy { get; set; }
        public bool Ascending { get; set; } = true;
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int PageSize { get; set; } = 12;
        public int TotalCount { get; set; }
    }
}