using System.ComponentModel.DataAnnotations;

namespace Lamasat_MVC.Models
{
    public class RegisterViewModel
    {
        [Required]
        [Display(Name = "First Name")]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Last Name")]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "RequiredField")]
        [DataType(DataType.Password)]
        [MinLength(8, ErrorMessage = "PasswordMinLengthError")]
        [Display(Name = "Password")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "RequiredField")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "PasswordsDoNotMatch")]
        [Display(Name = "ConfirmPassword")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Phone Number")]
        public string? PhoneNo { get; set; }

        public string? Address { get; set; }

        [Required(ErrorMessage = "RequiredField")]
        [Display(Name = "UserRole")]
        public string SelectedRole { get; set; } = "Buyer";
    }
}