using HospitalApp.Data;
using HospitalApp.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalApp.Services;

public class HospitalService : IHospitalService
{
    private readonly IDbContextFactory<AppDbContext> _factory;

    public HospitalService(IDbContextFactory<AppDbContext> factory)
    {
        _factory = factory;
    }

    private AppDbContext CreateContext() => _factory.CreateDbContext();

    // =====================================================================
    // DASHBOARD (Q4)
    // =====================================================================
    public async Task<DashboardStats> GetDashboardAsync()
    {
        using var db = CreateContext();
        var today = DateTime.Today;

        var stats = new DashboardStats
        {
            DepartmentCount = await db.Departments.CountAsync(),
            DoctorCount = await db.Doctors.CountAsync(),
            PatientCount = await db.Patients.CountAsync(),
            AppointmentCount = await db.Appointments.CountAsync(),

            // Q3.6 Count(): how many visits are booked today?
            TodaysAppointments = await db.Appointments.CountAsync(a => a.AppointmentDate == today),

            ScheduledCount = await db.Appointments.CountAsync(a => a.Status == "Scheduled"),
            CompletedCount = await db.Appointments.CountAsync(a => a.Status == "Completed"),
            CancelledCount = await db.Appointments.CountAsync(a => a.Status == "Cancelled"),

            // Q3.5 aggregation: doctors + appointments counted per department
            DepartmentSummary = await db.Departments
                .Select(dep => new DepartmentVisitSummary
                {
                    DepartmentId = dep.DepartmentId,
                    DepartmentName = dep.Name,
                    DoctorCount = dep.Doctors.Count(),
                    AppointmentCount = dep.Doctors.SelectMany(d => d.Appointments).Count()
                })
                .OrderByDescending(s => s.AppointmentCount)
                .ToListAsync()
        };

        stats.RecentAppointments = await JoinAppointmentsQuery(db, take: 8);
        return stats;
    }

    // =====================================================================
    // DEPARTMENTS CRUD
    // =====================================================================
    public async Task<List<Department>> GetDepartmentsAsync()
    {
        using var db = CreateContext();
        return await db.Departments
            .Include(d => d.Doctors)                 // 1:M navigation loaded for the dashboard / tables
            .OrderBy(d => d.Name)
            .ToListAsync();
    }

