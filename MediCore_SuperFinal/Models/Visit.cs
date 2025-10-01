using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class Visit
    {
        [Key]
        public int VisitID { get; set; }
        public DateTime VisitDate { get; set; }

        public string? Diagnosis { get; set; }
        public string? Treatment { get; set; }
        public string? Instructions { get; set; }
        public string? Medication { get; set; }
        public string? VisitSchedule { get; set; }
        public string? BloodPressure { get; set; }
        public string? HeartRate { get; set; }
        public string? Temperature { get; set; }

        [ForeignKey("PatientID")]
        public int PatientID { get; set; }
        public virtual Patient Patient { get; set; }
    }
}
