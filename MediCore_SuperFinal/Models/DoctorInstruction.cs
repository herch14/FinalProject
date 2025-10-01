using MediCore_SuperFinal.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class DoctorInstruction
    {
        [Key]
        public int InstructionID { get; set; }

        [Required]
        [ForeignKey("Patient")]
        public int PatientID { get; set; }

        [Required]
        public string GivenByDoctorId { get; set; } = string.Empty; // e.g., from logged-in user
        
        [Required]
        public int DoctorID { get; set; }

        [Required]
        public DateTime DateGiven { get; set; } = DateTime.Now;

        [Required]
        [StringLength(1000)]
        public string InstructionText { get; set; } = string.Empty;
        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now;

        public bool IsFollowUpRequired { get; set; } = false;

        [StringLength(500)]
        public string? Notes { get; set; } // extra details or clarifications

        [StringLength(50)]
        public string TargetAudience { get; set; } = "Nurse";

        [Required]
        [StringLength(20)]
        public string Status { get; set; } = "Pending"; // Pending, Completed

        // Navigation
        public Patient? Patient { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
