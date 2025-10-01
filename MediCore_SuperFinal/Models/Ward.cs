using System.ComponentModel.DataAnnotations;

namespace MediCore_SuperFinal.Models
{
    public class Ward
    {
        [Key]
        public int WardID { get; set; }

        [Required]
        [StringLength(100, ErrorMessage ="Ward Name cannot exceed 100 characters")]
        public string WardName { get; set; } = string.Empty;

        [Required]
        public int AvailableRooms { get; set; }

        [Required]
        public int Capacity { get; set; }

        public ICollection<Patient>? Patients { get; set; }
        public ICollection<Room> Rooms { get; set; }
        public ICollection<Bed> Beds { get; set; }
        public ICollection<Consumable> Consumables { get; set; } = new List<Consumable>();
        public ICollection<ConsumableRequest> ConsumableRequests { get; set; }


    }
}
