using MediCore_SuperFinal.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public enum ScriptStatus
    {
        New,
        ForwardedToPharmacy,
        ReceivedFromPharmacy,
        Verified
    }

    public class Prescription
    {
        public int PrescriptionId { get; set; }

        [ForeignKey("Patient")]
        public int PatientID { get; set; }   // make sure it's int, not string
        public Patient Patient { get; set; } = null!;

        [ForeignKey("Medication")]
        public int MedicationID { get; set; }
        public Medications Medication { get; set; } = null!;

        [Required]
        public int Quantity { get; set; }

        [StringLength(100, ErrorMessage = "Dosage cannot be longer than 100 characters.")]
        public string? Dosage { get; set; }

        public string? Frequency { get; set; }

        [StringLength(100, ErrorMessage = "Duration cannot be longer than 100 characters.")]
        public string? Duration { get; set; }

        [StringLength(500, ErrorMessage = "Additional notes cannot be longer than 500 characters.")]
        public string? AdditionalNotes { get; set; }

        [ForeignKey("Doctor")]
        public int? DoctorID { get; set; }   // optional
        public Doctor? Doctor { get; set; }

        public DateTime DatePrescribed { get; set; } = DateTime.Now;

        public ScriptStatus Status { get; set; } = ScriptStatus.New;

        public DateTime? DateForwarded { get; set; }
        public DateTime? DateReceived { get; set; }
        public DateTime? DateVerified { get; set; }
    }
    public class DashboardViewModel
    {
        public int TotalScriptsCount { get; set; }
        public int ProcessedScriptsCount { get; set; }
        public int UnverifiedScriptsCount { get; set; }

        public List<Prescription> NewScripts { get; set; } = new();
        public List<Prescription> ProcessedScriptsList { get; set; } = new();
        public List<Prescription> UnverifiedScriptsList { get; set; } = new();

    }

}
