using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class PrescribeViewModel
    {
        public int PatientID { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public int DoctorID { get; set; }
        public string DoctorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a medication")]
        public int MedicationID { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be greater than 0")]
        public int Quantity { get; set; }

        [Required(ErrorMessage = "Dosage is required")]
        [StringLength(100, ErrorMessage = "Dosage cannot exceed 100 characters")]
        public string Dosage { get; set; } = string.Empty;

        [Required(ErrorMessage = "Frequency is required")]
        [StringLength(100, ErrorMessage = "Frequency cannot exceed 100 characters")]
        public string Frequency { get; set; } = string.Empty;

        [Required(ErrorMessage = "Duration is required")]
        [StringLength(100, ErrorMessage = "Duration cannot exceed 100 characters")]
        public string Duration { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "Additional notes cannot exceed 250 characters")]
        public string AdditionalNotes { get; set; } = string.Empty;

        public List<SelectListItem> Medications { get; set; } = new List<SelectListItem>();
    }
}