    public async Task<Department?> GetDepartmentByIdAsync(int id)
    {
        using var db = CreateContext();
        return await db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == id);
    }

    public async Task AddDepartmentAsync(Department department)
    {
        using var db = CreateContext();
        db.Departments.Add(department);
        await db.SaveChangesAsync();
    }

    public async Task UpdateDepartmentAsync(Department department)
    {
        using var db = CreateContext();
        var existing = await db.Departments.FirstOrDefaultAsync(d => d.DepartmentId == department.DepartmentId);
        if (existing == null) return;
        existing.Name = department.Name;
        existing.Description = department.Description;
        existing.Location = department.Location;
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        using var db = CreateContext();
        var dept = await db.Departments
            .Include(d => d.Doctors)                 // check the 1:M side before deleting
            .FirstOrDefaultAsync(d => d.DepartmentId == id);
        if (dept == null) return false;

        if (dept.Doctors.Count > 0) return false;    // safe delete: FK Restrict would fail
        db.Departments.Remove(dept);
        await db.SaveChangesAsync();
        return true;
    }

    // =====================================================================
    // DOCTORS CRUD
    // =====================================================================
    public async Task<List<Doctor>> GetDoctorsAsync(int? departmentId, string? search)
    {
        using var db = CreateContext();

        // Q3.1 QUERY SYNTAX: find doctors in a selected department (plus optional name search)
        var query = from d in db.Doctors
                        .Include(d => d.Department)
                        .Include(d => d.Profile)
                    where (departmentId == null || d.DepartmentId == departmentId)
                          && (string.IsNullOrWhiteSpace(search) || d.FullName.Contains(search))
                    orderby d.FullName
                    select d;

        return await query.ToListAsync();
    }

    public async Task<Doctor?> GetDoctorByIdAsync(int id)
    {
        using var db = CreateContext();

        // Q5: eager loading across ALL three relationships with Include / ThenInclude
        return await db.Doctors
            .Include(d => d.Profile)                          // 1:1
            .Include(d => d.Department)                       // 1:M parent
            .Include(d => d.Appointments)                     // M:N junction rows
                .ThenInclude(a => a.Patient)                  // patient seen through each appointment
            .FirstOrDefaultAsync(d => d.DoctorId == id);      // Q3.6 FirstOrDefault()
    }

    public async Task AddDoctorAsync(Doctor doctor, DoctorProfile profile)
    {
        using var db = CreateContext();
        // 1:1 creation: attaching the profile navigation lets EF Core insert both
        // rows in one SaveChanges and link them through the unique FK.
        doctor.Profile = profile;
        db.Doctors.Add(doctor);
        await db.SaveChangesAsync();
    }

    public async Task UpdateDoctorAsync(Doctor doctor)
    {
        using var db = CreateContext();
        var existing = await db.Doctors.FirstOrDefaultAsync(d => d.DoctorId == doctor.DoctorId);
        if (existing == null) return;
        existing.FullName = doctor.FullName;
        existing.Email = doctor.Email;
        existing.Phone = doctor.Phone;
        existing.ConsultationFee = doctor.ConsultationFee;
        existing.IsAvailable = doctor.IsAvailable;
        existing.DepartmentId = doctor.DepartmentId;
        await db.SaveChangesAsync();
    }

    public async Task UpdateProfileAsync(DoctorProfile profile)
    {
        using var db = CreateContext();
        var existing = await db.DoctorProfiles.FirstOrDefaultAsync(p => p.DoctorProfileId == profile.DoctorProfileId);
        if (existing == null) return;
        existing.Qualification = profile.Qualification;
        existing.Specialization = profile.Specialization;
        existing.YearsOfExperience = profile.YearsOfExperience;
        existing.Biography = profile.Biography;
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeleteDoctorAsync(int id)
    {
        using var db = CreateContext();
        var doctor = await db.Doctors
            .Include(d => d.Appointments)
            .FirstOrDefaultAsync(d => d.DoctorId == id);
        if (doctor == null) return false;

        if (doctor.Appointments.Count > 0) return false; // safe delete: FK Restrict would fail
        db.Doctors.Remove(doctor);                        // DoctorProfile row is removed too (cascade)
        await db.SaveChangesAsync();
        return true;
    }

    // =====================================================================
    // PATIENTS CRUD
    // =====================================================================
    public async Task<List<Patient>> GetPatientsAsync(string? search)
    {
        using var db = CreateContext();

        // Method syntax with Where (filtering) + Include so each row can show its visit count
        var query = db.Patients.Include(p => p.Appointments).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.FullName.Contains(search)
                                     || (p.Phone != null && p.Phone.Contains(search)));
        }

        return await query
            .OrderBy(p => p.FullName)             // sorting
            .ToListAsync();
    }

    public async Task<Patient?> GetPatientByIdAsync(int id)
    {
        using var db = CreateContext();
        // Load the patient with all junction rows and the doctor behind each one
        return await db.Patients
            .Include(p => p.Appointments)
                .ThenInclude(a => a.Doctor!)
                    .ThenInclude(d => d.Department)
            .FirstOrDefaultAsync(p => p.PatientId == id);
    }

    public async Task AddPatientAsync(Patient patient)
    {
        using var db = CreateContext();
        db.Patients.Add(patient);
        await db.SaveChangesAsync();
    }

    public async Task UpdatePatientAsync(Patient patient)
    {
        using var db = CreateContext();
        var existing = await db.Patients.FirstOrDefaultAsync(p => p.PatientId == patient.PatientId);
        if (existing == null) return;
        existing.FullName = patient.FullName;
        existing.DateOfBirth = patient.DateOfBirth;
        existing.Gender = patient.Gender;
        existing.Phone = patient.Phone;
        existing.BloodGroup = patient.BloodGroup;
        await db.SaveChangesAsync();
    }

    public async Task<bool> DeletePatientAsync(int id)
    {
        using var db = CreateContext();
        var patient = await db.Patients
            .Include(p => p.Appointments)
            .FirstOrDefaultAsync(p => p.PatientId == id);
        if (patient == null) return false;

        if (patient.Appointments.Count > 0) return false; // safe delete: FK Restrict would fail
        db.Patients.Remove(patient);
        await db.SaveChangesAsync();
        return true;
    }

    // =====================================================================
    // APPOINTMENTS CRUD (junction entity rows)
    // =====================================================================
    public async Task<List<AppointmentDetailRow>> GetAppointmentRowsAsync(string? status, DateTime? date, string? patientName)
    {
        using var db = CreateContext();
        // The appointment screen reuses the Q3.4 join query with filters
        return await JoinAppointmentsQuery(db, status, date, patientName);
    }

    public async Task<Appointment?> GetAppointmentByIdAsync(int id)
    {
        using var db = CreateContext();
        // Q3.6 FirstOrDefault(): a single junction row with its navigation properties
        return await db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .FirstOrDefaultAsync(a => a.AppointmentId == id);
    }

    public async Task AddAppointmentAsync(Appointment appointment)
    {
        using var db = CreateContext();
        db.Appointments.Add(appointment);
        await db.SaveChangesAsync();
    }

    public async Task UpdateAppointmentAsync(Appointment appointment)
    {
        using var db = CreateContext();
        var existing = await db.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == appointment.AppointmentId);
        if (existing == null) return;
        existing.PatientId = appointment.PatientId;
        existing.DoctorId = appointment.DoctorId;
        existing.AppointmentDate = appointment.AppointmentDate;
        existing.AppointmentTime = appointment.AppointmentTime;
        existing.Reason = appointment.Reason;
        existing.Status = appointment.Status;
        await db.SaveChangesAsync();
    }

    public async Task<bool> SetAppointmentStatusAsync(int id, string status)
    {
        using var db = CreateContext();
        var appt = await db.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == id);
        if (appt == null) return false;
        appt.Status = status; // "Cancelled" = soft cancel, history is preserved
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAppointmentAsync(int id)
    {
        using var db = CreateContext();
        var appt = await db.Appointments.FirstOrDefaultAsync(a => a.AppointmentId == id);
        if (appt == null) return false;
        db.Appointments.Remove(appt);
        await db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsDoctorBusyAsync(int doctorId, DateTime date, TimeSpan time)
    {
        using var db = CreateContext();
        // Q3.6 Any(): at least one non-cancelled appointment at that exact slot?
        return await db.Appointments.AnyAsync(a =>
            a.DoctorId == doctorId
            && a.AppointmentDate == date
            && a.AppointmentTime == time
            && a.Status != "Cancelled");
    }

    // =====================================================================
    // Q3: NAMED LINQ DEMONSTRATIONS
    // =====================================================================

    /// <summary>Q3.1 QUERY SYNTAX: doctors belonging to a selected department.</summary>
    public async Task<List<Doctor>> QuerySyntax_DoctorsInDepartment(int departmentId)
    {
        using var db = CreateContext();
        var query = from d in db.Doctors
                    where d.DepartmentId == departmentId
                    orderby d.FullName
                    select d;
        return await query.ToListAsync();
    }

    /// <summary>Q3.2 METHOD SYNTAX with Where + Select: search patients by name and project chosen fields only.</summary>
    public async Task<List<PatientSearchResult>> MethodSyntax_SearchPatients(string name)
    {
        using var db = CreateContext();
        return await db.Patients
            .Where(p => p.FullName.Contains(name))
            .OrderBy(p => p.FullName)
            .Select(p => new PatientSearchResult     // projection: only the fields we need
            {
                PatientId = p.PatientId,
                FullName = p.FullName,
                Phone = p.Phone,
                BloodGroup = p.BloodGroup
            })
            .ToListAsync();
    }

    /// <summary>Q3.3 SORTING + FILTERING: appointments sorted by date then time, filtered by status/date.</summary>
    public async Task<List<Appointment>> SortAndFilterAppointmentsAsync(DateTime? date, string? status)
    {
        using var db = CreateContext();
        var query = db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsQueryable();

        if (date.HasValue)
        {
            query = query.Where(a => a.AppointmentDate == date.Value);
        }
        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(a => a.Status == status);
        }

        return await query
            .OrderBy(a => a.AppointmentDate)          // sorting
            .ThenBy(a => a.AppointmentTime)
            .ToListAsync();
    }

    /// <summary>Q3.4 JOIN across related entities (explicit query-syntax join over 4 tables).</summary>
    public async Task<List<AppointmentDetailRow>> Join_AppointmentDetailsAsync(int? take = null)
    {
        using var db = CreateContext();
        return await JoinAppointmentsQuery(db, take: take);
    }

    /// <summary>Q3.5 GROUPING + AGGREGATION: count appointments per doctor.</summary>
    public async Task<List<DoctorVisitSummary>> Group_VisitsPerDoctorAsync()
    {
        using var db = CreateContext();
        return await db.Appointments
            .GroupBy(a => new
            {
                a.DoctorId,
                DoctorName = a.Doctor!.FullName,
                DepartmentName = a.Doctor.Department!.Name
            })
            .Select(g => new DoctorVisitSummary
            {
                DoctorId = g.Key.DoctorId,
                DoctorName = g.Key.DoctorName,
                DepartmentName = g.Key.DepartmentName,
                TotalAppointments = g.Count(),                   // aggregate: COUNT
                Completed = g.Count(x => x.Status == "Completed"),
                Cancelled = g.Count(x => x.Status == "Cancelled")
            })
            .OrderByDescending(x => x.TotalAppointments)
            .ToListAsync();
    }

    /// <summary>Q3.5 GROUPING + AGGREGATION: doctors + appointments per department.</summary>
    public async Task<List<DepartmentVisitSummary>> Group_SummaryPerDepartmentAsync()
    {
        using var db = CreateContext();
        return await db.Departments
            .Select(dep => new DepartmentVisitSummary
            {
                DepartmentId = dep.DepartmentId,
                DepartmentName = dep.Name,
                DoctorCount = dep.Doctors.Count(),
                AppointmentCount = dep.Doctors.SelectMany(d => d.Appointments).Count()
            })
            .OrderByDescending(x => x.AppointmentCount)
            .ToListAsync();
    }

    /// <summary>Q3.6 Any(): whether a doctor has at least one appointment.</summary>
    public async Task<bool> Any_DoctorHasAppointments(int doctorId)
    {
        using var db = CreateContext();
        return await db.Appointments.AnyAsync(a => a.DoctorId == doctorId);
    }

    /// <summary>Q3.6 FirstOrDefault(): today's earliest visit of a doctor (null when none).</summary>
    public async Task<Appointment?> FirstOrDefault_TodaysFirstVisit(int doctorId)
    {
        using var db = CreateContext();
        var today = DateTime.Today;
        return await db.Appointments
            .Include(a => a.Patient)
            .Where(a => a.DoctorId == doctorId && a.AppointmentDate == today)
            .OrderBy(a => a.AppointmentTime)
            .FirstOrDefaultAsync();
    }

    /// <summary>Q3.6 Count(): number of appointments booked for today.</summary>
    public async Task<int> Count_TodaysVisits()
    {
        using var db = CreateContext();
        return await db.Appointments.CountAsync(a => a.AppointmentDate == DateTime.Today);
    }

    // =====================================================================
    // Private helper: the Q3.4 join used by both the LINQ lab and the
    // appointments screen, with optional filters.
    // =====================================================================
    private static async Task<List<AppointmentDetailRow>> JoinAppointmentsQuery(
        AppDbContext db,
        string? status = null,
        DateTime? date = null,
        string? patientName = null,
        int? take = null)
    {
        var query =
            from a in db.Appointments
            join p in db.Patients on a.PatientId equals p.PatientId          // FK -> Patient
            join d in db.Doctors on a.DoctorId equals d.DoctorId            // FK -> Doctor
            join dep in db.Departments on d.DepartmentId equals dep.DepartmentId
            where (string.IsNullOrWhiteSpace(status) || a.Status == status)
                  && (date == null || a.AppointmentDate == date.Value)
                  && (string.IsNullOrWhiteSpace(patientName) || p.FullName.Contains(patientName))
            orderby a.AppointmentDate descending, a.AppointmentTime
            select new AppointmentDetailRow
            {
                AppointmentId = a.AppointmentId,
                Date = a.AppointmentDate,
                Time = a.AppointmentTime,
                PatientName = p.FullName,
                DoctorName = d.FullName,
                DepartmentName = dep.Name,
                Reason = a.Reason,
                Status = a.Status
            };

        if (take.HasValue)
        {
            query = query.Take(take.Value);
        }

        return await query.ToListAsync();
    }
}
