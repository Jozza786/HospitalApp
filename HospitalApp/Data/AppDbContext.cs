using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // ---------------- Q2: DbSet properties (one per entity table) ----------------
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =====================================================================
        // 1) ONE-TO-ONE: Doctor (1) --- (1) DoctorProfile
        //    The FK DoctorId lives on DoctorProfile and gets a UNIQUE index,
        //    so every doctor can have at most one profile.
        // =====================================================================
        modelBuilder.Entity<DoctorProfile>(entity =>
        {
            entity.HasIndex(p => p.DoctorId).IsUnique();

            entity.HasOne(p => p.Doctor)
                  .WithOne(d => d.Profile)
                  .HasForeignKey<DoctorProfile>(p => p.DoctorId)
                  .OnDelete(DeleteBehavior.Cascade); // profile is removed with its doctor
        });

        // =====================================================================
        // 2) ONE-TO-MANY: Department (1) --- (M) Doctor
        //    Every doctor carries the FK DepartmentId.
        // =====================================================================
        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.HasOne(d => d.Department)
                  .WithMany(dep => dep.Doctors)
                  .HasForeignKey(d => d.DepartmentId)
                  .OnDelete(DeleteBehavior.Restrict); // block deleting a department that still has doctors

            entity.Property(d => d.ConsultationFee).HasPrecision(10, 2);
        });

        // =====================================================================
        // 3) MANY-TO-MANY: Patient (M) --- (N) Doctor, resolved through the
        //    Appointment ASSOCIATIVE ENTITY which stores its own attributes
        //    (date, time, reason, status) plus the two FKs.
        // =====================================================================
        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasOne(a => a.Patient)
                  .WithMany(p => p.Appointments)
                  .HasForeignKey(a => a.PatientId)
                  .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(a => a.Doctor)
                  .WithMany(d => d.Appointments)
                  .HasForeignKey(a => a.DoctorId)
                  .OnDelete(DeleteBehavior.Restrict);

            // Helpful index for the "appointments by date" query demo
            entity.HasIndex(a => a.AppointmentDate);

            // Business rule: restrict the allowed status values at the database level
            entity.ToTable(t => t.HasCheckConstraint(
                "CK_Appointments_Status",
                "[Status] IN ('Scheduled', 'Completed', 'Cancelled')"));
        });
    }
}
