using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters.")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(13, ErrorMessage = "Password cannot exceed 13 characters.")]
        public string Password { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "Role cannot exceed 100 characters.")]
        public string Role { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        public virtual ICollection<Employee> Employees { get; set; }
        public virtual ICollection<Administrator> Admin { get; set; }

    }
}
