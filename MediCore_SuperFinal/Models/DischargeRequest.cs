using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class DischargeRequest
    {
        [Key]
        public int RequestID { get; set; }

        [ForeignKey("Patient")]
        public int PatientID { get; set; }
        public virtual Patient Patient { get; set; }

        [Required]
        public string RequestedBy { get; set; } = string.Empty; // Doctor username/email

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public bool IsApproved { get; set; } = false; // Ward Admin approves
        public DateTime? ApprovedDate { get; set; }

        public string? ApprovedBy { get; set; } // Ward Admin name/email
    }
}
