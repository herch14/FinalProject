using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using MediCore_SuperFinal.Models;

namespace MediCore_SuperFinal.Models
{
    public class Medications
    {
        [Key]
        public int MedicationID { get; set; }

        [Required]
        [StringLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string GenericName { get; set; } = string.Empty;
        [Required]
        public int Schedule { get; set; }
        [Required]
        public int Unit { get; set; }

        [StringLength(50)]
        public string DosageForm { get; set; } = string.Empty;  // Tablet, Syrup, Injection, etc.

        [StringLength(50)]
        public string Strength { get; set; } = string.Empty;    // e.g., 250mg, 10mg/ml

        [NotMapped]
        public string Dosage => $"{DosageForm}{Strength}";   // e.g., 500mg, 5ml

        [StringLength(100)]
        public string Manufacturer { get; set; } = string.Empty;

        [Range(0, int.MaxValue)]
        public int QuantityOnHand { get; set; }  // Stock count

        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ExpiryDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime DateAdded { get; set; } = DateTime.Now;

        [StringLength(250)]
        public string? Notes { get; set; }
        public virtual ICollection<MedicationAdministration> Administration { get; set; }

    }
}
