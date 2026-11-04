using Preschool.Application.DTOs.Guardians;
using Preschool.Application.DTOs.Students;

namespace Preschool.Web.Models.Guardians;

public class LinkGuardianViewModel
{
    public int StudentId { get; set; }
    public int GuardianId { get; set; }
    public bool IsPrimary { get; set; }
    public string? RelationshipToStudent { get; set; }

    public StudentDto? Student { get; set; }
    public GuardianDto? Guardian { get; set; }
}