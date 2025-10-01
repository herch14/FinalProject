namespace MediCore_SuperFinal.Models
{
    public class BusinessInfoViewModel
    {
        public string HospitalName { get; set; } = "MediCore Hospital";
        public string Address { get; set; } = "123 Health St, Medical City, SA 12345";
        public string Phone { get; set; } = "+27 123 456 789";
        public string Email { get; set; } = "info@medicore.com";
        public string Website { get; set; } = "www.medicore.com";
        public string Description { get; set; } = "MediCore is a leading hospital providing comprehensive healthcare services, including emergency care, surgery, and specialized treatments.";
        public string LogoUrl { get; set; } = "~/images/logo.png";
        public DateTime EstablishedDate { get; set; } = new DateTime(2000, 1, 1);
        public int NumberOfBeds { get; set; } = 500;
        public string Specialties { get; set; } = "Cardiology, Oncology, Pediatrics, Orthopedics";
    }
}