using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public enum UserRole
    {
        Nurse,
        NursingSister
    }

    public class ApplicationUser
    {
        [Key]
        public string ID { get; set; }
        public string FullName { get; set; }
        public UserRole Role { get; set; }
    }
}
