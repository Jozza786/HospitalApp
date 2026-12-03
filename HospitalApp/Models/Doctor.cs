using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models;


public class Doctor
{
    /// <summary>Primary key of the Doctor table.</summary>
    [Key]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Doctor name is required")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required")]
    [EmailAddress(ErrorMessage = "Please enter a valid email address")]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Please enter a valid phone number")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [Range(0, 100000, ErrorMessage = "Consultation fee must be between 0 and 100000")]
    [Display(Name = "Consultation Fee")]
    public decimal ConsultationFee { get; set; }

    [Display(Name = "Available for booking")]
    public bool IsAvailable { get; set; } = true;

    // ---------------- 1:M relationship: Doctor belongs to one Department ----------------
    /// <summary>Foreign key to the Department this doctor belongs to.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Please select a department")]
    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    /// <summary>Navigation property to the parent Department (1:M).</summary>
    public Department? Department { get; set; }

    // ---------------- 1:1 relationship: Doctor has one DoctorProfile ----------------
    /// <summary>Navigation property for the 1:1 relationship (the FK lives on DoctorProfile.DoctorId).</summary>
    public DoctorProfile? Profile { get; set; }

    // ---------------- M:N relationship via the Appointment associative entity ----------------
    /// <summary>Navigation collection of appointments this doctor receives (junction rows).</summary>
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
