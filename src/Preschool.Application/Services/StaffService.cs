using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.Staff;
using Preschool.Core.Entities;
using Preschool.Core.Interfaces;

namespace Preschool.Application.Services;

public class StaffService : IStaffService
{
    private readonly IGenericRepository<Staff> _repo;

    public StaffService(IGenericRepository<Staff> repo) => _repo = repo;

    public async Task<(IReadOnlyList<StaffDto> Items, int TotalCount)> GetPagedAsync(
        int page, int pageSize, string? search, string? role, bool? isActive)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;

        var query = _repo.Query();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim();
            query = query.Where(x =>
                x.FirstName.Contains(s) ||
                x.LastName.Contains(s) ||
                x.Email.Contains(s));
        }

        if (!string.IsNullOrWhiteSpace(role))
            query = query.Where(x => x.Role == role);

        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        var total = await query.CountAsync();

        var items = await query
            .OrderBy(x => x.LastName)
            .ThenBy(x => x.FirstName)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(x => ToDto(x))
            .ToListAsync();

        return (items, total);
    }

    public async Task<StaffDto?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<int> CreateAsync(CreateStaffDto dto)
    {
        var entity = new Staff
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Role = dto.Role.Trim(),
            Email = dto.Email.Trim(),
            PhoneNumber = dto.PhoneNumber.Trim(),
            HireDate = dto.HireDate.Date,
            Salary = dto.Salary,
            IsActive = dto.IsActive
        };

        var created = await _repo.AddAsync(entity);
        return created.Id;
    }

    public async Task UpdateAsync(UpdateStaffDto dto)
    {
        var entity = await _repo.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException($"Staff {dto.Id} not found.");

        entity.FirstName = dto.FirstName.Trim();
        entity.LastName = dto.LastName.Trim();
        entity.Role = dto.Role.Trim();
        entity.Email = dto.Email.Trim();
        entity.PhoneNumber = dto.PhoneNumber.Trim();
        entity.HireDate = dto.HireDate.Date;
        entity.Salary = dto.Salary;
        entity.IsActive = dto.IsActive;

        await _repo.UpdateAsync(entity);
    }

    public async Task DeactivateAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id)
            ?? throw new InvalidOperationException($"Staff {id} not found.");

        entity.IsActive = false;
        await _repo.UpdateAsync(entity);
    }

    public async Task DeleteAsync(int id)
    {
        await _repo.DeleteAsync(id);
    }

    public async Task<IReadOnlyList<string>> GetDistinctRolesAsync()
    {
        return await _repo.Query()
            .Where(x => !string.IsNullOrWhiteSpace(x.Role))
            .Select(x => x.Role)
            .Distinct()
            .OrderBy(x => x)
            .ToListAsync();
    }

    private static StaffDto ToDto(Staff s) => new()
    {
        Id = s.Id,
        FirstName = s.FirstName,
        LastName = s.LastName,
        Role = s.Role,
        Email = s.Email,
        PhoneNumber = s.PhoneNumber,
        HireDate = s.HireDate,
        Salary = s.Salary,
        IsActive = s.IsActive
    };
}