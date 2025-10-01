using MediCore_SuperFinal.Models;

namespace MediCore_SuperFinal.ViewModels
{
    public class BedDetailsViewModel
    {
        public int BedID { get; set; }
        public string WardName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public int BedNumber { get; set; }
        public bool AvailabilityStatus { get; set; }

        public Patient? AssignedPatient { get; set; }
    }
}
