using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediCore_SuperFinal.Models
{
    public class VitalRecord
    {
        [Key]
        public int VitalRecordId { get; set; }

        [ForeignKey("Patient")]
        public int PatientId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.Now;

        [Display(Name = "Blood Pressure")]
        public string? BloodPressure { get; set; }

        [Display(Name = "Temperature (°C)")]
        public double? Temperature { get; set; }

        [Display(Name = "Sugar Level (mmol/L)")]
        public double? SugarLevel { get; set; }

        [Display(Name = "Pulse (bpm)")]
        public int? Pulse { get; set; }

        [Display(Name = "Respiration Rate (breaths/min)")]
        public int? RespirationRate { get; set; }

        [Display(Name = "Oxygen Saturation (%)")]
        public double? OxygenSaturation { get; set; }

        [Display(Name = "Weight (kg)")]
        public double? Weight { get; set; }

        [Display(Name = "Height (cm)")]
        public double? Height { get; set; }

        [ValidateNever]
        public Patient Patient { get; set; }

        [Display(Name = "Recorded By")]
        public string? RecordedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
