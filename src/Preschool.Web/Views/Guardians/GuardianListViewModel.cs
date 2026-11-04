using Preschool.Application.DTOs.Guardians;

namespace Preschool.Web.Models.Guardians;

public class GuardianListViewModel
{
    public IReadOnlyList<GuardianDto> Items { get; set; } = Array.Empty<GuardianDto>();
    public string? Search { get; set; }
}