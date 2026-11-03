using Preschool.Application.DTOs.Classrooms;
using Preschool.Application.DTOs.Staff;

namespace Preschool.Application.Services;

public interface IClassroomService
{
    Task<IReadOnlyList<ClassroomDto>> GetAllAsync();

    Task<ClassroomDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateClassroomDto dto);

    Task UpdateAsync(UpdateClassroomDto dto);

    Task DeleteAsync(int id);

    Task<IReadOnlyList<StaffDto>> GetAvailableTeachersAsync();
}