using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.Review
{
    public class UpdateReviewDto
    {
        [Required]
        public int ReviewId { get; set; }

        [Required]
        [Range(1, 5)]
        public int Rating { get; set; }

        [MaxLength(500)]
        public string? Comment { get; set; }
    }
}