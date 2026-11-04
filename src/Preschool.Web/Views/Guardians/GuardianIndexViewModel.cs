using Preschool.Application.DTOs.Guardians;
using Preschool.Application.DTOs.Students;

namespace Preschool.Web.Models.Guardians;

public class GuardianIndexViewModel
{
    public StudentDto Student { get; set; } = new();
    public IReadOnlyList<StudentGuardianDto> Guardians { get; set; } = Array.Empty<StudentGuardianDto>();
}