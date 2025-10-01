using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
        public class LoginViewModel
        {
            [Required]
            [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
            [EmailAddress(ErrorMessage = "Invalid email address.")]
            public string Email { get; set; }

            [Required]
            [DataType(DataType.Password)]
            public string Password { get; set; }

            public bool RememberMe { get; set; }
        }
    
}