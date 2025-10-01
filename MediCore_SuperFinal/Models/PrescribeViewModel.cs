using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class PrescribeViewModel
    {
        [Required]
        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public int Age { get; set; }

        public int? DoctorId { get; set; }

        [Required(ErrorMessage = "Medication name is required.")]
        [StringLength(200, ErrorMessage = "Medication name cannot be longer than 200 characters.")]
        public string Medication { get; set; } = string.Empty;

        [StringLength(100, ErrorMessage = "Dosage cannot be longer than 100 characters.")]
        public string? Dosage { get; set; }

        [StringLength(100, ErrorMessage = "Frequency cannot be longer than 100 characters.")]
        public string? Frequency { get; set; }

        [StringLength(100, ErrorMessage = "Duration cannot be longer than 100 characters.")]
        public string? Duration { get; set; }

        [StringLength(500, ErrorMessage = "Additional notes cannot be longer than 500 characters.")]
        public string? AdditionalNotes { get; set; }
    }
}