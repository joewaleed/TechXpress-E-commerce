using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.Category {
    public class CreateCategoryDto {
        [Required]
        [MaxLength(100)]
        public string NameEn { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string NameAr { get; set; } = string.Empty;
    }
}