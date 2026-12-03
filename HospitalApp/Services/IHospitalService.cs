using HospitalApp.Models;

namespace HospitalApp.Services;


public interface IHospitalService
{
    // ---------------- Dashboard ----------------
    Task<DashboardStats> GetDashboardAsync();

    // ---------------- Departments (1:M parent) ----------------
    Task<List<Department>> GetDepartmentsAsync();
    Task<Department?> GetDepartmentByIdAsync(int id);
    Task AddDepartmentAsync(Department department);
    Task UpdateDepartmentAsync(Department department);
    /// <summary>Safe delete: returns false when the department still has doctors.</summary>
    Task<bool> DeleteDepartmentAsync(int id);

    // ---------------- Doctors (1:M child, 1:1 owner, M:N participant) ----------------
    Task<List<Doctor>> GetDoctorsAsync(int? departmentId, string? search);
    /// <summary>Loads the doctor with Profile + Department + Appointments.Patient (eager loading / Include).</summary>
    Task<Doctor?> GetDoctorByIdAsync(int id);
    /// <summary>Creates a doctor AND his/her single 1:1 profile in one transaction.</summary>
    Task AddDoctorAsync(Doctor doctor, DoctorProfile profile);
    Task UpdateDoctorAsync(Doctor doctor);
    Task UpdateProfileAsync(DoctorProfile profile);
    /// <summary>Safe delete: returns false when the doctor still has appointments.</summary>
    Task<bool> DeleteDoctorAsync(int id);

    // ---------------- Patients ----------------
    Task<List<Patient>> GetPatientsAsync(string? search);
    Task<Patient?> GetPatientByIdAsync(int id);
    Task AddPatientAsync(Patient patient);
    Task UpdatePatientAsync(Patient patient);
    /// <summary>Safe delete: returns false when the patient still has appointments.</summary>
    Task<bool> DeletePatientAsync(int id);

    // ---------------- Appointments (junction entity rows) ----------------
    Task<List<AppointmentDetailRow>> GetAppointmentRowsAsync(string? status, DateTime? date, string? patientName);
    /// <summary>Loads one appointment with its navigation properties (FirstOrDefault).</summary>
    Task<Appointment?> GetAppointmentByIdAsync(int id);
    Task AddAppointmentAsync(Appointment appointment);
    Task UpdateAppointmentAsync(Appointment appointment);
    /// <summary>Cancel an appointment by switching its status (soft cancel).</summary>
    Task<bool> SetAppointmentStatusAsync(int id, string status);
    Task<bool> DeleteAppointmentAsync(int id);
    /// <summary>Business rule check used before booking (Any() demo).</summary>
    Task<bool> IsDoctorBusyAsync(int doctorId, DateTime date, TimeSpan time);

    // ---------------- Q3: named LINQ demonstrations ----------------
    /// <summary>Q3.1 Query syntax: doctors of a selected department.</summary>
    Task<List<Doctor>> QuerySyntax_DoctorsInDepartment(int departmentId);
    /// <summary>Q3.2 Method syntax with Where + Select: search patients and project selected fields.</summary>
    Task<List<PatientSearchResult>> MethodSyntax_SearchPatients(string name);
    /// <summary>Q3.3 Sorting + filtering: appointments ordered by date/time, filtered by status/date.</summary>
    Task<List<Appointment>> SortAndFilterAppointmentsAsync(DateTime? date, string? status);
    /// <summary>Q3.4 Join across related entities: appointment + patient + doctor names.</summary>
    Task<List<AppointmentDetailRow>> Join_AppointmentDetailsAsync(int? take = null);
    /// <summary>Q3.5 Grouping + aggregation: appointment counts per doctor.</summary>
    Task<List<DoctorVisitSummary>> Group_VisitsPerDoctorAsync();
    /// <summary>Q3.5 Grouping + aggregation: doctors + appointment counts per department.</summary>
    Task<List<DepartmentVisitSummary>> Group_SummaryPerDepartmentAsync();
    /// <summary>Q3.6 Any(): does a doctor have at least one appointment?</summary>
    Task<bool> Any_DoctorHasAppointments(int doctorId);
    /// <summary>Q3.6 FirstOrDefault(): today's earliest visit of a doctor.</summary>
    Task<Appointment?> FirstOrDefault_TodaysFirstVisit(int doctorId);
    /// <summary>Q3.6 Count(): number of appointments booked for today.</summary>
    Task<int> Count_TodaysVisits();
}
