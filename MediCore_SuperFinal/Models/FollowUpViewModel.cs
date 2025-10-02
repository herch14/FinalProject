using System;
using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class FollowUpViewModel
    {
        public int VisitID { get; set; }
        public int PatientID { get; set; }

        // Display only (readonly in view)
        public string PatientName { get; set; } = string.Empty;
        public string UrgencyLevel { get; set; } = string.Empty;
        public string PreviousDiagnosis { get; set; } = string.Empty;

        [Required(ErrorMessage = "Current condition is required.")]
        [Display(Name = "Current Condition")]
        public string CurrentCondition { get; set; } = string.Empty;

        [Display(Name = "Medication Updates")]
        public string? MedicationUpdates { get; set; }

        [Required(ErrorMessage = "Instructions are required.")]
        [Display(Name = "Instructions and Recommendations")]
        public string Instructions { get; set; } = string.Empty;

        [DataType(DataType.DateTime)]
        [Display(Name = "Next Follow-Up Date")]
        public DateTime? NextFollowUpDate { get; set; }

        [Display(Name = "Follow-Up Required")]
        public bool IsFollowUpRequired { get; set; } = true;

    }
}
