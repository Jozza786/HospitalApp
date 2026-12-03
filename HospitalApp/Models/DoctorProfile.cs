using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models;

public class DoctorProfile
{
    /// <summary>Primary key of the DoctorProfile table.</summary>
    [Key]
    public int DoctorProfileId { get; set; }

    // ---------------- 1:1 relationship: unique FK back to Doctor ----------------
    /// <summary>
    /// Foreign key to Doctor. A unique index is created on this column (Fluent API),
    /// which enforces the 1:1 cardinality at the database level.
    /// </summary>
    [Display(Name = "Doctor")]
    public int DoctorId { get; set; }

    [Required(ErrorMessage = "Qualification is required")]
    [StringLength(100)]
    [Display(Name = "Qualification")]
    public string Qualification { get; set; } = string.Empty;

    [Required(ErrorMessage = "Specialization is required")]
    [StringLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Range(0, 60, ErrorMessage = "Experience must be between 0 and 60 years")]
    [Display(Name = "Years of Experience")]
    public int YearsOfExperience { get; set; }

    [StringLength(1000)]
    public string? Biography { get; set; }

    /// <summary>Navigation property back to the owning Doctor (1:1).</summary>
    public Doctor? Doctor { get; set; }
}
