using MediCore_SuperFinal.Models;

namespace MediCore_SuperFinal.ViewModels
{
    public class MedicationAdministrationViewModel
    {
        public int PatientId { get; set; }
        public int MedicationId { get; set; }
        public string? AdministeredBy { get; set; }
        public string? UserRole { get; set; }

        public double Dose { get; set; }
        public string? Route { get; set; }
        public string? Notes { get; set; }

        public List<MedicationDropdownItem> MedicationList { get; set; } = new List<MedicationDropdownItem>();

        public Patient? Patient { get; internal set; }
        public bool ShowScheduled { get; internal set; }

    }

    public class MedicationDropdownItem
    {
        public int Value { get; set; }              // MedicationId as int
        public string Text { get; set; } = string.Empty;
        public int Schedule { get; set; }           // 0 = non-scheduled, >0 = scheduled
        public bool Selected { get; set; }
    }
}
