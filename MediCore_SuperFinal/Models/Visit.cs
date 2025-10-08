using MediCore_SuperFinal.Models;
using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class Visit
    {
        [Key]
        public int VisitID { get; set; }
        [Required]
        public int PatientID { get; set; }
        [Required]
        public DateTime VisitDate { get; set; }
        [StringLength(100)]
        public string? VisitSchedule { get; set; }
        [Required]
        [StringLength(100)]
        public string? Diagnosis { get; set; }
        [StringLength(200)]
        [Required]
        public string? Treatment { get; set; }
        [StringLength(200)]
        [Required]
        public string? Medication { get; set; }  // Keep the original string property
        [StringLength(50)]
        [Required]
        public string? BloodPressure { get; set; }
        [StringLength(50)]
        [Required]
        public string? HeartRate { get; set; }
        [StringLength(50)]
        [Required]
        public string? Temperature { get; set; }
        public bool IsFollowUpRequired { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime? FollowUpDate { get; set; }
        public string? Instructions { get; set; }

        public int? MedicationID { get; set; }  // Foreign key
        public virtual Patient? Patient { get; set; } // Nullable navigation property
        public virtual Medications? PrescribedMedication { get; set; }  // Renamed navigation property
    }
}