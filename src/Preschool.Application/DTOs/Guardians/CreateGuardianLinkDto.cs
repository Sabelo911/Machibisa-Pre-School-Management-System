using System.ComponentModel.DataAnnotations;

namespace Preschool.Application.DTOs.Guardians;

public class CreateGuardianLinkDto
{
    [Required]
    public int StudentId { get; set; }

    [Required]
    public int GuardianId { get; set; }

    public bool IsPrimary { get; set; }

    [StringLength(50)]
    public string? RelationshipToStudent { get; set; }
}