using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace MediCore_SuperFinal.Models
{
    public class VitalRecord
    {
        [Key]
        public int VitalRecordID { get; set; }

        [ForeignKey("Patient")]
        [Required]
        public int PatientID { get; set; }

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Blood Pressure is required")]
        [Display(Name = "Blood Pressure")]
        [StringLength(20, ErrorMessage = "Blood Pressure cannot exceed 20 characters")]
        public string BloodPressure { get; set; }

        [Required(ErrorMessage = "Temperature is required")]
        [Display(Name = "Temperature (°C)")]
        [Range(30.0, 45.0, ErrorMessage = "Temperature must be between 30°C and 45°C")]
        public double Temperature { get; set; }

        [Required(ErrorMessage = "Sugar Level is required")]
        [Display(Name = "Sugar Level (mmol/L)")]
        [Range(0.0, 50.0, ErrorMessage = "Sugar Level must be between 0 and 50 mmol/L")]
        public double SugarLevel { get; set; }

        [Required(ErrorMessage = "Pulse is required")]
        [Display(Name = "Pulse (bpm)")]
        [Range(30, 220, ErrorMessage = "Pulse must be between 30 and 220 bpm")]
        public int Pulse { get; set; }

        [Required(ErrorMessage = "Respiration Rate is required")]
        [Display(Name = "Respiration Rate (breaths/min)")]
        [Range(5, 60, ErrorMessage = "Respiration Rate must be between 5 and 60 breaths/min")]
        public int RespirationRate { get; set; }

        [Display(Name = "Oxygen Saturation (%)")]
        [Range(50.0, 100.0, ErrorMessage = "Oxygen Saturation must be between 50% and 100%")]
        public double? OxygenSaturation { get; set; }

        [Display(Name = "Weight (kg)")]
        [Range(0.0, 500.0, ErrorMessage = "Weight must be between 0 and 500 kg")]
        public double? Weight { get; set; }

        [Display(Name = "Height (cm)")]
        [Range(0.0, 300.0, ErrorMessage = "Height must be between 0 and 300 cm")]
        public double? Height { get; set; }

        [ValidateNever]
        public Patient Patient { get; set; }

        [Display(Name = "Recorded By")]
        [StringLength(100)]
        public string? RecordedBy { get; set; }

        public bool IsDeleted { get; set; } = false;
    }
}
