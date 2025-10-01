using System;
using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class Condition
    {
        public int ConditionId { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } // e.g., Hypertension, Asthma

        [Required]
        [StringLength(100)]
        public string Category { get; set; } // Chronic, Infectious, Genetic, Acute, Other

        [StringLength(500)]
        public string? Description { get; set; }

        [StringLength(50)]
        public string? Severity { get; set; } // Optional: Mild, Moderate, Severe, etc.

        [StringLength(20)]
        public string? Status { get; set; } // Active / Inactive

        [StringLength(20)]
        public string? ICD10Code { get; set; } // e.g., I10 for Hypertension

        [StringLength(50)]
        public string? SNOMEDCode { get; set; } // Optional SNOMED CT code

        public DateTime LastUpdated { get; set; }
        public string? LastUpdatedBy { get; set; }
    }
}
