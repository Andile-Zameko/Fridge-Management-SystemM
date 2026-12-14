using System.ComponentModel.DataAnnotations;

namespace FridgeManagementSystem.Models
{
    public class LoginViewModel
    {
        [Required]
        [MinLength(4, ErrorMessage = "Username must be at least 4 characters long.")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[0-9])(?=.*[\W]).{6,}$", ErrorMessage = "Password must be at least 6 characters long, contain at least one digit, and one special character.")]
        public string Password { get; set; }
        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }

    }
}
