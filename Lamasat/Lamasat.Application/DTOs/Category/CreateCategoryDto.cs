using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.Category
{
    public class CreateCategoryDto
    {
        [Required]
        [MaxLength(100)]
        public string CategoryName { get; set; } = string.Empty;

        [MaxLength(100)]
        public string? SubCategory { get; set; }

        public int? ParentId { get; set; }
    }
}