using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.Students;

public class CreateStudentDto
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Birth certificate number")]
    public string BirthCertificateNumber { get; set; } = string.Empty;

    [Required, DataType(DataType.Date)]
    public DateTime DateOfBirth { get; set; } = DateTime.UtcNow.Date.AddYears(-3);

    [StringLength(20)]
    public string? Gender { get; set; }

    [StringLength(500)]
    public string? Allergies { get; set; }

    [StringLength(1000)]
    public string? MedicalNotes { get; set; }

    [Required]
    public int ClassroomId { get; set; }
}