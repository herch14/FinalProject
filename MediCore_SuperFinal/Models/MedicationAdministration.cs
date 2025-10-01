using System.ComponentModel.DataAnnotations;
using MediCore_SuperFinal.Models;

namespace MediCore_SuperFinal.Models
{
    public class MedicationAdministration
    {
        [Key]
        public int MedicationAdministrationId { get; set; }
        public int PatientId { get; set; }
        public int MedicationId { get; set; }

        // Navigation Property
        public virtual Medications ? Medication { get; set; }

        [Required]
        public string? AdministeredBy { get; set; }

        [Required]
        public DateTime DateAdministered { get; set; }

        [Required]
        [Range(0.1, 1000)]
        public double Dose { get; set; } // e.g., 500 mg

        public string? Route { get; set; } = "Oral"; // Oral, IV, IM, etc.
        public string? Notes { get; set; }
        public bool OnSchedule { get; set; } = true; // for late/early doses

        public Patient? Patient { get; set; }
    }
}
