using Preschool.Application.DTOs.Students;

namespace Preschool.Application.Services;

public interface IStudentService
{
    Task<(IReadOnlyList<StudentDto> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search, int? classroomId, bool? incompleteOnly);

    Task<StudentDto?> GetByIdAsync(int id);

    Task<IReadOnlyList<StudentDto>> GetByClassroomAsync(int classroomId);

    Task<int> CreateAsync(CreateStudentDto dto);

    Task UpdateAsync(UpdateStudentDto dto, string? changedByUserId);

    Task DeleteAsync(int id);

    Task SetPhotoAsync(int id, string photoUrl);
}