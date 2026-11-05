using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.Guardians;

public class UpdateGuardianDto
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, StringLength(13, MinimumLength = 13)]
    [RegularExpression(@"^[0-9]{13}$", ErrorMessage = "ID number must be exactly 13 digits.")]
    [Display(Name = "ID number")]
    public string IdNumber { get; set; } = string.Empty;

    [Required, Phone, StringLength(30)]
    public string PhoneNumber { get; set; } = string.Empty;

    public bool HasWhatsApp { get; set; }

    [EmailAddress, StringLength(200)]
    public string? Email { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }
}