using Preschool.Application.DTOs.Classrooms;
using Preschool.Application.DTOs.Students;

namespace Preschool.Web.Models.Students;

public class UpdateStudentViewModel
{
    public UpdateStudentDto Student { get; set; } = new();
    public IReadOnlyList<ClassroomDto> ClassroomOptions { get; set; } = Array.Empty<ClassroomDto>();
}