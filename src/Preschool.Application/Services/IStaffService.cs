using Preschool.Application.DTOs.Staff;

namespace Preschool.Application.Services;

public interface IStaffService
{
    Task<(IReadOnlyList<StaffDto> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search, string? role, bool? isActive);

    Task<StaffDto?> GetByIdAsync(int id);

    Task<int> CreateAsync(CreateStaffDto dto);

    Task UpdateAsync(UpdateStaffDto dto);

    Task DeactivateAsync(int id);

    Task DeleteAsync(int id);

    Task<IReadOnlyList<string>> GetDistinctRolesAsync();
}