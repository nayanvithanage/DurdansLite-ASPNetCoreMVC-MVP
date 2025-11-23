using DurdansLite.Models;
using Microsoft.EntityFrameworkCore;

namespace DurdansLite.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // DbSets
        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Hospital> Hospitals { get; set; }
        public DbSet<DoctorAvailability> DoctorAvailabilities { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Patient Configuration
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.HasKey(e => e.PatientId);
                entity.HasIndex(e => e.ContactNumber);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            });

            // Doctor Configuration
            modelBuilder.Entity<Doctor>(entity =>
            {
                entity.HasKey(e => e.DoctorId);
                entity.Property(e => e.ConsultationFee).HasColumnType("decimal(18,2)");
                entity.HasIndex(e => e.Specialization);
            });

            // Hospital Configuration
            modelBuilder.Entity<Hospital>(entity =>
            {
                entity.HasKey(e => e.HospitalId);
                entity.HasIndex(e => e.Name);
            });

            // DoctorAvailability Configuration
            modelBuilder.Entity<DoctorAvailability>(entity =>
            {
                entity.HasKey(e => e.AvailabilityId);

                entity.HasOne(e => e.Doctor)
                    .WithMany(d => d.Availabilities)
                    .HasForeignKey(e => e.DoctorId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Hospital)
                    .WithMany(h => h.DoctorAvailabilities)
                    .HasForeignKey(e => e.HospitalId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Appointment Configuration
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasKey(e => e.AppointmentId);

                entity.HasOne(e => e.Patient)
                    .WithMany(p => p.Appointments)
                    .HasForeignKey(e => e.PatientId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Doctor)
                    .WithMany(d => d.Appointments)
                    .HasForeignKey(e => e.DoctorId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Hospital)
                    .WithMany(h => h.Appointments)
                    .HasForeignKey(e => e.HospitalId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(e => new { e.DoctorId, e.AppointmentDate, e.AppointmentTime })
                    .IsUnique();
            });
        }
    }
}
