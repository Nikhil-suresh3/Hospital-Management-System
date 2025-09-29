
using Microsoft.EntityFrameworkCore;
namespace CureHospital.Models
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
        : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<LabReport> LabReports { get; set; }
        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<BillingSection> BillingSections { get; set; }
        public DbSet<DispenseLog> DispenseLogs { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Doctor>()
                .HasMany(d => d.Appointments)
                .WithOne(a => a.Doctor)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict); // 👈 Prevent cascade

            modelBuilder.Entity<Patient>()
                .HasMany(p => p.Appointments)
                .WithOne(a => a.Patient)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Cascade); // 👈 Keep cascade if needed
            modelBuilder.Entity<LabReport>()
                .HasOne(r => r.Patient)
                .WithMany(p => p.LabReports)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict); // ✅ Prevent cascade

            modelBuilder.Entity<LabReport>()
                .HasOne(r => r.Doctor)
                .WithMany(d => d.LabReports)
                .HasForeignKey(r => r.DoctorId)
                .OnDelete(DeleteBehavior.Cascade); // ✅ Keep cascade if needed

        }
    }
}