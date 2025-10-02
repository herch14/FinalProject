using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class Doctor
    {
        [Key]
        public int DoctorID { get; set; }
        [Required]
        [StringLength(50)]
        public string? Name { get; set; }

        [Required]
        [StringLength(50)]
        public string? Surname { get; set; }

        [Required]
        [StringLength(50)]
        public string? Specialty { get; set; }
        [Required]
        [StringLength(15)]
        public string? PhoneNumber { get; set; }
        [Required]
        [StringLength(100)]
        public string? Email { get; set; }
        public virtual ICollection<Admission> Admissions { get; set; }

        public int UserID { get; set; }
    }
}
