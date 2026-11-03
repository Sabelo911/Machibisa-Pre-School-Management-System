using Microsoft.EntityFrameworkCore;
using Preschool.Application.DTOs.AcademicYears;
using Preschool.Core.Entities;
using Preschool.Core.Interfaces;

namespace Preschool.Application.Services;

public class AcademicYearService : IAcademicYearService
{
    private readonly IGenericRepository<AcademicYear> _repo;
    private readonly IGenericRepository<Enrollment> _enrollmentRepo;

    public AcademicYearService(
        IGenericRepository<AcademicYear> repo,
        IGenericRepository<Enrollment> enrollmentRepo)
    {
        _repo = repo;
        _enrollmentRepo = enrollmentRepo;
    }

    public async Task<IReadOnlyList<AcademicYearDto>> GetAllAsync()
    {
        return await _repo.Query()
            .OrderByDescending(y => y.StartDate)
            .Select(y => new AcademicYearDto
            {
                Id = y.Id,
                Name = y.Name,
                StartDate = y.StartDate,
                EndDate = y.EndDate,
                IsActive = y.IsActive
            })
            .ToListAsync();
    }

    public async Task<AcademicYearDto?> GetByIdAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id);
        return entity is null ? null : ToDto(entity);
    }

    public async Task<AcademicYearDto?> GetActiveAsync()
    {
        var entity = await _repo.Query()
            .Where(y => y.IsActive)
            .FirstOrDefaultAsync();
        return entity is null ? null : ToDto(entity);
    }

    public async Task<int> CreateAsync(CreateAcademicYearDto dto)
    {
        if (dto.EndDate < dto.StartDate)
            throw new InvalidOperationException("End date must be on or after start date.");

        var entity = new AcademicYear
        {
            Name = dto.Name.Trim(),
            StartDate = dto.StartDate.Date,
            EndDate = dto.EndDate.Date,
            IsActive = false
        };

        var created = await _repo.AddAsync(entity);
        return created.Id;
    }

    public async Task UpdateAsync(UpdateAcademicYearDto dto)
    {
        if (dto.EndDate < dto.StartDate)
            throw new InvalidOperationException("End date must be on or after start date.");

        var entity = await _repo.GetByIdAsync(dto.Id)
            ?? throw new InvalidOperationException($"Academic year {dto.Id} not found.");

        entity.Name = dto.Name.Trim();
        entity.StartDate = dto.StartDate.Date;
        entity.EndDate = dto.EndDate.Date;
        // IsActive deliberately not updated here — only ActivateAsync changes it

        await _repo.UpdateAsync(entity);
    }

    public async Task ActivateAsync(int id)
    {
        var target = await _repo.GetByIdAsync(id)
            ?? throw new InvalidOperationException($"Academic year {id} not found.");

        if (target.IsActive)
            return; // already active, nothing to do

        // Deactivate all others
        var currentlyActive = await _repo.Query()
            .Where(y => y.IsActive && y.Id != id)
            .ToListAsync();

        foreach (var year in currentlyActive)
        {
            year.IsActive = false;
            await _repo.UpdateAsync(year);
        }

        target.IsActive = true;
        await _repo.UpdateAsync(target);
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await _repo.GetByIdAsync(id)
            ?? throw new InvalidOperationException($"Academic year {id} not found.");

        if (entity.IsActive)
            throw new InvalidOperationException(
                "Cannot delete the active academic year. Activate another year first.");

        var hasEnrollments = await _enrollmentRepo.Query()
            .AnyAsync(e => e.AcademicYearId == id);

        if (hasEnrollments)
            throw new InvalidOperationException(
                "Cannot delete an academic year that has enrollments.");

        await _repo.DeleteAsync(id);
    }

    private static AcademicYearDto ToDto(AcademicYear y) => new()
    {
        Id = y.Id,
        Name = y.Name,
        StartDate = y.StartDate,
        EndDate = y.EndDate,
        IsActive = y.IsActive
    };
}