using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models;

public class Appointment
{
    /// <summary>Primary key of the Appointment table.</summary>
    [Key]
    public int AppointmentId { get; set; }

    // ---------------- FK #1: which patient booked the appointment ----------------
    [Range(1, int.MaxValue, ErrorMessage = "Please select a patient")]
    [Display(Name = "Patient")]
    public int PatientId { get; set; }

    // ---------------- FK #2: which doctor will attend the appointment ----------------
    [Range(1, int.MaxValue, ErrorMessage = "Please select a doctor")]
    [Display(Name = "Doctor")]
    public int DoctorId { get; set; }

    [Display(Name = "Appointment Date")]
    public DateTime AppointmentDate { get; set; } = DateTime.Today;

    [Display(Name = "Appointment Time")]
    public TimeSpan AppointmentTime { get; set; } = new TimeSpan(9, 0, 0);

    [Required(ErrorMessage = "Reason for the visit is required")]
    [StringLength(300)]
    public string Reason { get; set; } = string.Empty;

    /// <summary>Status: Scheduled, Completed or Cancelled (enforced by a DB check constraint).</summary>
    [Required]
    [StringLength(20)]
    public string Status { get; set; } = "Scheduled";

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    /// <summary>Navigation property to the patient who booked (1:M side).</summary>
    public Patient? Patient { get; set; }

    /// <summary>Navigation property to the doctor who will attend (1:M side).</summary>
    public Doctor? Doctor { get; set; }

    /// <summary>Allowed status values (kept in sync with the database check constraint).</summary>
    public static readonly string[] Statuses = { "Scheduled", "Completed", "Cancelled" };
}
