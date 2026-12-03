namespace HospitalApp.Models;

/// <summary>Projection result for the Q3 method-syntax patient search (Where + Select).</summary>
public class PatientSearchResult
{
    public int PatientId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? BloodGroup { get; set; }
}

/// <summary>Projection result for the Q3 JOIN across Appointment, Patient, Doctor and Department.</summary>
public class AppointmentDetailRow
{
    public int AppointmentId { get; set; }
    public DateTime Date { get; set; }
    public TimeSpan Time { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

/// <summary>Aggregation result for the Q3 grouping query: appointments per doctor.</summary>
public class DoctorVisitSummary
{
    public int DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public int TotalAppointments { get; set; }
    public int Completed { get; set; }
    public int Cancelled { get; set; }
}

/// <summary>Aggregation result for the Q3 grouping query: appointments + doctors per department.</summary>
public class DepartmentVisitSummary
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int DoctorCount { get; set; }
    public int AppointmentCount { get; set; }
}

/// <summary>Dashboard aggregate snapshot (Q4 dashboard).</summary>
public class DashboardStats
{
    public int DepartmentCount { get; set; }
    public int DoctorCount { get; set; }
    public int PatientCount { get; set; }
    public int AppointmentCount { get; set; }
    public int TodaysAppointments { get; set; }
    public int ScheduledCount { get; set; }
    public int CompletedCount { get; set; }
    public int CancelledCount { get; set; }
    public List<DepartmentVisitSummary> DepartmentSummary { get; set; } = new();
    public List<AppointmentDetailRow> RecentAppointments { get; set; } = new();
}
