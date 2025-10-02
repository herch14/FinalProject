namespace MediCore_SuperFinal.Models
{
    public class AllRecordsViewModel
    {
        public List<Visit>? Visits { get; set; } = new();
        public List<Treatment>? Treatments { get; set; } = new();
        public List<Prescription>? Prescriptions { get; set; } = new();
    }
}
