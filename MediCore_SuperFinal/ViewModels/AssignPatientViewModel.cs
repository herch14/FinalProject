using Microsoft.AspNetCore.Mvc.Rendering;

namespace MediCore_SuperFinal.ViewModels
{
    public class AssignPatientViewModel
    {
        public int BedID { get; set; }
        public string WardName { get; set; } = "";
        public string RoomNumber { get; set; } = "";
        public int PatientID { get; set; }
        public List<SelectListItem> Patients { get; set; } = new();
    }
}
