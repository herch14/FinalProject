using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Numerics;

namespace MediCore_SuperFinal.Models
{
    public class Admission
    {
        [Key]
        public int AdmissionID { get; set; }

        [ForeignKey("PatientID")]
        public int PatientID { get; set; }

        public virtual Patient Patient { get; set; }

        [ForeignKey("AdminID")]
        public int AdminID { get; set; }

        public virtual WardAdministrator Admin { get; set; }

        [ForeignKey("DoctorID")]
        public int DoctorID { get; set; }
        public virtual Doctor Doctor { get; set; }

        [ForeignKey("BedID")]
        public int BedID { get; set; }
        public virtual Bed Bed { get; set; }

        [Required]
        public DateOnly AdmissionDate { get; set; }
    }
}
