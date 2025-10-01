using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class WriteInstructionsViewModel
    {
        [Required]
        public int PatientId { get; set; }

        public string PatientName { get; set; } = string.Empty;

        public int Age { get; set; }


        [Required(ErrorMessage = "Instructions are required.")]
        [StringLength(500, ErrorMessage = "Instructions cannot be longer than 500 characters.")]
        public string Instructions { get; set; } = string.Empty;
    }
}