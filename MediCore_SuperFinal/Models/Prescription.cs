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

        [ForeignKey("PatientID")]
        public string PatientID { get; set; } // link to Patient entity 

        [Required]
        [StringLength(100)]
        public string Medication { get; set; }

        [Required]
        public int Quantity { get; set; }

        [ForeignKey("DoctorID")]
        public string DoctorID { get; set; }

        public DateTime DatePrescribed { get; set; } = DateTime.Now;

        public ScriptStatus Status { get; set; } = ScriptStatus.New;

        public DateTime? DateForwarded { get; set; }
        public DateTime? DateReceived { get; set; }
        public DateTime? DateVerified { get; set; }

        public ICollection<Doctor> Doctors { get; set; }
        public ICollection<Patient> Patients { get; set; }
    }
}
