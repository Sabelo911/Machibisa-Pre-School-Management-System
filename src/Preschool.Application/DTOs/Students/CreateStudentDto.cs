using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.Students;

public class CreateStudentDto
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^[0-9]{13}$", ErrorMessage = "Birth certificate number must be exactly 13 digits.")]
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