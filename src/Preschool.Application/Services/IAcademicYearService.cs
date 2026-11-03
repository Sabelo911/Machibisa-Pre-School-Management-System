using Preschool.Application.DTOs.AcademicYears;

namespace Preschool.Application.Services;

public interface IAcademicYearService
{
    Task<IReadOnlyList<AcademicYearDto>> GetAllAsync();

    Task<AcademicYearDto?> GetByIdAsync(int id);

    Task<AcademicYearDto?> GetActiveAsync();

    Task<int> CreateAsync(CreateAcademicYearDto dto);

    Task UpdateAsync(UpdateAcademicYearDto dto);

    Task ActivateAsync(int id);

    Task DeleteAsync(int id);
}