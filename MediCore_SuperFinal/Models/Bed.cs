using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MediCore_SuperFinal.Models
{
    public class Bed
    {
        [Key]
        public int BedID { get; set; }

        [ForeignKey("Ward")]
        public int WardID { get; set; }
        public Ward? Ward { get; set; }

        [ForeignKey("Room")]
        public int RoomID { get; set; }
        public Room? Room { get; set; }

        public bool Available { get; set; } = true;

        public ICollection<Patient>? Patients { get; set; }
       
        public string AvailabilityStatus => Available ? "Available" : "Occupied";

    }
}
