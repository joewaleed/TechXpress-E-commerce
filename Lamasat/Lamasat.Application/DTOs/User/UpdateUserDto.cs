using System.ComponentModel.DataAnnotations;

namespace Lamasat.Application.DTOs.User
{
    public class UpdateUserDto
    {
        [Required]
        public int UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Phone]
        public string? PhoneNo { get; set; }

        public string? Address { get; set; }

        public string? ProfileImage { get; set; }
    }
}