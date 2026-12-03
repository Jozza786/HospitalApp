using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Data;

/// <summary>
/// Q2: applies migrations at startup and seeds sample data on first run.
/// Appointment dates are seeded relative to DateTime.Today so that the
/// "today's visits" LINQ demos always return rows on any run day.
/// </summary>
public static class DbSeeder
{
    public static void Initialize(AppDbContext context)
    {
        try
        {
            // Code-First: create the database + tables from migrations if they do not exist
            context.Database.Migrate();

            if (context.Departments.Any())
            {
                return; // database already seeded
            }

            Seed(context);
            context.SaveChanges();
            Console.WriteLine("[DbSeeder] Database migrated and sample data seeded successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(
                "[DbSeeder] Could not reach SQL Server or seed the database.\n" +
                "           Check the 'HospitalDb' connection string in appsettings.json.\n" +
                "           (LocalDB example: Server=(localdb)\\MSSQLLocalDB | SQL Express example: Server=localhost\\SQLEXPRESS)\n" +
                $"           Details: {ex.Message}");
        }
    }

    private static void Seed(AppDbContext context)
    {
        // ---------- Departments (1:M parent entities) ----------
        var cardiology = new Department { Name = "Cardiology", Description = "Heart and blood vessel care", Location = "Block A - 1st Floor" };
        var neurology = new Department { Name = "Neurology", Description = "Brain and nervous system care", Location = "Block B - 2nd Floor" };
        var orthopedics = new Department { Name = "Orthopedics", Description = "Bones, joints and muscles", Location = "Block A - 2nd Floor" };
        var pediatrics = new Department { Name = "Pediatrics", Description = "Medical care for children", Location = "Block C - Ground Floor" };

        context.Departments.AddRange(cardiology, neurology, orthopedics, pediatrics);

        // ---------- Doctors with their 1:1 profiles ----------
        var drAyesha = new Doctor
        {
            FullName = "Dr. Ayesha Khan", Email = "ayesha.khan@hospital.com", Phone = "0300-1112223",
            ConsultationFee = 2500m, IsAvailable = true, Department = cardiology,
            Profile = new DoctorProfile { Qualification = "MBBS, FCPS (Cardiology)", Specialization = "Interventional Cardiology", YearsOfExperience = 12, Biography = "Specialist in coronary angioplasty and heart failure management." }
        };
        var drBilal = new Doctor
        {
            FullName = "Dr. Bilal Ahmed", Email = "bilal.ahmed@hospital.com", Phone = "0301-4445556",
            ConsultationFee = 1800m, IsAvailable = true, Department = cardiology,
            Profile = new DoctorProfile { Qualification = "MBBS, MD (Cardiology)", Specialization = "Echocardiography", YearsOfExperience = 8, Biography = "Focuses on non-invasive cardiac diagnostics." }
        };
        var drSana = new Doctor
        {
            FullName = "Dr. Sana Malik", Email = "sana.malik@hospital.com", Phone = "0302-7778889",
            ConsultationFee = 3000m, IsAvailable = true, Department = neurology,
            Profile = new DoctorProfile { Qualification = "MBBS, FCPS (Neurology)", Specialization = "Stroke and Epilepsy", YearsOfExperience = 15, Biography = "Consultant neurologist with interest in epilepsy surgery evaluation." }
        };
        var drUsman = new Doctor
        {
            FullName = "Dr. Usman Tariq", Email = "usman.tariq@hospital.com", Phone = "0303-2223334",
            ConsultationFee = 2200m, IsAvailable = false, Department = orthopedics,
            Profile = new DoctorProfile { Qualification = "MBBS, FCPS (Orthopedic Surgery)", Specialization = "Sports Injuries", YearsOfExperience = 10, Biography = "Team physician for the university sports department." }
        };
        var drHira = new Doctor
        {
            FullName = "Dr. Hira Butt", Email = "hira.butt@hospital.com", Phone = "0304-5556667",
            ConsultationFee = 1500m, IsAvailable = true, Department = orthopedics,
            Profile = new DoctorProfile { Qualification = "MBBS, MS (Orthopedics)", Specialization = "Spine Care", YearsOfExperience = 6, Biography = "Treats chronic back pain and spinal deformities." }
        };
        var drAli = new Doctor
        {
            FullName = "Dr. Ali Raza", Email = "ali.raza@hospital.com", Phone = "0305-8889990",
            ConsultationFee = 1200m, IsAvailable = true, Department = pediatrics,
            Profile = new DoctorProfile { Qualification = "MBBS, DCH, FCPS (Pediatrics)", Specialization = "Child Immunization", YearsOfExperience = 9, Biography = "Runs the vaccination and well-baby clinic." }
        };

        context.Doctors.AddRange(drAyesha, drBilal, drSana, drUsman, drHira, drAli);

        // ---------- Patients ----------
        var ahmed = new Patient { FullName = "Ahmed Hassan", DateOfBirth = new DateTime(1990, 4, 12), Gender = "Male", Phone = "0321-1213141", BloodGroup = "A+" };
        var fatima = new Patient { FullName = "Fatima Noor", DateOfBirth = new DateTime(1985, 9, 25), Gender = "Female", Phone = "0333-1516171", BloodGroup = "O+" };
        var hamza = new Patient { FullName = "Hamza Sheikh", DateOfBirth = new DateTime(2001, 1, 5), Gender = "Male", Phone = "0345-1819201", BloodGroup = "B+" };
        var zainab = new Patient { FullName = "Zainab Iqbal", DateOfBirth = new DateTime(1978, 12, 30), Gender = "Female", Phone = "0311-2122232", BloodGroup = "AB-" };
        var omar = new Patient { FullName = "Omar Farooq", DateOfBirth = new DateTime(2015, 6, 18), Gender = "Male", Phone = "0300-2425262", BloodGroup = "O-" };

        context.Patients.AddRange(ahmed, fatima, hamza, zainab, omar);

        // ---------- Appointments (M:N junction rows with their own attributes) ----------
        // Dates are relative to today so demos always show "today's visits".
        var today = DateTime.Today;
        var t0900 = new TimeSpan(9, 0, 0);
        var t1030 = new TimeSpan(10, 30, 0);
        var t1200 = new TimeSpan(12, 0, 0);
        var t1400 = new TimeSpan(14, 0, 0);
        var t1600 = new TimeSpan(16, 0, 0);

        context.Appointments.AddRange(
            new Appointment { Patient = ahmed, Doctor = drAyesha, AppointmentDate = today, AppointmentTime = t0900, Reason = "Chest pain follow-up", Status = "Scheduled" },
            new Appointment { Patient = fatima, Doctor = drSana, AppointmentDate = today, AppointmentTime = t1030, Reason = "Recurring migraine", Status = "Scheduled" },
            new Appointment { Patient = hamza, Doctor = drHira, AppointmentDate = today, AppointmentTime = t1400, Reason = "Back pain after sports injury", Status = "Completed" },

            new Appointment { Patient = fatima, Doctor = drAyesha, AppointmentDate = today.AddDays(-2), AppointmentTime = t1200, Reason = "Blood pressure review", Status = "Completed" },
            new Appointment { Patient = zainab, Doctor = drSana, AppointmentDate = today.AddDays(-1), AppointmentTime = t1600, Reason = "Dizziness and vertigo", Status = "Cancelled" },
            new Appointment { Patient = ahmed, Doctor = drBilal, AppointmentDate = today.AddDays(-1), AppointmentTime = t0900, Reason = "Echocardiogram report discussion", Status = "Completed" },

            new Appointment { Patient = omar, Doctor = drAli, AppointmentDate = today.AddDays(1), AppointmentTime = t1030, Reason = "Routine vaccination", Status = "Scheduled" },
            new Appointment { Patient = hamza, Doctor = drUsman, AppointmentDate = today.AddDays(2), AppointmentTime = t1400, Reason = "Knee pain assessment", Status = "Scheduled" },
            new Appointment { Patient = zainab, Doctor = drAyesha, AppointmentDate = today.AddDays(3), AppointmentTime = t1200, Reason = "Palpitations and ECG", Status = "Scheduled" },
            new Appointment { Patient = ahmed, Doctor = drSana, AppointmentDate = today.AddDays(4), AppointmentTime = t0900, Reason = "Numbness in left arm", Status = "Scheduled" },
            new Appointment { Patient = fatima, Doctor = drHira, AppointmentDate = today.AddDays(5), AppointmentTime = t1600, Reason = "Chronic lower back pain", Status = "Scheduled" },
            new Appointment { Patient = omar, Doctor = drBilal, AppointmentDate = today.AddDays(-5), AppointmentTime = t1030, Reason = "Heart murmur screening", Status = "Completed" }
        );
    }
}
