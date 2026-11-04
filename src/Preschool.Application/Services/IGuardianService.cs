using Preschool.Application.DTOs.Guardians;

namespace Preschool.Application.Services;

public interface IGuardianService
{
    // Guardian person CRUD
    Task<IReadOnlyList<GuardianDto>> GetAllAsync(string? search);
    Task<GuardianDto?> GetByIdAsync(int id);
    Task<int> CreateAsync(CreateGuardianDto dto);
    Task UpdateAsync(UpdateGuardianDto dto, string? changedByUserId);
    Task DeleteAsync(int id);

    // Links
    Task<IReadOnlyList<StudentGuardianDto>> GetGuardiansForStudentAsync(int studentId);
    Task<IReadOnlyList<StudentGuardianDto>> GetStudentsForGuardianAsync(int guardianId);

    Task<int> CreateAndLinkAsync(CreateGuardianDto dto, int studentId, bool isPrimary, string? relationship);
    Task<int> LinkExistingAsync(CreateGuardianLinkDto dto);
    Task UnlinkAsync(int linkId);
    Task SetPrimaryAsync(int linkId);
}