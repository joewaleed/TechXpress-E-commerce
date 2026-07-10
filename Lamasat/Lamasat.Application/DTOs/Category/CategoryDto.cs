namespace Lamasat.Application.DTOs.Category
{
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string NameEn { get; set; } = string.Empty;
        public string NameAr { get; set; } = string.Empty;
        public string? SubCategory { get; set; }
        public int? ParentId { get; set; }
        public string? ParentName { get; set; }
        public int ProductCount { get; set; }
        public List<CategoryDto> SubCategories { get; set; } = new();
    }
}