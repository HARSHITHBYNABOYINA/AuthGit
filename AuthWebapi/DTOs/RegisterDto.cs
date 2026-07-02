using System.ComponentModel.DataAnnotations;

namespace AuthWebapi.DTOs
{
    public class RegisterDto
    {
        [Required]
        [StringLength(20, MinimumLength = 4)]
        public string Username { get; set; } = string.Empty;
            
        [Required]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [RegularExpression(
            @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$",
            ErrorMessage = "Password must contain at least one uppercase, one lowercase, one number, one special character and be at least 8 characters.")]
        public string Password { get; set; } = string.Empty;
    }
}
