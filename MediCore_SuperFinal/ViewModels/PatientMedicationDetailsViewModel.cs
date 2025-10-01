using MediCore_SuperFinal.Models;

namespace MediCore_SuperFinal.ViewModels
{
    public class PatientMedicationDetailsViewModel
    {
        public Patient Patient { get; set; }

        // Last meds administered
        public List<MedicationAdministration> AdministrationHistory { get; set; } = new List<MedicationAdministration>();

        // Extra convenience: Patient allergies (if you want to render them quickly)
        public List<Allergy> Allergies
        {
            get => Patient?.Allergies?.ToList() ?? new List<Allergy>();
        }
    }
}
