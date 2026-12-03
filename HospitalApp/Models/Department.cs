using System.ComponentModel.DataAnnotations;

namespace HospitalApp.Models;


public class Department
{
    /// <summary>Primary key of the Department table.</summary>
    [Key]
    public int DepartmentId { get; set; }

    [Required(ErrorMessage = "Department name is required")]
    [StringLength(100)]
    [Display(Name = "Department Name")]
    public string Name { get; set; } = string.Empty;

    [StringLength(250)]
    [Display(Name = "Description")]
    public string? Description { get; set; }

    [StringLength(50)]
    [Display(Name = "Wing / Location")]
    public string? Location { get; set; }

    /// <summary>
    /// Navigation property (1:M side). One department holds a collection of doctors.
    /// </summary>
    public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
}
