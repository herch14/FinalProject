using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class Room
    {
        [Key]
        public int RoomID { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "Room Number cannot exceed 50 characters")]
        public string RoomNumber { get; set; } = string.Empty;
        [Required]
        public int NumberOfBeds { get; set; }

        [Required]
        public int AvailableBeds { get; set; }

        [ForeignKey("Ward")]
        public int WardID { get; set; }
        public Ward? Ward { get; set; }

        public ICollection<Patient>? Patients { get; set; }
        public ICollection<Bed> Beds { get; set; }

    }
}
