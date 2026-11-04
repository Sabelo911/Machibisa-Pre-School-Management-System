using Preschool.Application.DTOs.Guardians;
using Preschool.Application.DTOs.Students;

namespace Preschool.Web.Models.Guardians;

public class CreateGuardianFormViewModel
{
    public CreateGuardianDto Guardian { get; set; } = new();
    public int StudentId { get; set; }
    public bool IsPrimary { get; set; }
    public string? RelationshipToStudent { get; set; }

    // For display on the page: "Adding guardian for: Jane Dlamini (Sunflowers)"
    public StudentDto? Student { get; set; }
}