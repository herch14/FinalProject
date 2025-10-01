using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class PatientTransfer
    {
        [Key]
        public int TransferID { get; set; }

        [Required]
        public int PatientID { get; set; }
        public Patient Patient { get; set; }

        public int? FromBedID { get; set; }
        public Bed? FromBed { get; set; }

        public int? ToBedID { get; set; }
        public Bed? ToBed { get; set; }

        public int? FromWardID { get; set; }
        public Ward? FromWard { get; set; }

        public int? ToWardID { get; set; }
        public Ward? ToWard { get; set; }

        [Required]
        public DateTime TransferDate { get; set; } = DateTime.Now;

        public string Reason { get; set; } = string.Empty;
    }
}

