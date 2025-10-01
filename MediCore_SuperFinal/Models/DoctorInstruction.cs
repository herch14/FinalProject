using System.ComponentModel.DataAnnotations;
using MediCore_SuperFinal.Models;

namespace MediCore_SuperFinal.Models
{
    public class DoctorInstruction
    {
        [Key]
        public int InstructionId { get; set; }

        [Required]
        public int PatientId { get; set; }

        [Required]
        public string GivenByDoctorId { get; set; } = string.Empty; // e.g., from logged-in user

        [Required]
        public DateTime DateGiven { get; set; } = DateTime.Now;

        [Required]
        [StringLength(1000)]
        public string InstructionText { get; set; } = string.Empty;


        [StringLength(500)]
        public string? Notes { get; set; } // extra details or clarifications

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed

        // Navigation
        public Patient? Patient { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
