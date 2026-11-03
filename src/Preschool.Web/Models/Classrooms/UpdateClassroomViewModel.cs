using Preschool.Application.DTOs.Classrooms;
using Preschool.Application.DTOs.Staff;

namespace Preschool.Web.Models.Classrooms;

public class UpdateClassroomViewModel
{
    public UpdateClassroomDto Classroom { get; set; } = new();
    public IReadOnlyList<StaffDto> AvailableTeachers { get; set; } = Array.Empty<StaffDto>();
}