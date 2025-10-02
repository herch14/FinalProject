using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class Treatment
    {
        [Key]
        public int TreatmentID { get; set; }

        [ForeignKey("Patient")]
        public int PatientID { get; set; }
        public Patient? Patient { get; set; }

        [Required]
        [StringLength(100)]
        public string? TreatmentType { get; set; }  // e.g. Wound care, Medication administration

        [StringLength(200)]
        public string? MedicationName { get; set; } // Optional, for medication-related treatments

        public double? Dosage { get; set; } // e.g. 500
        public string? DosageUnit { get; set; } // mg, ml, etc.

        [StringLength(200)]
        public string? ProcedureDetails { get; set; } // e.g. IV line changed, catheter inserted

        [StringLength(500)]
        public string? Notes { get; set; } // Nurse free-text notes

        public string? TreatedBy { get; set; }  // Nurse/Doctor username

        [DataType(DataType.DateTime)]
        public DateTime Timestamp { get; set; }

        // Optional: vital signs at the time of treatment
        public string? BloodPressure { get; set; }
        public double? Temperature { get; set; }
        public double? SugarLevel { get; set; }

        // Flags
        public bool RequiresFollowUp { get; set; }
        public DateTime? FollowUpDate { get; set; }
    }
}
