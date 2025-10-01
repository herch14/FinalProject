using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class Patient
    {
        [Key]
        public int PatientID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "First Name cannot exceed 100 characters")]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "Last Name cannot exceed 100 characters")]
        public string LastName { get; set; } = string.Empty;

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        [Required]
        public string IDNumber { get; set; }

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public DateOnly AdmissionDate { get; set; }

        public bool HasMedicalAid { get; set; }
        public string? MedicalAid { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Email cannot be exceed 50 characters")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string Address { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Phone Number must be 10 digits and start with 0")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [RegularExpression(@"^0\d{9}$", ErrorMessage = "Emergency Phone Number must be 10 digits and start with 0")]
        public string EmergencyPhoneNumber { get; set; } = string.Empty;

        [Required]
        public string NextOfKin { get; set; } = string.Empty;

        //[Required]
        //public string Allergies { get; set; } = string.Empty;

        [Required]
        public string UrgencyLevel { get; set; } = string.Empty;

        [ForeignKey("Ward")]
        public int? WardID { get; set; }
        public virtual Ward? Ward { get; set; }

        [ForeignKey("Room")]
        public int? RoomID { get; set; }
        public virtual Room? Room { get; set; }

        [ForeignKey("Bed")]
        public int? BedID { get; set; }
        public virtual Bed? Bed { get; set; }

        public bool isActive { get; set; } = true;
        public DateTime? DischargeDate { get; set; }
        public string? DischargeReason { get; set; }
        public string? DischargedBy { get; set; }

        // Helper properties for display
        [NotMapped]
        public string WardName => Ward?.WardName ?? "N/A";

        [NotMapped]
        public int? BedNumber => Bed?.BedNumber;

        [NotMapped]
        public string BedNumberDisplay => Bed != null ? Bed.BedNumber.ToString() : "N/A";
        [NotMapped]
        public string RoomNumber => Room?.RoomNumber ?? "N/A";

        public virtual ICollection<Admission> Admissions { get; set; }
        public virtual ICollection<VitalRecord> Vitals { get; set; }
        public virtual ICollection<Visit> Visits { get; set; }
        public virtual ICollection<Treatment> Treatments { get; set; }
        public virtual ICollection<MedicationAdministration> MedicationAdministrations { get; set; } = new List<MedicationAdministration>();
        public virtual ICollection<Prescription> Prescriptions { get; set; }
        public virtual ICollection<DoctorInstruction> DoctorInstructions { get; set; }
        public virtual ICollection<Allergy> Allergies { get; set; } = new List<Allergy>();
        

        public Patient()
        {
            Admissions = new List<Admission>();
            Visits = new List<Visit>();
            Vitals = new List<VitalRecord>();
            Treatments = new List<Treatment>();
            MedicationAdministrations = new List<MedicationAdministration>();
            DoctorInstructions = new List<DoctorInstruction>();
            Allergies = new List<Allergy>();
            Prescriptions = new List<Prescription>();
        }
    }
}
