using Preschool.Application.DTOs.Classrooms;
using Preschool.Application.DTOs.Students;

namespace Preschool.Web.Models.Students;

public class StudentIndexViewModel
{
    public IReadOnlyList<StudentDto> Items { get; set; } = Array.Empty<StudentDto>();

    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }

    public int TotalPages => PageSize <= 0
        ? 1
        : (int)Math.Ceiling(TotalCount / (double)PageSize);

    // Filter state
    public string? Search { get; set; }
    public int? ClassroomId { get; set; }
    public bool? IncompleteOnly { get; set; }

    // Dropdown data
    public IReadOnlyList<ClassroomDto> ClassroomOptions { get; set; } = Array.Empty<ClassroomDto>();
}