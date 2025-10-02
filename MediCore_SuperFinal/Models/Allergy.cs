using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class Allergy
    {
        public int AllergyId { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        public string Category { get; set; } // Food, Drug, Environmental, Other

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Severity { get; set; } // Mild, Moderate, Severe, Life-threatening

        [StringLength(20)]
        public string? Status { get; set; } // Active / Inactive

        public DateTime LastUpdated { get; set; }
        public string? LastUpdatedBy { get; set; }

        // Foreign key
        public int PatientID { get; set; }
        public Patient? Patient { get; set; }
    }
}
