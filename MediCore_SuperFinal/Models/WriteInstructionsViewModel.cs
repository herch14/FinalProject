using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class WriteInstructionsViewModel
    {
        [Required]
        public int PatientId { get; set; }
        public int? DoctorID { get; set; } // nullable int


        public string PatientName { get; set; } = string.Empty;

        public int Age { get; set; }
        public bool IsFollowUpRequired { get; set; } = false;

        [Required(ErrorMessage = "Instructions are required.")]
        [StringLength(250, ErrorMessage = "Instructions cannot be longer than 500 characters.")]
        public string Instructions { get; set; } = string.Empty;
    }
}