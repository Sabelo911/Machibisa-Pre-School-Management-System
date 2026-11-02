using Preschool.Application.DTOs.Staff;

namespace Preschool.Web.Models.Staff;

public class StaffIndexViewModel
{
    public IReadOnlyList<StaffDto> Items { get; set; } = Array.Empty<StaffDto>();

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }

    public int TotalPages => PageSize <= 0
        ? 1
        : (int)Math.Ceiling(TotalCount / (double)PageSize);

    // Filter state (round-trip to the view so the search form keeps its values)
    public string? Search { get; set; }
    public string? Role { get; set; }
    public bool? IsActive { get; set; }

    // Dropdown data
    public IReadOnlyList<string> RoleOptions { get; set; } = Array.Empty<string>();
}