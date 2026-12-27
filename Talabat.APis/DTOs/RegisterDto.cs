using System.ComponentModel.DataAnnotations;

namespace Talabat.APis.DTOs
{
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
         public string DisplayName { get; set; }
        [Required]
        [Phone]
        public string PhoneNumber { get; set; }
        [Required]
        [RegularExpression("(?=^.{8,64}$)(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[!@#$%^&amp;*()_+]).*$",
        ErrorMessage = "Password must be 8 to 64 characters with 1 Uppercase, 1 Lowercase, 1 Digit, 1 Special Character")]
        public string Password{ get; set; }
    }
}
