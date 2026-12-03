using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models;

public class Patient
{
    /// <summary>Primary key of the Patient table.</summary>
    [Key]
    public int PatientId { get; set; }

    [Required(ErrorMessage = "Patient name is required")]
    [StringLength(100)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Date of Birth")]
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-30);

    [StringLength(10)]
    public string Gender { get; set; } = "Male";

    [Phone(ErrorMessage = "Please enter a valid phone number")]
    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(5)]
    [Display(Name = "Blood Group")]
    public string? BloodGroup { get; set; }

    /// <summary>
    /// Navigation collection of appointments booked by this patient (M:N junction rows).
    /// </summary>
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
