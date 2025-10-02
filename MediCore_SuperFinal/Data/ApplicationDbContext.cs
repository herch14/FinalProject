using MediCore_SuperFinal.Models;
using Microsoft.EntityFrameworkCore;

namespace MediCore_SuperFinal.Data
{
    public class ApplicationDbContext:DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }
        // Your application-specific DbSets
        public DbSet<Administrator> Admins { get; set; }
        public DbSet<Admission> Admissions { get; set; }
        public DbSet<Bed> Beds { get; set; }
        public DbSet<Consumable> Consumables { get; set; }
        public DbSet<ConsumableRequest> ConsumableRequests { get; set; }
        public DbSet<ConsumableStockHistory> ConsumableStockHistories { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<DoctorInstruction> DoctorInstructions { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<MedicationAdministration> MedicationAdministrations { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<DischargeRequest> DischargeRequests { get; set; }

        public DbSet<PatientTransfer> PatientTransfers { get; set; }
        public DbSet<Prescription> Prescriptions { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Treatment> Treatments { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<VitalRecord> VitalRecords { get; set; }
        public DbSet<Ward> Wards { get; set; }
        public DbSet<WardAdministrator> WardAdmins { get; set; }
        public DbSet<Allergy> Allergies { get; set; }
        public DbSet<Condition> Conditions { get; set; }
        public DbSet<Medications> Medication { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========= ConsumableRequest relationships =========
            modelBuilder.Entity<ConsumableRequest>()
                .HasOne(cr => cr.Consumable)
                .WithMany(c => c.ConsumableRequests)
                .HasForeignKey(cr => cr.ConsumableId)
                .OnDelete(DeleteBehavior.Cascade);   // keep cascade here

            modelBuilder.Entity<ConsumableRequest>()
                .HasOne(cr => cr.Ward)
                .WithMany(w => w.ConsumableRequests)
                .HasForeignKey(cr => cr.WardID)
                .OnDelete(DeleteBehavior.Restrict);  // prevent multiple cascade paths


            // ====== Beds relationships ======
            modelBuilder.Entity<Bed>()
                .HasOne(b => b.Room)
                .WithMany(r => r.Beds)
                .HasForeignKey(b => b.RoomID)
                .OnDelete(DeleteBehavior.Cascade);   // Keep cascade (delete beds if room is deleted)

            
        }

    }

}
